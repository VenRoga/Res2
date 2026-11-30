using Res2ContractsLib.Dtos;
using Res2ContractsLib.Dtos.Agency;
using Res2ContractsLib.Enums;
using Res2ContractsLib.Interfaces;
using System.Data;

namespace Res2CoreLib.Classes.BaseClasses
{
    ///очень перепроверить
    /// <summary>
    /// класс реализующий риелторское агенство, которое распределяет срос между игроками на основе их цен, рекламы и наличия супермаркетов
    /// </summary>
    public class BaseAgency : IResAgency
    {
        public AgencyResponseDto Distribute(AgencyRequestDto request)
        {
            var result = new List<SaleResultDto>();
            var sort = request.Offers.GroupBy(o => o.Kind);

            foreach (var q in sort)
            {
                BuildingKindEnum kind = q.Key;

                if (kind == BuildingKindEnum.Supermarket) continue;

                decimal BuildforSale = request.Build[kind].Spros; // базовый спрос каждого типаздания, без супермаркета
                decimal SeasonMult = request.Rules.SeasonMultipli.Hous[request.Season]; //сезонный множитель для жилых домов
                decimal ostSquare = BuildforSale * SeasonMult; //остаток площади для продажи, с учетом сезона

                var sortrequst = q.OrderBy(o => o.Price).ThenBy(o => o.ProjectId).ToList(); //сортируем по цене, от дешевых к дорогим

                foreach (var w in sortrequst)
                {
                    if (ostSquare <= 0) break;

                    decimal adMultiply = 1.0m; //стартовый множитель от рекламы, начинаем со 100%
                    adMultiply += w.AdvertsPrice * request.Rules.Advertisement.HousBonus;
                    adMultiply += w.LastAdvertPrice * request.Rules.Advertisement.HousBonus;

                    decimal synergyMultiply = 1.0m; //стартовый множитель от супермаркетов, который дает бонус другим
                    if (request.SupermarketPlayer.TryGetValue(w.PlayerId, out var supermarketCount))
                    {
                        synergyMultiply += supermarketCount * request.Rules.Synergy.HousBoost;
                    }

                    decimal totalMultiply = adMultiply * synergyMultiply; //итоговый множитель 
                    decimal actualSale = Math.Min(w.Square, ostSquare * totalMultiply); //применяем бонус рекламы, также сколько игрок может продать (небольше чем у него есть, и не больше чем осталось)

                    if (actualSale > 0)
                    {
                        result.Add(new SaleResultDto(
                            w.PlayerId,
                            w.ProjectId,
                            actualSale,
                            w.Price
                        ));

                        ostSquare -= actualSale; //вычитаем проданное из общего 
                    }
                }
            }

            return new AgencyResponseDto(result);
        }
    }
}