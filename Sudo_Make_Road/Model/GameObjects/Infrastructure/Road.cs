using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.GameObjects.Infrastructure
{
    [Flags]
    public enum Connection
    {
        NONE = 0,
        UP = 1 << 0, // 1
        LEFT = 1 << 1,  // 2
        DOWN = 1 << 2, // 4
        RIGHT = 1 << 3   // 8
    }
    public class Road : Structure, IPlaceable, IRemovable
    {
        #region Properties
        public double speedMultiplier { get; private set; }
        public Connection Connections { get; set; } // Represents which directions this road connects to other roads
        #endregion

        #region Constructors
        public Road(Connection connections, Vector<int> position = default, bool isLocked = false, double speedMultiplier = 1.0) : base(position)
        {
            IsLocked = isLocked;
            this.speedMultiplier = speedMultiplier;
            Connections = connections;
        }
        #endregion

        #region Road State Manipulation
        public void Connect(Vector<int> direction)
        {
            if (direction == Vector.UP) Connections |= Connection.UP;
            else if (direction == Vector.LEFT) Connections |= Connection.LEFT;
            else if (direction == Vector.DOWN) Connections |= Connection.DOWN;
            else if (direction == Vector.RIGHT) Connections |= Connection.RIGHT;
        }
        public void Disconnect(Vector<int> direction)
        {
            if (direction == Vector.UP) Connections &= ~Connection.UP;
            else if (direction == Vector.LEFT) Connections &= ~Connection.LEFT;
            else if (direction == Vector.DOWN) Connections &= ~Connection.DOWN;
            else if (direction == Vector.RIGHT) Connections &= ~Connection.RIGHT;
        }
        public void Rotate()
        {
            int v = (int)Connections;
            Connections = (Connection)(v >> 1 | v << 3 & 0b1111);
        }
        #endregion

        #region IPlaceable
        public static bool CanPlaceOn(Vector<int> position, Map map)
        {
            var tile = map.GetTile(position).StaticObject;
            if (tile is Road r) return !r.IsLocked;
            return tile is Grass or Forest;
        }
        public static int CostOfPlacement(Vector<int> pos, Map map)
        {
            int baseCost = 10; // Base cost for placing a road tile
            var tile = map.GetTile(pos).StaticObject;
            if (tile is Road road) return 0;
            if (tile is IRemovable r) return r.CostOfRemoval(pos, map) + baseCost;
            return baseCost;
        }
        public void PlaceOn(Vector<int> pos, Map map)
        {
            map.SetTile(pos, this);
            // Connect neighbors
            var dir = Vector.UP;
            // Iterating through all basic Connections (UP, LEFT, DOWN, RIGHT)
            for (Int32 mask = 0b1; mask <= 0b1000; mask = mask << 1)
            {
                if (!map.OutOfBounds(pos + dir) && map.GetTile(pos + dir).StaticObject is Road r)
                {
                    if ((mask & (int)Connections) != 0)
                        r.Connect(-dir);
                    else
                        r.Disconnect(-dir);
                }
                dir = dir.Rotate90(false);
            }
        }
        #endregion

        #region IRemoveable
        public bool IsLocked { get; private set; }
        int IRemovable.CostOfRemoval(Vector<int> pos, Map map) => 5;
        public void RemoveFrom(Vector<int> pos, Map map) => map.SetTile(pos, new Grass());
        #endregion
    }
}
