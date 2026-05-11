using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.GameObjects.Infrastructure
{
    public enum Orientation { HORIZONTAL, VERTICAL }
    public enum BridgeType { WEAK_SHORT, STRONG_SHORT, STRONG_LONG }
    public class Bridge : Structure, IPlaceable, IRemovable, IStaticObject
    {
        public int Size { get; }
        public double speedMultiplier { get; }
        public BridgeType BridgeType { get; set; }
        public Orientation Orientation { get; set; }

        public int BaseCost { get; }


        public Bridge(BridgeType bridgeType, Orientation orientation = Orientation.HORIZONTAL, Vector<int> position = default) : base(position)
        {
            BridgeType = bridgeType;
            Orientation = orientation;

            switch (bridgeType)
            {
                case BridgeType.WEAK_SHORT:
                    Size = 4;
                    speedMultiplier = 0.5;
                    BaseCost = 20;
                    break;
                case BridgeType.STRONG_SHORT:
                    Size = 4;
                    speedMultiplier = 0.7;
                    BaseCost = 30;
                    break;
                case BridgeType.STRONG_LONG:
                    Size = 6;
                    speedMultiplier = 1.0;
                    BaseCost = 50;
                    break;
            }
        }
        public void Rotate()
        {
            Orientation = Orientation == Orientation.HORIZONTAL ? Orientation.VERTICAL : Orientation.HORIZONTAL;
        }

        private int GetWaterWidth(Vector<int> pos, Map map)
        {
            if (map.OutOfBounds(pos) || map.GetTile(pos).StaticObject is not Water) { return 0; }

            Vector<int> dir = Orientation == Orientation.HORIZONTAL ? Vector.RIGHT : Vector.DOWN;
            // Find the two shores
            Vector<int> shore1 = pos;
            while (map.GetTile(shore1).StaticObject is Water)
            {
                shore1 -= dir;
                if (map.OutOfBounds(shore1)) return 0;
            }
            Vector<int> shore2 = pos;
            while (map.GetTile(shore2).StaticObject is Water)
            {
                shore2 += dir;
                if (map.OutOfBounds(shore2)) return 0;
            }
            if (map.GetTile(shore1).StaticObject is Bridge || map.GetTile(shore2).StaticObject is Bridge) return 0;
            // Length validation
            return (shore2 - shore1).OneNorm() - 1;

        }
        public bool CanPlaceOn(Vector<int> pos, Map map)
        {

            int width = GetWaterWidth(pos, map);
            return width > 0 && Size >= width;


        }

        public int CostOfPlacement(Vector<int> pos, Map map)
        {
            return GetWaterWidth(pos, map) * BaseCost;
        }

        public List<Vector<int>> GetCoveredTiles(Vector<int> pos, Map map)
        {
            List<Vector<int>> tiles = new List<Vector<int>>();
            if (map.OutOfBounds(pos) || map.GetTile(pos).StaticObject is not Water) return tiles;
            Vector<int> dir = Orientation == Orientation.HORIZONTAL ? Vector.RIGHT : Vector.DOWN;

            tiles.Add(pos);

            Vector<int> current = pos - dir;
            while (!map.OutOfBounds(current) && map.GetTile(current).StaticObject is Water)
            {
                tiles.Add(current);
                current -= dir;
            }
            current = pos + dir;
            while (!map.OutOfBounds(current) && map.GetTile(current).StaticObject is Water)
            {
                tiles.Add(current);
                current += dir;
            }
            return tiles;
        }

        public void PlaceOn(Vector<int> pos, Map map)
        {
            foreach (var tile in GetCoveredTiles(pos, map))
            {
                map.SetTile(tile, this);
            }
        }
        public List<Vector<int>> GetCoveredTilesForRemoving(Vector<int> pos, Map map)
        {
            List<Vector<int>> tiles = new List<Vector<int>>();
            if (map.OutOfBounds(pos)) return tiles;

            Vector<int> dir = Orientation == Orientation.HORIZONTAL ? Vector.RIGHT : Vector.DOWN;
            tiles.Add(pos);

            // Look backwards
            Vector<int> current = pos - dir;
            while (!map.OutOfBounds(current) && map.GetTile(current).StaticObject == this)
            {
                tiles.Add(current);
                current -= dir;
            }
            // Look forwards
            current = pos + dir;
            while (!map.OutOfBounds(current) && map.GetTile(current).StaticObject == this)
            {
                tiles.Add(current);
                current += dir;
            }
            return tiles;
        }

        #region IRemoveable
        //Copied from Road
        public bool IsLocked { get; private set; }
        public int CostOfRemoval(Vector<int> pos, Map map) => 5;
        public void RemoveFrom(Vector<int> pos, Map map)
        {
            foreach (var tile in GetCoveredTilesForRemoving(pos, map))
            {
                map.SetTile(tile, new Water());
            }
        }
        #endregion

    }
}
