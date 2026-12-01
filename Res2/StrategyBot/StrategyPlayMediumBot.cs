using System;
using System.Collections.Generic;
using System.Linq;
using Res2ContractsLib.Dtos.Decisions;
using Res2ContractsLib.Enums;
using Res2ContractsLib.Interfaces;
using Res2ContractsLib.Interfaces.BaseContext;

namespace Res2.StrategyBot
{
    public class StrategyPlayMediumBot : StrategyPlayEasyBot
    {
        public override string Name => "Medium Bot";
        public override string Description => "Учитывает сезонность, гибко назначает цену на жилье и подключает умеренную рекламу";

        protected override List<InvestRes> InvestRes(IPlayer player, IGameContext context)
        {
            var res = new List<InvestRes>();

            int ostTime = context.TotalTime - context.CurrentTime;
            int activeBuilds = player.View.Count(v => !v.IsCompleted(context.CurrentTime));
            if (activeBuilds >= 3 || ostTime <= 0)
            {
                return res;
            }
            var q = PickBuildingKind(player, context);
            if (!context.Build.TryGetValue(q, out var spec) || spec.Time > ostTime)
            {
                return res;
            }

            decimal Cost = spec.Time > 0 ? spec.Price / spec.Time : spec.Price;
            decimal reserveMonths = Math.Min(4m, Math.Max(1m, spec.Time)); //не требуем запас больше полной стоимости при короткой стройке

            if (Money >= spec.Price && Money >= Cost * reserveMonths)
            {
                res.Add(new InvestRes(q, 1)); //оставляем деньги минимум на 4 месяца стройки
            }

            return res;
        }

        protected override List<ListRes> ResList(IPlayer player, IGameContext context)
        {
            var res = new List<ListRes>();
            var houses = player.View.Where(v => v.Build.Kind != BuildingKindEnum.Supermarket && v.IsCompleted(context.CurrentTime) && v.UnSoldSquare > 0m);

            decimal flag = GetHousingFlag(context.Season);
            decimal availableMoney = Math.Max(0m, Money); //учитываем списание рекламы по мере прохода по домам

            foreach (var house in houses)
            {
                decimal Cost2 = house.Square > 0 ? house.Build.Price / house.Square : 0m;
                decimal price = Math.Round(Cost2 * flag, 0);

                decimal potentialRevenue = price * house.UnSoldSquare;

                decimal adBudget = Math.Min(Math.Round(potentialRevenue * 0.03m, 0), Math.Max(0m, availableMoney * 0.1m)); // Небольшой бюджет на рекламу (3% от стоимости выставляемого лота), если хватает денег
                availableMoney = Math.Max(0m, availableMoney - adBudget);

                res.Add(new ListRes(house.Id, house.UnSoldSquare, price, adBudget));
            }

            return res;
        }

        protected override List<AdDecisions> ResAd(IPlayer player, IGameContext context)
        {
            var res = new List<AdDecisions>();

            if (context.Season != SeasonEnum.Winter && context.Season != SeasonEnum.Autumn) // Рекламируем готовые супермаркеты в сезоны повышенного спроса на них
            {
                return res;
            }

            var activeMarkets = player.View.Where(v => v.Build.Kind == BuildingKindEnum.Supermarket && v.IsCompleted(context.CurrentTime)).ToList();

            if (activeMarkets.Count == 0 || Money < 200_000m)
            {
                return res;
            }

            decimal budgetPerMarket = Math.Min(150_000m, Math.Round(Money * 0.05m / activeMarkets.Count, 0));
            if (budgetPerMarket <= 0m)
            {
                return res;
            }

            foreach (var market in activeMarkets)
            {
                res.Add(new AdDecisions(market.Id, budgetPerMarket));
            }

            return res;
        }

        private static BuildingKindEnum PickBuildingKind(IPlayer player, IGameContext context)
        {
            int completedMarkets = player.View.Count(v => v.Build.Kind == BuildingKindEnum.Supermarket); //учитываем уже строящиеся супермаркеты
            int completedHouses = player.View.Count(v => v.Build.Kind != BuildingKindEnum.Supermarket && v.IsCompleted(context.CurrentTime));

            if (completedHouses > 0 && completedMarkets == 0 && context.Build.ContainsKey(BuildingKindEnum.Supermarket))
            {
                return BuildingKindEnum.Supermarket; // Поддерживаем базовый баланс супермаркетов и жилых домов
            }


            if ((context.Season == SeasonEnum.Spring || context.Season == SeasonEnum.Summer || context.Season == SeasonEnum.Autumn) && context.Build.ContainsKey(BuildingKindEnum.MonolithicHouse)) // Перед высоким сезоном по жилью (лето/осень) делаем ставку на более маржинальные дома 
            {
                return BuildingKindEnum.MonolithicHouse;
            }

            return context.Build.ContainsKey(BuildingKindEnum.PanelHouse) ? BuildingKindEnum.PanelHouse : BuildingKindEnum.Supermarket;
        }

        private static decimal GetHousingFlag(SeasonEnum season) => season switch
        {
            SeasonEnum.Autumn => 1.40m,
            SeasonEnum.Summer => 1.32m,
            SeasonEnum.Spring => 1.25m,
            SeasonEnum.Winter => 1.18m,
            _ => 1.25m
        };
    }
}