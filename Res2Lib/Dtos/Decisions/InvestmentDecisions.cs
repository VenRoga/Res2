using Res2ContractsLib.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Res2ContractsLib.Dtos.Decisions
{
    //перепроверить методы
    /// <summary>
    /// дто для действия построить n проектов какого то типа, сколько стоить будет будет выдавать context
    /// </summary>
    public class InvestmentDecisions
    {
        public BuildingKindEnum Kind { get; }
        public int Count { get; }

        public InvestmentDecisions(BuildingKindEnum kind, int count)
        {
            Kind = kind;
            Count = count;
        }
    }
}
