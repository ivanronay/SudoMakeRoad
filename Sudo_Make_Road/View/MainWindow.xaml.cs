using Sudo_Make_Road.ViewModel.ToolRelated.Tools;
using Sudo_Make_Road.ViewModel.ViewModels;
using System.Windows;
using System.Windows.Input;

namespace Sudo_Make_Road
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private WindowStyle _previousWindowStyle = WindowStyle.SingleBorderWindow;
        private WindowState _previousWindowState = WindowState.Normal;
        private bool _isFullscreen = true;
        private bool _isPanning = false;
        private Point _lastMousePosition;

        private Point _startPoint;

        public MainWindow()
        {
            InitializeComponent();
            //this.DataContextChanged += MainWindow_DataContextChanged;
        }

        //private void MainWindow_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        //{
        //    if (e.OldValue is GameViewModel oldViewModel)
        //    {
        //        oldViewModel.MapVM.RequestRedraw -= RedrawScreen;
        //        oldViewModel.MapVM.RequestCameraRecenter -= RecenterCamera;
        //    }
        //    if (e.NewValue is GameViewModel newViewModel)
        //    {
        //        newViewModel.MapVM.RequestRedraw += RedrawScreen;
        //        newViewModel.MapVM.RequestCameraRecenter += RecenterCamera;
        //    }
        //}

        private void RecenterCamera()
        {
            if (DataContext is GameViewModel viewModel)
            {
                viewModel.MapVM.ClampCamera(ViewportContainer.ActualWidth, ViewportContainer.ActualHeight);
            }
        }

        private void RedrawScreen()
        {
            Application.Current.Dispatcher.InvokeAsync(() =>
            {
                MapRenderer.InvalidateVisual();

            }, System.Windows.Threading.DispatcherPriority.Render);
        }

        #region Window resize
        private void ViewportContainer_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (DataContext is GameViewModel vm && e.NewSize.Width > 0 && e.NewSize.Height > 0)
            {
                vm.MapVM.ClampCamera(e.NewSize.Width, e.NewSize.Height);

                RedrawScreen();
            }
        }
        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            // F11 -> Fullscreen
            if (e.Key == Key.F11)
            {
                ToggleFullscreen();
                e.Handled = true;// We have to say WPF we got the focus
            }
            //esc -> Cancel station selectiong
            if (e.Key == Key.Escape && DataContext is GameViewModel viewModel)
            {
                //The combobx stole our esc. So we dont give it to him :D
                this.Focus();
                if (viewModel.IsPopupVisible)
                {
                    viewModel.ClosePopupCommand.Execute(null);
                    e.Handled = true; // We have to say WPF we got the focus
                    return;
                }

                if (viewModel.ToolBar.SelectedTool is InspectTool inspectTool)
                {
                    inspectTool.CancelSelection();
                }
                else
                {
                    viewModel.ToolBar.ResetToDefault();
                }
                e.Handled = true; // We have to say WPF we got the focus
            }
            if ((e.Key == Key.LeftShift || e.Key == Key.RightShift) && DataContext is GameViewModel vm)
            {
                vm.ToolBar.SelectedTool?.OnModifierKeyDown(sender, e);
                e.Handled = true;
            }
        }
        private void ToggleFullscreen()
        {
            if (_isFullscreen)
            {
                // Restore to windowed mode
                WindowStyle = _previousWindowStyle;
                WindowState = _previousWindowState;
                ResizeMode = ResizeMode.CanResize;
            }
            else
            {
                // Save current state so we can restore it later
                _previousWindowStyle = WindowStyle;
                _previousWindowState = WindowState;

                // Go True Fullscreen (Border-less Maximized)
                WindowStyle = WindowStyle.None;
                WindowState = WindowState.Maximized;
                ResizeMode = ResizeMode.NoResize;
            }

            _isFullscreen = !_isFullscreen;
            this.Focus();
            Keyboard.Focus(this);
        }
        #endregion

        #region Navigation (zoom and drag)
        private void ViewportContainer_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (DataContext is GameViewModel viewModel)
            {
                //Mouse position to know how zoom out on x y axis
                Point mousePos = e.GetPosition(ViewportContainer);

                //Before zoom world cordinates
                double worldXBeforeZoom = (mousePos.X / viewModel.MapVM.Zoom) + viewModel.MapVM.CameraX;
                double worldYBeforeZoom = (mousePos.Y / viewModel.MapVM.Zoom) + viewModel.MapVM.CameraY;


                //Zoom in/out 10 percent
                viewModel.MapVM.Zoom += e.Delta > 0 ? 0.02 : -0.02;

                if (viewModel.MapVM.Zoom < 0.2) viewModel.MapVM.Zoom = 0.2;//zoom out max
                if (viewModel.MapVM.Zoom > 4.0) viewModel.MapVM.Zoom = 4.0;//zoom in max

                viewModel.MapVM.CameraX = worldXBeforeZoom - (mousePos.X / viewModel.MapVM.Zoom);
                viewModel.MapVM.CameraY = worldYBeforeZoom - (mousePos.Y / viewModel.MapVM.Zoom);


                viewModel.MapVM.ClampCamera(ViewportContainer.ActualWidth, ViewportContainer.ActualHeight);
                RedrawScreen();
            }
        }
        private void Viewport_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            _isPanning = true;
            _lastMousePosition = e.GetPosition(ViewportContainer);
            ViewportContainer.CaptureMouse();
        }

        private void Viewport_MouseMove(object sender, MouseEventArgs e)
        {
            if (DataContext is GameViewModel viewModel)
            {
                if (_isPanning)
                {
                    Point currentPos = e.GetPosition(ViewportContainer);

                    //MATH
                    //How far the mouse moved
                    double deltaX = (_lastMousePosition.X - currentPos.X) / viewModel.MapVM.Zoom;
                    double deltaY = (_lastMousePosition.Y - currentPos.Y) / viewModel.MapVM.Zoom;

                    viewModel.MapVM.CameraX += deltaX;
                    viewModel.MapVM.CameraY += deltaY;

                    viewModel.MapVM.ClampCamera(ViewportContainer.ActualWidth, ViewportContainer.ActualHeight);
                    RedrawScreen();

                    _lastMousePosition = currentPos;
                }
                else viewModel.ToolBar.SelectedTool?.OnMouseMove(sender, e);
            }
        }
        private void Viewport_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is GameViewModel viewModel)
            {
                //Point clickPos = e.GetPosition(ViewportContainer);
                //var (gridX, gridY) = viewModel.MapVM.GetGridPositionFromScreen(clickPos.X, clickPos.Y);
                //viewModel.MapVM.HandleMapOnteraction(gridX, gridY);
                viewModel.ToolBar.SelectedTool?.OnMouseDown(sender, e);
            }
        }
        private void Viewport_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is GameViewModel viewModel)
            {
                viewModel.ToolBar.SelectedTool?.OnMouseUp(sender, e);
            }
        }
        private void Viewport_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            _isPanning = false;
            ViewportContainer.ReleaseMouseCapture();
        }

        #endregion
    }
}