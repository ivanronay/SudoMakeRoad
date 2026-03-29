using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.Model.Vehicles;
using Sudo_Make_Road.ViewModel.Core;
using Sudo_Make_Road.ViewModel.ForViews;
using Sudo_Make_Road.ViewModel.Tools;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Sudo_Make_Road.ViewModel.Popups
{
    public class VehiclePopup : IPopup
    {
        private GameViewModel _gameVM;
        private readonly Vehicle _vehicle;
        public ObservableCollection<RouteStation> Stops { get; } = new();
        public DelegateCommand AddStopCommand { get; }
        
        public VehiclePopup(Vehicle vehicle, GameViewModel gameViewModel)
        {
            _gameVM = gameViewModel;
            _vehicle = vehicle;
            foreach (Station station in _vehicle.GetRoute())
            {
                Stops.Add(new RouteStation(station, this));
            }
            AddStopCommand = new DelegateCommand(_ => AddNewStop());
        }

        private void AddNewStop()
        {
            //Hide the vehicle's popup, so user can select station freely
            _gameVM.SelectedPopup = null;

            _gameVM.ToolBar.SelectedTool = new InspectTool(_gameVM, station =>
            {
                if (station != null)
                {
                    //Add to route if user cliks on station
                    _vehicle.AddStop(station);

                    Stops.Add(new RouteStation(station, this));
                }
            });
            _gameVM.SelectedPopup = this;
        }
        public void RemoveStop(RouteStation stop, Station station)
        {
            Stops.Remove(stop);
            _vehicle.GetRoute().Remove(station);
        }
    }
}
