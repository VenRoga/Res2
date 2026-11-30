using Res2ContractsLib.Dtos.Player;
using Res2ContractsLib.Interfaces;
using Res2ContractsLib.Interfaces.BaseContext;
using System;
using System.Collections.Generic;
using System.Text;

namespace Res2.StrategyBot
{
    public class StrategyPlayMediumBot : IPlayerStrategy
    {
        string IPlayerStrategy.Name => throw new NotImplementedException();

        string IPlayerStrategy.Description => throw new NotImplementedException();

        TurnDecision IPlayerStrategy.Decide(IPlayer player, IGameContext context)
        {
            throw new NotImplementedException();
        }
    }
}
