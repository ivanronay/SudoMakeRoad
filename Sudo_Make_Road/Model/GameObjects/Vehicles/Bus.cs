using MessagePack;
using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.GameObjects.Vehicles
{
    [MessagePackObject(AllowPrivate = true)]
    public partial class Bus : Vehicle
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

            // 0) null checks
            if (currentStation?.BoundStructure == null || nextStation?.BoundStructure == null)
            {
                return false;
            }

            // 1) canUnload flag
            bool canUnload = false;

            if (Cargo.Count > 0 && Cargo.HasType && Cargo.Origin != currentStation)
            {
                if (currentStation.BoundStructure is IGoodsDemander demander &&
                    demander.WantsGoods(GoodsType.People))
                {
                    canUnload = true;
                }
            }


            // 2) canLoad flag
            bool canLoad = false;

            // The mighty if (explained in Truck.cs)
            if (!canUnload && nextStation.BoundStructure is IGoodsDemander nextDemander && nextDemander.WantsGoods(GoodsType.People)
                && Cargo.FreeSpace > 0 && (!Cargo.HasType || Cargo.Type == GoodsType.People)
                && currentStation.BoundStructure.GetStock(GoodsType.People) > 0)
            {
                canLoad = true;
            }

            // 3) check if we have to do sth
            if (!canUnload && !canLoad) return false;

            // 4) tick the timer
            _transferTimer += deltaTime;

            // 5) transfer one unit
            if (_transferTimer >= TransferInterval)
            {
                // I. if we can Unload
                if (canUnload)
                {
                    if (currentStation.UnloadGoods(GoodsType.People, 1, Cargo.Origin))
                    {
                        Cargo.Unload(1);
                        if (Cargo.Count == 0)
                        {
                            _transferTimer = -0.5; // Delay after loading for simulation
                        }
                        else
                        {
                            _transferTimer = 0;
                        }
                    }
                }

                // II. if we can Load
                else if (canLoad)
                {
                    if (currentStation.LoadGoods(GoodsType.People, 1))
                    {
                        Cargo.Load(GoodsType.People, 1, currentStation);
                        _transferTimer = 0;
                    }
                }
            }

            return true;
        }
    }
}
