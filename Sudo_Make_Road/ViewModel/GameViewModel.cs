using ELTE.ImageDownloader.ViewModel;
using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types.Interfaces;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road_UUI.Model.Structures;
using System.ComponentModel.DataAnnotations;

namespace Sudo_Make_Road.ViewModel
{
    // Egyszerűsített parancskezelő
    public class DelegateCommand<T> : ICommand
    {
        private readonly Action<T> _execute;
        public DelegateCommand(Action<T> execute) => _execute = execute;
        public event EventHandler? CanExecuteChanged;
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => _execute((T)parameter!);
    }

    public class RoadTool { public BitmapImage Image { get; set; } }//Dropdown-hoz
    public class BridgeTool { public BitmapImage Image { get; set; } }//Ez nem muszáj, RoadTool-t is lehetne hasznáni, de így átláthatóbb

    public class MapTile { public BitmapImage Texture { get; set; } }//Tile image load (egyenlőre statikus lesz, de használható majd a dinamikushoz is)

    public class GameViewModel : ViewModelBase
    {
        #region UI elements
        private int _windowHeight;
        public int WindowHeight
        {
            get { return _windowHeight; }
            set { _windowHeight = value; OnPropertyChanged(); }
        }

        private int _windowWidth;

        public int WindowWidth
        {
            get { return _windowWidth; }
            set { _windowWidth = value; OnPropertyChanged(); }
        }
        public const int TILE_SIZE = 128;
        public double CameraX { get; set; }
        public double CameraY { get; set; }
        public double Zoom { get; set; }
        //These are mybe useless and we can use WindowWidth, Height instead
        public int ViewportWidth { get; set; }
        public int ViewportHeight { get; set; }
        //Textures
        public Dictionary<Type, BitmapImage> TextureCache;
        public event Action RequestRedraw;
        public event Action RequestCameraRecenter;

        public BitmapImage CarTexture => TextureCache[typeof(Car)];
        #endregion
        public readonly GameModel _model;
        public int StartingMoney { get; private set; }
        public ObservableCollection<MapTile> Board { get; set; }
        public ObservableCollection<RoadTool> RoadToolbar { get; set; }
        public ObservableCollection<BridgeTool> BridgeToolbar { get; set; }

        private int _boardSize;
        public int BoardSize { get => _boardSize; set { _boardSize = value; OnPropertyChanged(); } }


        private RoadTool _selectedRoadTool;
        public RoadTool SelectedRoadTool
        {
            get => _selectedRoadTool;
            set { _selectedRoadTool = value; OnPropertyChanged(); }
        }

        private BridgeTool _selectedBridgeTool;
        public BridgeTool SelectedBridgeTool
        {
            get => _selectedBridgeTool;
            set { _selectedBridgeTool = value; OnPropertyChanged(); }
        }

        public DelegateCommand NewGameCommand { get; set; }

        public GameViewModel(int mapSize, int startingMoney)
        {
            WindowHeight = 720;
            WindowWidth  = 1280;
            BoardSize = mapSize;
            this.StartingMoney = startingMoney;

            _model = new GameModel();
            _model.MapGenerated += OnMapGenerated;

            Board = new ObservableCollection<MapTile>();
            RoadToolbar = new ObservableCollection<RoadTool>();
            BridgeToolbar = new ObservableCollection<BridgeTool>();

            LoadTextures();
            #region Toolbar setups
            // Az ÖSSZES úttípus hozzáadása a legördülő menühöz
            // NOTE: Legördülő menü logika: Mindig az első hozzáadot kép lesz az, amit megjelenít mielőtt kinyitnánk a listát.
            RoadToolbar.Add(new RoadTool { Image = TextureCache[typeof(Road_H)] });
            RoadToolbar.Add(new RoadTool { Image = TextureCache[typeof(Road_V)] });
            RoadToolbar.Add(new RoadTool { Image = TextureCache[typeof(Road_TL)] });
            RoadToolbar.Add(new RoadTool { Image = TextureCache[typeof(Road_TR)] });
            RoadToolbar.Add(new RoadTool { Image = TextureCache[typeof(Road_BL)] });
            RoadToolbar.Add(new RoadTool { Image = TextureCache[typeof(Road_BR)] });
            SelectedRoadTool = RoadToolbar[0];

            BridgeToolbar.Add(new BridgeTool { Image = TextureCache[typeof(Bridge_weak_short)] });
            BridgeToolbar.Add(new BridgeTool { Image = TextureCache[typeof(Bridge_strong_short)] });
            BridgeToolbar.Add(new BridgeTool { Image = TextureCache[typeof(Bridge_strong_long)] });
            SelectedBridgeTool = BridgeToolbar[0];
            #endregion

            NewGameCommand = new DelegateCommand((_) =>
            {
                OpenNewGameMenu();
            });

            _model.GenerateMap(BoardSize, startingMoney);

            //NewGameCommand = new DelegateCommand<string>(sizeStr => _model.GenerateMap(MapSize, StartingMoney));
        }

