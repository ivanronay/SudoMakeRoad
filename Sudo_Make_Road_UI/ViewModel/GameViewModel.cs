using ELTE.ImageDownloader.ViewModel;
using Sudo_Make_Road_UI.Model;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road_UI.ViewModel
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
        private readonly GameModel _model;
        public int StartingMoney { get; private set; }
        //Textures
        private Dictionary<TileType, BitmapImage> _tileTextureCache;
        private Dictionary<OtherType, BitmapImage> _otherTextureCache;
        public BitmapImage CarTexture => _otherTextureCache[OtherType.Car];
        public BitmapImage NewGameTexture => _otherTextureCache[OtherType.Newgame];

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
            BoardSize = mapSize;
            this.StartingMoney = startingMoney;

            _model = new GameModel();
            _model.MapGenerated += OnMapGenerated;

            Board = new ObservableCollection<MapTile>();
            RoadToolbar = new ObservableCollection<RoadTool>();
            BridgeToolbar = new ObservableCollection<BridgeTool>();

            #region Image caching
            // Képek betöltése memóriába (gyorsítás nélkül)
            _tileTextureCache = new Dictionary<TileType, BitmapImage>
            {
                { TileType.Grass,   ImageLoader.Load("Images/grass.png") },
                { TileType.City,    ImageLoader.Load("Images/city.png") },


                { TileType.Road_H,  ImageLoader.Load("Images/road_h.png") },
                { TileType.Road_V,  ImageLoader.Load("Images/road_v.png") },
                { TileType.Road_TL, ImageLoader.Load("Images/road_tl.png") },
                { TileType.Road_TR, ImageLoader.Load("Images/road_tr.png") },
                { TileType.Road_BR, ImageLoader.Load("Images/road_br.png") },
                { TileType.Road_BL, ImageLoader.Load("Images/road_bl.png") },


                { TileType.Bridge_weak_short,   ImageLoader.Load("Images/bridge_weak_short.png") },
                { TileType.Bridge_strong_short, ImageLoader.Load("Images/bridge_strong_short.png") },
                { TileType.Bridge_strong_long,  ImageLoader.Load("Images/bridge_strong_long.png") },
            };

            _otherTextureCache = new Dictionary<OtherType, BitmapImage>
            {
                { OtherType.Car,            ImageLoader.Load("Images/car.png") },
                { OtherType.Newgame,   ImageLoader.Load("Images/NewGame_button.png") }
            };
            #endregion
            #region Toolbar setups
            // Az ÖSSZES úttípus hozzáadása a legördülő menühöz
            // NOTE: Legördülő menü logika: Mindig az első hozzáadot kép lesz az, amit megjelenít mielőtt kinyitnánk a listát.
            RoadToolbar.Add(new RoadTool { Image = _tileTextureCache[TileType.Road_H] });
            RoadToolbar.Add(new RoadTool { Image = _tileTextureCache[TileType.Road_V] });
            RoadToolbar.Add(new RoadTool { Image = _tileTextureCache[TileType.Road_TL] });
            RoadToolbar.Add(new RoadTool { Image = _tileTextureCache[TileType.Road_TR] });
            RoadToolbar.Add(new RoadTool { Image = _tileTextureCache[TileType.Road_BL] });
            RoadToolbar.Add(new RoadTool { Image = _tileTextureCache[TileType.Road_BR] });
            SelectedRoadTool = RoadToolbar[0];

            BridgeToolbar.Add(new BridgeTool { Image = _tileTextureCache[TileType.Bridge_weak_short] });
            BridgeToolbar.Add(new BridgeTool { Image = _tileTextureCache[TileType.Bridge_strong_short] });
            BridgeToolbar.Add(new BridgeTool { Image = _tileTextureCache[TileType.Bridge_strong_long] });
            SelectedBridgeTool = BridgeToolbar[0];
            #endregion

            _model.GenerateMap(BoardSize, startingMoney);
            NewGameCommand = new DelegateCommand((_) =>
            {
                OpenNewGameMenu();
            });
            //NewGameCommand = new DelegateCommand<string>(sizeStr => _model.GenerateMap(MapSize, StartingMoney));
        }

        private void OnMapGenerated(object sender, EventArgs e)
        {
            Board.Clear();
            BoardSize = _model.Width;

            for (int y = 0; y < _model.Height; y++)
            {
                for (int x = 0; x < _model.Width; x++)
                {
                    TileType type = _model.Map[x, y];
                    BitmapImage texture = _tileTextureCache.TryGetValue(type, out var img) ? img : _tileTextureCache[TileType.Grass];

                    Board.Add(new MapTile { Texture = texture });
                }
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