using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.ViewModel.ViewModels;
using Sudo_Make_Road.ViewModel.Tools;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel.ToolRelated.Tools
{
    public class StationTool : Tool<Station>
    {
        public StationTool(GameViewModel gameVM, Station bindedItem, BitmapSource icon) : base(gameVM, bindedItem, icon) { }
        public override void OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            base.OnMouseDown(sender, e);
            Vector<int> position = _gameVM.MapVM.GetGridPositionFromScreen(e.GetPosition((IInputElement)sender));
            // Create a fresh station instance per placement to avoid sharing one object.
            Station newStation = new Station(_gameVM._model);
            _gameVM._model.PlaceObject(newStation, position);
            _gameVM.MapVM.RequestRedrawMap(); // need: lokalized redraw
        }
    }
}
