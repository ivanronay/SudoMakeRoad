using MessagePack;
using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road.Model
{
    [MessagePackObject(AllowPrivate = true)]
    public partial class Economy
    {
        [Key(0)]
        public int CurrentBalance { get; private set; }
        [Key(1)]
        public bool IsSandbox { get; private set; }
        public event EventHandler<int>? BalanceChanged;


        private static readonly Dictionary<GoodsType, int> GoodsValue = new()
        {
            {GoodsType.Wood, 10 },
            {GoodsType.Paper, 25 },
            {GoodsType.IronOre, 15 },
            {GoodsType.Iron, 30 },
            {GoodsType.Rail, 50 },
            {GoodsType.Grain, 10 },
            {GoodsType.Bread, 20 },
            {GoodsType.People, 15 },
        };
        public void Init(int startingBalance, bool isSandbox = false)
        {
            IsSandbox = isSandbox;
            CurrentBalance = isSandbox ? 999999 : startingBalance;
            BalanceChanged?.Invoke(this, CurrentBalance);
        }
        public void Spend(int price)
        {
            CurrentBalance -= price;
            BalanceChanged?.Invoke(this, CurrentBalance);
        }

        public void Earn(int amount)
        {
            CurrentBalance += amount;
            BalanceChanged?.Invoke(this, CurrentBalance);
        }

        public void EarnForGoods(GoodsType type, int amount, double multiplier = 1.0)
        {
            double baseValue = GoodsValue.GetValueOrDefault(type, 0) * amount;
            Earn((int)(baseValue * multiplier));
        }

    }
}