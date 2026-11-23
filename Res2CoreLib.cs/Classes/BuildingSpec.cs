using Res2ContractsLib.Enums;
using Res2ContractsLib.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Res2CoreLib.Classes
{
    public class BuildingSpec : IBuilding
    {
        public BuildingKindEnum Kind { get; init; }
        public string Name { get; init; } = string.Empty;
        public int Time { get; init; }
        public decimal Square { get; init; }
        public decimal Price { get; init; }
        public decimal Spros { get; init; }
        public decimal Prib { get; init; }

        public BuildingSpec(BuildingKindEnum kind, string name, int time, decimal square, decimal price, decimal spros, decimal prib)
        {
            Kind = kind;
            Name = name;
            Time = time;
            Square = square;
            Price = price;
            Spros = spros;
            Prib = prib;
        }
    }
}
