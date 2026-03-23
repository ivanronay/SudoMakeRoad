using Sudo_Make_Road.Model.Types; // Assuming Vector is here
using Sudo_Make_Road.Model.Types.Interfaces;
using Sudo_Make_Road.Model.Vehicles;
using Sudo_Make_Road.ViewModel.Core;
using Sudo_Make_Road.ViewModel.ForViews;
using System;
using System.Windows;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel.Tools
{
    // Inherit from Tool<Vehicle> since Vehicle is your abstract base class
    public class VehicleTool : Tool<Vehicle>
    {
        public VehicleTool(GameViewModel gameVM, Vehicle bindedItem, BitmapSource icon) : base(gameVM, bindedItem, icon) { }

        public DelegateCommand OnClick => new DelegateCommand((_) =>
        {
            _OnClick();
        });

        public void _OnClick()
        {
            // Just select the tool in the toolbar
            if (_gameVM.ToolBar.SelectedTool != this)
            {
                _gameVM.ToolBar.SelectedTool = this;
            }
        }

        public override void OnMouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            base.OnMouseDown(sender, e);

            // Get the position from the screen  
            Vector<int> position = _gameVM.MapVM.GetGridPositionFromScreen(e.GetPosition((IInputElement)sender));

            if (position.x < 0 || position.x >= _gameVM._model.Map.Width ||
                position.y < 0 || position.y >= _gameVM._model.Map.Height) return;

            IStaticObject clickedTile = _gameVM._model.Map.GetTile(position).StaticObject;
            
            // Road validation
            bool isRoad = clickedTile.GetType().Name.Contains("Road") || clickedTile.GetType().Name.Contains("Bridge");

            if (isRoad)
            {

                Vehicle newVehicle = (Vehicle)Activator.CreateInstance(BindedItem.GetType());

                newVehicle.Position = position;

                bool success = _gameVM._model.SpawnVehicle(newVehicle);

                if (success)
                {
                    _gameVM.MapVM.RequestRedrawMap();
                }
            }
        }
    }
}