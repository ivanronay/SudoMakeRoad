using Sudo_Make_Road.Model.Types.Interfaces;
using Sudo_Make_Road.ViewModel.Tools;
using Sudo_Make_Road.ViewModel.ViewModels;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel.ToolRelated.Tools
{
    public class RemoveTool : Tool
    {
        private bool _isDragging = false;
        public RemoveTool(GameViewModel gameVM, BitmapSource icon) : base(gameVM, icon)
        {
        }
        public override void OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            base.OnMouseDown(sender, e);
            _isDragging = true;
            Remove(sender, e);
        }
        public override void OnMouseMove(object sender, MouseEventArgs e)
        {
            base.OnMouseMove(sender, e);
            if (_isDragging)
            {
                Remove(sender, e);
            }
        }
        public override void OnMouseUp(object sender, MouseButtonEventArgs e)
        {
            base.OnMouseUp(sender, e);
            _isDragging = false;
        }
        private void Remove(object sender, MouseEventArgs e)
        {
            if (_gameVM == null || _gameVM._model == null || _gameVM._model.Map == null) throw new ArgumentException("view model or model or map was null");

            var currentPos = _gameVM.MapVM.GetGridPositionFromScreen(e.GetPosition((IInputElement)sender));
            if (_gameVM._model.Map.GetTile(currentPos).StaticObject is IRemovable rem)
            {
                _gameVM._model.RemoveObject(rem, currentPos);
            }
        }
    }
}
