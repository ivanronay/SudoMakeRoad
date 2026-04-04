using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.GameObjects.Vehicles;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model
{
    public class GameModel
    {
        private System.Timers.Timer _gameTimer;
        private int elapsedTime = 0;
        private int startingMoney = 300;
        public bool IsPaused { get; private set; }
        public Map? Map { get; private set; }
        public Economy Economy { get; private set; } = new Economy();
        public List<Vehicle> Vehicles { get; private set; } = new List<Vehicle>();

        public event EventHandler? MapGenerated;
        public event EventHandler? GameOver;

        private int _ticksInDebt = 0;
        public int MaxTickInDebts { get; private set; } = 10; // 10 sec
        public void GenerateMap(int size, bool isSandbox = false)
        {
            Economy.Init(startingMoney, isSandbox);
            Map = new Map(size, size);
            _gameTimer = new System.Timers.Timer(500);
            _gameTimer.Elapsed += new System.Timers.ElapsedEventHandler(tmr_Elapsed);
            StartSimulation();
            MapGenerated?.Invoke(this, EventArgs.Empty);
        }
        void tmr_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (Economy.CurrentBalance < 0)
            {
                _ticksInDebt++;
                if (_ticksInDebt >= MaxTickInDebts)
                {
                    PauseSimulation();
                    GameOver?.Invoke(this, EventArgs.Empty);
                }
            }

            elapsedTime++;

            if (Map != null)
            {
                foreach (var structure in Map.Structures.OfType<IndustrialBuilding>())
                {
                    structure.TryProduce(elapsedTime);
                }
            }
        }
        public void RemoveObject(IRemovable obj, Vector<int> position)
        {
            if (IsPaused) return;
            Map?.SetTile(position, new Grass());
        }
        public bool PlaceObject<T>(T obj, Vector<int> position)
        where T : IPlaceable
        {
            if (IsPaused || Map == null || obj == null) return false; // Invalid state

            if (obj.CanPlaceOn(position, Map))
            {
                Economy.Spend(obj.CostOfPlacement(position, Map));
                obj.PlaceOn(position, Map);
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
            Vehicles.Add(vehicle);       // Add to Layer 2
            return true;
        }
    }
}