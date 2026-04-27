using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.ViewModel.Tools;
using Sudo_Make_Road.ViewModel.ViewModels;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel.ToolRelated.Tools
{
    public class SmartPathTool : Tool
    {
        public Tool SelectedTool { get; private set; }
        public override List<(Vector<int>, BitmapSource)>? Preview => SelectedTool.Preview;
        private RoadDrawingTool roadTool;
        private SmartBridgeTool bridgeTool;
        public SmartPathTool(GameViewModel gameVM, BitmapSource icon) : base(gameVM, icon)
        {
            roadTool = new RoadDrawingTool(gameVM, null);
            bridgeTool = new SmartBridgeTool(gameVM, null);
            SelectedTool = roadTool;
        }
        protected override void _OnClick()
        {
            base._OnClick();
            bridgeTool.BoundItem.Init();
        }
        public override void OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (_gameVM == null || _gameVM._model == null || _gameVM._model.Map == null) throw new ArgumentException("view model or model or map was null");

            base.OnMouseDown(sender, e);
            var position = _gameVM.MapVM.GetGridPositionFromScreen(e.GetPosition((IInputElement)sender));
            if (_gameVM._model.Map.GetTile(position).StaticObject is Water)
            {
                if (SelectedTool != bridgeTool)
                {
                    SelectedTool = bridgeTool;
                    return;
                }
            }
            else
            {
                if (SelectedTool != roadTool)
                {
                    SelectedTool = roadTool;
                    return;
                }
            }
            SelectedTool.OnMouseDown(sender, e);
        }
        public override void OnMouseMove(object sender, MouseEventArgs e)
        {
            base.OnMouseMove(sender, e);
            SelectedTool.OnMouseMove(sender, e);
        }
        public override void OnMouseUp(object sender, MouseButtonEventArgs e)
        {
            base.OnMouseUp(sender, e);
            SelectedTool.OnMouseUp(sender, e);
        }
        public override void OnModifierKeyDown(object sender, KeyEventArgs e)
        {
            base.OnModifierKeyDown(sender, e);
            SelectedTool.OnModifierKeyDown(sender, e);
        }
    }
}
