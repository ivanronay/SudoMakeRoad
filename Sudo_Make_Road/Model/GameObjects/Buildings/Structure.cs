using MessagePack;
using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.GameObjects.Buildings
{
    [MessagePackObject(AllowPrivate = true)]
    [Union(0, typeof(Road))]
    [Union(1, typeof(Bridge))]
    [Union(2, typeof(TrafficLightJunction))]
    [Union(3, typeof(City))]
    [Union(4, typeof(Garage))]
    [Union(5, typeof(Station))]
    [Union(6, typeof(Bakery))]
    [Union(7, typeof(Farm))]
    [Union(8, typeof(IronSmelter))]
    [Union(9, typeof(Mine))]
    [Union(10, typeof(RailFactory))]
    public abstract partial class Structure : IStaticObject
    {
        [Key(20)]
        public Vector<int> Position { get; protected set; }

        protected Structure(Vector<int> position)
        {
            Position = position;
        }

        protected Structure() : this(default) { }

        public void SetPosition(Vector<int> pos)
        {
            Position = pos;
        }
    }

    [MessagePackObject(AllowPrivate = true)]
    [Union(0, typeof(Bakery))]
    [Union(1, typeof(Farm))]
    [Union(2, typeof(IronSmelter))]
    [Union(3, typeof(Mine))]
    [Union(4, typeof(RailFactory))]
    public abstract partial class IndustrialBuilding : Structure, IStoreable, IInteractive
    {
        [Key(21)]
        protected Dictionary<GoodsType, int> _storage = new();
        [Key(22)]
        protected ProductivityCurve _productivityCurve = new();
        [Key(23)]
        protected double _productionProgress = 0.0;
        [Key(24)]
        public double CurrentMultiplier { get; protected set; } = 1.0;

        public event Action StorageChanged;
        [IgnoreMember]
        public virtual int ProductionInterval => 20;
        [IgnoreMember]
        public virtual int MaxStorage => 50;
        [IgnoreMember]
        public virtual int ProductionRate => 1;

        protected IndustrialBuilding(Vector<int> position) : base(position) { }

        protected IndustrialBuilding() : base(default) { }

        public void TryProduce(int elapsedTick)
        {
            if (elapsedTick > 0 && elapsedTick % ProductionInterval == 0)
            {
                double multiplier = _productivityCurve.GetMultiplier(elapsedTick);
                CurrentMultiplier = multiplier;
                _productionProgress += multiplier;

                int timesToProduce = (int)_productionProgress;
                _productionProgress -= timesToProduce;

                for (int i = 0; i < timesToProduce; i++)
                {
                    Produce();
                }

                // new multiplier in the popup
                OnStorageChanged();
            }
        }

        public abstract void Produce();
        public Dictionary<GoodsType, int> GetStorage()
        {
            return _storage;
        }

        protected void AddToStorage(GoodsType type, int amount)
        {
            int current = _storage.GetValueOrDefault(type, 0);
            _storage[type] = Math.Min(current + amount, MaxStorage);
        }

        public int GetStock(GoodsType type)
        {
            return _storage.GetValueOrDefault(type, 0);
        }

        public bool TakeGoods(GoodsType type, int amount)
        {
            if (_storage.GetValueOrDefault(type, 0) < amount)
            {
                return false;
            }
            _storage[type] -= amount;
            return true;
        }
        public void StoreGoods(GoodsType type, int amount)
        {
            if (amount <= 0) return;

            // Accept only the structure's declared input goods type.
            // Using inference keeps this independent from optional interfaces.
            if (!StructureGoodsInference.TryGetRequiredInputGoodsType(this, out GoodsType requiredType))
            {
                return;
            }
            if (type != requiredType)
            {
                return;
            }

            int current = _storage.GetValueOrDefault(type, 0);
            _storage[type] = Math.Min(current + amount, MaxStorage);
        }
        protected void OnStorageChanged()
        {
            StorageChanged?.Invoke();
        }
    }
}
