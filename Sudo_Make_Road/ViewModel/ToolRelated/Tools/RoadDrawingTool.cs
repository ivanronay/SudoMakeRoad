using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.ViewModel.Tools;
using Sudo_Make_Road.ViewModel.ViewModels;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel.ToolRelated.Tools
{
    public class RoadDrawingTool : Tool<RoadDrawer>
    {
        private bool _isDragging = false;
        private Vector<int> _prevPos;

        public override List<(Vector<int>, BitmapSource)>? Preview => GetPreview();

        private List<(Vector<int>, BitmapSource)>? GetPreview()
        {
            var preview = new List<(Vector<int>, BitmapSource)>();
            foreach (var kvp in BoundItem.RoadPath)
            {
                var road = kvp.Value;
                var previewImage = _gameVM.TextureProvider.GetTexture(road);
                preview.Add((kvp.Key, previewImage));
            }
            return preview;
        }
        public RoadDrawingTool(GameViewModel gameVM, BitmapSource icon) : base(gameVM, new RoadDrawer(gameVM._model), icon)
        {
        }
        public override void OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            _isDragging = true;
            _prevPos = _gameVM.MapVM.GetGridPositionFromScreen(e.GetPosition((IInputElement)sender));
            BoundItem = new RoadDrawer(_gameVM._model);
            BoundItem.Begin(_prevPos);
        }
        public override void OnMouseMove(object sender, MouseEventArgs e)
        {
            if (_isDragging && BoundItem.IsActive)
            {
                var currentPos = _gameVM.MapVM.GetGridPositionFromScreen(e.GetPosition((IInputElement)sender));
                if (currentPos != _prevPos)
                {
                    BoundItem.Step(currentPos - _prevPos);
                    _prevPos = currentPos;
                    //_gameVM.MapVM.RequestRedrawMap();
                }
            }
        }
        public override void OnMouseUp(object sender, MouseButtonEventArgs e)
        {
            _isDragging = false;
            var dirtyTiles = BoundItem.RoadPath.Keys.ToList();
            BoundItem.Accept(); // For now we just Accept() -> Later might await some async yes/no confirmation
            //Only changing the map, if player accept the roads.
            _gameVM.MapVM.RebakeChunksForTiles(dirtyTiles);
            _gameVM.MapVM.RequestRedrawMap();
        }
    }
}
