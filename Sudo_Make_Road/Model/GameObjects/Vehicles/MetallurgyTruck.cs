using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.Model.Types.Interfaces;
namespace Sudo_Make_Road.Model.GameObjects.Vehicles
{
    public class MetallurgyTruck : Vehicle
    {
        public MetallurgyTruck() : base()
        {
            Cargo = new CargoContainer(20);
        }
        public override bool IsStationCompatible(Station station)
        {
            return station.BoundStructure switch
            {
                City => true,
                Mine => true,
                IronSmelter => true,
                RailFactory => true,
                _ => false
            };
        }
        public override Vehicle Clone()
        {
            return new MetallurgyTruck();
        }

        protected override bool TransferCargo(Station currentStation, Station nextStation, double deltaTime)
        {
            if (currentStation?.BoundStructure == null || nextStation?.BoundStructure == null) return false;

            // 1) Check if we CAN unload
            bool canUnload = false;
            if (Cargo.Count > 0 && Cargo.HasType && Cargo.Origin != currentStation)
            {
                if (currentStation.BoundStructure is IGoodsDemander demander &&
                    demander.WantsGoods(Cargo.Type))
                {
                    canUnload = true;
                }
            }

            // 2) Check if we can load
            bool canLoad = false;
            GoodsType? producedHere = InferProducedGoods(currentStation.BoundStructure);

            bool routeDemandsIt = false;
            if (producedHere != null)
            {
                foreach (Station s in Navigator.Route)
                {
                    if (s.BoundStructure is IGoodsDemander demander && demander.WantsGoods(producedHere.Value))
                    {
                        routeDemandsIt = true;
                        break;
                    }
                }
            }

            // The god of all if statements: We check for: 1) not unloading, 2) we dont carry people, 3) we have space in the cargo, 4) we either dont have cargo yet or we have the same type of cargo we want to load, 5) the current station has the goods we want to load, 6) SOME station on our route demands this good
            if (producedHere != null && routeDemandsIt && !canUnload && producedHere.Value != GoodsType.People
                && Cargo.FreeSpace > 0 && (!Cargo.HasType || Cargo.Type == producedHere.Value)
                && currentStation.BoundStructure.GetStock(producedHere.Value) > 0)
            {
                canLoad = true;
            }

            // 3) check if we have to sth
            if (!canUnload && !canLoad) return false;

            // 4) tick the timer
            _transferTimer += deltaTime;

            // 5) transfer one unit
            if (_transferTimer >= TransferInterval)
            {
                // I. if we can Unload
                if (canUnload)
                {
                    if (currentStation.UnloadGoods(Cargo.Type, 1, Cargo.Origin))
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
                // II. if we can Load (else if for priority)
                else if (canLoad)
                {
                    if (currentStation.LoadGoods(producedHere.Value, 1))
                    {
                        Cargo.Load(producedHere.Value, 1, currentStation);
                        _transferTimer = 0;
                    }
                }
            }
        
            return true;
        }

        private GoodsType? InferProducedGoods(IStoreable structure)
        {
            return structure switch
            {
                Mine => GoodsType.IronOre,
                IronSmelter => GoodsType.Iron,
                RailFactory => GoodsType.Rail,
                _ => null
            };
        }
    }
}
