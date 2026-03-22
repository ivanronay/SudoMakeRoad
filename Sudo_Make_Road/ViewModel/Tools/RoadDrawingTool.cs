using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.ViewModel.ForViews;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel.Tools
{
    public class RoadDrawingTool : Tool<RoadGenerator>
    {
        private bool _isDragging = false;
        private Vector<int> _prevPos;

        public RoadDrawingTool(GameViewModel gameVM, GameModel model, BitmapSource icon) : base(gameVM, new RoadGenerator(model.Map), icon) 
        {
        }
        public override void OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            _isDragging = true;
            _prevPos = _gameVM.MapVM.GetGridPositionFromScreen(e.GetPosition((IInputElement)sender));
            BindedItem.Begin(_prevPos);
        }
        public override void OnMouseMove(object sender, MouseEventArgs e)
        {
            if (_isDragging && !BindedItem.IsActive)
            {
                // _isDragging means there is an active RoadGenerator
                var currentPos = _gameVM.MapVM.GetGridPositionFromScreen(e.GetPosition((IInputElement)sender));
                if (currentPos != _prevPos)
                {
                    BindedItem.Step(currentPos - _prevPos);
                    _prevPos = currentPos;
                }
            }
        }
        public override void OnMouseUp(object sender, MouseButtonEventArgs e)
        {
            _isDragging = false;
            Accept();
        }
        public void Accept(){ BindedItem.Accept(); }
        public void Discard(){ BindedItem.Discard(); }

        //private Vector<int> GetMousePositionOnMap(MouseEventArgs mouseEvent)
        //{
        //    var position = mouseEvent.GetPosition(Application.Current.MainWindow);
        //    position.X = position.X / TILE_SIZE + 1;
        //    position.Y = position.Y / TILE_SIZE + 1;
        //    return new Vector<int>((int)position.X, (int)position.Y);
        //}
    }
}
