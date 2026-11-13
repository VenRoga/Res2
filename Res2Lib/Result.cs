using Res2ContractsLib.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Res2ContractsLib
{
    /// <summary>
    /// класс реализации результата игры
    /// </summary>
    public class Result
    {
        public int PlayerId { get; }
        public string PlayerName { get; }
        public decimal Money { get; } //денег на конец игры
        public decimal bonus { get; } //некоторые здания стоят по другому
        public decimal UnSoldSquare { get; } //непроданная площадь
        public decimal BuildInProgress { get; } //незаконченные злания
        public decimal ResultMoney { get; } //итоговая сумма на конец игры 

        public IReadOnlyList<IBuilding> Build { get; } //список всех объектов игрока
        
    }
}
