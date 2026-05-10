using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.ViewModel.Popups;
using Sudo_Make_Road.ViewModel.TextureHandling;
using Sudo_Make_Road.ViewModel.ToolRelated;
using Sudo_Make_Road.ViewModel.ToolRelated.Tools;
using Sudo_Make_Road.ViewModel.Tools;

namespace Sudo_Make_Road.ViewModel.ViewModels
{
    public class GameViewModel : ViewModelBase
    {
        private System.Windows.Threading.DispatcherTimer _memoryCleanupTimer;
        public GameModel _model { get; private set; }
        public MapViewModel MapVM { get; private set; }
        public TextureProvider TextureProvider { get; private set; }
        public AnimationTextureProvider AnimationTextureProvider { get; private set; }
        public ToolBar ToolBar { get; set; }
        public int CurrentBalance => _model.Economy.CurrentBalance;

        public DelegateCommand NewGameCommand { get; set; }
        public DelegateCommand DecreaseCommand { get; set; }
        public DelegateCommand IncreaseCommand { get; set; }
        public DelegateCommand PauseCommand { get; set; }
        public DelegateCommand ClosePopupCommand { get; set; }
        public DelegateCommand SaveGame { get; set; }
        public DelegateCommand LoadGame { get; set; }
        private IPopup? _selectedPopup;
        public IPopup? SelectedPopup
        {
            get => _selectedPopup;
            set
            {
                _selectedPopup = value;
                OnPropertyChanged(nameof(SelectedPopup));
                OnPropertyChanged(nameof(IsPopupVisible));
                OnPropertyChanged(nameof(IsMenuVisible));
            }
        }
        public bool IsPopupVisible => SelectedPopup != null;

        //STATION BLINKING
        // Set this to true if you want to debug the station blinking. Another part is in: InspectTool -> ExitSelectionMode
        private bool _isSelectingStation = false;
        public bool IsSelectingStation
        {
            get => _isSelectingStation;
            set
            {
                if (_isSelectingStation != value)
                {
                    _isSelectingStation = value;
                    OnPropertyChanged(); // Notifies if anything binds to IsSelectingStation directly
                    OnPropertyChanged(nameof(IsMenuVisible)); // Notifies the Menu Grid to hide/show!
                }
            }
        }
        public bool IsMenuVisible => !IsSelectingStation && !IsPopupVisible;

