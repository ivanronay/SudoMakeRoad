using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model
{
    public class Economy
    {
        public int CurrentBalance { get; private set; }
        public event EventHandler<int>? BalanceChanged;

        public void Init(int startingBalance)
        {
            CurrentBalance = startingBalance;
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

    }
}