using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.Model.Types.Interfaces;
using Sudo_Make_Road.ViewModel.ForViews;
using Sudo_Make_Road.ViewModel.Popups;
using System.Windows.Input;

namespace Sudo_Make_Road.ViewModel.Tools
{
    public class InspectTool : Tool<IInteractive>
    {
        public InspectTool(GameViewModel gameVM) : base(gameVM, null, null)
        {
        }

        public override void OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            var pos = _gameVM.MapVM.GetGridPositionFromScreen(e.GetPosition((System.Windows.IInputElement)sender));

            if (pos.x < 0 || pos.x >= _gameVM._model.Map.Width ||
                pos.y < 0 || pos.y >= _gameVM._model.Map.Height) return;

            var tile = _gameVM._model.Map.GetTile(pos);

            if (tile.StaticObject is City clickedCity)
            {
                _gameVM.SelectedPopup = new CityPopup(clickedCity);
            }
            else if (tile.StaticObject is Station clickedStation)
            {
                //_gameVM.SelectedPopup = new GaragePopup(clickedStation, _gameVM);
                _gameVM.SelectedPopup = new GaragePopup();
            }
            else if (tile.StaticObject is IndustrialBuilding clickedIndustry)
            {
                _gameVM.SelectedPopup = new IndustryPopup(clickedIndustry);
            }
            //else if (tile.StaticObject is Garage clickedGarage)
            //{
            //    //_gameVM.SelectedPopup = new GaragePopup(clickedGarage);
            //    _gameVM.SelectedPopup = new GaragePopup();
            //}
            else
            {
                _gameVM.SelectedPopup = null;
            }
        }

        public override void OnMouseMove(object sender, MouseEventArgs e) { }
        public override void OnMouseUp(object sender, MouseButtonEventArgs e) { }
    }
}