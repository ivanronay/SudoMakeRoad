using Sudo_Make_Road.Model.Types;
<<<<<<< HEAD:Sudo_Make_Road/Model/Structures/Road.cs

namespace Sudo_Make_Road.Model.Structures
{
    public class Road : StaticStructure
=======
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.Structures
{
    public class Road : StaticStructure, IStaticObject
>>>>>>> New_Game:Sudo_Make_Road_UI/Model/Structures/Road.cs
    {
        public bool IsLocked { get; private set; }
        public double SpeedMultiplier { get; private set; }

<<<<<<< HEAD:Sudo_Make_Road/Model/Structures/Road.cs
        public Road(Vector<int> position, bool isLocked, double speedmultiplier) : base(position)
=======
        public Road(Vector<int> position, bool isLocked, double speedmultiplier = 1) : base(position)
>>>>>>> New_Game:Sudo_Make_Road_UI/Model/Structures/Road.cs
        {
            IsLocked = isLocked;
            SpeedMultiplier = speedmultiplier;
        }
    }
}
