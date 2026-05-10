using MessagePack;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.GameObjects.Vehicles;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.GameObjects.Buildings
{
    [MessagePackObject(AllowPrivate = true)]
    public partial class Station : Structure, IInteractive, IPlaceable, IDeepCopy<Station>
    {
        [IgnoreMember]
        private IStoreable _boundStructure;
        [IgnoreMember]
        private Economy _economy;

        [IgnoreMember]
        public IStoreable BoundStructure => _boundStructure;
        [IgnoreMember]
        public Vehicle? Occupant { get; private set; }
        [Key(25)]
        private Vector<int> _occupantPos;
        public Station() : base() { }
        public Station(Vector<int> position = default) : base(position) { }
        public Station(GameModel model, Vector<int> position = default) : base(position)
        {
            _economy = model.Economy;
        }
        private Station(IStoreable boundStructure, Economy economy, Vector<int> position)
        {
            Position = position;
            _boundStructure = boundStructure;
            _economy = economy;
        }
        public void OnBeforeSerialize()
        {
            _occupantPos = Occupant?.GridPosition ?? default;
        }
        public void OnAfterDeserialize(List<Vehicle> vehicles)
        {
            Occupant = vehicles.FirstOrDefault(v => v.GridPosition == _occupantPos, null);
        }

        public void Initialize(IStoreable boundStructure, Economy economy) // Do we need this?
        {
            _boundStructure = boundStructure;
            _economy = economy;
        }

        public bool TryEnter(Vehicle vehicle)
        {
            if (Occupant == null || Occupant == vehicle)
            {
                Occupant = vehicle;
                return true;
            }
            return false;
        }

        public void Exit(Vehicle vehicle)
        {
            if (Occupant == vehicle)
            {
                Occupant = null;
            }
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



        // Vehicle implementációval
        // Vehicle.Cargo += stationA.LoadGoods(type, amount) || PICKUP
        // Vehicle.Cargo -= stationB.UnloadGoods(type, amount) || UNLOAD + MO
        public bool LoadGoods(GoodsType type, int amount)
        {
            return _boundStructure.TakeGoods(type, amount);
        }
        public bool UnloadGoods(GoodsType type, int amount, Station origin = null)
        {
            if (amount <= 0) return false;
            if (_boundStructure == null) return false;

            // Defensive validation using the object-oriented structure
            if (_boundStructure is IGoodsDemander demander)
            {
                if (!demander.WantsGoods(type)) return false;
            }
            else
            {
                return false;
            }

            _boundStructure.StoreGoods(type, amount);
            double distMultiplier = 1.0;
            if (origin != null && origin.Position != this.Position)
            {
                int dist = (this.Position - origin.Position).OneNorm();
                distMultiplier = 1.0 + (dist * 0.1); // +10% per tile
            }

            _economy.EarnForGoods(type, amount, distMultiplier);
            return true;
        }

        #region IPlaceable
        public bool CanPlaceOn(Vector<int> pos, Map map)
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

        public int CostOfPlacement(Vector<int> pos, Map map)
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
        #endregion

        #region IDeepCopy
        public Station DeepCopy() => new Station(_boundStructure, _economy, Position);
        #endregion
    }
}
