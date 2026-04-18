using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Buildings
{
    /// <summary>
    /// Tests for Station.LoadGoods, Station.UnloadGoods, and related Economy earnings.
    /// We avoid Map/Tile by using Station.Initialize() with manually constructed structures.
    /// </summary>
    public class StationTests
    {
        // Helper: create a Station bound to a structure without needing a full Map.
        private static Station MakeStation(IStoreable boundStructure, Economy economy, Vector<int> pos)
        {
            var station = new Station(pos);
            station.Initialize(boundStructure, economy);
            return station;
        }

        // ---------------------------------------------------------------
        // LoadGoods
        // ---------------------------------------------------------------

        [Fact]
        public void LoadGoods_WithSufficientStock_ReturnsTrue()
        {
            var mine = new Mine();
            mine.Produce(); // 1 IronOre
            var economy = new Economy();
            economy.Init(0);
            var station = MakeStation(mine, economy, new Vector<int>(0, 0));

            bool result = station.LoadGoods(GoodsType.IronOre, 1);
            Assert.True(result);
        }

        [Fact]
        public void LoadGoods_WithSufficientStock_RemovesFromStructure()
        {
            var mine = new Mine();
            mine.Produce(); mine.Produce(); // 2 IronOre
            var economy = new Economy();
            economy.Init(0);
            var station = MakeStation(mine, economy, new Vector<int>(0, 0));

            station.LoadGoods(GoodsType.IronOre, 1);
            Assert.Equal(1, mine.GetStock(GoodsType.IronOre));
        }

        [Fact]
        public void LoadGoods_WithInsufficientStock_ReturnsFalse()
        {
            var mine = new Mine(); // empty
            var economy = new Economy();
            economy.Init(0);
            var station = MakeStation(mine, economy, new Vector<int>(0, 0));

            bool result = station.LoadGoods(GoodsType.IronOre, 5);
            Assert.False(result);
        }

        // ---------------------------------------------------------------
        // UnloadGoods – to City
        // ---------------------------------------------------------------

        [Fact]
        public void UnloadGoods_CityAcceptsBread_ReturnsTrue()
        {
            var city = new City(new Vector<int>(0, 0), 5);
            var economy = new Economy();
            economy.Init(0);
            var stationA = MakeStation(new Mine(), economy, new Vector<int>(0, 0));
            var stationB = MakeStation(city, economy, new Vector<int>(3, 0));

            bool ok = stationB.UnloadGoods(GoodsType.Bread, 2, origin: stationA);
            Assert.True(ok);
        }

        [Fact]
        public void UnloadGoods_CityAcceptsBread_EarnsRevenue()
        {
            var city = new City(new Vector<int>(0, 0), 5);
            var economy = new Economy();
            economy.Init(0);
            var stationA = MakeStation(new Mine(), economy, new Vector<int>(0, 0));
            var stationB = MakeStation(city, economy, new Vector<int>(0, 0)); // same pos = multiplier 1.0

            stationB.UnloadGoods(GoodsType.Bread, 2, origin: stationA);

            // Bread base = 20, amount = 2 → 40, multiplier 1.0 (same position)
            Assert.Equal(40, economy.CurrentBalance);
        }

        [Fact]
        public void UnloadGoods_DistanceMultiplier_IncreasesRevenue()
        {
            var city = new City(new Vector<int>(0, 0), 5);
            var economy = new Economy();
            economy.Init(0);

            // Station A at (0,0), Station B at (5,0) → Manhattan dist = 5 → multiplier = 1.5
            var stationA = MakeStation(new Mine(), economy, new Vector<int>(0, 0));
            var stationB = MakeStation(city, economy, new Vector<int>(5, 0));

            stationB.UnloadGoods(GoodsType.Bread, 1, origin: stationA);

            // Bread base = 20 * 1 * 1.5 = 30
            Assert.Equal(30, economy.CurrentBalance);
        }

        [Fact]
        public void UnloadGoods_NoOrigin_EarnsBaseRevenue()
        {
            var city = new City(new Vector<int>(0, 0), 5);
            var economy = new Economy();
            economy.Init(0);
            var station = MakeStation(city, economy, new Vector<int>(0, 0));

            station.UnloadGoods(GoodsType.Bread, 3, origin: null);
            // multiplier = 1.0; Bread = 20 * 3 = 60
            Assert.Equal(60, economy.CurrentBalance);
        }

        [Fact]
        public void UnloadGoods_CityDoesNotWantWood_ReturnsFalse()
        {
            var city = new City(new Vector<int>(0, 0), 5);
            var economy = new Economy();
            economy.Init(0);
            var station = MakeStation(city, economy, new Vector<int>(0, 0));

            bool ok = station.UnloadGoods(GoodsType.Wood, 1);
            Assert.False(ok);
            Assert.Equal(0, economy.CurrentBalance);
        }

        [Fact]
        public void UnloadGoods_ZeroAmount_ReturnsFalse()
        {
            var city = new City(new Vector<int>(0, 0), 5);
            var economy = new Economy();
            economy.Init(0);
            var station = MakeStation(city, economy, new Vector<int>(0, 0));

            bool ok = station.UnloadGoods(GoodsType.Bread, 0);
            Assert.False(ok);
        }

        [Fact]
        public void UnloadGoods_NullBoundStructure_ReturnsFalse()
        {
            var economy = new Economy();
            economy.Init(0);
            var station = new Station(new Vector<int>(0, 0)); // no Initialize

            bool ok = station.UnloadGoods(GoodsType.Bread, 1);
            Assert.False(ok);
        }

        [Fact]
        public void UnloadGoods_ToIronSmelter_WrongGoodsType_ReturnsFalse()
        {
            var smelter = new IronSmelter();
            var economy = new Economy();
            economy.Init(0);
            var station = MakeStation(smelter, economy, new Vector<int>(0, 0));

            bool ok = station.UnloadGoods(GoodsType.Bread, 1);
            Assert.False(ok);
        }

        [Fact]
        public void UnloadGoods_ToIronSmelter_CorrectGoodsType_ReturnsTrue()
        {
            var smelter = new IronSmelter();
            var economy = new Economy();
            economy.Init(0);
            var station = MakeStation(smelter, economy, new Vector<int>(0, 0));

            bool ok = station.UnloadGoods(GoodsType.IronOre, 1);
            Assert.True(ok);
        }

        // ---------------------------------------------------------------
        // GetNeighbourPositions (static utility)
        // ---------------------------------------------------------------

        [Fact]
        public void GetNeighbourPositions_Returns4Neighbours()
        {
            var pos = new Vector<int>(5, 5);
            var neighbours = Station.GetNeighbourPositions(pos);
            Assert.Equal(4, neighbours.Count);
        }

        [Fact]
        public void GetNeighbourPositions_ContainsExpectedTiles()
        {
            var pos = new Vector<int>(3, 3);
            var neighbours = Station.GetNeighbourPositions(pos);

            Assert.Contains(new Vector<int>(3, 2), neighbours); // up
            Assert.Contains(new Vector<int>(3, 4), neighbours); // down
            Assert.Contains(new Vector<int>(2, 3), neighbours); // left
            Assert.Contains(new Vector<int>(4, 3), neighbours); // right
        }

        // ---------------------------------------------------------------
        // DeepCopy
        // ---------------------------------------------------------------

        [Fact]
        public void DeepCopy_ReturnsNewInstance()
        {
            var city = new City(new Vector<int>(0, 0), 5);
            var economy = new Economy();
            economy.Init(0);
            var station = MakeStation(city, economy, new Vector<int>(2, 2));

            var copy = station.DeepCopy();

            Assert.NotSame(station, copy);
            Assert.IsType<Station>(copy);
        }

        [Fact]
        public void DeepCopy_PreservesPosition()
        {
            var city = new City(new Vector<int>(0, 0), 5);
            var economy = new Economy();
            economy.Init(0);
            var station = MakeStation(city, economy, new Vector<int>(7, 3));

            var copy = station.DeepCopy();

            Assert.Equal(station.Position, copy.Position);
        }

        [Fact]
        public void DeepCopy_PreservesBoundStructure()
        {
            var city = new City(new Vector<int>(0, 0), 5);
            var economy = new Economy();
            economy.Init(0);
            var station = MakeStation(city, economy, new Vector<int>(2, 2));

            var copy = station.DeepCopy();

            Assert.Same(city, copy.BoundStructure);
        }
    }
}
