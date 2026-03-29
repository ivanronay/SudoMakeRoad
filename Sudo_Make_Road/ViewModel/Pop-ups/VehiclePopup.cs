using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.Model.Vehicles;
using Sudo_Make_Road.ViewModel.Core;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Sudo_Make_Road.ViewModel.Pop_ups
{
    public class VehiclePopup : IPopup
    {
        private readonly Vehicle _vehicle;
        public ObservableCollection<RouteStation> Stops { get; } = new();
        public DelegateCommand AddStopCommand { get; }
        
        public VehiclePopup(Vehicle vehicle)
        {
            _vehicle = vehicle;
            foreach (Station station in _vehicle.GetRoute())
            {
                Stops.Add(new RouteStation(station, this));
            }
            AddStopCommand = new DelegateCommand(AddNewStop);
        }

        private void AddNewStop(object? obj)
        {
            //_vehicle.AddRoute(obj);
            throw new NotImplementedException();
        }
        public void RemoveStop(RouteStation stop, Station station)
        {
            Stops.Remove(stop);
            _vehicle.GetRoute().Remove(station);
        }
    }
}
