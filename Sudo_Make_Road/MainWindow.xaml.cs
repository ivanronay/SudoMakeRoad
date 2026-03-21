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
        private Point _scrollMousePoint;
        private double _scrollHorizontalOffset;
        private double _scrollVerticalOffset;
        private bool _isDragging;

        private Point _startPoint;

        public MainWindow()
        {
            InitializeComponent();
        }

        #region Navigation (zoom and drag)
        private void MapScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            e.Handled = true; // Prevent default scrolling
            double zoomFactor = e.Delta > 0 ? 1.1 : 1 / 1.1; // 10% zoom in/out

            var newScaleX = MapScaleTransform.ScaleX * zoomFactor;
            var newScaleY = MapScaleTransform.ScaleY * zoomFactor;

            // Clamp zoom level between 20% and 500%
            if (newScaleX < 0.2) newScaleX = 0.2;
            if (newScaleX > 5.0) newScaleX = 5.0;
            if (newScaleY < 0.2) newScaleY = 0.2;
            if (newScaleY > 5.0) newScaleY = 5.0;

            MapScaleTransform.ScaleX = newScaleX;
            MapScaleTransform.ScaleY = newScaleY;
        }

        private void MapScrollViewer_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            _startPoint = e.GetPosition(MapScrollViewer);
            _isDragging = false;
        }

        private void MapScrollViewer_PreviewMouseMove(object sender, MouseEventArgs e)
        {
            if (e.RightButton == MouseButtonState.Pressed)
            {
                Point currentPos = e.GetPosition(MapScrollViewer);
                Vector delta = _startPoint - currentPos;

                // Only start dragging if the mouse moved more than 5 pixels
                // This prevents small "jitters" from blocking your road placement
                if (!_isDragging && delta.Length > 5)
                {
                    _isDragging = true;
                    _scrollHorizontalOffset = MapScrollViewer.HorizontalOffset;
                    _scrollVerticalOffset = MapScrollViewer.VerticalOffset;
                    MapScrollViewer.CaptureMouse();
                }

                if (_isDragging)
                {
                    MapScrollViewer.ScrollToHorizontalOffset(_scrollHorizontalOffset + delta.X);
                    MapScrollViewer.ScrollToVerticalOffset(_scrollVerticalOffset + delta.Y);
                    e.Handled = true; // Tell WPF we are dragging, don't click anything
                }
            }
        }

        private void MapScrollViewer_PreviewMouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (_isDragging)
            {
                _isDragging = false;
                MapScrollViewer.ReleaseMouseCapture();
                e.Handled = true; // Drag finished, don't trigger a "click" on the tile
            }
            // Stop panning
            _isDragging = false;
            MapScrollViewer.ReleaseMouseCapture();
        }
        #endregion

        private void MapDisplay_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is GameViewModel vm)
            {
                Point clickPosition = e.GetPosition(MapDisplay);

                int column = (int)(clickPosition.X / GameViewModel.TILE_SIZE);
                int row = (int)(clickPosition.Y / GameViewModel.TILE_SIZE);

                vm.HandleMapOnteraction(column, row);
            }
        }
<<<<<<< HEAD
=======

        private void MapDisplay_MouseMove(object sender, MouseEventArgs e)
        {
            if(DataContext is GameViewModel vm)
            {
                vm.RoadDrawingTool.OnMouseMove(sender, e);
            }
        }

        private void MapDisplay_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is GameViewModel vm)
            {
                vm.RoadDrawingTool.OnMouseLeftButtonUp(sender, e);
            }
        }

        private void MapDisplay_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is GameViewModel vm)
            {
                vm.RoadDrawingTool.OnMouseLeftButtonDown(sender, e);
            }
        }
>>>>>>> Road
    }
}