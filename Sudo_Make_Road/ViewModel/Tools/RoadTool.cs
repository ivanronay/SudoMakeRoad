using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.ViewModel.ForViews;
using System.Windows;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel.Tools
{
    public class RoadTool : Tool<Road>
    {
        public RoadTool(GameViewModel gameVM, Road bindedItem, BitmapSource icon) : base(gameVM, bindedItem, icon) { }
        public RoadTool(GameViewModel gameVM, Connection connections, BitmapSource icon) : base(gameVM, new Road(connections), icon) { }

        public override void OnClick()
        {
            base.OnClick();
            // Not sure if this is the best implementation
            if(_gameVM.ToolBar.SelectedTool == this)
                BindedItem.Rotate();
            else
                _gameVM.ToolBar.SelectedTool = this;
        }
        public override void OnMouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            base.OnMouseDown(sender, e);
            Vector<int> position = _gameVM.MapVM.GetGridPositionFromScreen(e.GetPosition((IInputElement) sender));
            _gameVM._model.PlaceObject<Road>(BindedItem, position); // need: copy construct
        }
    }
}
