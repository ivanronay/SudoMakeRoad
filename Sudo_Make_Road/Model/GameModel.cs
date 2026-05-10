using MessagePack;
using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.GameObjects.Vehicles;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.NaturalEffects;
using Sudo_Make_Road.Model.Pathfinding;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model
{
    [MessagePackObject(AllowPrivate = true)]
    public partial class GameModel : IMessagePackSerializationCallbackReceiver, IDisposable
    {
        [Key(0)]
        private int _seed = 104;
        [IgnoreMember]
        private Random _rng;
        [IgnoreMember]
        private System.Timers.Timer _gameTimer;
        [Key(1)]
        private int elapsedTime = 0;
        [Key(2)]
        private int _ticksInDebt = 0;
        [Key(3)]
        private bool _roadNetworkChangedThisTick = false;
        [Key(4)]
        public bool IsPaused { get; private set; }
        [Key(5)]
        public double SpeedMultiplier { get; private set; } = 1.0;
        [Key(6)]
        private double _lastActiveSpeed = 1.0;
        [Key(7)]
        public int MaxTickInDebts { get; private set; } = 10; // 10 sec

        [Key(8)]
        public Map? Map { get; private set; }
        [Key(9)]
        public Economy Economy { get; private set; } = new Economy();
        [IgnoreMember]
        public IPathfinder Pathfinder { get; } = new Pathfinder();
        [Key(10)]
        public List<Vehicle> Vehicles { get; private set; } = new List<Vehicle>();
        [IgnoreMember]
        public List<Station> Stations { get; private set; } = new List<Station>();
        [IgnoreMember]
        public List<Garage> Garages { get; private set; } = new();
        [IgnoreMember]
        public WeatherSystem Weather { get; } = new WeatherSystem();
        [IgnoreMember]
        public TrafficRegistry Traffic { get; } = new TrafficRegistry();

        [IgnoreMember]
        public System.Timers.Timer Timer => _gameTimer;
        public event EventHandler? MapGenerated;
        public event EventHandler? GameOver;
        public event EventHandler<double>? SpeedMultiplierChanged;

        public GameModel()
        {
            _rng = new Random(_seed);
            _gameTimer = new System.Timers.Timer(16);
            _gameTimer.Elapsed += new System.Timers.ElapsedEventHandler(tmr_Elapsed);
        }
        public void GenerateMap(int size, int chosenMoney)
        {
            Economy.Init(chosenMoney);
            Map = new Map(size, size, _rng);
            Map.TileChanged += OnTileChanged;
            StartSimulation();
            MapGenerated?.Invoke(this, EventArgs.Empty);
        }
        public void OnBeforeSerialize()
        {
            foreach (var vehicle in Vehicles)
            {
                vehicle.Navigator.OnBeforeSerialize();
                vehicle.Cargo.OnBeforeSerialize();
            }
            foreach (var structure in Map.Structures)
            {
                if (structure is Station station)
                {
                    station.OnBeforeSerialize();
                }
            }
        }
        public void OnAfterDeserialize()
        {
            Stations = new List<Station>();
            Garages = new List<Garage>();

            Map.TileChanged += OnTileChanged;
            foreach (var structure in Map.Structures)
            {
                if (structure is Station station)
                {
                    station.PlaceOn(station.Position, Map);
                    station.Initialize(station.BoundStructure, Economy);
                    station.OnAfterDeserialize(Vehicles);
                    Stations.Add(station);
                }
                else if (structure is Garage garage)
                {
                    garage.OnAfterSerialize(Economy);
                    garage.PlaceOn(garage.Position, Map);
                    Garages.Add(garage);
                }
                else if (structure is TrafficLightJunction trafficLightJunction)
                {
                    Timer.Elapsed += trafficLightJunction.Update;
                }
            }
            foreach (var vehicle in Vehicles)
            {
                vehicle.Navigator.OnAfterDeserialize(Map);
                vehicle.Cargo.OnAfterDeserialize(Map);
                if (vehicle.IsCurrentlyRepairing && Map.GetTile(vehicle.GridPosition).StaticObject is Garage garage)
                {
                    garage.EnterForRepair(vehicle);
                }
            }
            Traffic.Rebuild(Vehicles);
            if (IsPaused)
            {
                PauseSimulation();
            }
            else
            {
                UnPauseSimulation();
            }
        }
        async void tmr_Elapsed(object? sender, System.Timers.ElapsedEventArgs e)
        {
            if (SpeedMultiplier == 1)
            {
            }
            if (Map == null) return;
            elapsedTime++;
            double currentDeltaTime = 0.016 * SpeedMultiplier;
            // Update Weather
            Weather.Update(currentDeltaTime);
            // Update Cars
            Traffic.Rebuild(Vehicles);
            foreach (Vehicle vehicle in Vehicles)
            {
                if (!vehicle.Navigator.IsHeadingToRepair && vehicle.Condition == 0.0)
                {
                    await TrySendVehicleToRepairAsync(vehicle);
                }
                vehicle.DegradateCondition(0.01);
                vehicle.Update(currentDeltaTime, Map, elapsedTime, Traffic);
            }
            if (Map != null)
            {
                Map.Forests?.Update(Map, _rng);
                // Update Factories
                foreach (var structure in Map.GetStructuresSnapshot().OfType<IndustrialBuilding>())
                {
                    structure.TryProduce(elapsedTime);
                }
                // Update Cities
                foreach (var city in Map.GetStructuresSnapshot().OfType<City>())
                {
                    city.GeneratePassengers(elapsedTime);
                }
                // Update Garages
                foreach (var garage in Map.GetStructuresSnapshot().OfType<Garage>())
                {
                    garage.Update(currentDeltaTime);
                }
            }
            if (_roadNetworkChangedThisTick)
            {
                foreach (Vehicle vehicle in Vehicles)
                {
                    // Recalculate path
                    vehicle.Navigator.InvalidatePath();
                }
                _roadNetworkChangedThisTick = false;
            }
            // Forest animation refresh

            GlobalForestAnimator.UpdateForest(elapsedTime / 10);
            // Is it over?
            if (Economy.CurrentBalance < 0)
            {
                _ticksInDebt++;
                if (_ticksInDebt >= MaxTickInDebts)
                {
                    PauseSimulation();
                    GameOver?.Invoke(this, EventArgs.Empty);
                }
            }
            GlobalWaterAnimator.UpdateWater(currentDeltaTime);
        }
        public async Task<bool> TrySendVehicleToRepairAsync(Vehicle vehicle)
        {
            if (Map == null) throw new NullReferenceException("Map was null");
            if (vehicle.Navigator.IsHeadingToRepair || vehicle.Condition == 100) return false;

            int cost = (int)(100 - vehicle.Condition) * 5;
            if (Economy.CurrentBalance < cost) return false;

            Garage? bestGarage = null;
            Queue<Vector<int>> bestPath = new();
            int shortestDistance = int.MaxValue;

            foreach (Garage garage in Garages)
            {
                var path = await Pathfinder.FindPathAsync(Map, vehicle.Motor.GridPosition, garage.Position);
                if (path.Count > 0 && path.Count < shortestDistance)
                {
                    shortestDistance = path.Count;
                    bestGarage = garage;
                    bestPath = path;
                }
            }

            if (bestGarage == null) return false;
            if (Economy.CurrentBalance < cost || vehicle.Condition == 100) return false;

            TryRepairVehicle(vehicle);
            Economy.Spend(cost);

            vehicle.SendToRepair(bestGarage, bestPath);

            return true;
        }
        public bool TryRepairVehicle(Vehicle vehicle)
        {
            double cost = vehicle.GetRepairCost();
            //Check if we afford the repair
            if (vehicle.Condition < 100 && Economy.CurrentBalance >= cost)
            {
                return true; // Repair successful
            }

            return false; // Not enough money, or already at 100% condition.

        }
        public void RemoveObject(IRemovable obj, Vector<int> position)
        {
            if (IsPaused || Map == null) return;
            if (!obj.IsLocked)
            {
                Economy.Spend(obj.CostOfRemoval(position, Map));
                obj.RemoveFrom(position, Map);
                if (obj is TrafficLightJunction trafficLightJunction)
                {
                    Timer.Elapsed -= trafficLightJunction.Update;
                }
            }
        }
        public bool PlaceObject<T>(T obj, Vector<int> position)
        where T : IPlaceable
        {
            if (IsPaused || Map == null || obj == null) return false; // Invalid state

            if (obj.CanPlaceOn(position, Map))
            {
                Economy.Spend(obj.CostOfPlacement(position, Map));
                obj.PlaceOn(position, Map);
                // Ensure Station always has an Economy reference, regardless of how it was constructed.
                if (obj is Station newStation)
                {
                    newStation.Initialize(newStation.BoundStructure, Economy);
                    Stations.Add(newStation);
                }
                if (obj is Garage newGarage)
                {
                    Garages.Add(newGarage);
                }
                if (obj is TrafficLightJunction trafficLightJunction)
                {
                    Timer.Elapsed += trafficLightJunction.Update;
                }
                return true;
            }

            return false;
        }

        public void StartSimulation()
        {
            _gameTimer.Start();
            elapsedTime = 0;
            IsPaused = false;
        }
        public void PauseSimulation()
        {
            _gameTimer?.Stop();
            IsPaused = true;
            SpeedMultiplier = 0.0;
            SpeedMultiplierChanged?.Invoke(this, SpeedMultiplier);
        }
        public void UnPauseSimulation()
        {
            // restore last active speed
            SetSpeed(_lastActiveSpeed);
        }

        // 0 = pause, 1 = normal, 2 = fast, 4 = very fast
        // Optimized for a WPF slider of 0-3, because the actual speed at 3 will be 4x
        // The slider knows inbetween values too
        public void SetSpeed(double sliderValue)
        {
            if (sliderValue <= 0)
            {
                PauseSimulation();
                return;
            }

            // Map slider value [0..3] to multiplier [0..4]
            // sliderValue <= 2 maps 1:1. For > 2, it scales up to 4.
            double multiplier = sliderValue <= 2.0 ? sliderValue : (sliderValue * 2.0) - 2.0;

            _lastActiveSpeed = sliderValue;
            SpeedMultiplier = multiplier;
            IsPaused = false;

            _gameTimer.Interval = 16.0 / multiplier;
            if (!_gameTimer.Enabled)
                _gameTimer.Start();

            SpeedMultiplierChanged?.Invoke(this, SpeedMultiplier);
        }
        public void IncreaseSpeed()
        {
            if (SpeedMultiplier >= 3.0) return;
            SetSpeed(SpeedMultiplier + 1);
        }
        public void DecreaseSpeed()
        {
            if (SpeedMultiplier <= 1) return;
            SetSpeed(SpeedMultiplier / 2.0);
        }

        public bool SpawnVehicle(Vehicle vehicle)
        {
            if (IsPaused) return false;
            //Economy.Spend(vehicle.ActualPrice());
            Vehicles.Add(vehicle);
            return true;
        }
        private void OnTileChanged(Vector<int> pos, IStaticObject oldObj, IStaticObject newObj)
        {
            if (newObj is Road || newObj is Bridge || oldObj is Road || oldObj is Bridge)
            {
                _roadNetworkChangedThisTick = true;
            }
        }

        public void Dispose()
        {
            _gameTimer.Stop();
            _gameTimer.Elapsed -= tmr_Elapsed;
            Map.TileChanged -= OnTileChanged;
            foreach (var structure in Map.Structures)
            {
                if (structure is TrafficLightJunction trafficLightJunction)
                {
                    Timer.Elapsed -= trafficLightJunction.Update;
                }
            }
            _gameTimer.Dispose();
        }

    }
}