namespace Res2ContractsLib.Rules
{
    /// <summary>
    /// правила изменения цены от рекламы 
    /// </summary>
    public class AdvertisementRules
    {
        public decimal HousBonus { get; } //повышение цены на жилье от рекламы
        public decimal SupermarketBonus { get; } //повышение цены на супермаркеты от рекламы

        public AdvertisementRules(decimal housBonus, decimal supermarketBonus)
        {
            HousBonus = housBonus;
            SupermarketBonus = supermarketBonus;
        }
    }
}

