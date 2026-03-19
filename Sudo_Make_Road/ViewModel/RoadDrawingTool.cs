using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using System.Windows;
using System.Windows.Input;

namespace Sudo_Make_Road.ViewModel
{
    public class RoadDrawingTool
    {
        private bool _isDragging = false;
        private Vector<int> _prevPos;
        private GameModel _model;
        private int TILE_SIZE;
        private RoadGenerator? _roadGenerator;

        public RoadDrawingTool(GameModel model, int TILE_SIZE)
        {
            _model = model;
            this.TILE_SIZE = TILE_SIZE;

            Mouse.AddMouseDownHandler(Application.Current.MainWindow, (s, e) => OnMouseLeftButtonDown(s,e));
            Mouse.AddMouseUpHandler(Application.Current.MainWindow, (s, e) => OnMouseLeftButtonUp(s,e));
        }
        public void OnMouseLeftButtonDown(object self, MouseEventArgs mouseEvent)
        {
            _isDragging = true;
            _prevPos = GetMousePositionOnMap(mouseEvent);
            _roadGenerator = new RoadGenerator(_model.Map, _prevPos);
        }
        public void OnMouseMove(object self, MouseEventArgs mouseEvent)
        {
            if (_isDragging && !_roadGenerator!.IsFinished)
            {
                // _isDragging means there is an active RoadGenerator
                var currentPos = GetMousePositionOnMap(mouseEvent);
                if (currentPos != _prevPos)
                {
                    _roadGenerator!.Step(currentPos - _prevPos);
                    _prevPos = currentPos;
                }
            }
        }
        public void Accept(){ _roadGenerator?.Accept(); }
        public void Discard(){ _roadGenerator?.Discard(); }
        public void OnMouseLeftButtonUp(object self, MouseEventArgs mouseEvent)
        {
            _isDragging = false;
        }

        private Vector<int> GetMousePositionOnMap(MouseEventArgs mouseEvent)
        {
            var position = mouseEvent.GetPosition(Application.Current.MainWindow);
            position.X = position.X / TILE_SIZE;
            position.Y = position.Y / TILE_SIZE;
            return new Vector<int>((int)position.X, (int)position.Y);
        }
    }
}