        private double _speed;
        public double Speed
        {
            get { return _speed; }
            set { _speed = value; OnPropertyChanged(); }
        }
        private bool _isPaused;
        public bool IsPaused
        {
            get { return _isPaused; }
            set { _isPaused = value; OnPropertyChanged(); }
        }
        private bool _isMinimapVisible = false;
        public bool IsMinimapVisible
        {
            get => _isMinimapVisible;
            set
            {
                _isMinimapVisible = value;
                OnPropertyChanged(nameof(IsMinimapVisible));
            }
        }
        public GameViewModel(GameModel model, bool isLoading = false)
        {
            Speed = model.SpeedMultiplier;
            MapVM = new MapViewModel(model, this);
            _model = model;
            TextureProvider = new TextureProvider();
            AnimationTextureProvider = new AnimationTextureProvider(TextureProvider);
            Tool defaultInspectTool = new InspectTool(this);
            ToolBar = new ToolBar
            (
                defaultInspectTool,
                new SingleTool
                (
                    new SmartPathTool(this, TextureProvider.GetTexture(typeof(SmartPathTool)))
                ),
                new ToolGroup
                (
                    TextureProvider.GetTexture(typeof(Road), 5),
                    new RoadDrawingTool(this, TextureProvider.GetTexture(typeof(RoadDrawingTool), 0)),
                    new RoadTool(this, Connection.UP | Connection.DOWN, TextureProvider.GetTexture(typeof(Road), 5)),
                    new RoadTool(this, Connection.LEFT | Connection.DOWN, TextureProvider.GetTexture(typeof(Road), 6)),
                    new RoadTool(this, Connection.UP | Connection.LEFT | Connection.DOWN, TextureProvider.GetTexture(typeof(Road), 7)),
                    new RoadTool(this, Connection.UP | Connection.LEFT | Connection.DOWN | Connection.RIGHT, TextureProvider.GetTexture(typeof(Road), 15))
                ),
                new ToolGroup
                (
                    TextureProvider.GetTexture(typeof(Bridge), 0),

                    new SmartBridgeTool(this, TextureProvider.GetTexture(typeof(SmartBridgeTool))),
                    new BridgeTool(this, new Bridge(BridgeType.WEAK_SHORT), TextureProvider.GetTexture(typeof(Bridge), 0)),
                    new BridgeTool(this, new Bridge(BridgeType.STRONG_SHORT), TextureProvider.GetTexture(typeof(Bridge), 10)),
                    new BridgeTool(this, new Bridge(BridgeType.STRONG_LONG), TextureProvider.GetTexture(typeof(Bridge), 20))
                ),
                new SingleTool
                (
                    new SimpleTool<Station>(this, new Station(), TextureProvider.GetTexture(typeof(Station), 0))
                ),
                new SingleTool
                (
                    new SimpleTool<Garage>(this, new Garage(_model), TextureProvider.GetTexture(typeof(Garage), 0))
                ),
                new SingleTool
                (
                    new RemoveTool(this, TextureProvider.GetTexture(typeof(RemoveTool)))
                ),
                new SingleTool
                (
                    new SimpleTool<TrafficLightJunction>(this, new TrafficLightJunction(), TextureProvider.GetTexture(typeof(TrafficLightJunction)))
                )
            );
            ToolBar.DefaultTool = new InspectTool(this);

            NewGameCommand = new DelegateCommand((_) =>
            {
                _model.PauseSimulation();
                App.TriggerNewGameRequest();
            });
            IncreaseCommand = new DelegateCommand((_) =>
            {
                _model.IncreaseSpeed();
            });
            DecreaseCommand = new DelegateCommand((_) =>
            {
                _model.DecreaseSpeed();
            });
            PauseCommand = new DelegateCommand((_) =>
            {
                if (IsPaused)
                {
                    _model.UnPauseSimulation();
                    IsPaused = false;
                }
                else
                {
                    _model.PauseSimulation();
                    IsPaused = true;
                }
            });
            ClosePopupCommand = new DelegateCommand(_ => ClosePopup());
            SaveGame = new DelegateCommand((_) =>
            {
                App.TriggerSaveGameRequest();
            });
            LoadGame = new DelegateCommand((_) =>
            {
                App.TriggerLoadGameRequest();
            });

            _memoryCleanupTimer = new System.Windows.Threading.DispatcherTimer();
            _memoryCleanupTimer.Interval = TimeSpan.FromSeconds(2);
            _memoryCleanupTimer.Tick += MemoryCleanupTimer_Tick;
            _memoryCleanupTimer.Start();

            _model.Economy.BalanceChanged += Economy_BalanceChanged;
            _model.SpeedMultiplierChanged += OnSpeedChanged;
            if (isLoading)
                MapVM.OnMapGenerated(null, EventArgs.Empty);
        }

        public GameViewModel(GameModel model, int mapSize, int chosenMoney) : this(model)
        {
            _model!.GenerateMap(mapSize, chosenMoney);
        }

        public void OnSpeedChanged(object? sender, double speed)
        {
            Speed = speed;
        }

        private void MemoryCleanupTimer_Tick(object? sender, EventArgs e)
        {
            // We pass the current camera position from the MapVM
            // so the ChunkManager knows what is "far away"
            var bounds = MapVM.GetVisibleChunksBounds();

            // 2. Prune based on those bounds
            MapVM.ChunkManager.PruneFarChunks(
                bounds.firstChunkRenderedX,
                bounds.firstChunkRenderedY,
                bounds.lastChunkRenderedX,
                bounds.lastChunkRenderedY
            );
        }

        private void ClosePopup()
        {
            if (SelectedPopup is IndustryPopup factoryPopup)
            {
                //IF WE IMPLEMENT VEHICLE ROUTES CORRECTLY, IT WILL NEED A CLEANUP
                //Cleaning the Event
                factoryPopup.Cleanup();
            }
            else if (SelectedPopup is VehiclePopup vehiclePopup)
            {
                IsSelectingStation = false;
                // This is not nessesary, just for safety
                MapVM.InvalidStationsForSelection = null;
                vehiclePopup.Cleanup();
            }
            else if ( SelectedPopup is CityPopup cityPopup)
            {
                cityPopup.Cleanup();
            }
            if (ToolBar.SelectedTool is InspectTool)
            {
                ToolBar.SelectedTool = new InspectTool(this);
            }
            SelectedPopup = null;
        }

        private void Economy_BalanceChanged(object? sender, int e)
        {
            OnPropertyChanged(nameof(CurrentBalance));
        }
        public void Cleanup()
        {
            _model.Economy.BalanceChanged -= Economy_BalanceChanged;
            _model.SpeedMultiplierChanged -= OnSpeedChanged;
            _model.MapGenerated -= MapVM.OnMapGenerated;
            _memoryCleanupTimer.Stop();
            _memoryCleanupTimer.Tick -= MemoryCleanupTimer_Tick;
            _model.Dispose();
        }
    }
}
