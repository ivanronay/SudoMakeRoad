using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.Types.Interfaces;
using Sudo_Make_Road.ViewModel.Popups;
using Sudo_Make_Road.ViewModel.Tools;
using Sudo_Make_Road.ViewModel.ViewModels;
using System.Windows;
using System.Windows.Input;

namespace Sudo_Make_Road.ViewModel.ToolRelated.Tools
{
    public class InspectTool : Tool
    {
        private Action<Station?>? _onStationSelected = null;
        public InspectTool(GameViewModel gameVM) : base(gameVM, null)
        { }
        public InspectTool(GameViewModel gameVM, Action<Station?>? onStationSelected) : base(gameVM,  null)
        {
            _onStationSelected = onStationSelected;

            //BLINKING YEEEEEEEEEEE
            _gameVM.IsSelectingStation = true;
        }

        public override void OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (_gameVM == null || _gameVM._model == null || _gameVM._model.Map == null) throw new ArgumentException("view model or model or map was null");
            var pos = _gameVM.MapVM.GetGridPositionFromScreen(e.GetPosition((IInputElement)sender));

            if (pos.x < 0 || pos.x >= _gameVM._model.Map.Width ||
                pos.y < 0 || pos.y >= _gameVM._model.Map.Height) return;

            var tile = _gameVM._model.Map.GetTile(pos);

            if (_onStationSelected != null)
            {
                if (tile.StaticObject is Station clickedStation)
                {
                    ExitSelectionMode();
                    _onStationSelected(clickedStation);
                }
                // If another interactive thing is clicked, we ignore it
                // So we dont open another popup while in station selection mode. 
                return;
            }

            if (tile.StaticObject is City clickedCity)
            {
                _gameVM.SelectedPopup = new CityPopup(clickedCity);
            }
            else if (tile.StaticObject is IndustrialBuilding clickedIndustry)
            {
                _gameVM.SelectedPopup = new IndustryPopup(clickedIndustry);
            }
            else if (tile.StaticObject is TrafficLightJunction clickedTrafficLight)
            {
                foreach (var vehicle in _gameVM._model.Vehicles)
                {
                    if (vehicle.GridPosition == pos)
                    {
                        _gameVM.SelectedPopup = new VehiclePopup(vehicle, _gameVM);
                    }
                }
                _gameVM.SelectedPopup = new TrafficLightPopup(clickedTrafficLight);
            }
            else if (tile.StaticObject is Road)
            {
                foreach (var vehicle in _gameVM._model.Vehicles)
                {
                    if (vehicle.GridPosition == pos)
                    {
                        _gameVM.SelectedPopup = new VehiclePopup(vehicle, _gameVM);
                    }
                }
            }
            else if (tile.StaticObject is Station)
            {
                foreach (var vehicle in _gameVM._model.Vehicles)
                {
                    if (vehicle.GridPosition == pos)
                    {
                        _gameVM.SelectedPopup = new VehiclePopup(vehicle, _gameVM);
                    }
                }
            }
            else if (tile.StaticObject is Garage clickedGarage)
            {
                foreach (var vehicle in _gameVM._model.Vehicles)
                {
                    if (vehicle.GridPosition == pos)
                    {
                        _gameVM.SelectedPopup = new VehiclePopup(vehicle, _gameVM);
                        return;
                    }
                }
                _gameVM.SelectedPopup = new GaragePopup(clickedGarage, _gameVM);
            }
            else
            {
                _gameVM.SelectedPopup = null;
            }
        }
        public void CancelSelection() //When user hit esc
        {
            _onStationSelected?.Invoke(null);
            ExitSelectionMode();
        }
        private void ExitSelectionMode()//When user clicks the X or clicks on grayed part
        {
            //Comment this, to test station blinking
            _gameVM.IsSelectingStation = false;
            _gameVM.SelectedPopup = null;
            _gameVM.ToolBar.SelectedTool = new InspectTool(_gameVM);
        }
        public override void OnMouseMove(object sender, MouseEventArgs e) { }
        public override void OnMouseUp(object sender, MouseButtonEventArgs e) { }
    }
}