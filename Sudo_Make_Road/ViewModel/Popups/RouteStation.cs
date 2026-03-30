using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.ViewModel.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudo_Make_Road.ViewModel.Popups
{
    public class RouteStation : ViewModelBase
    {
        private readonly Station _station;
        private readonly VehiclePopup _vehiclePopup;
        public string StationName => "Station";//We can add random name if we want
        public DelegateCommand DeleteStopCommand { get; }
        public RouteStation(Station station, VehiclePopup carPopup)
        {
            _station = station;
            _vehiclePopup = carPopup;
            DeleteStopCommand = new DelegateCommand (_ => DeleteStop() );
        }

        private void DeleteStop()
        {
            _vehiclePopup.RemoveStop(this, _station);
        }
    }
}
