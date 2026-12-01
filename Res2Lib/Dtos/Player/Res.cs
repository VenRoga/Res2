using Res2ContractsLib.Dtos.Decisions;

namespace Res2ContractsLib.Dtos.Player
{
    /// <summary>
    /// решения игрока за ход
    /// </summary>
    public class Res
    {
        public IReadOnlyList<InvestRes> Investment { get;} //инвестиции
        public IReadOnlyList<ListRes> List { get; } //список решений по продаже проектов
        public IReadOnlyList<AdDecisions> Ad { get; } //затраты на рекламу

        public Res(IReadOnlyList<InvestRes> investment, IReadOnlyList<ListRes> list, IReadOnlyList<AdDecisions> ad)
        {
            Investment = investment;
            List = list;
            Ad = ad;
        }

        //пустой ход
        public static Res Empty => new Res(new List<InvestRes>(), new List<ListRes>(), new List<AdDecisions>());
    }
}
