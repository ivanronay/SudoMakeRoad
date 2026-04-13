using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.GameObjects.Buildings
{
    public class City : StaticStructure, IStoreable, IInteractive
    {
        public int Population { get; private set; }

        private Dictionary<GoodsType, int> _storage = new Dictionary<GoodsType, int>();
        private Random random = new Random();
        public City(Vector<int> position, int population) : base(position)
        {
            Population = population;
        }
        public City() : base() { Population = random.Next(9); }


        // Maybe ezek a metódusok kiszervezhetők egy Storage osztályba?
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
            return true;
        }
        public void StoreGoods(GoodsType type, int amount)
        {
            _storage[type] = _storage.GetValueOrDefault(type, 0) + amount;
        }

        public void Interact()
        {
            throw new NotImplementedException();
        }
    }
}
