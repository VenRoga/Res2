using Res2ContractsLib.Enums;
using Res2ContractsLib.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Res2CoreLib.Classes
{
    /// <summary>
    /// надо что бы никто не мог изменить состояние сделки, хранит историю продаж
    /// </summary>
    public class PastSale : IContract
    {
        public int Id { get; }
        public int Date { get; } 
        public BuildingKindEnum Kind { get; }
        public decimal Square { get; }
        public decimal Price { get; } //стоимость
        public decimal Prib { get; } //прибыль

        public PastSale(int id, int date, BuildingKindEnum kind, decimal square, decimal price)
        {
            Id = id;
            Date = date;
            Kind = kind;
            Square = square;
            Price = price;
            Prib = square * price; //выручка = метры * цену
        }
    }
}
