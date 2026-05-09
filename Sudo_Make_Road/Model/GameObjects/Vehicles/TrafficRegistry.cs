using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road.Model.GameObjects.Vehicles
{
    /// <summary>
    /// Tracks which vehicles occupy which tiles and in which direction.
    /// </summary>
    public class TrafficRegistry
    {
        private readonly Dictionary<Vector<int>, Dictionary<Vector<int>, Vehicle>> _registry = new();

        public bool TryReserve(Vector<int> tile, Vector<int> direction, Vehicle vehicle)
        {
            if (!_registry.ContainsKey(tile))
            {
                // Create a new entry
                _registry.Add(tile, new Dictionary<Vector<int>, Vehicle> { [direction] = vehicle });
                return true;
            }

            // Get the vehicles currently on this tile
            Dictionary<Vector<int>, Vehicle> occupants = _registry[tile];

            Vector<int> opposite = -direction;

            foreach (var (existingDir, existingVehicle) in occupants)
            {
                if (existingVehicle == vehicle) continue; // Already holds this tile

                if (existingDir != opposite)
                    return false; // Same or perpendicular direction — blocked
            }

            // All other occupants are oncoming — safe to share
            occupants[direction] = vehicle;
            return true;
        }

        public void Release(Vector<int> tile, Vector<int> direction, Vehicle vehicle)
        {
            // If the tile is not tracked at all, there's nothing to release
            if (!_registry.ContainsKey(tile)) return;

            Dictionary<Vector<int>, Vehicle> occupants = _registry[tile];

            // If this exact vehicle holds the reservation for this direction, remove it
            if (occupants.ContainsKey(direction) && occupants[direction] == vehicle)
            {
                occupants.Remove(direction);

                // If the tile is now completely empty, clean it up from the registry
                if (occupants.Count == 0)
                {
                    _registry.Remove(tile);
                }
            }
        }

        public bool TryGetBlockingVehicle(Vector<int> tile, Vector<int> direction, Vehicle requester, out Vehicle? blocker)
        {
            blocker = null; // Default: no one is blocking

            if (!_registry.ContainsKey(tile)) return false;

            Dictionary<Vector<int>, Vehicle> occupants = _registry[tile];
            Vector<int> opposite = -direction;

            foreach (var (existingDir, existingVehicle) in occupants)
            {
                if (existingVehicle == requester) continue;
                
                if (existingDir != opposite)
                {
                    // This vehicle is blocking us (same direction or perpendicular)
                    blocker = existingVehicle;
                    return true; 
                }
            }

            return false;
        }

        // We need rebuild because we can bux and sell vehicles, and that could break the logic
        // So we rebuild every update
        public void Rebuild(IEnumerable<Vehicle> vehicles)
        {
            _registry.Clear();
            foreach (var v in vehicles)
            {
                var tile = v.Motor.GridPosition;
                var dir = v.Motor.LastDirection;

                if (dir == Vector.ZERO) continue; // Vehicle hasn't moved yet

                if (!_registry.ContainsKey(tile))
                {
                    _registry.Add(tile, new Dictionary<Vector<int>, Vehicle>());
                }

                _registry[tile].TryAdd(dir, v);
            }
        }
    }
}
