using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road_UnitTests.Model
{
    public class EconomyTests
    {
        // ---------------------------------------------------------------
        // Init
        // ---------------------------------------------------------------

        [Fact]
        public void Init_SetsStartingBalance()
        {
            var economy = new Economy();
            economy.Init(5000);
            Assert.Equal(5000, economy.CurrentBalance);
        }

        [Fact]
        public void Init_SandboxMode_SetsLargeBalance()
        {
            var economy = new Economy();
            economy.Init(100, isSandbox: true);
            Assert.Equal(999999, economy.CurrentBalance);
            Assert.True(economy.IsSandbox);
        }

        [Fact]
        public void Init_NormalMode_IsSandboxFalse()
        {
            var economy = new Economy();
            economy.Init(1000);
            Assert.False(economy.IsSandbox);
        }

        // ---------------------------------------------------------------
        // Spend
        // ---------------------------------------------------------------

        [Fact]
        public void Spend_DecreasesBalance()
        {
            var economy = new Economy();
            economy.Init(1000);
            economy.Spend(300, new(0,0));
            Assert.Equal(700, economy.CurrentBalance);
        }

        [Fact]
        public void Spend_AllowsNegativeBalance()
        {
            var economy = new Economy();
            economy.Init(100);
            economy.Spend(200, new(0,0));
            Assert.Equal(-100, economy.CurrentBalance);
        }

        [Fact]
        public void Spend_FiresBalanceChangedEvent()
        {
            var economy = new Economy();
            economy.Init(1000);

            int? received = null;
            economy.BalanceChanged += (_, val) => received = val;

            economy.Spend(400, new(0,0));

            Assert.Equal(600, received);
        }

        // ---------------------------------------------------------------
        // Earn
        // ---------------------------------------------------------------

        [Fact]
        public void Earn_IncreasesBalance()
        {
            var economy = new Economy();
            economy.Init(500);
            economy.Earn(250, new(0,0));
            Assert.Equal(750, economy.CurrentBalance);
        }

        [Fact]
        public void Earn_FiresBalanceChangedEvent()
        {
            var economy = new Economy();
            economy.Init(0);

            int? received = null;
            economy.BalanceChanged += (_, val) => received = val;

            economy.Earn(100, new(0,0));

            Assert.Equal(100, received);
        }

        // ---------------------------------------------------------------
        // EarnForGoods
        // ---------------------------------------------------------------

        [Fact]
        public void EarnForGoods_Wood_UsesCorrectBaseValue()
        {
            // Wood base value = 10; amount = 3 => 30
            var economy = new Economy();
            economy.Init(0);
            economy.EarnForGoods(GoodsType.Wood, 3, new(0,0));
            Assert.Equal(30, economy.CurrentBalance);
        }

        [Fact]
        public void EarnForGoods_People_UsesCorrectBaseValue()
        {
            // People base value = 15; amount = 2 => 30
            var economy = new Economy();
            economy.Init(0);
            economy.EarnForGoods(GoodsType.People, 2, new(0,0));
            Assert.Equal(30, economy.CurrentBalance);
        }

        [Fact]
        public void EarnForGoods_WithMultiplier_ScalesCorrectly()
        {
            // Bread base = 20; amount = 5; multiplier = 2.0 => 200
            var economy = new Economy();
            economy.Init(0);
            economy.EarnForGoods(GoodsType.Bread, 5, new(0, 0), multiplier: 2.0);
            Assert.Equal(200, economy.CurrentBalance);
        }

        [Fact]
        public void EarnForGoods_Rail_UsesCorrectBaseValue()
        {
            // Rail base value = 50; amount = 1 => 50
            var economy = new Economy();
            economy.Init(0);
            economy.EarnForGoods(GoodsType.Rail, 1, new(0,0));
            Assert.Equal(50, economy.CurrentBalance);
        }

        [Fact]
        public void EarnForGoods_UnknownGoodsType_EarnsNothing()
        {
            // (int)999 is not in the dictionary; should earn 0
            var economy = new Economy();
            economy.Init(100);
            economy.EarnForGoods((GoodsType)999, 10, new(0,0));
            Assert.Equal(100, economy.CurrentBalance);
        }

        // ---------------------------------------------------------------
        // Spend then Earn sequence
        // ---------------------------------------------------------------

        [Fact]
        public void SpendThenEarn_ResultsInCorrectBalance()
        {
            var economy = new Economy();
            economy.Init(1000);
            economy.Spend(600, new(0,0));
            economy.Earn(200, new(0,0));
            Assert.Equal(600, economy.CurrentBalance);
        }
    }
}
