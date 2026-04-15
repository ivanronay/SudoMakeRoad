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
        public RoadTool(GameViewModel gameVM, Road boundItem, BitmapSource icon) : base(gameVM, boundItem, icon) { }
        public RoadTool(GameViewModel gameVM, Connection connections, BitmapSource icon) : base(gameVM, new Road(connections), icon) { }
        public override void OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            base.OnMouseDown(sender, e);
            Vector<int> position = _gameVM.MapVM.GetGridPositionFromScreen(e.GetPosition((IInputElement)sender));
            _gameVM._model.PlaceObject(new Road(BoundItem.Connections), position); // need: copy construct
            _gameVM.MapVM.RequestRedrawMap(); // need: lokalized redraw
        }
        public override void OnModifierKeyDown(object sender, KeyEventArgs e)
        {
            base.OnModifierKeyDown(sender, e);
            BoundItem.Rotate();
            Icon = _gameVM.TextureProvider.GetTexture(BoundItem);
        }
    }
}
