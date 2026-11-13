using Res2ContractsLib.Dtos.Player;
using Res2ContractsLib.Enums;
using Res2ContractsLib.Interfaces;
using Res2ContractsLib.Rules;
using System;
using System.Collections.Generic;
using System.Text;

namespace Res2ContractsLib.Dtos.Agency
{
    //перепроверить  супермаркеты
    /// <summary>
    /// запрос к агенству в этом месяце
    /// </summary>
    public class AgencyRequestDto
    {
        public IReadOnlyList<PlayerOfferDto> Offers { get; }
        public SeasonEnum Season { get; }
        public IReadOnlyDictionary<BuildingKindEnum, IBuilding> Build { get; }
        public IReadOnlyDictionary<int, int> SupermarketPlayer { get; }
        public GameRules Rules { get; }


        public AgencyRequestDto(IReadOnlyList<PlayerOfferDto> offers, SeasonEnum season, IReadOnlyDictionary<BuildingKindEnum, IBuilding> build, IReadOnlyDictionary<int, int> supermarketPlayer, GameRules rules)
        {
            Offers = offers;
            Season = season;
            Build = build;
            SupermarketPlayer = supermarketPlayer;
            Rules = rules;
        }
    }
}
