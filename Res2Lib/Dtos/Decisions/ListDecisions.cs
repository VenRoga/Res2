using Res2ContractsLib.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Res2ContractsLib.Dtos.Decisions
{
    //перепроверить методы
    /// <summary>
    /// дто действия продажи проекта x по цене y, затраты на рекламу z
    /// </summary>
    public class ListDecisions
    {
        public int ProjectId { get; } 
        public decimal Square { get; } 
        public decimal Price { get; }
        public decimal Advertising { get; } //стоимость рекламы

        public ListDecisions(int projectId, decimal square, decimal price, decimal advertising)
        {
            ProjectId = projectId;
            Square = square;
            Price = price;
            Advertising = advertising;
        }
    }
}
