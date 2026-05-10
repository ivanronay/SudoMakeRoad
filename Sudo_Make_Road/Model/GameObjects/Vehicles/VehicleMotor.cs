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
        protected double Speed;
        public VehicleMotor(double speed)
        {
            FacingDirection = new(0, -1);
            Speed = speed;
        }
        public VehicleMotor() { } // for deserialization
        // Moves the car slightly towards the target. Returns TRUE if it arrived.
        public bool DriveTowards(Vector<int> targetGrid, double deltaTime, Map map)
        {
            if (map != null && map.GetTile(targetGrid).StaticObject is TrafficLightJunction tj)
                if (tj.GreenLight != GridPosition - targetGrid)
                    return false;

            // Convert GRID destination into decimal WORLD coordinates
            Vector<double> targetWorld = Vector.IntToDouble(targetGrid);

            // Get the raw direction vector pointing from the car to the target
            Vector<double> direction = targetWorld - WorldPosition;

            // Calculate exact distance using Pythagorean theorem (from Vector library)
            double distanceToTarget = Vector.TwoNorm(direction);
            DistanceToTarget = distanceToTarget; // Only for the animatior

            // Calculate how far the car wants to move this frame
            double stepDistance = Speed * deltaTime;

            // Did we arrive? (0.05 is a tiny buffer to prevent floating-point math errors)
            if (distanceToTarget <= stepDistance || distanceToTarget < 0.05)
            {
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