        private void LoadTextures()
        {
            TextureCache = new Dictionary<Type, BitmapImage>
            {
                { typeof(Grass),   ImageLoader.Load("Images/grass.png") },
                { typeof(City),    ImageLoader.Load("Images/city.png") },


                { typeof(Road_H),  ImageLoader.Load("Images/road_h.png") },
                { typeof(Road_V),  ImageLoader.Load("Images/road_v.png") },
                { typeof(Road_TL), ImageLoader.Load("Images/road_tl.png") },
                { typeof(Road_TR), ImageLoader.Load("Images/road_tr.png") },
                { typeof(Road_BR), ImageLoader.Load("Images/road_br.png") },
                { typeof(Road_BL), ImageLoader.Load("Images/road_bl.png") },


                { typeof(Bridge_weak_short),   ImageLoader.Load("Images/bridge_weak_short.png") },
                { typeof(Bridge_strong_short), ImageLoader.Load("Images/bridge_strong_short.png") },
                { typeof(Bridge_strong_long),  ImageLoader.Load("Images/bridge_strong_long.png") },

                { typeof(Car), ImageLoader.Load("Images/car_transparent.png") },

            };
        }

        private void OnMapGenerated(object? sender, EventArgs e)
        {
            CameraX = 0;
            CameraY = 0;
            Zoom = 1;
            RequestCameraRecenter?.Invoke();
            RequestRedraw?.Invoke();
        }

        public (int gridX, int gridY) GetGridPositionFromScreen(double screenX, double screenY)
        {
            // Camera offset to figure out where the mouse is in the "World"
            double worldX = (screenX / Zoom) + CameraX;
            double worldY = (screenY / Zoom) + CameraY;

            // Get the position in map's array
            int gridX = (int)(worldX/TILE_SIZE);
            int gridY = (int)(worldY/TILE_SIZE);

            return (gridX, gridY);
        }

