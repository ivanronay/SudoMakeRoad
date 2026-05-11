using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Vehicles;
using Sudo_Make_Road.ViewModel.ToolRelated.Tools;
using Sudo_Make_Road.ViewModel.ViewModels;
using System.Collections.ObjectModel;

namespace Sudo_Make_Road.ViewModel.Popups
{
    public class VehiclePopup : ViewModelBase, IPopup
    {
        private GameViewModel _gameVM;
        private readonly Vehicle _vehicle;
        public string Name { get; set; }
        public string CargoType => _vehicle.Cargo.HasType ? _vehicle.Cargo.Type.ToString() : "Empty";
        public string CargoCount => $"{_vehicle.Cargo.Count} / {_vehicle.Cargo.Capacity}";
        public double CurrentCondition => _vehicle.Condition;
        public ObservableCollection<RouteStation> Stops { get; } = new();
        public DelegateCommand AddStopCommand { get; }
        public DelegateCommand RepairCommand { get; }
        public DelegateCommand SellCommand { get; }

        public VehiclePopup(Vehicle vehicle, GameViewModel gameViewModel)
        {
            _gameVM = gameViewModel;
            _vehicle = vehicle;
            _vehicle.Cargo.CargoChanged += OnVehicleCargoChanged;
            _vehicle.ConditionChanged += OnVehicleConditionChanged;
            Name = "Vehicle"; // This could be changed, like with an ID
            if (_vehicle.Route != null)
            {
                foreach (Station station in _vehicle.Route)
                {
                    Stops.Add(new RouteStation(station, this));
                }
            }

            AddStopCommand = new DelegateCommand(_ => AddNewStop());
            RepairCommand = new DelegateCommand(async _ =>
            {
                bool success = await _gameVM._model.TrySendVehicleToRepairAsync(_vehicle);
                if (!success)
                {
                    _gameVM.SelectedPopup = new MessagePopup("ERROR", "Cannot reach garage or money is less than 0", _gameVM, this);
                }
            });
            SellCommand = new DelegateCommand(async _ =>
            {
                bool success = await _gameVM._model.SellCar(_vehicle);
                if (!success)
                    _gameVM.SelectedPopup = new MessagePopup("ERROR", "Cannot reach garage or money is less than 0", _gameVM, this);
                else
                    _gameVM.SelectedPopup = null;
            });
        }
        private void OnVehicleCargoChanged()
        {
            OnPropertyChanged(nameof(CargoType));
            OnPropertyChanged(nameof(CargoCount));
        }
        private void OnVehicleConditionChanged()
        {
            OnPropertyChanged(nameof(CurrentCondition));
        }

        public void Cleanup()
        {
            _vehicle.ConditionChanged -= OnVehicleConditionChanged;
            _vehicle.Cargo.CargoChanged -= OnVehicleCargoChanged;
        }


        //This is only for the VehiclePopupWindow, so I can preview the popup window
        //public VehiclePopup()
        //{
        //    Name = "Vehicle";
        //    Station station1 = new Station();
        //    Station station2 = new Station();
        //    Station station3 = new Station();
        //    Stops.Add(new RouteStation(station1, this));
        //    Stops.Add(new RouteStation(station2, this));
        //    Stops.Add(new RouteStation(station3, this));
        //}

        private void AddNewStop()
        {
            //Hide the vehicle's popup, so user can select station freely
            _gameVM.SelectedPopup = null;
            //This is just a cheat sheat for the render (which station will NOT blink)
            var invelidStations = _vehicle.Route.ToHashSet();

            //Add all the stations that's not compatible with the vehicle
            foreach (var station in _gameVM._model.Stations)
            {
                if (!_vehicle.IsStationCompatible(station))
                {
                    invelidStations.Add(station);
                }
            }
            _gameVM.MapVM.InvalidStationsForSelection = invelidStations;

            _gameVM.ToolBar.SelectedTool = new InspectTool(_gameVM, station =>
            {
                _gameVM.MapVM.InvalidStationsForSelection = null;
                if (station == null)
                {
                    _gameVM.SelectedPopup = this;
                    return;
                }
                if (!_vehicle.IsStationCompatible(station))
                {
                    _gameVM.SelectedPopup = new MessagePopup(
                        "Invalid  Station",
                        "This  station cannot  be  assigned  to  this  type  of  vehicle.",
                        _gameVM,
                        this);
                    return;
                }
                if (_vehicle.Route.Contains(station))
                {
                    _gameVM.SelectedPopup = new MessagePopup(
                        "Duplicate  Station",
                        "This  station  is  alrerady  in  the  route.",
                        _gameVM,
                        this);
                    return;
                }
                if (_vehicle.AddStop(station))
                {
                    Stops.Add(new RouteStation(station, this));
                }
                _gameVM.SelectedPopup = this;
                //Clear the cheat sheat, as the window closed.
                //_gameVM.MapVM.InvalidStationsForSelection = null;
            });
        }
        public void RemoveStop(RouteStation stop, Station station)
        {
            Stops.Remove(stop);
            _vehicle.RemoveStop(station);
        }
    }
}
