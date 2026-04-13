using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.Model.Types.Interfaces;
using System.Security.Cryptography.Xml;
using System.Windows.Controls;

namespace Sudo_Make_Road.Model.GameObjects.Buildings
{
    public class Station : Structure, IInteractive, IPlaceable
    {


        public static int CostOfPlacement => 100;

        private IStoreable _boundStructure;
        public IStoreable BoundedStructure => _boundStructure;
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

        public static List<Vector<int>> GetNeighbourPositions(Vector<int> pos)
        {
            // For now its
            return new List<Vector<int>>
            {
                new Vector<int>(pos.x,     pos.y - 1),
                new Vector<int>(pos.x,     pos.y + 1), 
                new Vector<int>(pos.x - 1, pos.y),
                new Vector<int>(pos.x + 1, pos.y),
            };
        }
       
        public override void Interact()
        {
            throw new NotImplementedException();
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
            // Valid 1x1 area
            if (map.OutOfBounds(pos)) return false;
            if (map.GetTile(pos).StaticObject is not Grass) return false;

            foreach (var n in GetNeighbourPositions(pos))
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
            map.SetTile(new Vector<int>(pos.x, pos.y), this);
            var borders = Station.GetNeighbourPositions(pos);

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
