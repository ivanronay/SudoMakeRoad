<<<<<<< HEAD
﻿using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;



namespace Sudo_Make_Road.Model.Structures
{
    public class Road : StaticStructure, IStaticObject
=======
﻿using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.Structures
{
    [Flags] public enum Connection
    {
        NONE = 0, // Is this deletable?
        UP = 1 << 0, // 1
        LEFT = 1 << 1,  // 2
        DOWN = 1 << 2, // 4
        RIGHT = 1 << 3   // 8
    }
    public class Road : StaticStructure, IPlaceable, IRemovable
>>>>>>> Road
    {
        public double SpeedMultiplier { get; private set; }
        public bool IsLocked { get; private set; }
        public int CostOfPlacement => 10; // Example cost, can be adjusted based on game design
        public int CostOfRemoval => 5;
        public Connection Connections { get; set; } // Represents which directions this road connects to other roads

<<<<<<< HEAD
        public Road(Vector<int> position, bool isLocked, double speedmultiplier = 1) : base(position)
=======
        public Road(Connection connections, Vector<int> position = default, bool isLocked = false, double speedmultiplier = 1.0) : base(position)
>>>>>>> Road
        {
            IsLocked = isLocked;
            SpeedMultiplier = speedmultiplier;
            Connections = connections;
        }
<<<<<<< HEAD
        public Road() : base() { IsLocked = false; SpeedMultiplier = 1; }
=======
        public bool CanPlaceOn(Vector<int> position, Map map)
        {
            return CanPlace(position, map);
        }
        public static bool CanPlace(Vector<int> position, Map map)
        {
            // This is problematic => rethink IPlacable
            return map.GetTile(position).StaticObject is Grass; // Is ConstructibleArea necessary?
        }
        
>>>>>>> Road
    }
}
