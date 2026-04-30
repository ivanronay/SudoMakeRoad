using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.ViewModel.ViewModels;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel.Tools
{
    /*
        Tools appear in the ToolBar. They are used to interact with the map, e.g. placing roads, bridges, etc.
        To implement your own Tool
            1. Inherit from Tool<T>
            2. Define a constructor that handles the state of the objects (e.g. Road -> connections)
            3. Set BoundItem to the object that the tool should place (e.g. Road will place the Bound Road)
               (Although BoundItem can be more abstract e.g. RoadGenerator for RoadDrawing)
            4. Implement the mouse eventhandlers to define how the tool interacts with the map when selected
     */
    public abstract class Tool : ViewModelBase
    {
        #region Fields and Properties
        protected GameViewModel _gameVM;
        public virtual List<(Vector<int>, BitmapSource)>? Preview => null;
        private BitmapSource? _icon;
        public BitmapSource? Icon
        {
            get => _icon;
            set { _icon = value; OnPropertyChanged(nameof(Icon)); }
        }
        #endregion

        #region Constructor
        public Tool(GameViewModel gameVM, BitmapSource? icon)
        {
            _gameVM = gameVM;
            Icon = icon;
            OnClick = new DelegateCommand((_) => _OnClick());
        }
        #endregion

        #region Mouse Eventhandlers
        // Mouse eventhandlers that run when the tool is selected and the player interacts with the map
        public virtual void OnMouseDown(object sender, MouseButtonEventArgs e) { }
        public virtual void OnMouseMove(object sender, MouseEventArgs e) { }
        public virtual void OnMouseUp(object sender, MouseButtonEventArgs e) { }
        public virtual void OnModifierKeyDown(object sender, KeyEventArgs e) { }

        // Runs when the player clicks on the tool in the UI
        // Select + additional behaviour
        // e.g. to rotate road tools
        // But this behaviour can be used for anything
        public DelegateCommand OnClick { get; protected set; }
        // Since the DelegateCommand is exposed this can be protected
        protected virtual void _OnClick()
        {
            _gameVM.ToolBar.SelectedTool = this;
        }
        #endregion
    }
    public abstract class Tool<T> : Tool
    {
        #region Fields and Properties
        public T BoundItem { get; protected set; }
        #endregion

        #region Constructor
        public Tool(GameViewModel gameVM, T boundItem, BitmapSource? icon) : base(gameVM, icon)
        {
            BoundItem = boundItem;
        }
        #endregion
    }
}
