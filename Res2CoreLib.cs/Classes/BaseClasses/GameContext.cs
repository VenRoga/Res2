using Res2ContractsLib.Enums;
using Res2ContractsLib.Interfaces;
using Res2ContractsLib.Interfaces.BaseContext;
using Res2ContractsLib.Rules;

namespace Res2CoreLib.BaseClasses.BaseClasses
{
    public class GameContext : IGameContext
    {
        public int CurrentTime { get; }
        public int TotalTime { get; }
        public SeasonEnum Season { get; }
        public IReadOnlyList<IPlayer> Players { get; }
        public IReadOnlyDictionary<BuildingKindEnum, IBuilding> Build { get; }
        public GameRules Rule { get; } 

        public GameContext(int currentTime, int totalTime, SeasonEnum season, IReadOnlyList<IPlayer> players, IReadOnlyDictionary<BuildingKindEnum, IBuilding> build, GameRules rule)
        {
            CurrentTime = currentTime;
            TotalTime = totalTime;
            Season = season;
            Players = players;
            Build = build;
            Rule = rule;
        }
    }
}
