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
        private WriteableBitmap _mapBitmap;
        public WriteableBitmap MapBitmap
        {
            get => _mapBitmap;
            set { _mapBitmap = value; OnPropertyChanged(); }
        }
        public double CameraX { get; set; }
        public double CameraY { get; set; }
        public double Zoom { get; set; }
        public int ViewportWidth { get; set; }
        public int ViewportHeight { get; set; }
        //Textures
        private Dictionary<Type, BitmapImage> _textureCache;
        private Dictionary<Type, byte[]> _bakedTilePixels;
        public BitmapImage CarTexture => _textureCache[typeof(Car)];
        #endregion
        private readonly GameModel _model;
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
            _model.MapGenerated += OnMapGenerated_Async;

            Board = new ObservableCollection<MapTile>();
            RoadToolbar = new ObservableCollection<RoadTool>();
            BridgeToolbar = new ObservableCollection<BridgeTool>();

            #region Image caching
            // Képek betöltése memóriába (gyorsítás nélkül)
            _textureCache = new Dictionary<Type, BitmapImage>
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
            #endregion
            #region Toolbar setups
            // Az ÖSSZES úttípus hozzáadása a legördülő menühöz
            // NOTE: Legördülő menü logika: Mindig az első hozzáadot kép lesz az, amit megjelenít mielőtt kinyitnánk a listát.
            RoadToolbar.Add(new RoadTool { Image = _textureCache[typeof(Road_H)] });
            RoadToolbar.Add(new RoadTool { Image = _textureCache[typeof(Road_V)] });
            RoadToolbar.Add(new RoadTool { Image = _textureCache[typeof(Road_TL)] });
            RoadToolbar.Add(new RoadTool { Image = _textureCache[typeof(Road_TR)] });
            RoadToolbar.Add(new RoadTool { Image = _textureCache[typeof(Road_BL)] });
            RoadToolbar.Add(new RoadTool { Image = _textureCache[typeof(Road_BR)] });
            SelectedRoadTool = RoadToolbar[0];

            BridgeToolbar.Add(new BridgeTool { Image = _textureCache[typeof(Bridge_weak_short)] });
            BridgeToolbar.Add(new BridgeTool { Image = _textureCache[typeof(Bridge_strong_short)] });
            BridgeToolbar.Add(new BridgeTool { Image = _textureCache[typeof(Bridge_strong_long)] });
            SelectedBridgeTool = BridgeToolbar[0];
            #endregion

            NewGameCommand = new DelegateCommand((_) =>
            {
                OpenNewGameMenu();
            });

            BakeTextures();
            _model.GenerateMap(BoardSize, startingMoney);

            //NewGameCommand = new DelegateCommand<string>(sizeStr => _model.GenerateMap(MapSize, StartingMoney));
        }
        private async void OnMapGenerated_Async(object sender, EventArgs e)
        {
            CameraX = 0;
            CameraY = 0;
            Zoom = 3;
            RenderViewport();
        }
        public (int gridX, int gridY) GetGridPositionFromScreen(double screenX, double screenY)
        {
            // Camera offset to figure out where the mouse is in the "World"
            double worldX = (screenX/Zoom) + CameraX;
            double worldY = (screenY/Zoom) + CameraY;

            // Get the position in map's array
            int gridX = (int)(worldX/TILE_SIZE);
            int gridY = (int)(worldY/TILE_SIZE);

            return (gridX, gridY);
        }
        public void RenderViewport()
        {
            if (_model?.Map == null) return;

            //If we declare the window, but not open, it has 0 size.
            //Therefore we want to create 0x0 size WritableBitmap, wich not possibel, so it will crash.
            //So we need this line
            if(ViewportWidth <=0 || ViewportHeight <= 0) return;

            int bufferWidth = (int)(ViewportWidth / Zoom);
            int bufferHeight = (int)(ViewportHeight / Zoom);

            //If too zoomed out we return to not burn PC
            if (bufferWidth > 16000 || bufferHeight > 16000) return;

            if (MapBitmap == null || MapBitmap.PixelWidth != ViewportWidth || MapBitmap.PixelHeight != ViewportHeight)
            {
                MapBitmap = new WriteableBitmap(ViewportWidth, ViewportHeight, 96, 96, PixelFormats.Bgra32, null);
            }

            //THE MATH
            //We calculate what is on the screen.
            int startCol = Math.Max(0, (int)(CameraX / TILE_SIZE));
            int startRow = Math.Max(0, (int)(CameraY / TILE_SIZE));

            int endCol = Math.Min(_model.Map.Width - 1, (int)((CameraX + ViewportWidth) / TILE_SIZE));
            int endRow = Math.Min(_model.Map.Height - 1, (int)((CameraY + ViewportHeight) / TILE_SIZE));

            for(int y = startRow; y<= endRow; y++)
            {
                for(int x = startCol; x<= endCol; x++)
                {
                    Type type = _model.Map[x,y].GetType();
                    byte[] tilePixels = _bakedTilePixels.ContainsKey(type) ? _bakedTilePixels[type] : _bakedTilePixels[typeof(Grass)];

                    //Where this tile belong on the screen
                    int screenX = (x * TILE_SIZE) - (int)CameraX;
                    int screenY = (y * TILE_SIZE) - (int)CameraY;

                    // THE HALF IMAGE IS NOT IN THE SCREEN PROBLEM.
                    // WE SOLVE IT WITH CROP (for now)
                    int sourceX = 0;
                    int sourceY = 0;
                    int drawWidth  = TILE_SIZE;
                    int drawHeight = TILE_SIZE;

                    if (screenX < 0) 
                    { 
                        sourceX = -screenX; 
                        drawWidth -= screenX;
                        screenX = 0; }

                    if (screenY < 0) 
                    { 
                        sourceY = -screenY; 
                        drawHeight -= screenY; 
                        screenY = 0; 
                    }
                    if (screenX + drawWidth > MapBitmap.PixelWidth) 
                    { 
                        drawWidth = MapBitmap.PixelWidth - screenX; 
                    }
                    if (screenY + drawHeight > MapBitmap.PixelHeight) 
                    { 
                        drawHeight = MapBitmap.PixelHeight - screenY; 
                    }

                    if (drawWidth <= 0 || drawHeight <= 0 ||
                        sourceX < 0 || sourceY < 0 ||
                        sourceX + drawWidth > TILE_SIZE ||
                        sourceY + drawHeight > TILE_SIZE)
                    {
                        continue;
                    }

                    // This part is what it was before.
                    int sourceStride = TILE_SIZE * 4;
                    int offset = (sourceY * sourceStride) + (sourceX * 4);

                    Int32Rect destRect = new Int32Rect(screenX, screenY, drawWidth, drawHeight);
                    MapBitmap.WritePixels(destRect, tilePixels, sourceStride, offset);
                }
            }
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
                byte[] roadBytes = _bakedTilePixels[typeof(Road_H)];

                Int32Rect rect = new Int32Rect(x * TILE_SIZE, y * TILE_SIZE, TILE_SIZE, TILE_SIZE);
                MapBitmap.WritePixels(rect, roadBytes, TILE_SIZE * 4, 0);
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

        private void BakeTextures()
        {
            _bakedTilePixels = new Dictionary<Type, byte[]>();


            //foreach ((TileType, BitmapImage)  item in _tileTextureCache)
            foreach (var item in _textureCache)
            {
                BitmapSource src = item.Value;

                if (src.PixelWidth != TILE_SIZE || src.PixelHeight != TILE_SIZE)
                {
                    src = new TransformedBitmap(src, new ScaleTransform((double)TILE_SIZE / src.PixelWidth, (double)TILE_SIZE / src.PixelHeight));
                }


                if (src.Format != PixelFormats.Bgra32)
                {
                    src = new FormatConvertedBitmap(src, PixelFormats.Bgra32, null, 0);
                }

                //Length of 1 row of pixels
                //We use Bgr32, which means 4 * 8 bits, where 4 is
                //Blue               (B)
                //Green              (G)
                //Red                (R)
                //Alpha/Transparency (A)
                int stride = TILE_SIZE * 4;
                byte[] pixels = new byte[TILE_SIZE * stride];
                src.CopyPixels(pixels, stride, 0);

                _bakedTilePixels[item.Key] = pixels;
            }
        }
    }
}