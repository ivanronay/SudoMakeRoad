using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.Model.Types.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudo_Make_Road.Model.GameObjects.Vehicles
{
    public class AgriTruck : Truck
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
            AgriTruck newTruck = new AgriTruck();

            return newTruck;
        }
    }
}
