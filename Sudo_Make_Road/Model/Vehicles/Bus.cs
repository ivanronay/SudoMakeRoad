using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road.Model.Vehicles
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
