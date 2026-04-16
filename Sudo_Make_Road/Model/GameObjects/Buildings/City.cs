using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.GameObjects.Buildings
{
    public class City : Structure, IInteractive, IStoreable, IGoodsDemander
    {
        public int Population { get; private set; }
        public int WaitingPassengers { get; private set; }

        private Dictionary<GoodsType, int> _storage = new Dictionary<GoodsType, int>();
        private Random random = new Random();
        public City(Vector<int> position, int population) : base(position)
        {
            Population = population;
            WaitingPassengers = population / 2;
        }
        public City() : base()
        {
            Population = random.Next(15);
            WaitingPassengers = Population / 2;
        }

        public bool WantsGoods(GoodsType type) => type == GoodsType.People;


        // Maybe ezek a metódusok kiszervezhetők egy Storage osztályba?
        public int GetStock(GoodsType type)
        {
            if (type == GoodsType.People)
            {
                return WaitingPassengers;
            }
            return _storage.GetValueOrDefault(type, 0);
        }

        public bool TakeGoods(GoodsType type, int amount)
        {
            if (type == GoodsType.People)
            {
                if (WaitingPassengers < amount)
                {
                    return false;
                }
                WaitingPassengers -= amount;
                Population -= amount; // Az emberek elhagyták a várost
                return true;
            }
            _storage[type] -= amount;
            return true;
        }
        public void StoreGoods(GoodsType type, int amount)
        {
            if (type == GoodsType.People)
            {
                Population += amount; // Az emberek megérkeztek a városba
            }
        }

        public void GeneratePassengers()
        {
            int maxWaiting = Population / 2; // vagy pl. Population / 2

            if (WaitingPassengers >= maxWaiting)
                return;

            int newPassengers = random.Next(0, 3); // 0–2 új utas

            WaitingPassengers = Math.Min(
                WaitingPassengers + newPassengers,
                maxWaiting
            );
        }
    }
}
