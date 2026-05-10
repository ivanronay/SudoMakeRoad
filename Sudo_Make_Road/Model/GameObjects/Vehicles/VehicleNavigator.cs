using MessagePack;
using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Pathfinding;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.GameObjects.Vehicles
{
    [MessagePackObject(AllowPrivate = true)]
    public partial class VehicleNavigator
    {
        [IgnoreMember]
        private Garage? _repairTarget = null;
        [Key(0)]
        private Vector<int> _repairTargetPos; // for serialization
        [IgnoreMember]
        public bool IsHeadingToRepair => _repairTarget != null;
        [IgnoreMember]
        private List<Station> _route = new();
        [Key(2)]
        private List<Vector<int>> _routePositions; // for serialization
        [IgnoreMember]
        public IReadOnlyList<Station> Route => _route;

        // The Physical Path (A* output)
        [Key(3)]
        private Queue<Vector<int>> _currentPath = new();
        [Key(4)]
        private int _currentStationIndex = 0;
        [IgnoreMember]
        private IPathfinder _pathfinder;

        [Key(5)]
        public bool IsCalculatingPath { get; private set; }

        // Tells the vehicle if it's currently holding a path to follow
        [IgnoreMember]
        public bool HasPath => _currentPath.Count > 0;

        // Tells the vehicle if the very next tile is the end of its current route segment
        [Key(6)]
        public bool IsApproachingDestination => _currentPath.Count == 1;

        // Tells the vehicle if it needs to ask A* for a new path
        [IgnoreMember]
        public bool NeedsPath => (_currentPath?.Count ?? 0) == 0 && (_route?.Count ?? 0) >= 1 && !IsCalculatingPath;
        [Key(7)]
        public double WaitTimeRemaining { get; set; } = 0;

        public VehicleNavigator()
        {
            IsCalculatingPath = false;
            _currentStationIndex = 0;
            _pathfinder = new Pathfinder();
        }
        public void OnBeforeSerialize()
        {
            _repairTargetPos = _repairTarget?.Position ?? new Vector<int>(-1, -1);
            _routePositions = _route.Select(s => s.Position).ToList();
        }

        public void OnAfterDeserialize(Map map)
        {
            _repairTarget = map.OutOfBounds(_repairTargetPos) ? null : map.GetTile(_repairTargetPos).StaticObject as Garage;
            _route = _routePositions.Select(pos => map.GetTile(pos).StaticObject as Station).Where(s => s != null).ToList()!;
        }
        public void SetRepairDetour(Garage garage, Queue<Vector<int>> routeToGarage)
        {
            _repairTarget = garage;
            _currentPath = routeToGarage;

            _currentStationIndex++;
            if (_currentStationIndex < 0) _currentStationIndex = _route.Count - 1;
        }
        public void CheckArrival(Vehicle vehicle)
        {
            if (_repairTarget != null)
            {
                _repairTarget.EnterForRepair(vehicle);
                _repairTarget = null;

                InvalidatePath();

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
        public void PopTile() => _currentPath.Dequeue();

        // --- Station-arrival tracking ---
        [Key(8)]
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