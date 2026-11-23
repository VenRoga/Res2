using Res2ContractsLib.Interfaces;
using Res2ContractsLib.Enums;

namespace Res2ContractsLib.Rules
{ 
    /// <summary>
    /// Главные правила игры, включает все остальные правила
    /// </summary>
    public class GameRules
    {
        public decimal InitialMoney { get; }
        public IReadOnlyDictionary<BuildingKindEnum, IBuilding> Buildings { get; }

        public AdvertisementRules Advertisement { get; }
        public SynergyRules Synergy { get; }
        public SeasonMultipliRules SeasonMultipli { get; }
        public DelayRules Delay { get; }

        public GameRules(decimal initialMoney, IReadOnlyDictionary<BuildingKindEnum, IBuilding> buildings,
            AdvertisementRules advertisement, SynergyRules synergy, SeasonMultipliRules seasonMultipli, DelayRules delay)
        {
            InitialMoney = initialMoney;
            Buildings = buildings;
            Advertisement = advertisement;
            Synergy = synergy;
            SeasonMultipli = seasonMultipli;
            Delay = delay;
        }
    }
}
