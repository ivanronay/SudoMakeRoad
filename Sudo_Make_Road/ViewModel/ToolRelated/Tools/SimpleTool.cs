using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;
using Sudo_Make_Road.ViewModel.Tools;
using Sudo_Make_Road.ViewModel.ViewModels;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel.ToolRelated.Tools
{
    /*
        A SimpleTool is a tool that copies and places the BoundItem.
        Nothing more, nothing less.
     */
    public class SimpleTool<T> : Tool<T>
    where T : IPlaceable, new()
    {
        public SimpleTool(GameViewModel gameVM, T bindedItem, BitmapSource icon) : base(gameVM, bindedItem, icon) { }
        public override void OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            base.OnMouseDown(sender, e);
            Vector<int> position = _gameVM.MapVM.GetGridPositionFromScreen(e.GetPosition((IInputElement)sender));
            _gameVM._model.PlaceObject(new T(), position); // need: copy construct
            _gameVM.MapVM.RequestRedrawMap(); // need: localized redraw
        }
    }
}
