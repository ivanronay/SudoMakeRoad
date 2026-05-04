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
            //Type = VehicleType.TRUCK;
            _industryType = industryType;
            Cargo = new CargoContainer(20);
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

        protected override bool TransferCargo(Station currentStation, Station nextStation, double deltaTime)
        {
            if (currentStation?.BoundStructure == null || nextStation?.BoundStructure == null) return false;

            // 1) Unload at current stop if it wants what we carry.
            if (Cargo.Count > 0 && Cargo.HasType && Cargo.Origin != currentStation)
            {
                if (currentStation.BoundStructure is IGoodsDemander demander &&
                    demander.WantsGoods(Cargo.Type))
                {
                    currentStation.UnloadGoods(Cargo.Type, Cargo.Count, Cargo.Origin);
                    Cargo.Unload();
                }
            }

            // 2) Determine what the next stop wants, and try to pick it up here.
            GoodsType? desiredForNext = InferDesiredGoodsForNext(nextStation.BoundStructure);
            if (desiredForNext == null) return false; // next doesn't demand anything we handle

            GoodsType desired = desiredForNext.Value;

            // Truck never carries People.
            if (desired == GoodsType.People) return false;

            // If we're already full, we're ready to go.
            int free = Cargo.FreeSpace;
            if (free <= 0) return false;

            // If we already have cargo (and couldn't unload here), don't block departure.
            if (Cargo.Count > 0 && Cargo.HasType) return false;

            int available = currentStation.BoundStructure.GetStock(desired);
            if (available <= 0) return true; // wait for production (returning true in TransferCargo means "stay")

            int amountToPickup = Math.Min(free, available);
            if (amountToPickup <= 0) return false;

            // Condition checks: space + stock (via GetStock) + actual TakeGoods via Station.LoadGoods.
            if (currentStation.LoadGoods(desired, amountToPickup))
            {
                Cargo.Load(desired, amountToPickup, currentStation);
                return false;
            }

            // If TakeGoods failed despite stock check (race / mismatch), try again later.
            return true;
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
