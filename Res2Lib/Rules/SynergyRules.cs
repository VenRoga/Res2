namespace Res2ContractsLib.Rules
{
    /// <summary>
    /// правила повышение цены на жилье от супермаркетов и тп
    /// </summary>
    public class SynergyRules
    {
        public decimal HousBoost { get; } //повышение цены на жилье от супермаркетов 
        public decimal SupermarketBoost { get; } //повышение цены на супермаркеты от жилья

        public SynergyRules(decimal housBoost, decimal supermarketBoost)
        {
            HousBoost = housBoost;
            SupermarketBoost = supermarketBoost;
        }
    }
}
