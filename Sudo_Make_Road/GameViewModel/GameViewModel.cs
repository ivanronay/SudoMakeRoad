using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.Types;
using ELTE.ImageDownloader.ViewModel;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows.Media.Imaging;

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

    public class MapTile { public BitmapImage Texture { get; set; } }//Tile image load (egyenlőre statikus lesz, de használható majd a dinamikushoz is)

    public class GameViewModel : ViewModelBase
    {
        private readonly GameModel _model;
        private Dictionary<TileType, BitmapImage> _textureCache;

        public ObservableCollection<MapTile> Board { get; set; }
        public ObservableCollection<RoadTool> RoadToolbar { get; set; }

        private int _boardSize;
        public int BoardSize { get => _boardSize; set { _boardSize = value; OnPropertyChanged(); } }

        public BitmapImage CarIcon { get; }

        private RoadTool _selectedRoadTool;
        public RoadTool SelectedRoadTool
        {
            get => _selectedRoadTool;
            set { _selectedRoadTool = value; OnPropertyChanged(); }
        }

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
                { TileType.Water,   LoadImage("Images/Fog.png") },
                { TileType.City,    LoadImage("Images/city.png") },
                { TileType.Road_H,  LoadImage("Images/road_h.png") },
                { TileType.Road_V,  LoadImage("Images/road_v.png") },
                { TileType.Road_TL, LoadImage("Images/road_tl.png") },
                { TileType.Road_TR, LoadImage("Images/road_tr.png") },
                { TileType.Road_BR, LoadImage("Images/road_br.png") },
                { TileType.Road_BL, LoadImage("Images/road_bl.png") },
                { TileType.Forest, LoadImage("Images/tree_with_bgr.png") }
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
                    TileType type = _model.Map[x, y];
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
        }
    }
}