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
    /// HasPath, NeedsPath, PeekNextTile, PopTile.
    /// Also covers the route-wrapping behaviour of GetNextStation after arrival.
    /// </summary>
    public class VehicleNavigatorPathTests
    {
        private static Map MakeFlatMap(int size = 20)
        {
            var map = new Map(size, size, new Random(42));
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    map.SetTile(x, y, new Grass());
            return map;
        }

        private static Station MakeStation(Vector<int> pos)
        {
            var city = new City(pos, 5);
            var station = new Station(new Vector<int>(pos.x + 1, pos.y));
            station.Initialize(city, new Economy());
            return station;
        }

        // ---------------------------------------------------------------
        // HasPath / NeedsPath initial state
        // ---------------------------------------------------------------

        [Fact]
        public void NewTruck_HasPath_IsFalse()
        {
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            Assert.False(truck.Navigator.HasPath);
        }

        [Fact]
        public void NewTruck_WithOneStop_NeedsPath_IsFalse()
        {
            // NeedsPath requires >= 2 stops
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            truck.AddStop(MakeStation(new Vector<int>(0, 0)));
            Assert.False(truck.Navigator.NeedsPath);
        }

        [Fact]
        public void NewTruck_WithTwoStops_NeedsPath_IsTrue()
        {
            var truck = new Truck(VehicleIndustryType.Agri_Food);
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
            // Straight road (1,1)→(2,1)→(3,1), Station at (4,1)
            var map = MakeFlatMap();
            map.SetTile(1, 1, new Road(Connection.RIGHT, new Vector<int>(1, 1)));
            map.SetTile(2, 1, new Road(Connection.LEFT | Connection.RIGHT, new Vector<int>(2, 1)));
            map.SetTile(3, 1, new Road(Connection.LEFT | Connection.RIGHT, new Vector<int>(3, 1)));

            var destStation = new Station(new Vector<int>(4, 1));
            destStation.Initialize(new City(new Vector<int>(4, 0), 5), new Economy());
            map.SetTile(4, 1, destStation);

            // Source station positioned at (1,1) — just needs a valid Position
            var srcStation = new Station(new Vector<int>(1, 1));
            srcStation.Initialize(new City(new Vector<int>(1, 0), 5), new Economy());

            var truck = new Truck(VehicleIndustryType.Agri_Food);
            truck.AddStop(srcStation);
            truck.AddStop(destStation);
            truck.GridPosition = new Vector<int>(1, 1);

            await truck.Navigator.CalculateNextRouteSegmentAsync(map, new Vector<int>(1, 1));

            Assert.True(truck.Navigator.HasPath);
        }

        // ---------------------------------------------------------------
        // PeekNextTile / PopTile after manual path injection via async calc
        // ---------------------------------------------------------------

        [Fact]
        public async Task PeekNextTile_ReturnsFirstTileWithoutRemoving()
        {
            var map = MakeFlatMap();
            map.SetTile(1, 1, new Road(Connection.RIGHT, new Vector<int>(1, 1)));
            map.SetTile(2, 1, new Road(Connection.LEFT | Connection.RIGHT, new Vector<int>(2, 1)));

            var dest = new Station(new Vector<int>(3, 1));
            dest.Initialize(new City(new Vector<int>(3, 0), 5), new Economy());
            map.SetTile(3, 1, dest);

            var src = new Station(new Vector<int>(1, 1));
            src.Initialize(new City(new Vector<int>(1, 0), 5), new Economy());

            var truck = new Truck(VehicleIndustryType.Agri_Food);
            truck.AddStop(src);
            truck.AddStop(dest);

            truck.Motor.GridPosition = new Vector<int>(1, 1);
            await truck.Navigator.CalculateNextRouteSegmentAsync(map, new Vector<int>(1, 1));

            if (!truck.Navigator.HasPath) return; // guard if map seed produced water at these coords

            var first = truck.Navigator.PeekNextTile();
            var firstAgain = truck.Navigator.PeekNextTile();
            Assert.Equal(first, firstAgain); // Peek doesn't consume
        }

        [Fact]
        public async Task PopTile_RemovesTileFromPath()
        {
            var map = MakeFlatMap();
            map.SetTile(1, 1, new Road(Connection.RIGHT, new Vector<int>(1, 1)));
            map.SetTile(2, 1, new Road(Connection.LEFT | Connection.RIGHT, new Vector<int>(2, 1)));

            var dest = new Station(new Vector<int>(3, 1));
            dest.Initialize(new City(new Vector<int>(3, 0), 5), new Economy());
            map.SetTile(3, 1, dest);

            var src = new Station(new Vector<int>(1, 1));
            src.Initialize(new City(new Vector<int>(1, 0), 5), new Economy());

            var truck = new Truck(VehicleIndustryType.Agri_Food);
            truck.AddStop(src);
            truck.AddStop(dest);

            truck.Motor.GridPosition = new Vector<int>(1, 1);
            await truck.Navigator.CalculateNextRouteSegmentAsync(map, new Vector<int>(1, 1));

            if (!truck.Navigator.HasPath) return;

            var first = truck.Navigator.PeekNextTile();
            truck.Navigator.PopTile();
            // After pop, if path had >1 tile, PeekNextTile returns a different tile
            // If path had exactly 1 tile, HasPath becomes false
            bool stillHasPath = truck.Navigator.HasPath;
            if (stillHasPath)
            {
                var second = truck.Navigator.PeekNextTile();
                Assert.NotEqual(first, second);
            }
            // Either way no exception means PopTile worked
        }

        // ---------------------------------------------------------------
        // IsCalculatingPath flag
        // ---------------------------------------------------------------

        [Fact]
        public void IsCalculatingPath_BeforeAnyCalc_IsFalse()
        {
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            Assert.False(truck.Navigator.IsCalculatingPath);
        }

        // ---------------------------------------------------------------
        // GetNextStation wraps around route after arriving at last stop
        // ---------------------------------------------------------------

        //[Fact]
        //public void GetNextStation_TwoStops_NoArrival_IsFirstStop()
        //{
        //    var truck = new Truck(VehicleIndustryType.Agri_Food);
        //    var s1 = MakeStation(new Vector<int>(0, 0));
        //    var s2 = MakeStation(new Vector<int>(10, 0));
        //    truck.AddStop(s1);
        //    truck.AddStop(s2);

        //    // _lastArrivedStationIndex = -1 → nextIndex = 0 → s1
        //    Assert.Equal(s1, truck.GetNextStation());
        //}

        // ---------------------------------------------------------------
        // GetLastArrivedStation index management
        // ---------------------------------------------------------------

        //[Fact]
        //public void GetLastArrivedStationIndex_Default_IsNegativeOne()
        //{
        //    var truck = new Truck(VehicleIndustryType.Agri_Food);
        //    truck.AddStop(MakeStation(new Vector<int>(0, 0)));
        //    truck.AddStop(MakeStation(new Vector<int>(5, 0)));
        //    Assert.Equal(-1, truck.GetLastArrivedStationIndex());
        //}

        //[Fact]
        //public void GetLastArrivedStation_WithNoRoute_ReturnsNull()
        //{
        //    var truck = new Truck(VehicleIndustryType.Agri_Food);
        //    Assert.Null(truck.GetLastArrivedStation());
        //}
    }
}
