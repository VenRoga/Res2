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
            var res = new List<InvestRes>();

            int ostTime = context.TotalTime - context.CurrentTime;
            if (ostTime <= 0)
            {
                return res;
            }

            var activeBuilds = player.View
                .Where(v => !v.IsCompleted(context.CurrentTime))
                .ToList();

            if (activeBuilds.Count >= 4) // Не берем больше 4 одновременных строек, чтобы не перегрузить бюджет
            {
                return res;
            }

            decimal currentBurn = activeBuilds.Sum(v =>  // Считаем текущую ежемесячную нагрузку от уже запущенных строек
            {
                int left = Math.Max(1, v.End - context.CurrentTime + 1);
                return v.Price / left;
            });

            var q = PickHardBuildingKind(player, context, ostTime);
            if (!context.Build.TryGetValue(q, out var spec) || spec.Time > ostTime)
            {
                return res;
            }

            decimal cost = spec.Time > 0 ? spec.Price / spec.Time : spec.Price;
            decimal totalCost = currentBurn + cost;

            if (Money < spec.Price || Money < totalCost * 3m) //проверяем, что хватает на полную стоимость стройки + запас на 3 месяца
            {
                return res;
            }

            int count = 1;
            if (activeBuilds.Count <= 1 && ostTime >= spec.Time + 2 && Money >= spec.Price * 2m && Money >= (currentBurn + cost * 2m) * 6m) // Если строек мало, времени с запасом и денег хватает на 6 месяцев двойной нагрузки - строим сразу 2 объекта
            {
                count = 2;
            }

            res.Add(new InvestRes(q, count));
            return res;
        }

        protected override List<ListRes> ResList(IPlayer player, IGameContext context)
        {
            var res = new List<ListRes>();

            var houses = player.View
                .Where(v => v.Build.Kind != BuildingKindEnum.Supermarket && v.IsCompleted(context.CurrentTime) && v.UnSoldSquare > 0m)
                .ToList();

            if (houses.Count == 0)
            {
                return res;
            }

            decimal flag = GetHardHousingFlag(context, player);
            decimal adPool = Math.Max(0m, Money * 0.15m); // Выделяем общий лимит на рекламу жилья (до 15% от остатка денег)

            foreach (var house in houses)
            {
                decimal cost2 = house.Square > 0 ? house.Build.Price / house.Square : 0m;
                decimal qualityBonus = house.Build.Kind switch // Дополнительная наценка за класс жилья
                {
                    BuildingKindEnum.BrickHouse => 0.08m,
                    BuildingKindEnum.MonolithicHouse => 0.04m,
                    _ => 0m
                };

                decimal price = Math.Round(cost2 * (flag + qualityBonus), 0);

                decimal potentialRevenue = price * house.UnSoldSquare;

                decimal adBudget = Math.Min( // Бюджет на рекламу дома: 5% от потенциальной выручки, но не больше доли из общего пула
                    Math.Round(potentialRevenue * 0.05m, 0),
                    Math.Round(adPool / houses.Count, 0)
                );

                res.Add(new ListRes(house.Id, house.UnSoldSquare, price, Math.Max(0m, adBudget)));
            }

            return res;
        }

        protected override List<AdDecisions> ResAd(IPlayer player, IGameContext context)
        {
            var res = new List<AdDecisions>();

            var activeMarkets = player.View
                .Where(v => v.Build.Kind == BuildingKindEnum.Supermarket && v.IsCompleted(context.CurrentTime))
                .ToList();

            if (activeMarkets.Count == 0 || Money < 300_000m)
            {
                return res;
            }

            decimal seasonShare = context.Season switch // Доля бюджета на рекламу супермаркетов зависит от сезонного спроса
            {
                SeasonEnum.Winter => 0.08m,
                SeasonEnum.Autumn => 0.06m,
                SeasonEnum.Summer => 0.04m,
                _ => 0.02m
            };

            decimal totalMarketAd = Math.Min(400_000m * activeMarkets.Count, Math.Round(Money * seasonShare, 0));
            decimal perMarket = Math.Round(totalMarketAd / activeMarkets.Count, 0);

            if (perMarket <= 0m)
            {
                return res;
            }

            foreach (var market in activeMarkets)
            {
                res.Add(new AdDecisions(market.Id, perMarket));
            }

            return res;
        }

        private static BuildingKindEnum PickHardBuildingKind(IPlayer player, IGameContext context, int ostTime)
        {
            int supermarkets = player.View.Count(v => v.Build.Kind == BuildingKindEnum.Supermarket);
            int houses = player.View.Count(v => v.Build.Kind != BuildingKindEnum.Supermarket);

            if (houses >= 2 && supermarkets == 0 && context.Build.ContainsKey(BuildingKindEnum.Supermarket) && // Если уже есть 2+ дома и ни одного супермаркета — добираем супермаркет для баланса
                context.Build[BuildingKindEnum.Supermarket].Time <= ostTime)
            {
                return BuildingKindEnum.Supermarket;
            }

            if (ostTime <= 6 && context.Build.ContainsKey(BuildingKindEnum.Supermarket))  // В конце игры (осталось <= 6 ходов) выгоднее достроить быстрый супермаркет
            {
                return BuildingKindEnum.Supermarket;
            }

            if ((context.Season == SeasonEnum.Spring || context.Season == SeasonEnum.Summer) && ostTime >= 9)  // Весной и летом при достаточном запасе времени делаем ставку на более маржинальные дома
            {
                if (context.Build.ContainsKey(BuildingKindEnum.BrickHouse) && context.Build[BuildingKindEnum.BrickHouse].Time <= ostTime)
                {
                    return BuildingKindEnum.BrickHouse;
                }

                if (context.Build.ContainsKey(BuildingKindEnum.MonolithicHouse) && context.Build[BuildingKindEnum.MonolithicHouse].Time <= ostTime)
                {
                    return BuildingKindEnum.MonolithicHouse;
                }
            }

            return context.Build.ContainsKey(BuildingKindEnum.PanelHouse)
                ? BuildingKindEnum.PanelHouse
                : BuildingKindEnum.Supermarket;
        }

        private static decimal GetHardHousingFlag(IGameContext context, IPlayer player)
        {
            decimal flag = context.Season switch
            {
                SeasonEnum.Autumn => 1.45m,
                SeasonEnum.Summer => 1.35m,
                SeasonEnum.Spring => 1.25m,
                SeasonEnum.Winter => 1.18m,
                _ => 1.25m
            };

            decimal rivalsSoldSquare = context.Players // Считаем объем продаж конкурентов: если рынок перенасыщен, немного снижаем наценку
                .Where(p => p.Id != player.Id) 
                .SelectMany(p => p.Contract)
                .Sum(c => c.Square);

            if (rivalsSoldSquare > 2000m)
            {
                flag -= 0.05m;
            }

            return Math.Max(1.08m, flag); // Минимальная наценка +8%, чтобы не уйти в минус
        }
    }
}