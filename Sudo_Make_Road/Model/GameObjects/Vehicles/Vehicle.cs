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
        // - A VehicleNavigator-t nem módosítjuk, ezért ezt az állapotot a Vehicle-ben tartjuk.
        //
        // Miért "index" és nem Station referencia?
        // - A route egy listában van; az index olcsó, egyszerű, és elég az inferenciához (last + next stop).
        private int _lastArrivedStationIndex = -1;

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

                    if (!Navigator.HasPath)
                    {
                        // A* szegmens vége: amikor a path queue kiürül, a jármű a szegmens cél tile-ján áll.
                        // Itt ellenőrizzük, hogy ez egy route-beli Station pozíciója-e, és ha igen, eltesszük az indexét.
                        UpdateArrivedStationFromPosition();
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
            // -1 => még nem érkeztünk route-beli állomásra.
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
