using Res2ContractsLib.Interfaces;
using Res2ContractsLib.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Res2ContractsLib.Rules
{ //пока затычка
    public class GameRules
    {
        public decimal Money => throw new NotImplementedException();

        public IReadOnlyDictionary<BuildingKindEnum, IBuilding> Build => throw new NotImplementedException();

        public AdvertisementRules AdvertisementRule => throw new NotImplementedException();

        public DelayRules DelayRule => throw new NotImplementedException();

        public SynergyRules SynergyRule => throw new NotImplementedException();

        public SeasonMultipliRules seasonMultipliRule => throw new NotImplementedException();
    }
}
