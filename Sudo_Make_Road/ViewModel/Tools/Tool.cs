using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.ViewModel.Core;
using Sudo_Make_Road.ViewModel.ForViews;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel.Tools
{
    public abstract class Tool : ViewModelBase
    {
        private BitmapSource _icon;
        public BitmapSource Icon
        {
            get => _icon;
            set { _icon = value; OnPropertyChanged(nameof(Icon)); }
        }
        // Mouse eventhandlers that run when the tool is selected and the player interacts with the map
        public virtual void OnMouseDown(object sender, MouseButtonEventArgs e) { }
        public virtual void OnMouseMove(object sender, MouseEventArgs e) { }
        public virtual void OnMouseUp(object sender, MouseButtonEventArgs e) { }
        public virtual void OnMouseWheel(object sender, MouseWheelEventArgs e) { }

        // Runs when the player clicks on the tool in the UI
        // Select + additional behaviour
        // e.g. to rotate road tools
        // But this behaviour can be used for anything
        public DelegateCommand OnClick { get; protected set; }
    }
    public abstract class Tool<T> : Tool
    {
        protected GameViewModel _gameVM;
        public T BindedItem { get; protected set; }
        public Tool(GameViewModel gameVM, T bindedItem, BitmapSource icon)
        {
            _gameVM = gameVM;
            BindedItem = bindedItem;
            Icon = icon;
        }
        
        
    }
}
