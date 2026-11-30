using System;
using System.Collections.Generic;
using Res2ContractsLib.Interfaces;

namespace Res2ContractsLib
{
    /// <summary>
    /// итоговый результат игрока по завершении хода
    /// </summary>
    public class Result
    {
        public int PlayerId { get; }
        public string PlayerName { get; }
        public int Rank { get; set; }
        public decimal Money { get; }
        public decimal Bonus { get; }
        public decimal UnsoldValue { get; }
        public decimal BuildInProgress { get; }
        public decimal ResultMoney { get; }
        public IReadOnlyList<IView> Build { get; }

        public Result( int playerId, string playerName, decimal money, decimal bonus, decimal unsoldSquare, decimal buildInProgress, decimal resultMoney, IReadOnlyList<IView> build, int rank = 0)
        {
            PlayerId = playerId;
            PlayerName = playerName;
            Money = money;
            Bonus = bonus;
            UnsoldValue = unsoldSquare;
            BuildInProgress = buildInProgress;
            ResultMoney = resultMoney;
            Build = build ?? Array.Empty<IView>();
            Rank = rank;
        }
    }
}