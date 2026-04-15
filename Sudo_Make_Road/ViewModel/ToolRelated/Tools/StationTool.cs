using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.ViewModel.Tools;
using Sudo_Make_Road.ViewModel.ViewModels;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel.ToolRelated.Tools
{
    public class StationTool : Tool<Station>
    {
        public StationTool(GameViewModel gameVM, Station boundItem, BitmapSource icon) : base(gameVM, boundItem, icon) { }
        public override void OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            base.OnMouseDown(sender, e);
            Vector<int> position = _gameVM.MapVM.GetGridPositionFromScreen(e.GetPosition((IInputElement)sender));
            //if (_gameVM._model.Map.OutOfBounds(position)) return;
            //Station newStation = new Station(_gameVM._model);
            _gameVM._model.PlaceObject(BindedItem, position); // need: copy construct
        }
    }
}
