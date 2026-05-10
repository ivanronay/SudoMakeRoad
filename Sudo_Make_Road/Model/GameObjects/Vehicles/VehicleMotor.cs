using MessagePack;
using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road.Model.GameObjects.Vehicles
{
    [MessagePackObject(AllowPrivate = true)]
    public partial class VehicleMotor
    {
        // Position on the grid
        [Key(0)]
        public Vector<int> GridPosition { get; set; }
        // Position on the world (for smooth animation)
        [Key(1)]
        public Vector<double> WorldPosition { get; set; }
        // Usefull for Render
        [Key(2)]
        public Vector<double> FacingDirection { get; private set; }
        [Key(3)]
        public double DistanceToTarget { get; private set; }
        [Key(4)]
        public double Speed;
        [Key(5)]
        public Vector<int> CurrentGridDirection { get; set; } = Vector.ZERO;
        [Key(6)]
        public Vector<int>? TargetGridPosition { get; set; } = null;

        public VehicleMotor(double speed)
        {
            FacingDirection = new(0, -1);
            Speed = speed;
        }
        public VehicleMotor() { } // for deserialization
        // Moves the car slightly towards the target. Returns TRUE if it arrived.
        public bool DriveTowards(Vector<int> targetGrid, double deltaTime, Map map, Vehicle owner, TrafficRegistry? traffic = null)
        {
            if (targetGrid == GridPosition) return true;

            if (map != null && map.GetTile(targetGrid).StaticObject is TrafficLightJunction tj)
                if (tj.GreenLight != GridPosition - targetGrid)
                    return false;

            // Check if the next tile is free to enter
            Vector<int> intDirection = targetGrid - GridPosition;
            CurrentGridDirection = intDirection;

            if (traffic != null && !traffic.TryReserve(targetGrid, owner))
                return false; // Waiting in place...

            TargetGridPosition = targetGrid;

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
                if (traffic != null)
                    traffic.Release(GridPosition, owner);

                // Snap perfectly to the center of the tile
                GridPosition = targetGrid;
                TargetGridPosition = null;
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
