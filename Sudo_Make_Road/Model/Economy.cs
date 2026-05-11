using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road.Model
{
    public class Economy
    {
        public int CurrentBalance { get; private set; }
        public bool IsSandbox { get; private set; }
        public event EventHandler<int>? BalanceChanged;
        public event Action<Vector<double>, int, bool>? OnTransactionVisualRequested;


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
        public void Spend(int amount, Vector<double> worldPosition)
        {
            CurrentBalance -= amount;
            BalanceChanged?.Invoke(this, CurrentBalance);
            OnTransactionVisualRequested?.Invoke(worldPosition, amount, false);
        }

        public void Earn(int amount, Vector<double> worldPosition)
        {
            CurrentBalance += amount;
            BalanceChanged?.Invoke(this, CurrentBalance);
            OnTransactionVisualRequested?.Invoke(worldPosition, amount, true);
        }

        public void EarnForGoods(GoodsType type, int amount, Vector<double> worldPosition, double multiplier = 1.0)
        {
            double baseValue = GoodsValue.GetValueOrDefault(type, 0) * amount;
            Earn((int)(baseValue * multiplier), worldPosition);
        }

    }
}