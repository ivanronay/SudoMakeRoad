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
        }

        #region Navigation (zoom and drag)
        private void ViewportContainer_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if(DataContext is GameViewModel viewModel && e.NewSize.Width > 0 && e.NewSize.Height > 0)
            {
                viewModel.ViewportWidth  = (int)e.NewSize.Width;
                viewModel.ViewportHeight = (int)e.NewSize.Height;
                viewModel.RenderViewport();
            }
        }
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
                    double zoomChange = e.Delta > 0 ? 0.1 : -0.1;
                    viewModel.Zoom += zoomChange;

                    if (viewModel.Zoom < 0.2) viewModel.Zoom = 0.2;//zoom out max
                    if (viewModel.Zoom > 3.0) viewModel.Zoom = 3.0;//zoom in max

                    viewModel.CameraX = worldXBeforeZoom - (mousePos.X / viewModel.Zoom);
                    viewModel.CameraY = worldXBeforeZoom - (mousePos.Y / viewModel.Zoom);

                    viewModel.RenderViewport();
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
                if (_isPanning) {
                    Point currentPos = e.GetPosition(ViewportContainer);

                    //MATH
                    //How far the mause moved
                    double deltaX = (_lastMousePosition.X - currentPos.X) / viewModel.Zoom;
                    double deltaY = (_lastMousePosition.Y - currentPos.Y) / viewModel.Zoom;

                    viewModel.CameraX += deltaX;
                    viewModel.CameraY += deltaY;

                    //Update the scrren
                    viewModel.RenderViewport();

                    _lastMousePosition=currentPos;
                }

                // Auto road tool will go here :D
                // Dont forget to use viewModel.GetGridPositionFromScreen(x,y)
                if (e.LeftButton == MouseButtonState.Pressed && !_isPanning)
                {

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
                if (gridX >= 0 && gridX < 150 && gridY >= 0 && gridY < 150)
                {
                    viewModel.RenderViewport();
                }
            }
        }

        #endregion
        private void MapDisplay_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is GameViewModel viewModel)
            {
                Point clickPosition = e.GetPosition(MapDisplay);

                int column = (int)(clickPosition.X / GameViewModel.TILE_SIZE);
                int row = (int)(clickPosition.Y / GameViewModel.TILE_SIZE);

                viewModel.HandleMapOnteraction(column, row);
            }
        }
    }
}