using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.MapRelated.Generators;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.ViewModel.ViewModels;
using Sudo_Make_Road.ViewModel.Tools;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel.ToolRelated.Tools
{
    public class RoadDrawingTool : Tool<RoadDrawer>
    {
        private bool _isDragging = false;
        private Vector<int> _prevPos;

        public RoadDrawingTool(GameViewModel gameVM, GameModel model, BitmapSource icon) : base(gameVM, new RoadDrawer(model), icon)
        //public RoadDrawingTool(GameViewModel gameVM, GameModel model, BitmapSource icon) : base(gameVM, new RoadDrawer(model.Map), icon) 
        {
        }
        public override void OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            _isDragging = true;
            _prevPos = _gameVM.MapVM.GetGridPositionFromScreen(e.GetPosition((IInputElement)sender));
            BindedItem = new RoadDrawer(_gameVM._model);
            //BindedItem = new RoadDrawer(_gameVM._model.Map);
            BindedItem.Begin(_prevPos);
        }
        public override void OnMouseMove(object sender, MouseEventArgs e)
        {
            if (_isDragging && BindedItem.IsActive)
            {
                var currentPos = _gameVM.MapVM.GetGridPositionFromScreen(e.GetPosition((IInputElement)sender));
                if (currentPos != _prevPos)
                {
                    BindedItem.Step(currentPos - _prevPos);
                    _prevPos = currentPos;

                    // dynamic rendering while drawing.
                    _gameVM.MapVM.DrawnRoads = BindedItem.RoadPath;
                    _gameVM.MapVM.RequestRedrawMap();
                }
            }
        }
        public override void OnMouseUp(object sender, MouseButtonEventArgs e)
        {
            _isDragging = false;
            var dirtyTiles = BindedItem.RoadPath.Keys.ToList();
            _gameVM.MapVM.DrawnRoads = null;
            BindedItem.Accept(); // For now we just Accept() -> Later might await some async yes/no confirmation
            //Only changing the map, if player accept the roads.
            _gameVM.MapVM.RebakeChunksForTiles(dirtyTiles);
            _gameVM.MapVM.RequestRedrawMap();
        }
    }
}
