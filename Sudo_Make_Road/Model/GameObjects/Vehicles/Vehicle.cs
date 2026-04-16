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

        // Station-arrival tracking
        //
        // Miért kell?
        // - A jármű mozgása tile-ok között történik, de a későbbi pickup/unload logika "Station megérkezésre" épül.
        // - Az állapotot a Vehicleben tartjuk (Akár lehetne a navigátorban is)
        private int _lastArrivedStationIndex = -1;

        // Cargo container
        //
        // Simple container: type + count + capacity.
        protected GoodsType _cargoType;
        protected int _cargoCount;
        protected int _cargoCapacity;
        protected bool _hasCargoType;
        protected Station _cargoOrigin;

        // Waiting at station
        //
        // 
        // We are getting the current tick from the GameModel.
        private int _waitUntilTick = -1;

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
        public Vehicle(double speed = 5.0)
        {
            Motor = new VehicleMotor(speed);
            Navigator = new VehicleNavigator();
            //Condition = rand.Next(40, 100);
            Condition = 100;
            _cargoCapacity = 0;
            _cargoCount = 0;
            _hasCargoType = false;
        }

        public void Update(double deltaTime, Map map, int currentTick)
        {
            // If we're waiting at a station, re-check readiness every tick.
            // - If the station becomes ready before the timeout, depart immediately.
            // - Otherwise keep waiting until the timeout expires, then depart anyway.
            if (_waitUntilTick >= 0)
            {
                UpdateArrivedStationFromPosition();

                Station current = GetLastArrivedStation();
                Station next = GetNextStation();

                if (current != null && next != null && IsReadyToDepartFromStation(current, next))
                {
                    _waitUntilTick = -1;
                }
                else
                {
                    if (currentTick >= 0 && currentTick < _waitUntilTick)
                    {
                        return;
                    }

                    _waitUntilTick = -1;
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
                    Navigator.PopTile(); // Tell the brain to target the next tile in the queue

                    if (!Navigator.HasPath)
                    {
                        // A* finished
                        // Check for station position
                        UpdateArrivedStationFromPosition();

                        // Default behavior: if a derived vehicle decides it's not ready, it can start waiting.
                        Station current = GetLastArrivedStation();
                        Station next = GetNextStation();
                        if (current != null && next != null && !IsReadyToDepartFromStation(current, next))
                        {
                            StartWaitTicks(currentTick, 10); // 5s @ 500ms/tick => 10 tick
                        }
                    }
                }
            }
        }

        private void UpdateArrivedStationFromPosition()
        {
            IReadOnlyList<Station> route = Navigator.Route;
            if (route == null) return;
            if (route.Count == 0) return;

            Vector<int> pos = Motor.GridPosition;
            for (int i = 0; i < route.Count; i++)
            {
                Vector<int> stationPos = route[i].Position;
                if (stationPos.x == pos.x && stationPos.y == pos.y)
                {
                    _lastArrivedStationIndex = i;
                    return;
                }
            }
        }

        public int GetLastArrivedStationIndex()
        {
            return _lastArrivedStationIndex;
        }

        public Station GetLastArrivedStation()
        {
            IReadOnlyList<Station> route = Navigator.Route;
            if (route == null) return null;
            if (_lastArrivedStationIndex < 0) return null;
            if (_lastArrivedStationIndex >= route.Count) return null;
            return route[_lastArrivedStationIndex];
        }

        public Station GetNextStation()
        {
            // A route loop-ol. A "next" a legutóbbi érkezés utáni stop.
            // Ha még nem volt érkezés, akkor az első stop felé tartunk.
            IReadOnlyList<Station> route = Navigator.Route;
            if (route == null) return null;
            if (route.Count == 0) return null;
            if (route.Count == 1) return route[0];

            int nextIndex;
            if (_lastArrivedStationIndex >= 0)
            {
                nextIndex = (_lastArrivedStationIndex + 1) % route.Count;
            }
            else
            {
                nextIndex = 0;
            }
            return route[nextIndex];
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
        public IReadOnlyList<IRoutable> Route => Navigator.Route;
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
