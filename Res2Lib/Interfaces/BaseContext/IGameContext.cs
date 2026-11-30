using Res2ContractsLib.Rules;
using Res2ContractsLib.Enums;

namespace Res2ContractsLib.Interfaces.BaseContext
{
    /// <summary>
    /// Представление игрового поля 
    /// </summary>
    public interface IGameContext
    {
        int CurrentTime { get; } //текущее время
        int TotalTime { get; } //всего времени
        SeasonEnum Season { get; } //текущий сезон
        IReadOnlyList<IPlayer> Players { get; } //списко игроков
        IReadOnlyDictionary<BuildingKindEnum, IBuilding> Build { get; }
        GameRules Rule { get; } //текущие правила  поля
    }
}
