using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.Model.Types.Interfaces;


namespace Sudo_Make_Road.Model.GameObjects.Vehicles
{
    public abstract class Vehicle : IInteractive
    {
        // -- Pathfinding related --
        public VehicleMotor Motor { get; }
        public VehicleNavigator Navigator { get; }

        // Cargo container
        //
        // Simple container: type + count + capacity.
        protected GoodsType _cargoType;
        protected int _cargoCount;
        protected int _cargoCapacity;
        protected bool _hasCargoType;
        protected Station _cargoOrigin;

        // Waiting at station
        private int _waitUntilTick = -1;

        // -- Stats --
        public double Condition { get; protected set; } = 100;
        protected int _initialCost;
        public int ActualPrice() => _initialCost;
        public VehicleType Type { get; protected set; }
        public event Action ConditionChanged;

        // Prototype design pattern. This is needed when we place a truck
        public Vehicle()
        {
            Motor = new VehicleMotor(speed: 2.0);
            Navigator = new VehicleNavigator();
            Condition = 100;
            _cargoCapacity = 0;
            _cargoCount = 0;
            _hasCargoType = false;
        }

        public void Update(double deltaTime, Map map, int currentTick)
        {
            // If we're waiting at a station, re-check readiness every tick.
            if (_waitUntilTick >= 0)
            {
                Navigator.UpdateArrivedStationFromPosition(Motor.GridPosition);
                Station current = Navigator.GetLastArrivedStation();
                Station next = Navigator.GetNextStation();

                if (current != null && next != null)
                {
                    IsReadyToDepartFromStation(current, next);
                }

                if (IsWaiting(currentTick))
                {
                    return;
                }
            }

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
                    Navigator.PopTile();

                    if (!Navigator.HasPath)
                    {
                        Navigator.UpdateArrivedStationFromPosition(Motor.GridPosition);

                        Station current = Navigator.GetLastArrivedStation();
                        Station next = Navigator.GetNextStation();
                        if (current != null && next != null)
                        {
                            StartWaitTicks(currentTick, 250);
                        }
                    }
                }
            }
        }

        // --- CARGO HELPERS ---
        public int GetCargoCount()
        {
            return _cargoCount;
        }

        public int GetCargoCapacity()
        {
            return _cargoCapacity;
        }

        public bool HasCargoType()
        {
            return _hasCargoType;
        }

        public GoodsType GetCargoType()
        {
            return _cargoType;
        }

        public int GetFreeCargoSpace()
        {
            return Math.Max(0, _cargoCapacity - _cargoCount);
        }

        // --- WAITING HELPERS ---
        public void StartWaitTicks(int currentTick, int ticksToWait)
        {
            if (ticksToWait <= 0) return;
            if (currentTick < 0) currentTick = 0;
            _waitUntilTick = currentTick + ticksToWait;
        }

        public bool IsWaiting(int currentTick)
        {
            if (_waitUntilTick < 0) return false;
            if (currentTick >= _waitUntilTick)
            {
                _waitUntilTick = -1;
                return false;
            }
            return currentTick >= 0;
        }

        protected virtual bool IsReadyToDepartFromStation(Station currentStation, Station nextStation)
        {
            return true;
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
