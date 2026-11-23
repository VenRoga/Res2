using Res2ContractsLib.Enums;

namespace Res2ContractsLib.Rules
{
    /// <summary>
    /// правила измения цены от сезона
    /// </summary>
    public class SeasonMultipliRules
    {
        public IReadOnlyDictionary<SeasonEnum, decimal> Hous { get; }
        public IReadOnlyDictionary<SeasonEnum, decimal> Supermarket { get; }

        public SeasonMultipliRules(IReadOnlyDictionary<SeasonEnum, decimal> housing, IReadOnlyDictionary<SeasonEnum, decimal> supermarket)
        {
            Hous = housing;
            Supermarket = supermarket;
        }
    }
}
