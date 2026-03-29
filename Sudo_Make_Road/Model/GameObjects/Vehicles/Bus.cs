using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road.Model.GameObjects.Vehicles
{
    class Bus : Vehicle
    {
        private int _passengerCount;
        public Bus()
        {
            Type = VehicleType.BUS;
        }
    }
}
