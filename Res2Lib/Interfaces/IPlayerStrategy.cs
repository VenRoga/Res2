using Res2ContractsLib.Dtos.Player;
using Res2ContractsLib.Interfaces.BaseContext;

namespace Res2ContractsLib.Interfaces
{
    /// <summary>
    /// Представление стратегии машины
    /// </summary>
    public interface IPlayerStrategy
    {
        string Name { get; } //название стратегии
        string Description { get; } //описание
        TurnDecision Decide(IPlayer player, IGameContext context); //ход машины по стратегии
    }
}
