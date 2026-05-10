using MessagePack;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.GameObjects.Buildings
{
    [MessagePackObject(AllowPrivate = true)]
    public partial class City : Structure, IInteractive, IStoreable, IGoodsDemander
    {
        [Key(0)]
        public int Population { get; private set; }
        [Key(1)]
        public int WaitingPassengers { get; private set; }
        [Key(2)]
        private Dictionary<GoodsType, int> _storage = new Dictionary<GoodsType, int>();
        [IgnoreMember]
        private Random _rng;

        // A város fejlődéséhez szükséges pontok. Amikor eléri a limitet, nő egyet a population.
        [Key(3)]
        private double _growthPoints = 0;
        [IgnoreMember]
        private const double POINTS_PER_POPULATION_GROWTH = 100.0;
        public event Action StorageChanged;
        public City(Vector<int> position, int population) : base(position)
        {
            _rng = new Random();
            Population = population <= 0 ? 1 : population;
            WaitingPassengers = Population / 2;
        }

        public City(Random rng) : base()
        {
            _rng = rng;
            Population = _rng.Next(1, 15); // minimum 1
            WaitingPassengers = Population / 2;
        }

        public City() : base()
        {
            _rng = new Random();
            Population = _rng.Next(1, 15); // minimum 1
            WaitingPassengers = Population / 2;
        }

        private static readonly Dictionary<GoodsType, int> AcceptedGoodsRewards = new()
        {
            { GoodsType.People, 5 },
            { GoodsType.Bread, 10 },
            { GoodsType.Rail, 15 }
        };

        public bool WantsGoods(GoodsType type) => AcceptedGoodsRewards.ContainsKey(type);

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
                // A Population már nem csökken. Az utasok csak "ingázók", megvan az állandó otthonuk.
                return true;
            }
            _storage[type] -= amount;
            StorageChanged?.Invoke();
            return true;
        }
        public void StoreGoods(GoodsType type, int amount)
        {
            if (AcceptedGoodsRewards.TryGetValue(type, out int rewardPerUnit))
            {
                _growthPoints += amount * rewardPerUnit;

                // Amíg ki tud tölteni egy szintet, növelje a City population-t
                while (_growthPoints >= POINTS_PER_POPULATION_GROWTH)
                {
                    Population++;
                    _growthPoints -= POINTS_PER_POPULATION_GROWTH;
                }
            }
        }

        [IgnoreMember]
        public int GenerationInterval => 60; // kb. 1 másodperc (60 FPS mellett)

        public void GeneratePassengers(int elapsedTick)
        {
            if (elapsedTick <= 0 || elapsedTick % GenerationInterval != 0)
                return;

            int maxWaiting = Population / 2;

            if (WaitingPassengers >= maxWaiting)
                return;

            int newPassengers = _rng.Next(0, 3); // 0–2 új utas

            WaitingPassengers = Math.Min(
                WaitingPassengers + newPassengers,
                maxWaiting
            );
            StorageChanged?.Invoke();
        }
    }
}
