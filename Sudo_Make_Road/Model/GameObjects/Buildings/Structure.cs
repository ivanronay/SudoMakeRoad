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

    public abstract class StaticStructure : Structure
    {
        public StaticStructure(Vector<int> position) : base(position) { } // could be protected?
        public StaticStructure() : base(default) { }
    }

    public abstract class InteractiveStructure : Structure, IInteractive
    {
        public InteractiveStructure(Vector<int> position) : base(position) { }

        public abstract void Interact();
    }

    public abstract class IndustrialBuilding : InteractiveStructure, IStoreable
    {
        protected Dictionary<GoodsType, int> _storage = new Dictionary<GoodsType, int>();
        protected int _productionRate;

        public event Action StorageChanged;

        protected IndustrialBuilding(Vector<int> position, int productionRate) : base(position)
        {
            _productionRate = productionRate;
        }

        protected IndustrialBuilding() : base(default) { }

        public abstract void Produce();
        public Dictionary<GoodsType, int> GetStorage()
        {
            return _storage;
        }

        public int GetStock(GoodsType type)
        {
            return _storage.GetValueOrDefault(type, 0);
        }

        public bool TakeGoods(GoodsType type, int amount)
        {
            if (_storage.GetValueOrDefault(type,0) < amount)
            {
                return false;
            }
            _storage[type] -= amount;
            StorageChanged?.Invoke();
            return true;
        }
        public void StoreGoods(GoodsType type, int amount)
        {
            _storage[type] = _storage.GetValueOrDefault(type, 0) + amount;
            StorageChanged?.Invoke();
        }
        public override void Interact()
        {
            throw new NotImplementedException();
        }
    }
}
