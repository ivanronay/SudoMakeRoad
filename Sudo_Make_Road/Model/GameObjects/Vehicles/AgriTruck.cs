using MessagePack;
using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.GameObjects.Vehicles
{
    [MessagePackObject(AllowPrivate = true)]
    public partial class AgriTruck : Truck
    {
        public AgriTruck() : base() { }

        public override bool IsStationCompatible(Station station)
        {
            return station.BoundStructure switch
            {
                City => true,
                Farm => true,
                Bakery => true,
                _ => false
            };
        }

        protected override GoodsType? InferProducedGoods(IStoreable structure)
        {
            return structure switch
            {
                Farm => GoodsType.Grain,
                Bakery => GoodsType.Bread,
                _ => null
            };
        }

        public override Vehicle Clone()
        {
            return new AgriTruck();
        }
    }
}
