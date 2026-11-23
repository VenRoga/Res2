using Res2ContractsLib.Enums;

namespace Res2ContractsLib.Interfaces
{
    /// <summary>
    /// Представление сделки. Кто что когда за сколько продали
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
