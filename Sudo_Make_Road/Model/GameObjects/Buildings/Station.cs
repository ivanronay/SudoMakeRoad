using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.GameObjects.Buildings
{
    public class Station : Structure, IInteractive, IPlaceable
    {
        private IStoreable _boundStructure;
        private Economy _economy;

        public Station(Vector<int> position = default) : base(position) { }
        public Station(GameModel model, Vector<int> position = default) : base(position)
        {
            _economy = model.Economy;
        }
        public void Initialize(IStoreable boundStructure, Economy economy)
        {
            _boundStructure = boundStructure;
            _economy = economy;
        }

        public static List<Vector<int>> GetBorderPositions(Vector<int> topLeft)
        {
            var border = new List<Vector<int>>();

            for (int dx = 0; dx < 2; dx++)
            {
                border.Add(new Vector<int>(topLeft.x + dx, topLeft.y - 1)); // top
                border.Add(new Vector<int>(topLeft.x + dx, topLeft.y + 2)); // bottom
            }
            for (int dy = 0; dy < 2; dy++)
            {
                border.Add(new Vector<int>(topLeft.x - 1, topLeft.y + dy)); // left
                border.Add(new Vector<int>(topLeft.x + 2, topLeft.y + dy)); // right
            }
            return border;
        }


        // Vehicle implementációval
        // Vehicle.Cargo += stationA.LoadGoods(type, amount) || PICKUP
        // Vehicle.Cargo -= stationB.UnloadGoods(type, amount) || UNLOAD + MO
        public bool LoadGoods(GoodsType type, int amount)
        {
            return _boundStructure.TakeGoods(type, amount);
        }
        public void UnloadGoods(GoodsType type, int amount)
        {
            _boundStructure.StoreGoods(type, amount);
            _economy.EarnForGoods(type, amount);

        }

        public static bool CanPlaceOn(Vector<int> pos, Map map)
        {
            // Valid 2x2 area
            for (int dx = 0; dx < 2; dx++)
            {
                for (int dy = 0; dy < 2; dy++)
                {
                    var p = new Vector<int>(pos.x + dx, pos.y + dy);
                    if (map.OutOfBounds(p)) return false;
                    if (map.GetTile(p).StaticObject is not Grass) return false;
                }
            }

            foreach (var n in GetBorderPositions(pos))
            {
                if (!map.OutOfBounds(n) && map.GetTile(n).StaticObject is City or IndustrialBuilding)
                {
                    return true;
                }
            }
            return false;
        }

        public static int CostOfPlacement(Vector<int> pos, Map map)
        {
            return 100;
        }

        public void PlaceOn(Vector<int> pos, Map map)
        {
            Position = pos;
            for (int dx = 0; dx < 2; dx++)
            {
                for (int dy = 0; dy < 2; dy++)
                {
                    map.SetTile(new Vector<int>(pos.x + dx, pos.y + dy), this);
                }
            }
            var borders = Station.GetBorderPositions(pos);

            foreach (var border in borders)
            {
                if (!map.OutOfBounds(border))
                {
                    var tile = map.GetTile(border);
                    if (tile.StaticObject is IStoreable storeable)
                    {
                        _boundStructure = storeable; // Egyelőre csak az első ilyet engedjuk meg
                        break;
                    }
                }
            }
        }
    }
}
