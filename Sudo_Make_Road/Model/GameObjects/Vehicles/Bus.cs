using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.GameObjects.Vehicles
{
    class Bus : Vehicle
    {


        public Bus() : base()
        {
            Type = VehicleType.BUS;
            _cargoCapacity = 30;
        }
        public override bool IsStationCompatible(Station station)
        {
            return station.BoundStructure is City;
        }
        public override Vehicle Clone()
        {
            return new Bus();
        }
// Teljesen próbáltam retard proofra írni a metódust, de igazából valszeg lehet egyszerűbben.
        protected override bool IsReadyToDepartFromStation(Station currentStation, Station nextStation) // Lehet hogy ezt ki lehet majd szervezni
        {
            if (currentStation?.BoundStructure == null || nextStation?.BoundStructure == null) return true;

            // 1) Unload at current stop if it wants People (cities do).
            if (_cargoCount > 0 && _hasCargoType && _cargoOrigin != currentStation)
            {
                if (_cargoType == GoodsType.People &&
                    currentStation.BoundStructure is IGoodsDemander demander &&
                    demander.WantsGoods(GoodsType.People))
                {
                    currentStation.UnloadGoods(GoodsType.People, _cargoCount, _cargoOrigin);
                    _cargoCount = 0;
                    _hasCargoType = false;
                    _cargoOrigin = null;
                }
            }

            // 2) Only ever pick up People.
            int free = GetFreeCargoSpace();
            if (free <= 0) return true;

            // If we still have cargo we couldn't unload here, don't block departure.
            if (_cargoCount > 0 && _hasCargoType) return true;

            // Only wait for pickup if the next stop actually wants People.
            if (nextStation.BoundStructure is not IGoodsDemander nextDemander ||
                !nextDemander.WantsGoods(GoodsType.People))
            {
                return true;
            }

            int available = currentStation.BoundStructure.GetStock(GoodsType.People);
            if (available <= 0) return false; // wait for people to appear

            int amountToPickup = Math.Min(free, available);
            if (amountToPickup <= 0) return true;

            if (currentStation.LoadGoods(GoodsType.People, amountToPickup))
            {
                _cargoType = GoodsType.People;
                _hasCargoType = true;
                _cargoCount += amountToPickup;
                _cargoOrigin = currentStation;
                return true;
            }

            return false;
        }
    }
}
