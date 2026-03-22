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
            BindedItem = new RoadGenerator(_gameVM._model.Map);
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
                }
            }
        }
        public override void OnMouseUp(object sender, MouseButtonEventArgs e)
        {
            _isDragging = false;
            BindedItem.Accept(); // For now we just Accept() -> Later might await some async yes/no confirmation
            _gameVM.MapVM.RequestRedrawMap();
        }
    }
}
