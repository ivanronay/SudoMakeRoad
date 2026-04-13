using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;
using System.Data;



namespace Sudo_Make_Road.Model.GameObjects.Infrastructure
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
    {
        public double SpeedMultiplier { get; private set; }
        public bool IsLocked { get; private set; }
        public static int CostOfPlacement => 10;
        public int CostOfRemoval => 5;
        public Connection Connections { get; set; } // Represents which directions this road connects to other roads

        public Road(Connection connections, Vector<int> position = default, bool isLocked = false, double speedMultiplier = 1.0) : base(position)
        {
            IsLocked = isLocked;
            speedMultiplier = SpeedMultiplier;
            Connections = connections;
        }
        public static bool CanPlaceOn(Vector<int> position, Map map)
        {
            var tile = map.GetTile(position).StaticObject;
            if (tile is Road r) return !r.IsLocked;
            return tile is Grass; // Is ConstructibleArea necessary?
        }
        public void Rotate()
        {
            int v = (int)Connections;
            Connections = (Connection)((v >> 1)|(v << 3) & 0b1111);
        }
    }
}
