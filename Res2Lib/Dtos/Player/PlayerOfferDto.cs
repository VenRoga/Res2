using Res2ContractsLib.Enums;
using System;
using System.Collections.Generic;
using System.Text;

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
        public decimal Squre { get; }
        public decimal Prive { get; }
        public decimal AdvertsPrice { get; }
        public decimal LastAdvertPrice { get; }

        public PlayerOfferDto(int playerId, int projectId, BuildingKindEnum kind, decimal squre, decimal prive, decimal advertsPrice, decimal lastAdvertPrice)
        {
            PlayerId = playerId;
            ProjectId = projectId;
            Kind = kind;
            Squre = squre;
            Prive = prive;
            AdvertsPrice = advertsPrice;
            LastAdvertPrice = lastAdvertPrice;
        }
    }
}
