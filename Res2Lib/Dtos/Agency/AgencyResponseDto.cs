using Res2ContractsLib.Enums;
using Res2ContractsLib.Interfaces;
using Res2ContractsLib.Rules;
using System;
using System.Collections.Generic;
using System.Text;
using Res2ContractsLib.Dtos.Player;

namespace Res2ContractsLib.Dtos.Agency
{
    //перепроверить  супермаркеты
    /// <summary>
    /// ответ агенства на запрос в этом месяце
    /// </summary>
    public class AgencyResponseDto
    {
        public IReadOnlyList<SaleResultDto> Sales { get; }

        public AgencyResponseDto(IReadOnlyList<SaleResultDto> sales)
        {
            Sales = sales;
        }
    }
}
