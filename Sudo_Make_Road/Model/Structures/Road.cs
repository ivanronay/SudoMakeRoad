using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;



namespace Sudo_Make_Road.Model.Structures
{
    public class Road : StaticStructure, IStaticObject
    {
        public bool IsLocked { get; private set; }
        public double SpeedMultiplier { get; private set; }

        public Road(Vector<int> position, bool isLocked, double speedmultiplier = 1) : base(position)
        {
            IsLocked = isLocked;
            SpeedMultiplier = speedmultiplier;
        }
        public Road() : base() { IsLocked = false; SpeedMultiplier = 1; }
    }
}
