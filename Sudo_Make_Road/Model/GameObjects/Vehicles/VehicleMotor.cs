using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road.Model.GameObjects.Vehicles
{
    public class VehicleMotor
    {
        // Position on the grid
        public Vector<int> GridPosition { get; set; }
        // Position on the world (for smooth animation)
        public Vector<double> WorldPosition { get; set; }
        // Usefull for Render
        public Vector<double> FacingDirection { get; private set; }
        public double DistanceToTarget { get; private set; }
        public double Speed;

        public Vector<int> LastDirection { get; set; } = Vector.ZERO;

        public VehicleMotor(double speed)
        {
            FacingDirection = new(0, -1);
            Speed = speed;
        }
        // Moves the car slightly towards the target. Returns TRUE if it arrived.
        public bool DriveTowards(Vector<int> targetGrid, double deltaTime, Map map, Vehicle owner, TrafficRegistry? traffic = null)
        {
            if (map != null && map.GetTile(targetGrid).StaticObject is TrafficLightJunction tj)
                if (tj.GreenLight != GridPosition - targetGrid)
                    return false;

            // Check if the next tile is free to enter
            Vector<int> intDirection = targetGrid - GridPosition;
            if (traffic != null && !traffic.TryReserve(targetGrid, intDirection, owner))
                return false; // Waiting in place...

            // Convert GRID destination into decimal WORLD coordinates
            Vector<double> targetWorld = Vector.IntToDouble(targetGrid);

            // Get the raw direction vector pointing from the car to the target
            Vector<double> direction = targetWorld - WorldPosition;

            double distanceToTarget = Vector.TwoNorm(direction);
            DistanceToTarget = distanceToTarget; // Only for the animatior

            // Calculate how far the car wants to move this frame
            double stepDistance = Speed * deltaTime;

            // Did we arrive? (0.05 is a tiny buffer to prevent floating-point math errors)
            if (distanceToTarget <= stepDistance || distanceToTarget < 0.05)
            {
                // Release the old tile before moving
                if (traffic != null && LastDirection != Vector.ZERO)
                    traffic.Release(GridPosition, LastDirection, owner);

                LastDirection = targetGrid - GridPosition;

                // Snap perfectly to the center of the tile
                GridPosition = targetGrid;
                WorldPosition = targetWorld;
                return true;
            }

            // Normalizing: Keeps the direction, but makes the length exactly 1.0. 
            // This prevents cars from driving faster diagonally.
            FacingDirection = direction / distanceToTarget;

            // Move the car smoothly based on time passed
            WorldPosition += FacingDirection * (Speed * deltaTime);


            return false; // Still driving
        }
    }
}
