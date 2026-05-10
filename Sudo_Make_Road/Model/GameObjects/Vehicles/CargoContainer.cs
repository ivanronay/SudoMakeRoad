using MessagePack;
using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road.Model.GameObjects.Vehicles
{
    [MessagePackObject(AllowPrivate = true)]
    public partial class CargoContainer
    {
        [Key(0)]
        public GoodsType Type { get; private set; }
        [Key(1)]
        public int Count { get; private set; }
        [Key(2)]
        public int Capacity { get; private set; }
        [Key(3)]
        public bool HasType { get; private set; }
        [IgnoreMember]
        public Station? Origin { get; private set; }
        [Key(4)]
        private Vector<int> _originPos; // for serialization
        public event Action CargoChanged;

        public CargoContainer(int capacity)
        {
            Capacity = capacity;
            Count = 0;
            HasType = false;
        }
        public CargoContainer() { } // for serialization
        [IgnoreMember]
        public int FreeSpace => Math.Max(0, Capacity - Count);

        public void OnBeforeSerialize()
        {
            _originPos = Origin?.Position ?? new Vector<int>(-1, -1);
        }
        public void OnAfterDeserialize(Map map)
        {
            Origin = map.OutOfBounds(_originPos) ? null : map.GetTile(_originPos).StaticObject as Station;
        }

        public void Load(GoodsType type, int amount, Station origin)
        {
            Type = type;
            HasType = true;
            Count += amount;
            Origin = origin;
            CargoChanged?.Invoke();
        }

        public void Unload()
        {
            Count = 0;
            HasType = false;
            Origin = null;
            CargoChanged?.Invoke();
        }

        public void Unload(int amount)
        {
            Count -= amount;
            if (Count <= 0)
            {
                Count = 0;
                HasType = false;
                Origin = null;
            }
            CargoChanged?.Invoke();
        }
    }
}
