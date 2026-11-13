using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Res2ContractsLib.Interfaces
{
    /// <summary>
    /// Представление объекта (строится или готово)
    /// </summary>
    public interface IView
    {
        int Id { get; }
        int OwnerId { get; } //владелец
        IBuilding Build {  get; }
        int Start {  get; } //начало строительства
        int End { get; } //окончание строительства
        int Time { get; } //время строительства
        decimal Price { get; } //стоимость
        decimal Square { get; } //общая площадь
        decimal SoldSquare {  get; } //проданные метры
        decimal UnSoldSquare { get; } //непроданные метры
        bool IsCompleted { get; } //построенно или нет

    }
}
