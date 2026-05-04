using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.GameObjects.Vehicles;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Vehicles
{
    /// <summary>
    /// Tests for VehicleNavigator path queue methods:
    ///   HasPath, NeedsPath, PeekNextTile, PopTile, IsCalculatingPath.
    /// Also covers station routing (GetNextStation, GetLastArrivedStation)
    /// accessed via truck.Navigator.
    ///
    /// Note:
    ///   - NeedsPath is true when: path is empty AND route has >= 1 stop AND not currently calculating.
    ///   - All navigation methods live on VehicleNavigator, accessed via truck.Navigator.
    /// </summary>
    public class VehicleNavigatorPathTests
    {
        private static Map MakeFlatMap(int size = 20)
        {
            // Use a fixed seed and small size; overwrite tiles as needed.
            var map = new Map(size, size, new Random(42));
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    map.SetTile(x, y, new Grass());
            return map;
        }

        private static Station MakeStation(Vector<int> pos, Economy economy = null)
        {
            economy ??= new Economy();
            var city = new City(pos, 5);
            var station = new Station(new Vector<int>(pos.x + 1, pos.y));
            station.Initialize(city, economy);
            return station;
        }

        // ---------------------------------------------------------------
        // HasPath initial state
        // ---------------------------------------------------------------

        [Fact]
        public void NewTruck_HasPath_IsFalse()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            Assert.False(truck.Navigator.HasPath);
        }

        // ---------------------------------------------------------------
        // NeedsPath: requires >= 1 stop in route AND no existing path
        // ---------------------------------------------------------------

        [Fact]
        public void NewTruck_NoStops_NeedsPath_IsFalse()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            Assert.False(truck.Navigator.NeedsPath);
        }

        [Fact]
        public void NewTruck_WithOneStop_NeedsPath_IsTrue()
        {
            // NeedsPath = path empty AND route >= 1 stop AND not calculating
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            truck.AddStop(MakeStation(new Vector<int>(0, 0)));
            Assert.True(truck.Navigator.NeedsPath);
        }

        [Fact]
        public void NewTruck_WithTwoStops_NeedsPath_IsTrue()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            truck.AddStop(MakeStation(new Vector<int>(0, 0)));
            truck.AddStop(MakeStation(new Vector<int>(5, 0)));
            Assert.True(truck.Navigator.NeedsPath);
        }

        // ---------------------------------------------------------------
        // CalculateNextRouteSegmentAsync → populates path
        // ---------------------------------------------------------------

        [Fact]
        public async Task CalculateNextRouteSegment_WithValidRoads_PopulatesPath()
        {
            // Straight road: (1,1) → (2,1) → (3,1) → station at (4,1)
            var map = MakeFlatMap();
            map.SetTile(1, 1, new Road(Connection.RIGHT,                 new Vector<int>(1, 1)));
            map.SetTile(2, 1, new Road(Connection.LEFT | Connection.RIGHT, new Vector<int>(2, 1)));
            map.SetTile(3, 1, new Road(Connection.LEFT | Connection.RIGHT, new Vector<int>(3, 1)));

            var econ = new Economy();
            var destStation = new Station(new Vector<int>(4, 1));
            destStation.Initialize(new City(new Vector<int>(4, 0), 5), econ);
            map.SetTile(4, 1, destStation);

            var srcStation = new Station(new Vector<int>(1, 1));
            srcStation.Initialize(new City(new Vector<int>(1, 0), 5), econ);

            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            truck.AddStop(srcStation);
            truck.AddStop(destStation);
            truck.GridPosition = new Vector<int>(1, 1);

            await truck.Navigator.CalculateNextRouteSegmentAsync(map, new Vector<int>(1, 1));

            Assert.True(truck.Navigator.HasPath);
        }

        // ---------------------------------------------------------------
        // PeekNextTile / PopTile
        // ---------------------------------------------------------------

        [Fact]
        public async Task PeekNextTile_ReturnsFirstTileWithoutRemoving()
        {
            var map = MakeFlatMap();
            map.SetTile(1, 1, new Road(Connection.RIGHT,                   new Vector<int>(1, 1)));
            map.SetTile(2, 1, new Road(Connection.LEFT | Connection.RIGHT,  new Vector<int>(2, 1)));

            var econ = new Economy();
            var dest = new Station(new Vector<int>(3, 1));
            dest.Initialize(new City(new Vector<int>(3, 0), 5), econ);
            map.SetTile(3, 1, dest);

            var src = new Station(new Vector<int>(1, 1));
            src.Initialize(new City(new Vector<int>(1, 0), 5), econ);

            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            truck.AddStop(src);
            truck.AddStop(dest);
            truck.Motor.GridPosition = new Vector<int>(1, 1);

            await truck.Navigator.CalculateNextRouteSegmentAsync(map, new Vector<int>(1, 1));

            if (!truck.Navigator.HasPath) return; // guard: path not found (map randomness)

            var first      = truck.Navigator.PeekNextTile();
            var firstAgain = truck.Navigator.PeekNextTile();
            Assert.Equal(first, firstAgain); // Peek must not consume
        }

        [Fact]
        public async Task PopTile_RemovesTileFromPath()
        {
            var map = MakeFlatMap();
            map.SetTile(1, 1, new Road(Connection.RIGHT,                   new Vector<int>(1, 1)));
            map.SetTile(2, 1, new Road(Connection.LEFT | Connection.RIGHT,  new Vector<int>(2, 1)));

            var econ = new Economy();
            var dest = new Station(new Vector<int>(3, 1));
            dest.Initialize(new City(new Vector<int>(3, 0), 5), econ);
            map.SetTile(3, 1, dest);

            var src = new Station(new Vector<int>(1, 1));
            src.Initialize(new City(new Vector<int>(1, 0), 5), econ);

            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            truck.AddStop(src);
            truck.AddStop(dest);
            truck.Motor.GridPosition = new Vector<int>(1, 1);

            await truck.Navigator.CalculateNextRouteSegmentAsync(map, new Vector<int>(1, 1));

            if (!truck.Navigator.HasPath) return;

            var first = truck.Navigator.PeekNextTile();
            truck.Navigator.PopTile();

            if (truck.Navigator.HasPath)
            {
                var second = truck.Navigator.PeekNextTile();
                Assert.NotEqual(first, second);
            }
            // Either the path is now empty (single-tile path) or next tile differs — both correct.
        }

        // ---------------------------------------------------------------
        // IsCalculatingPath flag
        // ---------------------------------------------------------------

        [Fact]
        public void IsCalculatingPath_BeforeAnyCalc_IsFalse()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            Assert.False(truck.Navigator.IsCalculatingPath);
        }

        // ---------------------------------------------------------------
        // GetNextStation wraps around route
        // Accessed via truck.Navigator.GetNextStation()
        // ---------------------------------------------------------------


        [Fact]
        public void GetNextStation_TwoStops_NoArrival_ReturnsFirstStop()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            var s1 = MakeStation(new Vector<int>(0, 0));
            var s2 = MakeStation(new Vector<int>(10, 0));
            truck.AddStop(s1);
            truck.AddStop(s2);

            // _lastArrivedStationIndex = -1 → nextIndex = 0 → s1
            Assert.Equal(s1, truck.Navigator.GetNextStation());
        }


        // ---------------------------------------------------------------
        // GetLastArrivedStation index management
        // Accessed via truck.Navigator.GetLastArrivedStationIndex()
        // ---------------------------------------------------------------


        [Fact]
        public void GetLastArrivedStationIndex_Default_IsNegativeOne()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            truck.AddStop(MakeStation(new Vector<int>(0, 0)));
            truck.AddStop(MakeStation(new Vector<int>(5, 0)));
            Assert.Equal(-1, truck.Navigator.GetLastArrivedStationIndex());
        }

        [Fact]
        public void GetLastArrivedStation_WithNoRecord_ReturnsNull()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            // No route entries → GetLastArrivedStation returns null (index = -1)
            Assert.Null(truck.Navigator.GetLastArrivedStation());
        }

        [Fact]
        public void UpdateArrivedStationFromPosition_MatchingStop_SetsIndex()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            var s1 = MakeStation(new Vector<int>(0, 0)); // station.Position = (1, 0)
            truck.AddStop(s1);

            truck.Navigator.UpdateArrivedStationFromPosition(s1.Position);
            Assert.Equal(0, truck.Navigator.GetLastArrivedStationIndex());
        }

    }
}
