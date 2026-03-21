using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.ViewModel.Core;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel.ForViews
{
    // Lehet hogy ezeket egy ToolBase osztályba tenném
    public class RoadTool { public BitmapSource Image { get; set; } }//Dropdown-hoz
    public class BridgeTool { public BitmapSource Image { get; set; } }//Ez nem muszáj, RoadTool-t is lehetne hasznáni, de így átláthatóbb
    public class MapTile { public BitmapSource Texture { get; set; } }//Tile image load (egyenlőre statikus lesz, de használható majd a dinamikushoz is)

    public class GameViewModel : ViewModelBase
    {

        public readonly GameModel _model;
        public  MapViewModel MapVM { get; private set; }

        #region UI elements

        public BitmapSource RoadPopUp_acceptBtnTexture => ImageLoader.Load("Images/Nontiles/check.png");
        public BitmapSource RoadPopUp_cancelBtnTexture => ImageLoader.Load("Images/Nontiles/discard.png");

        public TextureProvider _textureProvider;

        #endregion
        public ObservableCollection<MapTile> Board { get; set; } // not used?
        public ObservableCollection<RoadTool> RoadToolbar { get; set; }
        public ObservableCollection<BridgeTool> BridgeToolbar { get; set; }

        public RoadDrawingTool RoadDrawingTool;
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


        private bool _isRoadDrawingEnded;
        public bool IsRoadDrawingEnded 
        {
            get => _isRoadDrawingEnded;
            set { _isRoadDrawingEnded = value; OnPropertyChanged(); }
        }

        private string _roadPopUp_text;

        public string RoadPopUp_text
        {
            get => _roadPopUp_text;
            set { _roadPopUp_text = value; OnPropertyChanged(); }
        }
        public DelegateCommand NewGameCommand { get; set; }
        public DelegateCommand AcceptChanges { get; set; }
        public DelegateCommand DiscardChanges { get; set; }

        public GameViewModel(GameModel model)
        {
            MapVM = new MapViewModel(model, this);
            _model = model;

            Board = new ObservableCollection<MapTile>();
            RoadToolbar = new ObservableCollection<RoadTool>();
            BridgeToolbar = new ObservableCollection<BridgeTool>();
            RoadDrawingTool = new RoadDrawingTool(_model, MapVM.TILE_SIZE);

            _textureProvider = new TextureProvider(MapVM.TILE_SIZE);

            #region Toolbar setups
            // Az ÖSSZES úttípus hozzáadása a legördülő menühöz
            // NOTE: Legördülő menü logika: Mindig az első hozzáadot kép lesz az, amit megjelenít mielőtt kinyitnánk a listát.
            Road dummy = new Road(Connection.NONE);
            dummy.Connections = Connection.LEFT | Connection.RIGHT;
            RoadToolbar.Add(new RoadTool { Image = _textureProvider.GetTexture(dummy)});
            dummy.Connections = Connection.UP | Connection.LEFT;
            RoadToolbar.Add(new RoadTool { Image = _textureProvider.GetTexture(dummy)});
            dummy.Connections = Connection.UP | Connection.LEFT | Connection.RIGHT;
            RoadToolbar.Add(new RoadTool { Image = _textureProvider.GetTexture(dummy)});
            dummy.Connections = Connection.UP | Connection.LEFT | Connection.DOWN | Connection.RIGHT;
            RoadToolbar.Add(new RoadTool { Image = _textureProvider.GetTexture(dummy)});

            //BridgeToolbar.Add(new BridgeTool { Image = _textureCache[typeof(Bridge_weak_short)] });
            //BridgeToolbar.Add(new BridgeTool { Image = _textureCache[typeof(Bridge_strong_short)] });
            //BridgeToolbar.Add(new BridgeTool { Image = _textureCache[typeof(Bridge_strong_long)] });
            //SelectedBridgeTool = BridgeToolbar[0];
            #endregion

            NewGameCommand = new DelegateCommand((_) =>
            {
                OpenNewGameMenu();
            });

            //BridgeToolbar.Add(new BridgeTool { Image = _textureCache[typeof(Bridge_weak_short)] });
            //BridgeToolbar.Add(new BridgeTool { Image = _textureCache[typeof(Bridge_strong_short)] });
            //BridgeToolbar.Add(new BridgeTool { Image = _textureCache[typeof(Bridge_strong_long)] });
            //SelectedBridgeTool = BridgeToolbar[0];

            IsRoadDrawingEnded = false;

            NewGameCommand = new DelegateCommand((_) =>
            {
                //OpenNewGameMenu();
            });
            AcceptChanges = new DelegateCommand((_) =>
            {
                //OpenNewGameMenu();
            });
            DiscardChanges = new DelegateCommand((_) =>
            {
                //OpenNewGameMenu();
            });

            //BakeTextures();
            _model.GenerateMap(100);

            NewGameCommand = new DelegateCommand((_) =>
            {
                OpenNewGameMenu();
            });
        }

        #region Map drawing no async
        //private void OnMapGenerated(object sender, EventArgs e)
        //{
        //    int pixelWidth = _model.Width * _mapVM.TILE_SIZE;
        //    int pixelHeight = _model.Height * _mapVM.TILE_SIZE;

        //    WriteableBitmap bitmap = new WriteableBitmap(pixelWidth, pixelHeight, 96, 96, PixelFormats.Bgra32, null);

        //    for (int y = 0; y < _model.Height; y++)
        //    {
        //        for (int x = 0; x < _model.Width; x++)
        //        {
        //            TileType type = _model.Map[x, y];
        //            BitmapSource texture = _textureCache.TryGetValue(type, out var img) ? img : _textureCache["Grass];
        //            DrawTileOntoBitmap(bitmap, texture, x * _mapVM.TILE_SIZE, y * _mapVM.TILE_SIZE);
        //        }
        //    }

        //    MapBitmap = bitmap;
        //}

        //private void DrawTileOntoBitmap(WriteableBitmap targetBitmap, BitmapSource tileImage, int pixelX, int pixelY)
        //{
        //    if (tileImage == null) return;

        //    //If the image is bigger than 32x32, than we down scale it.
        //    if (tileImage.PixelWidth != _mapVM.TILE_SIZE || tileImage.PixelHeight != _mapVM.TILE_SIZE)
        //    {
        //        double scaleX = (double)_mapVM.TILE_SIZE / tileImage.PixelWidth;
        //        double scaleY = (double)_mapVM.TILE_SIZE / tileImage.PixelHeight;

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
        //        DrawTileOntoBitmap(MapBitmap, SelectedRoadTool.Image, x * _mapVM.TILE_SIZE, y * _mapVM.TILE_SIZE);
        //    }
        //}
        #endregion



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
                _model.GenerateMap(setupViewModel.MapSize);
                _model.StartSimulation();
            }
            _model.UnPauseSimulation();
        }
    }
}