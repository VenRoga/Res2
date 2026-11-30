using Res2ContractsLib.Enums;

namespace Res2ContractsLib.Dtos.Player
{
    /// <summary>
    /// дто для продажи жилья от игрока
    /// </summary>
    public class PlayerOfferDto
    {
        public int PlayerId { get; }
        public int ProjectId { get; }
        public BuildingKindEnum Kind { get; }
        public decimal Square { get; }
        public decimal Price { get; }
        public decimal AdvertsPrice { get; }
        public decimal LastAdvertPrice { get; }

        public PlayerOfferDto(int playerId, int projectId, BuildingKindEnum kind, decimal squre, decimal prive, decimal advertsPrice, decimal lastAdvertPrice)
        {
            PlayerId = playerId;
            ProjectId = projectId;
            Kind = kind;
            Square = squre;
            Price = prive;
            AdvertsPrice = advertsPrice;
            LastAdvertPrice = lastAdvertPrice;
        }
    }
}
