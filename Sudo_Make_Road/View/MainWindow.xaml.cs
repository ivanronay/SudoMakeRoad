using Sudo_Make_Road.ViewModel;
using System.Windows;
using System.Windows.Input;

namespace Sudo_Make_Road
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private bool _isPanning = false;
        private Point _lastMousePosition;

        private Point _startPoint;

        public MainWindow()
        {
            InitializeComponent();
            this.DataContextChanged += MainWindow_DataContextChanged;
        }

        private void MainWindow_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if(e.OldValue is GameViewModel oldGameViewModel)
            {
                oldGameViewModel.RequestRedraw -= RedrawScreen;
            }
            if(e.NewValue is GameViewModel newGameViewModel)
            {
                newGameViewModel.RequestRedraw -= RedrawScreen;
            }
        }

        private void RedrawScreen()
        {
            MapRenderer.InvalidateVisual();
        }

        #region Navigation (zoom and drag)
        private void ViewportContainer_MouseWheel(object sender, MouseWheelEventArgs e)
        {
                if (DataContext is GameViewModel viewModel)
                {
                    //Mouse position to know how zoom out on x y axis
                    Point mousePos = e.GetPosition(ViewportContainer);

                    //Before zoom world cordinates
                    double worldXBeforeZoom = (mousePos.X / viewModel.Zoom) + viewModel.CameraX;
                    double worldYBeforeZoom = (mousePos.Y / viewModel.Zoom) + viewModel.CameraY;

                    //Zoom in/out 10 percent
                    viewModel.Zoom += e.Delta > 0 ? 0.1 : -0.1;

                    if (viewModel.Zoom < 0.2) viewModel.Zoom = 0.2;//zoom out max
                    if (viewModel.Zoom > 3.0) viewModel.Zoom = 3.0;//zoom in max

                    viewModel.CameraX = worldXBeforeZoom - (mousePos.X / viewModel.Zoom);
                    viewModel.CameraY = worldXBeforeZoom - (mousePos.Y / viewModel.Zoom);
                    
                    viewModel.ClampCamera(ViewportContainer.ActualWidth, ViewportContainer.ActualHeight);
                    RedrawScreen();
                }
        }
        private void Viewport_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            _isPanning = true;
            _lastMousePosition = e.GetPosition(ViewportContainer);
            ViewportContainer.CaptureMouse();
        }
        private void Viewport_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            _isPanning = false;
            ViewportContainer.ReleaseMouseCapture();
        }
        private void Viewport_MouseMove(object sender, MouseEventArgs e)
        {
            if(DataContext is GameViewModel viewModel) 
            { 
                if (_isPanning) 
                {
                    Point currentPos = e.GetPosition(ViewportContainer);

                    //MATH
                    //How far the mouse moved
                    double deltaX = (_lastMousePosition.X - currentPos.X) / viewModel.Zoom;
                    double deltaY = (_lastMousePosition.Y - currentPos.Y) / viewModel.Zoom;

                    viewModel.CameraX += deltaX;
                    viewModel.CameraY += deltaY;

                    viewModel.ClampCamera(ViewportContainer.ActualWidth, ViewportContainer.ActualHeight);
                    RedrawScreen();

                    _lastMousePosition=currentPos;
                }
            }
        }
        private void Viewport_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            //THIS IS JUST DUMMY CODE
            if (DataContext is GameViewModel viewModel)
            {
                Point clickPos = e.GetPosition(ViewportContainer);
                var (gridX, gridY) = viewModel.GetGridPositionFromScreen(clickPos.X, clickPos.Y);
                viewModel.HandleMapOnteraction(gridX, gridY);
            }
        }

        #endregion
    }
}