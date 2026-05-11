using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Pathfinding;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.GameObjects.Vehicles
{
    public class VehicleNavigator
    {
        public Garage? RepairTarget { get; private set; } = null;
        public bool IsHeadingToRepair => RepairTarget != null;
        public bool ToBeSold { get; set; } = false;
        public bool ArrivedAtSell { get; set; } = false;
        private List<Station> _route = new();
        public IReadOnlyList<Station> Route => _route;

        // The Physical Path (A* output)
        private Queue<Vector<int>> _currentPath = new();
        private int _currentStationIndex = 0;
        private IPathfinder _pathfinder;

        public bool IsCalculatingPath { get; private set; }

        // Tells the vehicle if it's currently holding a path to follow
        public bool HasPath => _currentPath.Count > 0;

        // Tells the vehicle if the very next tile is the end of its current route segment
        public bool IsApproachingDestination => _currentPath.Count == 1;

        // Tells the vehicle if it needs to ask A* for a new path
        public bool NeedsPath => (_currentPath?.Count ?? 0) == 0 && (_route?.Count ?? 0) >= 1 && !IsCalculatingPath;
        public double WaitTimeRemaining { get; set; } = 0;

        public VehicleNavigator()
        {
            IsCalculatingPath = false;
            _currentStationIndex = 0;
            _pathfinder = new Pathfinder();
        }
        public void SetRepairDetour(Garage garage, Queue<Vector<int>> routeToGarage)
        {
            RepairTarget = garage;
            _currentPath = routeToGarage;

            _currentStationIndex++;
            if (_currentStationIndex < 0) _currentStationIndex = _route.Count - 1;
        }
        public void CheckArrival(Vehicle vehicle)
        {
            if (RepairTarget != null)
            {
                // Sell
                if (ToBeSold)
                {
                    ArrivedAtSell = true;
                    RepairTarget.SellVehicle(vehicle);
                }
                else
                {
                    // Repair
                    RepairTarget.EnterForRepair(vehicle);
                    RepairTarget = null;
                    InvalidatePath();
                }
                return;
            }
            else
            {
                WaitTimeRemaining = 1.0;
            }
        }
        public bool AddStop(Station stop)
        {
            if (_route.Contains(stop)) return false;
            _route.Add(stop);

            if (_currentStationIndex == 0 && _currentStationIndex == _lastArrivedStationIndex)
            {
                _currentPath.Clear();
            }
            return true;
        }

        public bool RemoveStop(Station stop)
        {
            if (!_route.Contains(stop)) return false;
            _route.Remove(stop);

            _currentPath.Clear();
            return true;
        }

        // Asks A* for the route in the background so the game doesn't freeze
        public async Task CalculateNextRouteSegmentAsync(Map map, Vector<int> currentGridPosition)
        {
            IsCalculatingPath = true;

            try
            {
                if (_route == null || _route.Count == 0) return;
                if (_currentStationIndex >= _route.Count)
                    _currentStationIndex = 0;

                // Target the next station in the loop
                _currentStationIndex = (_currentStationIndex + 1) % _route.Count;
                Vector<int> end = _route[_currentStationIndex].Position;

                // Wait for background thread to calculate roads
                _currentPath = await _pathfinder.FindPathAsync(map, currentGridPosition, end);

            }
            finally
            {
                IsCalculatingPath = false;
            }
        }
        public void InvalidatePath()
        {
            if (_currentPath.Count > 2)
            {
                // Save the 2 tiles the car is physically driving towards right now
                Vector<int> immediateTarget = _currentPath.ElementAt(0);
                Vector<int> lookaheadTarget = _currentPath.ElementAt(1);

                _currentPath.Clear();
                _currentPath.Enqueue(immediateTarget);
                _currentPath.Enqueue(lookaheadTarget);
                _currentStationIndex--;
                if (_currentStationIndex < 0) _currentStationIndex = _route.Count - 1;
            }
        }

        // Looks at the next tile without removing it from the queue
        public Vector<int> PeekNextTile() => _currentPath.Peek();

        // Removes the tile from the queue once the car physically reaches it
        public void PopTile() => _currentPath.TryDequeue(out var _);

        // --- Station-arrival tracking ---
        private int _lastArrivedStationIndex = -1;

        public void UpdateArrivedStationFromPosition(Vector<int> gridPosition)
        {
            if (_route == null || _route.Count == 0) return;

            for (int i = 0; i < _route.Count; i++)
            {
                Vector<int> stationPos = _route[i].Position;
                if (stationPos.x == gridPosition.x && stationPos.y == gridPosition.y)
                {
                    _lastArrivedStationIndex = i;
                    return;
                }
            }
        }

        public int LastArrivedStationIndex => _lastArrivedStationIndex;

        public Station? LastArrivedStation
        {
            get
            {
                if (_route == null) return null;
                if (_lastArrivedStationIndex < 0) return null;
                if (_lastArrivedStationIndex >= _route.Count) return null;
                return _route[_lastArrivedStationIndex];
            }
        }

        public Station? NextStation
        {
            get
            {
                if (_route == null || _route.Count == 0) return null;
                if (_route.Count == 1) return _route[0];

                int nextIndex = _lastArrivedStationIndex >= 0
                    ? (_lastArrivedStationIndex + 1) % _route.Count
                    : 0;
                return _route[nextIndex];
            }
        }

        // Predict corners
        public Vector<int>? PeekNextNextTile()
        {
            if (_currentPath != null && _currentPath.Count > 1)
            {
                return _currentPath.ElementAt(1);
            }
            return null;
        }
    }
}