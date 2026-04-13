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
        public Map Map { get; private set; }
        public Economy Economy { get; private set; } = new Economy();
        public List<Vehicle> Vehicles { get; private set; } = new List<Vehicle>();
        public List<Station> Stations { get; private set; } = new List<Station>();

        public event EventHandler? MapGenerated;
        public event EventHandler? GameOver;

        private int _ticksInDebt = 0;
        public int MaxTickInDebts { get; private set; } = 10; // 10 sec
        public void GenerateMap(int size, int chosenMoney)
        {
            Economy.Init(chosenMoney);
            Map = new Map(size, size);
            _gameTimer = new System.Timers.Timer(500);
            _gameTimer.Elapsed += new System.Timers.ElapsedEventHandler(tmr_Elapsed);
            StartSimulation();
            MapGenerated?.Invoke(this, EventArgs.Empty);
        }
        void tmr_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            foreach (Vehicle vehicle in Vehicles)
            {
                vehicle.DegradateCondition(0.5);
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
            elapsedTime++;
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

        //public bool BuyAndPlaceStation(Vector<int> position)
        //{
        //    if (IsPaused) return false;
        //    if (Map == null) return false;
        //    if (!Station.CanPlaceOn(position, Map)) return false;
        //    var station = new Station(position);

        //    var borders = Station.GetBorderPositions(position);
        //    IStoreable boundStructure = null;

        //    foreach (var pos in borders)
        //    {
        //        if (!Map.OutOfBounds(pos))
        //        {
        //            var tile = Map.GetTile(pos);
        //            if (tile.StaticObject is IStoreable storeable)
        //            {
        //                boundStructure = storeable; // Egyelőre csak az első ilyet engedjuk meg
        //                break;
        //            }
        //        }
        //    }
        //    station.Initialize(boundStructure, Economy);
        //    Economy.Spend(Station.CostOfPlacement);

        //    for (int dx = 0; dx < 2; dx++)
        //    {
        //        for (int dy = 0; dy < 2; dy++)
        //        {
        //            Map.SetTile(new Vector<int>(position.x + dx, position.y + dy), station);
        //        }
        //    }
        //    Stations.Add(station);
        //    return true;

        //}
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