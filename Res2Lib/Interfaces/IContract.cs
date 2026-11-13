using System;
using System.Collections.Generic;
using System.Text;
using Res2ContractsLib.Enums;

namespace Res2ContractsLib.Interfaces
{
    /// <summary>
    /// Представление сделки. Видно кто что когда за сколько продали
    /// </summary>
    public interface IContract
    {
        int Id { get; }
        int Date { get; } //когда продали
        BuildingKindEnum Kind { get; }
        decimal Square { get; }
        decimal Price { get; } //стоимость
        decimal Prib { get; } //прибыль 
    }
}
