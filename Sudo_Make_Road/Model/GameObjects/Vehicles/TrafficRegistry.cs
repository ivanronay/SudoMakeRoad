using Sudo_Make_Road.Model.Types;
using System.Collections.Generic;

namespace Sudo_Make_Road.Model.GameObjects.Vehicles
{
    /// <summary>
    /// Tracks which vehicles occupy which tiles and in which direction.
    /// </summary>
    public class TrafficRegistry
    {
        private readonly Dictionary<Vector<int>, HashSet<Vehicle>> _registry = new();
        private readonly object _lockObj = new object();

        public bool TryReserve(Vector<int> tile, Vehicle vehicle)
        {
            lock (_lockObj)
            {
                if (!_registry.ContainsKey(tile))
                {
                    _registry.Add(tile, new HashSet<Vehicle> { vehicle });
                    return true;
                }

                HashSet<Vehicle> occupants = _registry[tile];
                Vector<int> opposite = -vehicle.Motor.CurrentGridDirection;

                foreach (var existingVehicle in occupants)
                {
                    if (existingVehicle == vehicle) continue;

                    Vector<int> existingDir = existingVehicle.Motor.CurrentGridDirection;
                    if (existingDir == Vector.ZERO || existingDir != opposite)
                        return false; 
                }

                occupants.Add(vehicle);
                return true;
            }
        }

        public void Release(Vector<int> tile, Vehicle vehicle)
        {
            lock (_lockObj)
            {
                if (!_registry.ContainsKey(tile)) return;

                HashSet<Vehicle> occupants = _registry[tile];
                occupants.Remove(vehicle);

                if (occupants.Count == 0)
                {
                    _registry.Remove(tile);
                }
            }
        }

        public bool TryGetBlockingVehicle(Vector<int> tile, Vector<int> direction, Vehicle requester, out Vehicle? blocker)
        {
            lock (_lockObj)
            {
                blocker = null;
                if (!_registry.ContainsKey(tile)) return false;

                HashSet<Vehicle> occupants = _registry[tile];
                Vector<int> opposite = -direction;

                foreach (var existingVehicle in occupants)
                {
                    if (existingVehicle == requester) continue;

                    Vector<int> existingDir = existingVehicle.Motor.CurrentGridDirection;
                    if (existingDir == Vector.ZERO || existingDir != opposite)
                    {
                        blocker = existingVehicle;
                        return true;
                    }
                }

                return false;
            }
        }

        public void Rebuild(IEnumerable<Vehicle> vehicles)
        {
            lock (_lockObj)
            {
                _registry.Clear();
                foreach (var vehicle in vehicles)
                {
                    if (vehicle.IsParked) continue;

                    RegisterVehicle(vehicle.Motor.GridPosition, vehicle);
                    if (vehicle.Motor.TargetGridPosition.HasValue)
                    {
                        RegisterVehicle(vehicle.Motor.TargetGridPosition.Value, vehicle);
                    }
                }
            }
        }

        private void RegisterVehicle(Vector<int> tile, Vehicle vehicle)
        {
            lock (_lockObj)
            {
                if (!_registry.ContainsKey(tile))
                    _registry[tile] = new HashSet<Vehicle>();
                _registry[tile].Add(vehicle);
            }
        }
    }
}
