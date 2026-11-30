using Res2ContractsLib.Interfaces;

namespace Res2CoreLib.Classes
{
    //очень перепроверить
    /// <summary>
    /// Представляет строительный проект игрока (жилой дом или супермаркет)
    /// </summary>
    public class Project : IView
    {
        public int Id { get; }
        public int OwnerId { get; }
        public IBuilding Build { get; }
        public int Start { get; }
        public int End { get; private set; }
        public int Time { get; private set; }
        public decimal Square { get; }
        public decimal Price { get; private set; }

        public void InvestInConstruction()
        {
            Price += MonthlySpend; //прибавляем месячную норму
        }

        public void ApplyDelay(int months = 1)
        {
            Time += months;
            End += months;
        }

        public decimal SoldSquare { get; set; }
        public decimal UnSoldSquare => Square - SoldSquare;
        public bool IsCompleted(int currentMonth) => currentMonth >= End;
        public decimal MonthlySpend { get; } //сколько тратится в месяц
        public decimal AdMoneyForAgencyCurr { get; set; }
        public decimal AdMoneyForAgencyLast { get; set; }

        public decimal CostPerSquareMeter => Build.Price / Build.Square; //себестоимость

        public Project(int id, int ownerId, IBuilding build, int startMonth, int delayMonths = 0)
        {
            Id = id;
            OwnerId = ownerId;
            Build = build;
            Start = startMonth;
            Time = build.Time + delayMonths;
            End = startMonth + Time;
            Square = build.Square;
            SoldSquare = 0;
            Price = 0;
            MonthlySpend = build.Price / Time;
        }
    }
}