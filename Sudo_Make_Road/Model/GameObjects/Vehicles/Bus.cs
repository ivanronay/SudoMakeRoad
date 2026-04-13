using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road.Model.GameObjects.Vehicles
{
    class Bus : Vehicle
    {
        private int _passengerCount;
        public Bus() : base()
        {
            Type = VehicleType.BUS;
        }
        public override bool IsStationCompatible(Station station)
        {
            return station.BoundedStructure is City;
        }
        public override Vehicle Clone()
        {
            return new Bus();
        }
    }
}
