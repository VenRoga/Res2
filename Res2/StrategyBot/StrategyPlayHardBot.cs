using System;
using System.Collections.Generic;
using System.Linq;
using Res2ContractsLib.Dtos.Decisions;
using Res2ContractsLib.Enums;
using Res2ContractsLib.Interfaces;
using Res2ContractsLib.Interfaces.BaseContext;

namespace Res2.StrategyBot
{
    public class StrategyPlayHardBot : StrategyPlayMediumBot
    {
        public override string Name => "Hard Bot";
        public override string Description => "Контролирует денежный поток строек, учитывает рынок и конкурентов, оптимизирует цену и рекламу";

        protected override List<InvestRes> InvestRes(IPlayer player, IGameContext context)
        {
            var result = new List<InvestRes>();

            int remainingMonths = context.TotalTime - context.CurrentTime;
            if (remainingMonths <= 0)
                return result;

            var activeBuilds = player.View
                .Where(v => !v.IsCompleted(context.CurrentTime))
                .ToList();

            if (activeBuilds.Count >= 4)
                return result;

            // Оцениваем примерную ежемесячную нагрузку от уже начатых строек
            decimal currentMonthlyBurn = activeBuilds.Sum(v =>
            {
                int left = Math.Max(1, v.End - context.CurrentTime + 1);
                return v.Price / left;
            });

            var targetKind = PickHardBuildingKind(player, context, remainingMonths);
            if (!context.Build.TryGetValue(targetKind, out var spec) || spec.Time > remainingMonths)
                return result;

            decimal newMonthlyCost = spec.Time > 0 ? spec.Price / spec.Time : spec.Price;
            decimal totalProjectedMonthly = currentMonthlyBurn + newMonthlyCost;

            // Требуем запас денег хотя бы на 3 месяца суммарной нагрузки по стройкам
            if (player.Money < totalProjectedMonthly * 3m)
                return result;

            int count = 1;
            // Если денег заметно больше текущей нагрузки и впереди достаточно времени, можно взять 2 объекта
            if (activeBuilds.Count <= 1 && remainingMonths >= spec.Time + 2 && player.Money >= totalProjectedMonthly * 6m)
                count = 2;

            result.Add(new InvestRes(targetKind, count));
            return result;
        }

        protected override List<ListRes> ResList(IPlayer player, IGameContext context)
        {
            var result = new List<ListRes>();

            var houses = player.View
                .Where(v => v.Build.Kind != BuildingKindEnum.Supermarket && v.UnSoldSquare > 0m)
                .ToList();

            if (houses.Count == 0)
                return result;

            decimal baseMarkup = GetHardHousingMarkup(context, player);
            // Оставляем часть баланса на текущие стройки и супермаркеты
            decimal availableAdPool = Math.Max(0m, player.Money * 0.15m);

            foreach (var house in houses)
            {
                decimal costPerM2 = house.Square > 0 ? house.Build.Price / house.Square : 0m;
                // Более дорогие/качественные дома получают чуть более высокую наценку
                decimal qualityBonus = house.Build.Kind switch
                {
                    BuildingKindEnum.BrickHouse => 0.08m,
                    BuildingKindEnum.MonolithicHouse => 0.04m,
                    _ => 0m
                };

                decimal price = Math.Round(costPerM2 * (baseMarkup + qualityBonus), 0);

                // Выставляем сразу всю доступную площадь, чтобы быстрее оборачивать капитал
                decimal potentialRevenue = price * house.UnSoldSquare;
                decimal adBudget = Math.Min(
                    Math.Round(potentialRevenue * 0.05m, 0),
                    Math.Round(availableAdPool / houses.Count, 0)
                );

                result.Add(new ListRes(house.Id, house.UnSoldSquare, price, Math.Max(0m, adBudget)));
            }

            return result;
        }

        protected override List<AdDecisions> ResAd(IPlayer player, IGameContext context)
        {
            var result = new List<AdDecisions>();

            var activeMarkets = player.View
                .Where(v => v.Build.Kind == BuildingKindEnum.Supermarket && v.IsCompleted(context.CurrentTime))
                .ToList();

            if (activeMarkets.Count == 0 || player.Money < 300_000m)
                return result;

            // В высокий сезон для супермаркетов даём больше рекламы, в межсезонье — умеренно
            decimal seasonShare = context.Season switch
            {
                SeasonEnum.Winter => 0.08m,
                SeasonEnum.Autumn => 0.06m,
                SeasonEnum.Summer => 0.04m,
                _ => 0.02m
            };

            decimal totalMarketAd = Math.Min(400_000m * activeMarkets.Count, Math.Round(player.Money * seasonShare, 0));
            decimal perMarket = Math.Round(totalMarketAd / activeMarkets.Count, 0);

            if (perMarket <= 0m)
                return result;

            foreach (var market in activeMarkets)
            {
                result.Add(new AdDecisions(market.Id, perMarket));
            }

            return result;
        }

        private static BuildingKindEnum PickHardBuildingKind(IPlayer player, IGameContext context, int remainingMonths)
        {
            int supermarkets = player.View.Count(v => v.Build.Kind == BuildingKindEnum.Supermarket);
            int houses = player.View.Count(v => v.Build.Kind != BuildingKindEnum.Supermarket);

            // Поддерживаем связку жилых объектов и супермаркетов для синергии и стабильного денежного потока
            if (houses >= 2 && supermarkets == 0 && context.Build.ContainsKey(BuildingKindEnum.Supermarket) &&
                context.Build[BuildingKindEnum.Supermarket].Time <= remainingMonths)
            {
                return BuildingKindEnum.Supermarket;
            }

            // Если до конца игры осталось мало месяцев, строим самое быстрое из доступного
            if (remainingMonths <= 6 && context.Build.ContainsKey(BuildingKindEnum.Supermarket))
                return BuildingKindEnum.Supermarket;

            // Под высокий сезон по жилью (лето/осень) предпочитаем BrickHouse или MonolithicHouse
            if ((context.Season == SeasonEnum.Spring || context.Season == SeasonEnum.Summer) && remainingMonths >= 9)
            {
                if (context.Build.ContainsKey(BuildingKindEnum.BrickHouse) && context.Build[BuildingKindEnum.BrickHouse].Time <= remainingMonths)
                    return BuildingKindEnum.BrickHouse;

                if (context.Build.ContainsKey(BuildingKindEnum.MonolithicHouse) && context.Build[BuildingKindEnum.MonolithicHouse].Time <= remainingMonths)
                    return BuildingKindEnum.MonolithicHouse;
            }

            return context.Build.ContainsKey(BuildingKindEnum.PanelHouse)
                ? BuildingKindEnum.PanelHouse
                : BuildingKindEnum.Supermarket;
        }

        private static decimal GetHardHousingMarkup(IGameContext context, IPlayer player)
        {
            decimal markup = context.Season switch
            {
                SeasonEnum.Autumn => 1.45m,
                SeasonEnum.Summer => 1.35m,
                SeasonEnum.Spring => 1.25m,
                SeasonEnum.Winter => 1.18m,
                _ => 1.25m
            };

            // Если у конкурентов уже много проданных квадратных метров, чуть сдерживаем цену ради объёма продаж
            decimal rivalsSoldSquare = context.Players
                .Where(p => p.Id != player.Id)
                .SelectMany(p => p.Contract)
                .Sum(c => c.Square);

            if (rivalsSoldSquare > 2000m)
                markup -= 0.05m;

            return Math.Max(1.08m, markup);
        }
    }
}