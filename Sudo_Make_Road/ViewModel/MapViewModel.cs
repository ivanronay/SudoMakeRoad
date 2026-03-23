using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.ViewModel.ForViews;
using System.Windows;
using System.Windows.Input;

namespace Sudo_Make_Road.ViewModel
{
    public class MapViewModel
    {
        private GameModel _model;
        private GameViewModel _gameVM;
        public int TILE_SIZE = 128;
        public double CameraX { get; set; }
        public double CameraY { get; set; }
        public double Zoom { get; set; }
        public int ViewportWidth { get; set; }
        public int ViewportHeight { get; set; }

        public event Action RequestRedraw;
        public event Action RequestCameraRecenter;

        public MapViewModel(GameModel model, GameViewModel gameVM)
        {
            _model = model;
            _gameVM = gameVM;
            _model.MapGenerated += OnMapGenerated;
        }

        public void OnMapGenerated(object? sender, EventArgs e)
        {
            // I'd put this in MapVM
            int width = _model.Map.Width;
            int height = _model.Map.Height;
            int pixelWidth = width * TILE_SIZE;
            int pixelHeight = height * TILE_SIZE;
            CameraX = 0;
            CameraY = 0;
            Zoom = 1;
            RequestCameraRecenter?.Invoke();
            RequestRedraw?.Invoke();
        }

        public (int gridX, int gridY) GetGridPositionFromScreen(double screenX, double screenY)
        {
            // Camera offset to figure out where the mouse is in the "World"
            double worldX = screenX / Zoom + CameraX;
            double worldY = screenY / Zoom + CameraY;

            // Get the position in map's array
            int gridX = (int)(worldX / TILE_SIZE);
            int gridY = (int)(worldY / TILE_SIZE);

            return (gridX, gridY);
        }
        // Clarify interface
        public Vector<int> GetGridPositionFromScreen(Point point)
        {
            // Camera offset to figure out where the mouse is in the "World"
            double worldX = point.X / Zoom + CameraX;
            double worldY = point.Y / Zoom + CameraY;

            // Get the position in map's array
            int gridX = (int)(worldX / TILE_SIZE);
            int gridY = (int)(worldY / TILE_SIZE);

            return new Vector<int>(gridX, gridY);
        }

        //This fixes too zoomed out and going out of the map
        public void ClampCamera(double actualScreenWidth, double actualScreenHeight)
        {
            if (_model?.Map == null) return;
            double worldWidth = _model.Map.Width * TILE_SIZE;
            double worldHeight = _model.Map.Height * TILE_SIZE;

            double minZoomX = actualScreenWidth / worldWidth;
            double minZoomY = actualScreenHeight / worldHeight;

            // fix too zoomed out in fullscrean + small map (Not working properly now)
            double dynamicMinZoom = Math.Max(minZoomX, minZoomY);

            //dynamicMinZoom = Math.Max(dynamicMinZoom, 0.1);
            //TEMPERARY 0.5 FOR THE MILESTONE
            dynamicMinZoom = Math.Max(dynamicMinZoom, 0.25);
 
            if (Zoom < dynamicMinZoom) Zoom = dynamicMinZoom;
            if (Zoom > 4.0) Zoom = 4.0; //ZOOM MAX OUT IS HERE

            double visibleWorldWidth = actualScreenWidth / Zoom;
            double visibleWorldHeight = actualScreenHeight / Zoom;

            if (worldWidth <= visibleWorldWidth)
                CameraX = -(visibleWorldWidth - worldWidth) / 2;
            else
                CameraX = Math.Clamp(CameraX, 0, worldWidth - visibleWorldWidth);

            if (worldHeight <= visibleWorldHeight)
                CameraY = -(visibleWorldHeight - worldHeight) / 2;
            else
                CameraY = Math.Clamp(CameraY, 0, worldHeight - visibleWorldHeight);
        }
        public void HandleMapOnteraction(int x, int y)
        {
            //if (x < 0 || x >= _model.Map.Width || y < 0 || y >= _model.Map.Height) return;
            //if (_gameVM.SelectedRoadTool != null)
            //{
            //    Road dummy = new Road(Connection.UP | Connection.DOWN);

            //    Int32Rect rect = new Int32Rect(x * TILE_SIZE, y * TILE_SIZE, TILE_SIZE, TILE_SIZE);
            //    RequestRedraw?.Invoke();
            //}
        }
        public void RequestRedrawMap()
        {
            RequestRedraw?.Invoke();
        }
    }
}
