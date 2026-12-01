using Res2ContractsLib.Dtos.Decisions;
using Res2ContractsLib.Dtos.Player;
using Res2ContractsLib.Enums;
using Res2ContractsLib.Interfaces;
using Res2ContractsLib.Interfaces.BaseContext;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Res2.StrategyBot
{
    /// <summary>
    /// Самый простой бот для игры, чередует стройку супермаркета и жилья, продает жилье с фиксированной наценкой, не использует рекламу
    /// от него будут строиться более сложные боты, которые переопределяют методы InvestRes и ResList
    /// </summary>
    public class StrategyPlayEasyBot : IPlayerStrategy
    {
        public virtual string Name => "Easy Bot";
        public virtual string Description => "Строит базовые объекты при наличии запаса денег и продает жилье с фиксированной наценкой";

        protected decimal Money { get; private set; }

        public Res Res(IPlayer player, IGameContext context)
        {
            Money = player.Money; // Изначально доступны все деньги

            var investments = InvestRes(player, context);
            foreach (var inv in investments)
            {
                Money -= context.Build[inv.Kind].Price * inv.Count; // Вычитаем затраты на стройку
            }

            var listings = ResList(player, context);
            foreach (var list in listings)
            {
                Money -= list.Advertising; // Вычитаем затраты на рекламу жилья
            }

            var ads = ResAd(player, context);

            return new Res(investments, listings, ads);
        }

        protected virtual List<InvestRes> InvestRes(IPlayer player, IGameContext context)
        {
            var res = new List<InvestRes>();

            int ostTime = context.TotalTime - context.CurrentTime; // Не начинаем стройку в самом конце игры, если объект не успеет построиться
            int activeBuilds = player.View.Count(v => !v.IsCompleted(context.CurrentTime));
            if (activeBuilds >= 2 || ostTime <= 0)
            {
                return res;
            }

            bool hasSupermarket = player.View.Any(v => v.Build.Kind == BuildingKindEnum.Supermarket); // Простейшая стратегия: если есть супермаркет, строим дом, если нет — строим супермаркет
            var q = hasSupermarket ? BuildingKindEnum.PanelHouse : BuildingKindEnum.Supermarket;

            if (context.Build.TryGetValue(q, out var spec) && spec.Time <= ostTime)
            {
                decimal Cost = spec.Time > 0 ? spec.Price / spec.Time : spec.Price;
                decimal reserveMonths = Math.Min(3m, Math.Max(1m, spec.Time)); // не требуем запас больше полной стоимости при короткой стройке

                if (Money >= spec.Price && Money >= Cost * reserveMonths)
                {
                    res.Add(new InvestRes(q, 1));
                }
            }

            return res;
        }

        protected virtual List<ListRes> ResList(IPlayer player, IGameContext context)
        {
            var res = new List<ListRes>();
            var houses = player.View.Where(v => v.Build.Kind != BuildingKindEnum.Supermarket && v.IsCompleted(context.CurrentTime) && v.UnSoldSquare > 0m);

            foreach (var house in houses)
            {
                decimal Cost2 = house.Square > 0 ? house.Build.Price / house.Square : 0m;
                decimal price = Math.Round(Cost2 * 1.25m, 0); // Фиксированная наценка +25%
                res.Add(new ListRes(house.Id, house.UnSoldSquare, price, 0m));
            }

            return res;
        }

        protected virtual List<AdDecisions> ResAd(IPlayer player, IGameContext context)
        {
            return new List<AdDecisions>(); // Этот бот не использует рекламу
        }
    }
}