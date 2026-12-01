using Res2ContractsLib.Enums;

namespace Res2ContractsLib.Dtos.Decisions
{
    //перепроверить методы
    /// <summary>
    /// дто для действия построить n проектов какого то типа, сколько стоить будет будет выдавать context
    /// </summary>
    public class InvestRes
    {
        public BuildingKindEnum Kind { get; }
        public int Count { get; }

        public InvestRes(BuildingKindEnum kind, int count)
        {
            Kind = kind;
            Count = count;
        }
    }
}
