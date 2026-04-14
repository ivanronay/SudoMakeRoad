using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.ViewModel.Tools;
using Sudo_Make_Road.ViewModel.ViewModels;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel.ToolRelated.Tools
{
    public class RoadTool : Tool<Road>
    {
        public RoadTool(GameViewModel gameVM, Road bindedItem, BitmapSource icon) : base(gameVM, bindedItem, icon) { }
        public RoadTool(GameViewModel gameVM, Connection connections, BitmapSource icon) : base(gameVM, new Road(connections), icon) { }
        protected override void _OnClick()
        {
            // Not sure if this is the best implementation
            if (_gameVM.ToolBar.SelectedTool == this)
            {
                BoundItem.Rotate();
                Icon = _gameVM.TextureProvider.GetTexture(BoundItem);
            }
            else
                _gameVM.ToolBar.SelectedTool = this;
        }
        public override void OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            base.OnMouseDown(sender, e);
            Vector<int> position = _gameVM.MapVM.GetGridPositionFromScreen(e.GetPosition((IInputElement)sender));
            _gameVM._model.PlaceObject(new Road(BoundItem.Connections), position); // need: copy construct
            _gameVM.MapVM.RequestRedrawMap(); // need: lokalized redraw
        }
    }
}
