using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Buildings
{
    public class CityTests
    {
        // ---------------------------------------------------------------
        // Construction
        // ---------------------------------------------------------------

        [Fact]
        public void Constructor_WithPopulation_SetsPopulation()
        {
            var city = new City(new Vector<int>(0, 0), 10);
            Assert.Equal(10, city.Population);
        }

        [Fact]
        public void Constructor_WithZeroPopulation_ClampsToOne()
        {
            var city = new City(new Vector<int>(0, 0), 0);
            Assert.Equal(1, city.Population);
        }

        [Fact]
        public void Constructor_WithNegativePopulation_ClampsToOne()
        {
            var city = new City(new Vector<int>(0, 0), -5);
            Assert.Equal(1, city.Population);
        }

        [Fact]
        public void Constructor_WaitingPassengers_IsHalfPopulation()
        {
            var city = new City(new Vector<int>(0, 0), 10);
            Assert.Equal(5, city.WaitingPassengers);
        }

        // ---------------------------------------------------------------
        // WantsGoods
        // ---------------------------------------------------------------

        [Theory]
        [InlineData(GoodsType.People)]
        [InlineData(GoodsType.Bread)]
        [InlineData(GoodsType.Rail)]
        public void WantsGoods_AcceptedTypes_ReturnsTrue(GoodsType type)
        {
            var city = new City(new Vector<int>(0, 0), 5);
            Assert.True(city.WantsGoods(type));
        }

        [Theory]
        [InlineData(GoodsType.Wood)]
        [InlineData(GoodsType.IronOre)]
        [InlineData(GoodsType.Grain)]
        [InlineData(GoodsType.Iron)]
        [InlineData(GoodsType.Paper)]
        public void WantsGoods_RejectedTypes_ReturnsFalse(GoodsType type)
        {
            var city = new City(new Vector<int>(0, 0), 5);
            Assert.False(city.WantsGoods(type));
        }

        // ---------------------------------------------------------------
        // GetStock / TakeGoods (People)
        // ---------------------------------------------------------------

        [Fact]
        public void GetStock_People_ReturnsWaitingPassengers()
        {
            var city = new City(new Vector<int>(0, 0), 10);
            Assert.Equal(city.WaitingPassengers, city.GetStock(GoodsType.People));
        }

        [Fact]
        public void TakeGoods_People_SufficientPassengers_Succeeds()
        {
            var city = new City(new Vector<int>(0, 0), 10); // 5 waiting
            bool result = city.TakeGoods(GoodsType.People, 3);
            Assert.True(result);
            Assert.Equal(2, city.WaitingPassengers);
        }

        [Fact]
        public void TakeGoods_People_InsufficientPassengers_Fails()
        {
            var city = new City(new Vector<int>(0, 0), 4); // 2 waiting
            bool result = city.TakeGoods(GoodsType.People, 5);
            Assert.False(result);
            Assert.Equal(2, city.WaitingPassengers); // unchanged
        }

        [Fact]
        public void TakeGoods_People_ExactAmount_Succeeds()
        {
            var city = new City(new Vector<int>(0, 0), 6); // 3 waiting
            bool result = city.TakeGoods(GoodsType.People, 3);
            Assert.True(result);
            Assert.Equal(0, city.WaitingPassengers);
        }

        // ---------------------------------------------------------------
        // StoreGoods – population growth
        // ---------------------------------------------------------------

        [Fact]
        public void StoreGoods_Bread_AccumulatesGrowthPoints()
        {
            // Bread reward = 10 pts/unit. Need 100 pts for pop growth.
            var city = new City(new Vector<int>(0, 0), 5);
            int initialPop = city.Population;

            // Store 9 Bread → 90 pts, not enough for growth
            city.StoreGoods(GoodsType.Bread, 9);
            Assert.Equal(initialPop, city.Population);

            // Store 1 more → 100 pts, should grow by 1
            city.StoreGoods(GoodsType.Bread, 1);
            Assert.Equal(initialPop + 1, city.Population);
        }

        [Fact]
        public void StoreGoods_Rail_AccumulatesGrowthPoints()
        {
            // Rail reward = 15 pts/unit. 7 units = 105 pts → 1 growth level
            var city = new City(new Vector<int>(0, 0), 5);
            int initialPop = city.Population;

            city.StoreGoods(GoodsType.Rail, 7);
            Assert.Equal(initialPop + 1, city.Population);
        }

        [Fact]
        public void StoreGoods_People_AccumulatesGrowthPoints()
        {
            // People reward = 5 pts/unit. 20 units = 100 pts → 1 level
            var city = new City(new Vector<int>(0, 0), 5);
            int initialPop = city.Population;

            city.StoreGoods(GoodsType.People, 20);
            Assert.Equal(initialPop + 1, city.Population);
        }

        [Fact]
        public void StoreGoods_UnacceptedType_DoesNotGrow()
        {
            var city = new City(new Vector<int>(0, 0), 5);
            int initialPop = city.Population;

            city.StoreGoods(GoodsType.Wood, 1000); // Wood is not accepted
            Assert.Equal(initialPop, city.Population);
        }

        [Fact]
        public void StoreGoods_MultipleGrowthLevelsAtOnce()
        {
            // 200 pts → 2 levels
            var city = new City(new Vector<int>(0, 0), 5);
            int initialPop = city.Population;

            city.StoreGoods(GoodsType.Bread, 20); // 20 * 10 = 200 pts
            Assert.Equal(initialPop + 2, city.Population);
        }

        // ---------------------------------------------------------------
        // GeneratePassengers
        // ---------------------------------------------------------------

        [Fact]
        public void GeneratePassengers_NonIntervalTick_DoesNothing()
        {
            var city = new City(new Vector<int>(0, 0), 10);
            city.TakeGoods(GoodsType.People, city.WaitingPassengers); // drain to 0

            city.GeneratePassengers(1); // Not a multiple of GenerationInterval (60)
            Assert.Equal(0, city.WaitingPassengers);
        }

        [Fact]
        public void GeneratePassengers_ZeroTick_DoesNothing()
        {
            var city = new City(new Vector<int>(0, 0), 10);
            city.TakeGoods(GoodsType.People, city.WaitingPassengers);

            city.GeneratePassengers(0);
            Assert.Equal(0, city.WaitingPassengers);
        }

        [Fact]
        public void GeneratePassengers_AtCap_DoesNotExceedMax()
        {
            var city = new City(new Vector<int>(0, 0), 10); // max = 5
            for (int i = 1; i <= 10; i++)
            {
                city.GeneratePassengers(60 * i);
            }
            Assert.True(city.WaitingPassengers <= city.Population / 2);
        }
    }
}
