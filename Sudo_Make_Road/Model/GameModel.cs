using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;
using Sudo_Make_Road.Model.Vehicles;

namespace Sudo_Make_Road.Model
{
    public class GameModel
    {
        private System.Timers.Timer _gameTimer;
        private int elapsedTime = 0;
        public bool IsPaused { get; private set; }
        public Map Map { get; private set; }
        public Economy Economy { get; private set; } = new Economy();
        public List<Vehicle> Vehicles { get; private set; } = new List<Vehicle>();

        public event EventHandler? MapGenerated;

        public GameModel()
        {

        }
        public void GenerateMap(int size)
        {
            Map = new Map(size, size);
            _gameTimer = new System.Timers.Timer(500);
            _gameTimer.Elapsed += new System.Timers.ElapsedEventHandler(tmr_Elapsed);
            MapGenerated?.Invoke(this, EventArgs.Empty);
        }
        void tmr_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            Console.WriteLine(_gameTimer);
            elapsedTime++;
        }
        public void RemoveObject(IRemovable obj, Vector<int> position)
        {
            Map?.SetTile(position, new Grass());
        }
        public bool PlaceObject<T>(T obj, Vector<int> position)
        where T : IPlaceable
        {
            if(Map == null) return false; // Map not generated yet
            if (Economy.Affords(T.CostOfPlacement) && T.CanPlaceOn(position, Map))
            {
                Economy.Pay(T.CostOfPlacement);
                // need: IPlacable place()
                Map.SetTile(position, obj);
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
            // Optional: Check if the user has enough money, or if a car is already on this exact tile
            if (Economy.Affords(vehicle.ActualPrice()))
            {
                Economy.Pay(vehicle.ActualPrice());

                Vehicles.Add(vehicle);       // Add to Layer 2
                return true;
            }
            return false;
        }
    }
}