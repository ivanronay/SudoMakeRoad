using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.GameObjects.Buildings
{
    public abstract class Structure : IStaticObject
    {
        public Vector<int> Position { get; protected set; }

        protected Structure(Vector<int> position)
        {
            Position = position;
        }

        protected Structure() : this(default) { }
    }

    public abstract class IndustrialBuilding : Structure, IStoreable, IInteractive
    {
        protected Dictionary<GoodsType, int> _storage = new Dictionary<GoodsType, int>();
        protected int _productionRate;

        public int ProductionInterval { get; protected set; } = 20;

        public int MaxStorage { get; protected set; } = 50;

        protected IndustrialBuilding(Vector<int> position, int productionRate) : base(position)
        {
            _productionRate = productionRate;
        }

        public void TryProduce(int elapsedTick)
        {
            if (elapsedTick > 0 && elapsedTick % ProductionInterval == 0)
            {
                Produce();
            }
        }

        protected void AddToStorage(GoodsType type, int amount)
        {
            int current = _storage.GetValueOrDefault(type, 0);
            _storage[type] = Math.Min(current + amount, MaxStorage);
        }

        protected IndustrialBuilding() : base(default) { }

        public abstract void Produce();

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
            _storage[type] = _storage.GetValueOrDefault(type, 0) + amount;
        }
    }
}
