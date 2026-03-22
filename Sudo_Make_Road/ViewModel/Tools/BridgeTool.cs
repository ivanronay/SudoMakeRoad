using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.ViewModel.Core;
using Sudo_Make_Road.ViewModel.ForViews;
using Sudo_Make_Road_UUI.Model.Structures;
using System.Windows;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel.Tools
{
    public class BridgeTool : Tool<Bridge>
    {
        public BridgeTool(GameViewModel gameVM, Bridge bindedItem, BitmapSource icon) : base(gameVM, bindedItem, icon) { }

        public DelegateCommand OnClick => new DelegateCommand((_) =>
        {
            _OnClick();
        });
        public void _OnClick()
        {
            // If bridges can rotate, call BindedItem.Rotate() here
        }

        public override void OnMouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            base.OnMouseDown(sender, e);
            Vector<int> position = _gameVM.MapVM.GetGridPositionFromScreen(e.GetPosition((IInputElement)sender));

            //_gameVM._model.PlaceObject<Bridge>(BindedItem, position); // need: copy construct
        }
    }
}
