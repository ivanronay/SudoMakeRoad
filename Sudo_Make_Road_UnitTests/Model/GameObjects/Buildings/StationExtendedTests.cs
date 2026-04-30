using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Buildings
{
    /// <summary>
    /// Extended tests for Station:
    ///   - LoadGoods (happy path, insufficient stock, wrong type)
    ///   - UnloadGoods (happy path, zero amount, null BoundStructure, WantsGoods=false,
    ///                  distance multiplier effect on economy)
    ///   - CostOfPlacement
    ///   - DeepCopy
    ///   - GetNeighbourPositions (static helper)
    /// </summary>
    public class StationExtendedTests
    {
        // ---------------------------------------------------------------
        // Helpers
        // ---------------------------------------------------------------

        private static (Station station, City city, Economy economy) MakeCityStation(
            Vector<int> stationPos, int population = 10)
        {
            var economy = new Economy();
            economy.Init(0);
            var city = new City(new Vector<int>(stationPos.x, stationPos.y + 1), population);
            var station = new Station(stationPos);
            station.Initialize(city, economy);
            return (station, city, economy);
        }

        private static (Station station, Bakery bakery, Economy economy) MakeBakeryStation()
        {
            var economy = new Economy();
            economy.Init(0);
            var bakery = new Bakery();
            var station = new Station(new Vector<int>(0, 0));
            station.Initialize(bakery, economy);
            return (station, bakery, economy);
        }

        // ---------------------------------------------------------------
        // LoadGoods
        // ---------------------------------------------------------------

        [Fact]
        public void LoadGoods_SufficientStock_ReturnsTrue()
        {
            var (station, city, _) = MakeCityStation(new Vector<int>(0, 0), population: 10);
            // 10 pop → 5 waiting passengers

            bool result = station.LoadGoods(GoodsType.People, 3);

            Assert.True(result);
            Assert.Equal(2, city.WaitingPassengers); // 5 - 3
        }

        [Fact]
        public void LoadGoods_InsufficientStock_ReturnsFalse()
        {
            var (station, city, _) = MakeCityStation(new Vector<int>(0, 0), population: 2);
            // 2 pop → 1 waiting

            bool result = station.LoadGoods(GoodsType.People, 5);

            Assert.False(result);
            Assert.Equal(1, city.WaitingPassengers); // unchanged
        }

        [Fact]
        public void LoadGoods_ExactStock_ReturnsTrueAndDrainsToZero()
        {
            var (station, city, _) = MakeCityStation(new Vector<int>(0, 0), population: 6);
            // 6 pop → 3 waiting

            bool result = station.LoadGoods(GoodsType.People, 3);

            Assert.True(result);
            Assert.Equal(0, city.WaitingPassengers);
        }

        [Fact]
        public void LoadGoods_IndustrialBuilding_TakesGoods()
        {
            var (station, bakery, _) = MakeBakeryStation();
            // Bread-et tesztelünk: előbb tegyünk bele
            bakery.StoreGoods(GoodsType.Grain, 5);
            bakery.Produce(); // 1 Bread-et termel
            
            bool result = station.LoadGoods(GoodsType.Bread, 1);
            
            Assert.True(result);
            Assert.Equal(0, bakery.GetStock(GoodsType.Bread));
        }

        // ---------------------------------------------------------------
        // UnloadGoods — happy path
        // ---------------------------------------------------------------

        [Fact]
        public void UnloadGoods_People_ToCity_ReturnsTrue()
        {
            var (station, city, economy) = MakeCityStation(new Vector<int>(0, 0), population: 4);
            // Feltöltjük: van hely (max = pop/2 = 2; jelenlegi = 2 → drain first)
            city.TakeGoods(GoodsType.People, city.WaitingPassengers); // 0 passenger

            bool result = station.UnloadGoods(GoodsType.People, 2);

            Assert.True(result);
        }

        [Fact]
        public void UnloadGoods_Bread_ToCity_IncreasesEconomy()
        {
            var economy = new Economy();
            economy.Init(0);
            var city = new City(new Vector<int>(0, 1), 5);
            var station = new Station(new Vector<int>(0, 0));
            station.Initialize(city, economy);

            bool result = station.UnloadGoods(GoodsType.Bread, 2);

            Assert.True(result);
            // Bread base value = 20; 2 units × 20 × 1.0 multiplier = 40
            Assert.Equal(40, economy.CurrentBalance);
        }

        [Fact]
        public void UnloadGoods_Rail_ToCity_IncreasesEconomy()
        {
            var economy = new Economy();
            economy.Init(0);
            var city = new City(new Vector<int>(0, 1), 5);
            var station = new Station(new Vector<int>(0, 0));
            station.Initialize(city, economy);

            station.UnloadGoods(GoodsType.Rail, 1);

            // Rail base value = 50; 1 unit × 50 × 1.0 = 50
            Assert.Equal(50, economy.CurrentBalance);
        }

        // ---------------------------------------------------------------
        // UnloadGoods — távolság szorzó
        // ---------------------------------------------------------------

        [Fact]
        public void UnloadGoods_WithOriginFarAway_MultiplierIncreasesRevenue()
        {
            var economy = new Economy();
            economy.Init(0);
            var city = new City(new Vector<int>(0, 1), 5);
            var destStation = new Station(new Vector<int>(0, 0));
            destStation.Initialize(city, economy);

            // Origin 10 tile Manhattan-távolságra → multiplier = 1.0 + 10*0.1 = 2.0
            var originStation = new Station(new Vector<int>(0, 10));
            originStation.Initialize(city, economy);

            destStation.UnloadGoods(GoodsType.Bread, 1, originStation);

            // Bread = 20; multiplier = 1.0 + 10*0.1 = 2.0 → 40
            Assert.Equal(40, economy.CurrentBalance);
        }

        [Fact]
        public void UnloadGoods_SamePositionAsOrigin_MultiplierIsOne()
        {
            var economy = new Economy();
            economy.Init(0);
            var city = new City(new Vector<int>(0, 1), 5);
            var station = new Station(new Vector<int>(0, 0));
            station.Initialize(city, economy);

            // origin == destination → dist = 0 → multiplier = 1.0
            station.UnloadGoods(GoodsType.Bread, 1, station);

            // Bread = 20; 1.0 × 20 = 20
            Assert.Equal(20, economy.CurrentBalance);
        }

        [Fact]
        public void UnloadGoods_NullOrigin_MultiplierIsOne()
        {
            var economy = new Economy();
            economy.Init(0);
            var city = new City(new Vector<int>(0, 1), 5);
            var station = new Station(new Vector<int>(0, 0));
            station.Initialize(city, economy);

            station.UnloadGoods(GoodsType.Bread, 1, null);

            Assert.Equal(20, economy.CurrentBalance);
        }

        // ---------------------------------------------------------------
        // UnloadGoods — guard paths
        // ---------------------------------------------------------------

        [Fact]
        public void UnloadGoods_ZeroAmount_ReturnsFalse()
        {
            var (station, _, _) = MakeCityStation(new Vector<int>(0, 0));
            bool result = station.UnloadGoods(GoodsType.People, 0);
            Assert.False(result);
        }

        [Fact]
        public void UnloadGoods_NegativeAmount_ReturnsFalse()
        {
            var (station, _, _) = MakeCityStation(new Vector<int>(0, 0));
            bool result = station.UnloadGoods(GoodsType.People, -1);
            Assert.False(result);
        }

        [Fact]
        public void UnloadGoods_TypeNotWanted_ReturnsFalse()
        {
            var (station, _, _) = MakeCityStation(new Vector<int>(0, 0));
            // City nem fogad el Wood-ot
            bool result = station.UnloadGoods(GoodsType.Wood, 5);
            Assert.False(result);
        }

        [Fact]
        public void UnloadGoods_NullBoundStructure_ReturnsFalse()
        {
            // Uniniciált station (nincs BoundStructure)
            var station = new Station(new Vector<int>(0, 0));
            bool result = station.UnloadGoods(GoodsType.People, 1);
            Assert.False(result);
        }

        [Fact]
        public void UnloadGoods_BoundStructureNotDemander_ReturnsFalse()
        {
            // Farm nem IGoodsDemander
            var economy = new Economy();
            economy.Init(0);
            var farm = new Farm();
            var station = new Station(new Vector<int>(0, 0));
            station.Initialize(farm, economy);

            bool result = station.UnloadGoods(GoodsType.Grain, 1);

            Assert.False(result);
        }

        // ---------------------------------------------------------------
        // CostOfPlacement
        // ---------------------------------------------------------------

        [Fact]
        public void CostOfPlacement_ReturnsOneHundred()
        {
            var station = new Station(new Vector<int>(0, 0));
            var map = new Sudo_Make_Road.Model.MapRelated.Map(20, 20, new Random(42));
            Assert.Equal(100, station.CostOfPlacement(new Vector<int>(0, 0), map));
        }

        // ---------------------------------------------------------------
        // DeepCopy
        // ---------------------------------------------------------------

        [Fact]
        public void DeepCopy_ReturnsNewInstance()
        {
            var (station, _, _) = MakeCityStation(new Vector<int>(3, 3));
            var copy = station.DeepCopy();
            Assert.NotSame(station, copy);
            Assert.IsType<Station>(copy);
        }

        [Fact]
        public void DeepCopy_PreservesPosition()
        {
            var pos = new Vector<int>(5, 7);
            var (station, _, _) = MakeCityStation(pos);
            var copy = station.DeepCopy();
            Assert.Equal(pos, copy.Position);
        }

        [Fact]
        public void DeepCopy_PreservesBoundStructure()
        {
            var (station, city, _) = MakeCityStation(new Vector<int>(0, 0));
            var copy = station.DeepCopy();
            Assert.Same(city, copy.BoundStructure); // shallow copy of reference
        }

        // ---------------------------------------------------------------
        // GetNeighbourPositions (static)
        // ---------------------------------------------------------------

        [Fact]
        public void GetNeighbourPositions_ReturnsFourNeighbours()
        {
            var pos = new Vector<int>(5, 5);
            var neighbours = Station.GetNeighbourPositions(pos);
            Assert.Equal(4, neighbours.Count);
        }

        [Fact]
        public void GetNeighbourPositions_ContainsAllFourCardinalDirections()
        {
            var pos = new Vector<int>(5, 5);
            var n = Station.GetNeighbourPositions(pos);

            Assert.Contains(new Vector<int>(5, 4), n); // UP
            Assert.Contains(new Vector<int>(5, 6), n); // DOWN
            Assert.Contains(new Vector<int>(4, 5), n); // LEFT
            Assert.Contains(new Vector<int>(6, 5), n); // RIGHT
        }

        [Fact]
        public void GetNeighbourPositions_Origin_ReturnsCorrectOffsets()
        {
            var n = Station.GetNeighbourPositions(new Vector<int>(0, 0));
            Assert.Contains(new Vector<int>(0, -1), n);
            Assert.Contains(new Vector<int>(0,  1), n);
            Assert.Contains(new Vector<int>(-1, 0), n);
            Assert.Contains(new Vector<int>(1,  0), n);
        }

        // ---------------------------------------------------------------
        // Initialize (frissen hozzáadott state)
        // ---------------------------------------------------------------

        [Fact]
        public void Initialize_SetsBoundStructure()
        {
            var station = new Station();
            var city = new City(new Vector<int>(0, 0), 5);
            var economy = new Economy();
            economy.Init(0);

            station.Initialize(city, economy);

            Assert.Same(city, station.BoundStructure);
        }

        [Fact]
        public void Initialize_CanBeCalledTwice_OverwritesBoundStructure()
        {
            var station = new Station();
            var economy = new Economy();
            economy.Init(0);

            var cityA = new City(new Vector<int>(0, 0), 5);
            var cityB = new City(new Vector<int>(1, 0), 8);

            station.Initialize(cityA, economy);
            station.Initialize(cityB, economy);

            Assert.Same(cityB, station.BoundStructure);
        }
    }
}
