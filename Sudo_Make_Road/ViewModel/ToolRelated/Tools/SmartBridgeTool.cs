using Sudo_Make_Road.Model.MapRelated.Generators;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.ViewModel.Tools;
using Sudo_Make_Road.ViewModel.ViewModels;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel.ToolRelated.Tools
{
    public class SmartBridgeTool : Tool<BridgePlacer>
    {
        public SmartBridgeTool(GameViewModel gameVM, BridgePlacer bridgePlacer, BitmapSource icon) : base(gameVM, bridgePlacer, icon)
        {
        }
        protected override void _OnClick()
        {
            _gameVM.ToolBar.SelectedTool = this;
            BoundItem.Init();
        }
        public override void OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            base.OnMouseDown(sender, e);
            Vector<int> position = _gameVM.MapVM.GetGridPositionFromScreen(e.GetPosition((IInputElement)sender));
            BoundItem.CalculateTiles(position);
        }
        public override void OnMouseMove(object sender, MouseEventArgs e)
        {
            base.OnMouseMove(sender, e);
            Vector<int> position = _gameVM.MapVM.GetGridPositionFromScreen(e.GetPosition((IInputElement)sender));
            BoundItem.CalculateTiles(position);
        }
        public override void OnMouseUp(object sender, MouseButtonEventArgs e)
        {
            base.OnMouseUp(sender, e);
            BoundItem.Accept();
            _gameVM.MapVM.RequestRedrawMap();
        }
        public override void OnModifierKeyDown(object sender, KeyEventArgs e)
        {
            base.OnModifierKeyDown(sender, e);
            BoundItem.Rotate();
            BoundItem.Discard();
        }
    }
}
