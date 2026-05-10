using MessagePack;
using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.Model.Types.Interfaces;



namespace Sudo_Make_Road.Model.GameObjects.Infrastructure
{
    [MessagePackObject(AllowPrivate = true)]
    public partial class Road : Structure, IPlaceable, IRemovable
    {
        [Key(0)]
        public double SpeedMultiplier { get; protected set; }
        [IgnoreMember]
        public int CostOfRemoval => 5;
        [Key(1)]
        public Connection Connections { get; set; } // Represents which directions this road connects to other roads

        #region Constructors
        public Road() { }
        public Road(Connection connections, Vector<int> position = default, bool isLocked = false, double speedMultiplier = 1.0) : base(position)
        {
            IsLocked = isLocked;
            SpeedMultiplier = speedMultiplier;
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
        public bool CanPlaceOn(Vector<int> position, Map map)
        {
            var tile = map.GetTile(position).StaticObject;
            if (tile is Road r) return !r.IsLocked;
            return tile is Grass or Forest;
        }
        public int CostOfPlacement(Vector<int> pos, Map map)
        {
            int baseCost = 10; // Base cost for placing a road tile
            var tile = map.GetTile(pos).StaticObject;
            if (tile is Road) return 0;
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
        [Key(2)]
        public virtual bool IsLocked { get; protected set; } = false;
        int IRemovable.CostOfRemoval(Vector<int> pos, Map map) => 5;
        public void RemoveFrom(Vector<int> pos, Map map)
        {
            map.SetTile(pos, new Grass());
            // Connect neighbors
            var dir = Vector.UP;
            // Iterating through all basic Connections (UP, LEFT, DOWN, RIGHT)
            for (Int32 mask = 0b1; mask <= 0b1000; mask = mask << 1)
            {
                if (!map.OutOfBounds(pos + dir) && map.GetTile(pos + dir).StaticObject is Road r)
                {
                    if ((mask & (int)Connections) != 0)
                        r.Disconnect(-dir);
                }
                dir = dir.Rotate90(false);
            }
        }
        #endregion
    }
}
