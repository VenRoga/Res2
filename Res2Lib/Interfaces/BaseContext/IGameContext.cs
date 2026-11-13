using System;
using System.Collections.Generic;
using System.Text;
using Res2ContractsLib.Rules;
using Res2ContractsLib.Enums;

namespace Res2ContractsLib.Interfaces.BaseContext
{
    /// <summary>
    /// Представление игрового поля 
    /// </summary>
    public interface IGameContext
    {
        int CurrentTime { get; }
        int Time { get; } //текущее время
        int TotalTime { get; } //всего времени
        SeasonEnum Season { get; } //текущий сезон
        IReadOnlyList<IPlayer> Players { get; } //списко игроков
        GameRules Rule { get; } //текущие правила  поля
    }
}
