using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.Structures
{
    public class Road : StaticStructure, IPlaceable, IRemovable
    {
        public double SpeedMultiplier { get; private set; }
        public bool IsLocked { get; private set; }
        public int CostOfPlacement => 10; // Example cost, can be adjusted based on game design
        public int CostOfRemoval => 5;

        public Road(Vector<int> position, bool isLocked, double speedmultiplier) : base(position)
        {
            IsLocked = isLocked;
            SpeedMultiplier = speedmultiplier;
        }
        public bool CanPlaceOn(Vector<int> position, Map map)
        {
            return (map.GetTile(position).StaticObject is Grass); // Is ConstructibleArea necessary?
        }
    }
}
