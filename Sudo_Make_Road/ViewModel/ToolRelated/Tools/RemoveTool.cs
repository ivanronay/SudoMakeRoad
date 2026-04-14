using Sudo_Make_Road.Model.Types.Interfaces;
using Sudo_Make_Road.ViewModel.Tools;
using Sudo_Make_Road.ViewModel.ViewModels;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel.ToolRelated.Tools
{
    public class RemoveTool : Tool<IRemovable>
    {
        public RemoveTool(GameViewModel gameVM, BitmapSource icon) : base(gameVM, null, icon) { }
        public override void OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            var pos = _gameVM.MapVM.GetGridPositionFromScreen(e.GetPosition((IInputElement)sender));

            if (_gameVM._model.Map.OutOfBounds(pos)) return;

            var tile = _gameVM._model.Map.GetTile(pos);

            if (tile.StaticObject is IRemovable removable && !removable.IsLocked)
            {
                int cost = removable.CostOfRemoval(pos, _gameVM._model.Map);

                if (_gameVM._model.Economy.CurrentBalance >= cost)
                {
                    _gameVM._model.Economy.Spend(cost);

                    removable.RemoveFrom(pos, _gameVM._model.Map);
                }
            }
            //_gameVM.MapVM.RequestRedrawMap();
        }
        public override void OnMouseMove(object sender, MouseEventArgs e) { }
        public override void OnMouseUp(object sender, MouseButtonEventArgs e) { }
    }
}
