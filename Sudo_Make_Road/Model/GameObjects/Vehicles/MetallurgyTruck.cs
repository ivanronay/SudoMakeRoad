using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.Model.Types.Interfaces;
namespace Sudo_Make_Road.Model.GameObjects.Vehicles
{
    public class MetallurgyTruck : Truck
    {
        public MetallurgyTruck() : base() { }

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

        protected override GoodsType? InferProducedGoods(IStoreable structure)
        {
            return structure switch
            {
                Mine => GoodsType.IronOre,
                IronSmelter => GoodsType.Iron,
                RailFactory => GoodsType.Rail,
                _ => null
            };
        }
        public override Vehicle Clone()
        {
            MetallurgyTruck newTruck= new MetallurgyTruck();
            newTruck.Cargo = new CargoContainer(Random.Shared.Next(15, 31));

            return newTruck;
        }
    }
}
