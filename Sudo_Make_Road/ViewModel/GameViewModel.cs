<<<<<<< HEAD:Sudo_Make_Road/ViewModel/GameViewModel.cs
﻿using Sudo_Make_Road.Model;
using ELTE.ImageDownloader.ViewModel;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.ViewModel
=======
﻿using ELTE.ImageDownloader.ViewModel;
using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types.Interfaces;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Sudo_Make_Road_UI.Model.Structures;
using Sudo_Make_Road_UUI.Model.Structures;
using System.ComponentModel.DataAnnotations;

namespace Sudo_Make_Road_UI.ViewModel
>>>>>>> New_Game:Sudo_Make_Road_UI/ViewModel/GameViewModel.cs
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
<<<<<<< HEAD:Sudo_Make_Road/ViewModel/GameViewModel.cs
=======
    public class BridgeTool { public BitmapImage Image { get; set; } }//Ez nem muszáj, RoadTool-t is lehetne hasznáni, de így átláthatóbb
>>>>>>> New_Game:Sudo_Make_Road_UI/ViewModel/GameViewModel.cs

    public class MapTile { public BitmapImage Texture { get; set; } }//Tile image load (egyenlőre statikus lesz, de használható majd a dinamikushoz is)

    public class GameViewModel : ViewModelBase
    {
<<<<<<< HEAD:Sudo_Make_Road/ViewModel/GameViewModel.cs
        private readonly GameModel _model;
        private Dictionary<TileType, BitmapImage> _textureCache;

        public ObservableCollection<MapTile> Board { get; set; }
        public ObservableCollection<RoadTool> RoadToolbar { get; set; }
=======
        public const int TILE_SIZE = 128;

        private readonly GameModel _model;
        public int StartingMoney { get; private set; }

        private WriteableBitmap _mapBitmap;
        public WriteableBitmap MapBitmap
        {
            get => _mapBitmap;
            set { _mapBitmap = value; OnPropertyChanged(); }
        }
        //Textures
        private Dictionary<Type, BitmapImage> _textureCache;
        private Dictionary<Type, byte[]> _bakedTilePixels;
        public BitmapImage CarTexture => _textureCache[typeof(Car)];

        public ObservableCollection<MapTile> Board { get; set; }
        public ObservableCollection<RoadTool> RoadToolbar { get; set; }
        public ObservableCollection<BridgeTool> BridgeToolbar { get; set; }
>>>>>>> New_Game:Sudo_Make_Road_UI/ViewModel/GameViewModel.cs

        private int _boardSize;
        public int BoardSize { get => _boardSize; set { _boardSize = value; OnPropertyChanged(); } }

<<<<<<< HEAD:Sudo_Make_Road/ViewModel/GameViewModel.cs
        public BitmapImage CarIcon { get; }
=======
>>>>>>> New_Game:Sudo_Make_Road_UI/ViewModel/GameViewModel.cs

        private RoadTool _selectedRoadTool;
        public RoadTool SelectedRoadTool
        {
            get => _selectedRoadTool;
            set { _selectedRoadTool = value; OnPropertyChanged(); }
        }

<<<<<<< HEAD:Sudo_Make_Road/ViewModel/GameViewModel.cs
        public DelegateCommand<string> NewGameCommand { get; set; }

        public GameViewModel()
        {
            _model = new GameModel();
            _model.MapGenerated += OnMapGenerated;

            Board = new ObservableCollection<MapTile>();
            RoadToolbar = new ObservableCollection<RoadTool>();

            // Képek betöltése memóriába (gyorsítás nélkül)
            _textureCache = new Dictionary<TileType, BitmapImage>
            {
                { TileType.Grass,   LoadImage("Images/grass.png") },
                { TileType.City,    LoadImage("Images/city.png") },
                { TileType.Road_H,  LoadImage("Images/road_h.png") },
                { TileType.Road_V,  LoadImage("Images/road_v.png") },
                { TileType.Road_TL, LoadImage("Images/road_tl.png") },
                { TileType.Road_TR, LoadImage("Images/road_tr.png") },
                { TileType.Road_BR, LoadImage("Images/road_br.png") },
                { TileType.Road_BL, LoadImage("Images/road_bl.png") }
            };

            CarIcon = LoadImage("Images/car.png");

            // Az ÖSSZES úttípus hozzáadása a legördülő menühöz
            // NOTE: Legördülő menü logika: Mindig az első hozzáadot kép lesz az, amit megjelenít mielőtt kinyitnánk a listát.
            RoadToolbar.Add(new RoadTool { Image = _textureCache[TileType.Road_H] });
            RoadToolbar.Add(new RoadTool { Image = _textureCache[TileType.Road_V] });
            RoadToolbar.Add(new RoadTool { Image = _textureCache[TileType.Road_TL] });
            RoadToolbar.Add(new RoadTool { Image = _textureCache[TileType.Road_TR] });
            RoadToolbar.Add(new RoadTool { Image = _textureCache[TileType.Road_BL] });
            RoadToolbar.Add(new RoadTool { Image = _textureCache[TileType.Road_BR] });


            SelectedRoadTool = RoadToolbar[0];

            NewGameCommand = new DelegateCommand<string>(sizeStr => _model.GenerateMap(int.Parse(sizeStr)));
        }

        private void OnMapGenerated(object sender, EventArgs e)
        {
            Board.Clear();
            BoardSize = _model.Map.Width;

            for (int y = 0; y < _model.Map.Height; y++)
            {
                for (int x = 0; x < _model.Map.Width; x++)
                {
                    IStaticObject type = _model.Map[x, y];
                    BitmapImage texture = _textureCache.TryGetValue(type, out var img) ? img : _textureCache[TileType.Grass];

                    Board.Add(new MapTile { Texture = texture });
                }
            }
        }

        private BitmapImage LoadImage(string path) // Assuming path is "Images/grass.png"
        {
            try
            {
                // Just point directly to the root of the current application
                var uri = new Uri($"pack://application:,,,/{path}");

                var img = new BitmapImage(uri);
                img.Freeze();
                return img;
            }
            catch { return null; }
=======
        private BridgeTool _selectedBridgeTool;
        public BridgeTool SelectedBridgeTool
        {
            get => _selectedBridgeTool;
            set { _selectedBridgeTool = value; OnPropertyChanged(); }
        }

        public DelegateCommand NewGameCommand { get; set; }

        public GameViewModel(int mapSize, int startingMoney)
        {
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
            RoadToolbar.Add(new RoadTool { Image = _textureCache[typeof(Road_H)]  });
            RoadToolbar.Add(new RoadTool { Image = _textureCache[typeof(Road_V)]  });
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

        //private void OnMapGenerated(object sender, EventArgs e)
        //{
        //    Board.Clear();
        //    BoardSize = _model.Width;

        //    for (int y = 0; y < _model.Height; y++)
        //    {
        //        for (int x = 0; x < _model.Width; x++)
        //        {
        //            TileType type = _model.Map[x, y];
        //            BitmapImage texture = _tileTextureCache.TryGetValue(type, out var img) ? img : _tileTextureCache["Grass];

        //            Board.Add(new MapTile { Texture = texture });
        //        }
        //    }
        //}

        private async void OnMapGenerated_Async(object sender, EventArgs e)
        {
            int width = _model.Map.Width;
            int height = _model.Map.Height;
            int pixelWidth = width * TILE_SIZE;
            int pixelHeight = height * TILE_SIZE;

            // IMPORTANT: THIS IS ON UI THRED!!!!
            // blank canvas
            WriteableBitmap bitmap = new WriteableBitmap(pixelWidth, pixelHeight, 96, 96, PixelFormats.Bgra32, null);

            // THIS IS ON BACKGROUND THRED
            byte[] giantMapArray = await System.Threading.Tasks.Task.Run(() =>
            {
                int giantStride = pixelWidth * 4;
                byte[] mapData = new byte[pixelHeight * giantStride];
                int tileStride = TILE_SIZE * 4;

                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        Type type = _model.Map[x, y].StaticObject.GetType();
                        byte[] tilePixels = _bakedTilePixels.ContainsKey(type) ? _bakedTilePixels[type] : _bakedTilePixels[typeof(Grass)];

                        for (int tileY = 0; tileY < TILE_SIZE; tileY++)
                        {
                            int targetIndex = ((y * TILE_SIZE + tileY) * giantStride) + (x * tileStride);
                            int sourceIndex = tileY * tileStride;
                            Buffer.BlockCopy(tilePixels, sourceIndex, mapData, targetIndex, tileStride);
                        }
                    }
                }
                return mapData;
            });

            // We copy one, not in every iteration
            bitmap.WritePixels(new Int32Rect(0, 0, pixelWidth, pixelHeight), giantMapArray, pixelWidth * 4, 0);
            MapBitmap = bitmap;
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
>>>>>>> New_Game:Sudo_Make_Road_UI/ViewModel/GameViewModel.cs
        }
    }
}