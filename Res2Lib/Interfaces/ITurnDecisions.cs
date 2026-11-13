using Res2ContractsLib.Interfaces.BaseContext;
using System;
using System.Collections.Generic;
using System.Text;
using Res2ContractsLib.Dtos.Decisions;

namespace Res2ContractsLib.Interfaces
{
    //пока затычка
    public interface ITurnDecisions
    {
        IReadOnlyList<InvestmentDecisions> Investments { get; }
        IReadOnlyList<ListDecisions> SaleRequest { get; } //что выставляем на продажу

        IReadOnlyList<AdDecisions> Advertisements { get; } //реклама

    }
}
