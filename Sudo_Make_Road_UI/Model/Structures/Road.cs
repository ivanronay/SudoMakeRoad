using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road.Model.Structures
{
    public abstract class Road : StaticStructure
    {
        public bool IsLocked { get; private set; }
        public double speedMultiplier { get; private set; }


        public Road(Vector<int> position, bool isLocked, double speedMultiplier) : base(position)
        {
            IsLocked = isLocked;
            speedMultiplier = speedMultiplier;
        }
    }
}
