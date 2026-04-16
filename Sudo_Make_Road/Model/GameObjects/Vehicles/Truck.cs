using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.Model.Types.Interfaces;
namespace Sudo_Make_Road.Model.GameObjects.Vehicles
{
    public class Truck : Vehicle
    {
        private readonly VehicleIndustryType _industryType;
        public Truck(VehicleIndustryType industryType) : base()
        {
            _industryType = industryType;
            _cargoCapacity = 20;
        }
        public override bool IsStationCompatible(Station station)
        {
            return (_industryType, station.BoundStructure) switch
            {
                (VehicleIndustryType.Agri_Food, Farm) => true,
                (VehicleIndustryType.Agri_Food, Bakery) => true,
                (VehicleIndustryType.Agri_Food, City) => true,
                (VehicleIndustryType.Metallurgy, Mine) => true,
                (VehicleIndustryType.Metallurgy, IronSmelter) => true,
                (VehicleIndustryType.Metallurgy, RailFactory) => true,
                (VehicleIndustryType.Metallurgy, City) => true,
                _ => false
            };
        }
        public override Vehicle Clone()
        {
            return new Truck(this._industryType);
        }

        protected override bool IsReadyToDepartFromStation(Station currentStation, Station nextStation)
        {
            if (currentStation?.BoundStructure == null || nextStation?.BoundStructure == null) return true;

            // 1) Unload at current stop if it wants what we carry.
            if (_cargoCount > 0 && _hasCargoType)
            {
                if (currentStation.BoundStructure is IGoodsDemander demander &&
                    demander.WantsGoods(_cargoType)) 
                {
                    currentStation.UnloadGoods(_cargoType, _cargoCount, _cargoOrigin);
                    _cargoCount = 0;
                    _hasCargoType = false;
                    _cargoOrigin = null;
                }
            }

            // 2) Determine what the next stop wants, and try to pick it up here.
            GoodsType? desiredForNext = InferDesiredGoodsForNext(nextStation.BoundStructure);
            if (desiredForNext == null) return true; // next doesn't demand anything we handle

            GoodsType desired = desiredForNext.Value;

            // Truck never carries People.
            if (desired == GoodsType.People) return true; // Probably not needed because we cant add a City Station to a Truck route

            // If we're already full, we're ready to go.
            int free = GetFreeCargoSpace();
            if (free <= 0) return true;

            // If we already have cargo (and couldn't unload here), don't block departure.
            if (_cargoCount > 0 && _hasCargoType) return true;

            int available = currentStation.BoundStructure.GetStock(desired);
            if (available <= 0) return false; // wait for production

            int amountToPickup = Math.Min(free, available);
            if (amountToPickup <= 0) return true;

            // Condition checks: space + stock (via GetStock) + actual TakeGoods via Station.LoadGoods.
            if (currentStation.LoadGoods(desired, amountToPickup))
            {
                _cargoType = desired;
                _hasCargoType = true;
                _cargoCount += amountToPickup;
                _cargoOrigin = currentStation;
                return true;
            }

            // If TakeGoods failed despite stock check (race / mismatch), try again later.
            return false;
        }

        private GoodsType? InferDesiredGoodsForNext(IStoreable nextStructure)
        {
            // Use explicit inference rules to avoid having to "guess" from WantsGoods(bool).
            return nextStructure switch
            {
                Bakery => GoodsType.Grain,
                IronSmelter => GoodsType.IronOre,
                RailFactory => GoodsType.Iron,
                City => _industryType == VehicleIndustryType.Agri_Food ? GoodsType.Bread : GoodsType.Rail,
                _ => null
            };
        }
    }
}