        //This fixes too zoomed out and going out of the map
        public void ClampCamera(double actualScreenWidth, double actualScreenHeight)
        {
            if (_model?.Map == null) return;
            double worldWidth = _model.Map.Width * TILE_SIZE;
            double worldHeight = _model.Map.Height * TILE_SIZE;

            double minZoomX = actualScreenWidth / worldWidth;
            double minZoomY = actualScreenHeight / worldHeight;

            // fix too zoomed out in fullscrean + small map
            double dynamicMinZoom = Math.Max(minZoomX, minZoomY);

            dynamicMinZoom = Math.Max(dynamicMinZoom, 0.1);

            if (Zoom < dynamicMinZoom) Zoom = dynamicMinZoom;
            if (Zoom > 3.0) Zoom = 3.0;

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

        #region Map drawing no async
        //private void OnMapGenerated(object sender, EventArgs e)
        //{
        //    int pixelWidth = _model.Width * TILE_SIZE;
        //    int pixelHeight = _model.Height * TILE_SIZE;

        //    WriteableBitmap bitmap = new WriteableBitmap(pixelWidth, pixelHeight, 96, 96, PixelFormats.Bgra32, null);

        //    for (int y = 0; y < _model.Height; y++)
        //    {
        //        for (int x = 0; x < _model.Width; x++)
        //        {
        //            TileType type = _model.Map[x, y];
        //            BitmapSource texture = _textureCache.TryGetValue(type, out var img) ? img : _textureCache["Grass];
        //            DrawTileOntoBitmap(bitmap, texture, x * TILE_SIZE, y * TILE_SIZE);
        //        }
        //    }

        //    MapBitmap = bitmap;
        //}

        //private void DrawTileOntoBitmap(WriteableBitmap targetBitmap, BitmapSource tileImage, int pixelX, int pixelY)
        //{
        //    if (tileImage == null) return;

        //    //If the image is bigger than 32x32, than we down scale it.
        //    if (tileImage.PixelWidth != TILE_SIZE || tileImage.PixelHeight != TILE_SIZE)
        //    {
        //        double scaleX = (double)TILE_SIZE / tileImage.PixelWidth;
        //        double scaleY = (double)TILE_SIZE / tileImage.PixelHeight;

        //        tileImage = new TransformedBitmap(tileImage, new ScaleTransform(scaleX, scaleY));
        //    }

        //    if (tileImage.Format != PixelFormats.Bgr32)
        //    {
        //        tileImage = new FormatConvertedBitmap(tileImage, PixelFormats.Bgr32, null, 0);
        //    }

        //    //Length of 1 row of pixels
        //    //We use Bgr32, which means 4 * 8 bits, where 4 is
        //    //Blue               (B)
        //    //Green              (G)
        //    //Red                (R)
        //    //Alpha/Transparency (A)
        //    int stride = tileImage.PixelWidth * 4;
        //    byte[] pixelData = new byte[tileImage.PixelHeight * stride];
        //    tileImage.CopyPixels(pixelData, stride, 0);

        //    //This is a ractangular (or Target Box).
        //    //pixelX, pixelY -> these are the top left corner
        //    //Hight, Width   -> these wil tell how many pixel we need to draw onto the canvas
        //    Int32Rect rect = new Int32Rect(pixelX, pixelY, tileImage.PixelWidth, tileImage.PixelHeight);
        //    //First  param -> tell where to draw
        //    //Second param -> tell what  to draw
        //    targetBitmap.WritePixels(rect, pixelData, stride, 0);
        //}

        //public void HandleMapOnteraction_default(int x, int y)
        //{
        //    if (x < 0 || x >= _model.Width || y < 0 || y >= _model.Height) return;
        //    TileType clcikedTileType = _model.Map[x, y];
        //    if (SelectedRoadTool != null)
        //    {
        //        DrawTileOntoBitmap(MapBitmap, SelectedRoadTool.Image, x * TILE_SIZE, y * TILE_SIZE);
        //    }
        //}
        #endregion

        public void HandleMapOnteraction(int x, int y)
        {
            if (x < 0 || x >= _model.Map.Width || y < 0 || y >= _model.Map.Height) return;
            if (SelectedRoadTool != null)
            {
                //Auto place roads will be here
                RequestRedraw?.Invoke();
            }
        }

        private void OpenNewGameMenu() //EZT MEG KELL BESZÉLNI, HOGY MVVM-BE BELEILLIK-E
        {
            _model.PauseSimulation();
            GenerationSettingsViewModel setupViewModel = new GenerationSettingsViewModel();
            GenerationSettingsWindow setupWindow = new GenerationSettingsWindow
            {
                DataContext = setupViewModel,
            };
            bool? result = setupWindow.ShowDialog();

            setupWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;

            if (result == true)
            {
                //Board.Clear();
                _model.GenerateMap(setupViewModel.MapSize, setupViewModel.StartingMoney);
                _model.StartSimulation();
            }
            _model.UnPauseSimulation();
        }

    }
}