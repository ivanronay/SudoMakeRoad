using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.GameObjects.Vehicles;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Pathfinding;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model
{
    public class GameModel
    {
        private int _seed = 105;
        private Random _rng;
        private System.Timers.Timer _gameTimer;
        private int elapsedTime = 0;
        private int _ticksInDebt = 0;
        private bool _roadNetworkChangedThisTick = false;
        public bool IsPaused { get; private set; }
        public int MaxTickInDebts { get; private set; } = 10; // 10 sec
        public Map? Map { get; private set; }
        public Economy Economy { get; private set; } = new Economy();
        public IPathfinder Pathfinder { get; } = new Pathfinder();
        public List<Vehicle> Vehicles { get; private set; } = new List<Vehicle>();
        public List<Station> Stations { get; private set; } = new List<Station>();
        public List<Garage> Garages { get; private set; } = new();

        public System.Timers.Timer Timer => _gameTimer;
        public event EventHandler? MapGenerated;
        public event EventHandler? GameOver;

        public GameModel()
        {
            _rng = new Random(_seed);
            _gameTimer = new System.Timers.Timer(16);
            _gameTimer.Elapsed += new System.Timers.ElapsedEventHandler(tmr_Elapsed);
        }
        public void GenerateMap(int size, int chosenMoney)
        {
            Forest.Initialize(this, _rng, 60 * 30, 20d);
            Economy.Init(chosenMoney);
            Map = new Map(size, size, _rng);
            Map.TileChanged += OnTileChanged;
            StartSimulation();
            MapGenerated?.Invoke(this, EventArgs.Empty);
        }
        void tmr_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            elapsedTime++;
            double deltaTimeForCars = 0.016;
            foreach (Vehicle vehicle in Vehicles)
            {
                vehicle.DegradateCondition(0.01);
                vehicle.Update(deltaTimeForCars, Map, elapsedTime);
            }
            if (Economy.CurrentBalance < 0)
            {
                _ticksInDebt++;
                if (_ticksInDebt >= MaxTickInDebts)
                {
                    PauseSimulation();
                    GameOver?.Invoke(this, EventArgs.Empty);
                }
            }
            Forest.Update();
            if (Map != null)
            {
                foreach (var structure in Map.Structures.OfType<IndustrialBuilding>().ToList())
                {
                    structure.TryProduce(elapsedTime);
                }
                foreach (var city in Map.Structures.OfType<City>().ToList())
                {
                    city.GeneratePassengers(elapsedTime);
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
        }
        public async Task<bool> TrySendVehicleToRepairAsync(Vehicle vehicle)
        {
            if (vehicle.Navigator.IsHeadingToRepair || vehicle.Condition == 100) return false;

            int cost = (int)(100 - vehicle.Condition) * 5;
            if (Economy.CurrentBalance < cost) return false;

            Garage? bestGarage = null;
            Queue<Vector<int>> bestPath = new();
            int shortestDistance = int.MaxValue;

            foreach (Garage garage in Garages)
            {
                var path = await Pathfinder.FindPathAsync(Map, vehicle.Motor.GridPosition, garage.Position);
                if(path.Count > 0 && path.Count < shortestDistance)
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
                Economy.Spend((int)cost);
                vehicle.ApplyRepair();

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
                if (obj is Station station)
                {
                    station.Initialize(station.BoundStructure, Economy);
                    Stations.Add(station);
                }
                if (obj is Garage newGarage)
                {
                    Garages.Add(newGarage);
                }
                return true;

            }
            if (obj is Station newStation)
            {
                Stations.Add(newStation);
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
        }
        public void UnPauseSimulation()
        {
            _gameTimer?.Start();
            IsPaused = false;
        }

        public bool SpawnVehicle(Vehicle vehicle)
        {
            if (IsPaused) return false;
            Economy.Spend(vehicle.ActualPrice());
            Vehicles.Add(vehicle);
            return true;
        }
        public Garage FindClosestGarage(Vector<int> position)
        {
            Garage closest = null;
            double minDistance =double.MaxValue;
            foreach(Garage garage in Garages)
            {
                double dist = Vector.
            }
        }
        private void OnTileChanged(Vector<int> pos, IStaticObject oldObj, IStaticObject newObj)
        {
            if(newObj is Road || newObj is Bridge  || oldObj is Road || oldObj is Bridge)
            {
                _roadNetworkChangedThisTick = true;
            }
        }
    }
}