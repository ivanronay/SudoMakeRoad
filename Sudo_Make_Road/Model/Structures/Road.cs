using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road.Model.Structures
{
    public class Road : StaticStructure
    {
        public bool IsLocked { get; private set; }
        public double SpeedMultiplier { get; private set; }

        public Road(Vector<int> position, bool isLocked, double speedmultiplier) : base(position)
        {
            IsLocked = isLocked;
            SpeedMultiplier = speedmultiplier;
        }
    }
}
