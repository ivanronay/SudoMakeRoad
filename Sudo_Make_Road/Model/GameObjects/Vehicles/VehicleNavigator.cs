using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Pathfinding;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.GameObjects.Vehicles
{
    public class VehicleNavigator
    {
        private List<Station> _route;
        public IReadOnlyList<Station> Route => _route;

        // The Physical Path (A* output)
        private Queue<Vector<int>> _currentPath;
        private int _currentStationIndex = 0;
        public bool IsCalculatingPath { get; private set; }

        private IPathfinder _pathfinder;

        // Tells the vehicle if it's currently holding a path to follow
        public bool HasPath => _currentPath.Count > 0;

        // Tells the vehicle if it needs to ask A* for a new path
        public bool NeedsPath => _currentPath.Count == 0 && _route.Count >= 2 && !IsCalculatingPath;

        public VehicleNavigator()
        {
            _route = new();
            _currentPath = new();
            IsCalculatingPath = false;
            _currentStationIndex = 0;
            _pathfinder = new Pathfinder();
        }
        public bool AddStop(Station station)
        {
            if (_route.Contains(station)) return false; // Prevent duplicates
            _route.Add(station);
            return true;
        }

        public bool RemoveStop(Station station)
        {
            if (!_route.Contains(station)) return false;
            _route.Remove(station);
            return true;
        }

        // Asks A* for the route in the background so the game doesn't freeze
        public async Task CalculateNextRouteSegmentAsync(Map map, Vector<int> currentGridPosition)
        {
            IsCalculatingPath = true;

            // Target the next station in the loop
            _currentStationIndex = (_currentStationIndex + 1) % _route.Count;
            Vector<int> end = _route[_currentStationIndex].Position;

            // Wait for background thread to calculate roads
            _currentPath = await _pathfinder.FindPathAsync(map, currentGridPosition, end);

            IsCalculatingPath = false;
        }
        public void InvalidatePath()
        {
            if(_currentPath.Count > 0)
            {
                _currentPath.Clear();

                _currentStationIndex--;
                if (_currentStationIndex < 0) _currentStationIndex = _route.Count - 1;
            }
        }

        // Looks at the next tile without removing it from the queue
        public Vector<int> PeekNextTile() => _currentPath.Peek();

        // Removes the tile from the queue once the car physically reaches it
        public void PopTile() => _currentPath.Dequeue();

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

        public int GetLastArrivedStationIndex() => _lastArrivedStationIndex;

        public Station GetLastArrivedStation()
        {
            if (_route == null) return null;
            if (_lastArrivedStationIndex < 0) return null;
            if (_lastArrivedStationIndex >= _route.Count) return null;
            return _route[_lastArrivedStationIndex];
        }

        public Station GetNextStation()
        {
            if (_route == null || _route.Count == 0) return null;
            if (_route.Count == 1) return _route[0];

            int nextIndex = _lastArrivedStationIndex >= 0
                ? (_lastArrivedStationIndex + 1) % _route.Count
                : 0;
            return _route[nextIndex];
        }
    }
}