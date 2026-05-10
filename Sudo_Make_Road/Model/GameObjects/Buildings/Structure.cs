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

        public void SetPosition(Vector<int> pos)
        {
            Position = pos;
        }
    }

    public abstract class IndustrialBuilding : Structure, IStoreable, IInteractive
    {
        protected Dictionary<GoodsType, int> _storage = new();
        private ProductivityCurve _productivityCurve = new();
        private double _productionProgress = 0.0;
        public double CurrentMultiplier { get; private set; } = 1.0;

        public event Action StorageChanged;
        public virtual int ProductionInterval => 600;
        public virtual int MaxStorage => 50;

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
