using Res2ContractsLib.Interfaces;
using Res2ContractsLib.Enums;

namespace Res2ContractsLib.Rules
{ 
    /// <summary>
    /// Главные правила игры, включает все остальные правила
    /// </summary>
    public class GameRules
    {
        public const double SaleProbabilityFactor = 1.0;
        public const decimal FailedSaleMultiplier = 0.95m; //продажа

        public static double CalculateSaleProbability(
            decimal price, decimal costPerM2)
        {
            if (price <= costPerM2)
                return 1.0;

            double markup = (double)(price / costPerM2 - 1m);

            return Math.Exp(-SaleProbabilityFactor * markup);
        }
        public decimal CalculateSupermarketAdMultiplier(decimal budget) //рекламный множитель
        {
            decimal effect =
                Math.Max(0m, budget) * Advertisement.SupermarketBonus;

            return 1m + effect / (1m + effect);
        }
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
