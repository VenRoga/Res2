using Res2ContractsLib.Dtos.Decisions;

namespace Res2ContractsLib.Dtos.Player
{
    /// <summary>
    /// решения игрока за ход
    /// </summary>
    public class TurnDecision
    {
        public IReadOnlyList<InvestmentDecisions> Investment { get;} //инвестиции
        public IReadOnlyList<ListDecisions> List { get; } //список решений по продаже проектов
        public IReadOnlyList<AdDecisions> Ad { get; } //затраты на рекламу

        public TurnDecision(IReadOnlyList<InvestmentDecisions> investment, IReadOnlyList<ListDecisions> list, IReadOnlyList<AdDecisions> ad)
        {
            Investment = investment;
            List = list;
            Ad = ad;
        }

        //пустой ход
        public static TurnDecision Empty => new TurnDecision(new List<InvestmentDecisions>(), new List<ListDecisions>(), new List<AdDecisions>());
    }
}
