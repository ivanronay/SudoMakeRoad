using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.GameObjects.Vehicles
{
    public class Bus : Vehicle
    {
        public override int DriveFrames => 6;
        public override int TurnFrames => 6;
        public override int LoadFrames => 27;
        public Bus() : base()
        {
            Type = VehicleType.BUS;
            Cargo = new CargoContainer(30);
        }
        public override bool IsStationCompatible(Station station)
        {
            return station.BoundStructure is City;
        }
        public override Vehicle Clone()
        {
            return new Bus();
        }

        protected override bool TransferCargo(Station currentStation, Station nextStation, double deltaTime)
        {
            if (currentStation?.BoundStructure == null || nextStation?.BoundStructure == null) return false;

            // 1) Unload at current stop if it wants People (cities do).
            if (Cargo.Count > 0 && Cargo.HasType && Cargo.Origin != currentStation)
            {
                if (Cargo.Type == GoodsType.People &&
                    currentStation.BoundStructure is IGoodsDemander demander &&
                    demander.WantsGoods(GoodsType.People))
                {
                    currentStation.UnloadGoods(GoodsType.People, Cargo.Count, Cargo.Origin);
                    Cargo.Unload();
                }
            }

            // 2) Only ever pick up People.
            int free = Cargo.FreeSpace;
            if (free <= 0) return false;

            // If we still have cargo we couldn't unload here, don't block departure.
            if (Cargo.Count > 0 && Cargo.HasType) return false;

            // Only wait for pickup if the next stop actually wants People.
            if (nextStation.BoundStructure is not IGoodsDemander nextDemander ||
                !nextDemander.WantsGoods(GoodsType.People))
            {
                return false;
            }

            int available = currentStation.BoundStructure.GetStock(GoodsType.People);
            if (available <= 0) return true; // wait for people to appear (returning true in TransferCargo means "stay")

            int amountToPickup = Math.Min(free, available);
            if (amountToPickup <= 0) return false;

            if (currentStation.LoadGoods(GoodsType.People, amountToPickup))
            {
                Cargo.Load(GoodsType.People, amountToPickup, currentStation);
                return false;
            }

            return true;
        }
    }
}
