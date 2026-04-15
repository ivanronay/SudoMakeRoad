using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.ViewModel.Tools;
using Sudo_Make_Road.ViewModel.ViewModels;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel.ToolRelated.Tools
{
    public class BridgeTool : Tool<Bridge>
    {
        public BridgeTool(GameViewModel gameVM, Bridge boundItem, BitmapSource icon) : base(gameVM, boundItem, icon) { }
        public BridgeTool(GameViewModel gameVM, BridgeType bridgeType, BitmapSource icon, Orientation orientation = Orientation.HORIZONTAL) : base(gameVM, new Bridge(bridgeType, orientation), icon) { }
        public override void OnMouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            base.OnMouseDown(sender, e);
            Vector<int> position = _gameVM.MapVM.GetGridPositionFromScreen(e.GetPosition((IInputElement)sender));
            _gameVM._model.PlaceObject(new Bridge(BoundItem.BridgeType, BoundItem.Orientation), position); // need: copy construct
            _gameVM.MapVM.RequestRedrawMap();
        }
        public override void OnModifierKeyDown(object sender, KeyEventArgs e)
        {
            base.OnModifierKeyDown(sender, e);
            BoundItem.Rotate();
            Icon = _gameVM.TextureProvider.GetTexture(BoundItem);
        }
    }
}
