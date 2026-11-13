using System;
using System.Collections.Generic;
using System.Text;

namespace Res2ContractsLib.Dtos.Decisions
{
    //перепроверить методы
    /// <summary>
    /// дто для действия затраты на рекламу для супермаркета
    /// </summary>
    public class AdDecisions
    {
        public int ProjectId { get; }
        public decimal Advertising { get; }

        public AdDecisions(int projectId, decimal advertising)
        {
            ProjectId = projectId;
            Advertising = advertising;
        }


    }
}
