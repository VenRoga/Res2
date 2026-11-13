using System;
using System.Collections.Generic;
using System.Security.AccessControl;
using System.Text;

namespace Res2ContractsLib.Dtos
{
    /// <summary>
    /// дто для результата хода 
    /// </summary>
    public class SaleResultDto
    {
        public int PlayerId { get; }
        public int ProjectId { get; }
        public decimal Square { get; } //сколько метров продали
        public decimal Price { get; } //за сколько каждый метр продали
        public decimal Plus => Square * Price;

        public SaleResultDto(int playerId, int projectId, decimal square, decimal price)
        {
            PlayerId = playerId;
            ProjectId = projectId;
            Square = square;
            Price = price;
        }
    }
}
