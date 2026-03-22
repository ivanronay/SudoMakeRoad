using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.Model.Types.Interfaces;
using Sudo_Make_Road.ViewModel.ForViews;
using Sudo_Make_Road_UUI.Model.Structures;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel.Tools
{
    public abstract class Tool{}
    public abstract class Tool<T> : Tool
    where T : IStaticObject
    {
        protected GameViewModel _gameVM;
        public BitmapSource Icon { get; protected set; }
        public T BindedItem { get; protected set; }
        public Tool(GameViewModel gameVM, T bindedItem, BitmapSource icon)
        {
            _gameVM = gameVM;
            BindedItem = bindedItem;
            Icon = icon;
        }
        // Mouse eventhandlers that run when the tool is selected and the player interacts with the map
        public virtual void OnMouseDown(object sender, MouseButtonEventArgs e) { }
        public virtual void OnMouseMove(object sender, MouseEventArgs e) { }
        public virtual void OnMouseUp(object sender, MouseEventArgs e) { }
        public virtual void OnMouseWheel(object sender, MouseWheelEventArgs e) { }
        // Runs when the player clicks on the tool in the UI
        // Select + additional behaviour
        // e.g. to rotate road tools
        // But this behaviour can be used for anything
        public virtual void OnClick() {}
    }
}
