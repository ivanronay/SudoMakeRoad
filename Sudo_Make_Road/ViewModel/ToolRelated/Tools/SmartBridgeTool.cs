using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.MapRelated;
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
        public override List<(Vector<int>, BitmapSource)>? Preview => GetPreview();
        public SmartBridgeTool(GameViewModel gameVM, BitmapSource icon) : base(gameVM, new BridgePlacer(gameVM._model), icon)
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
        private List<(Vector<int>, BitmapSource)>? GetPreview()
        {
            var preview = new List<(Vector<int>, BitmapSource)>();
            foreach (var tilePosition in BoundItem.PlannedBridgeTiles)
            {
                int variant = 10 * (int)BoundItem.PlannedBridgeType + (int)BoundItem.Orientation;
                BitmapSource roadTexture = _gameVM.TextureProvider.GetTexture(typeof(Bridge), variant);
                preview.Add((tilePosition, roadTexture));
            }
            return preview;
        }
    }
}
