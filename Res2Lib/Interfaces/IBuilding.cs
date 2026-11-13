using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Res2ContractsLib.Enums;

namespace Res2ContractsLib.Interfaces
{
    /// <summary>
    /// Представление здания
    /// </summary>
    public interface IBuilding
    {
        BuildingKindEnum Kind { get; }
        string Name { get; }
        int Time {  get; } //время строительства здания
        decimal Square { get; } 
        decimal Price { get; } //стоимость здания

        decimal Spros { get; } //уровень спроса здания
        decimal Prib { get; } //прибыль здания      
    }
}
