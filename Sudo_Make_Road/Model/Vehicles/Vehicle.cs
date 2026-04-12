using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Pathfinding;
using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;
using System.Windows.Media.Converters;


namespace Sudo_Make_Road.Model.Vehicles
{
    public abstract class Vehicle : IInteractive
    {
        // -- Pathfinding related --
        public VehicleMotor Motor { get; }
        public VehicleNavigator Navigator { get; }

        // -- Stats --
        protected Vector<double> _velocity; // should be a vector type
        public double Condition { get; protected set; } = 100;
        protected int _creationTime;
        protected int _initialCost;
        public int ActualPrice() => _initialCost;
        public VehicleType Type { get; protected set; }
        public event Action ConditionChanged;
        Random rand = new Random();
        // Prototype design pattern. This is needed when we place a truck
        public Vehicle()
        {
            Motor = new VehicleMotor(speed: 2.0);
            Navigator = new VehicleNavigator();
            //Condition = rand.Next(40, 100);
            Condition = 100;
        }

        public void Update(double deltaTime, Map map)
        {
            // If we dont created pathfinder yet, we make one
            if (Navigator.NeedsPath)
            {
                _ = Navigator.CalculateNextRouteSegmentAsync(map, Motor.GridPosition);
                return;
            }

            if (Navigator.HasPath)
            {
                Vector<int> nextTile = Navigator.PeekNextTile();

                // Motor handles the float math and returns true when we hit the center of the tile
                bool arrivedAtTile = Motor.DriveTowards(nextTile, deltaTime);

                if (arrivedAtTile)
                {
                    Navigator.PopTile(); // Tell the brain to target the next tile in the queue
                }
            }
        }

        // --- HELPER METHODS FOR MODEL ---
        public void DegradateCondition(double amount)
        {
            Condition -= amount;
            if (Condition <= 0) Condition = 0;
            ConditionChanged?.Invoke();
        }
        public void ApplyRepair()
        {
            Condition = 100;
            ConditionChanged?.Invoke();
        }
        public double GetRepairCost()
        {
            double damage = 100 - Condition;
            return damage * 5;
        }

        // --- HELPER METHODS FOR UI ---
        public IReadOnlyList<Station> Route => Navigator.Route;
        public Vector<int> GridPosition
        {
            get => Motor.GridPosition;
            set
            {
                Motor.GridPosition = value;
                Motor.WorldPosition = Vector.IntToDouble(value);
            }
        }
        public bool AddStop(Station station) => Navigator.AddStop(station);
        public bool RemoveStop(Station station) => Navigator.RemoveStop(station);
        public abstract bool IsStationCompatible(Station station);
        public abstract Vehicle Clone();
    }

}
