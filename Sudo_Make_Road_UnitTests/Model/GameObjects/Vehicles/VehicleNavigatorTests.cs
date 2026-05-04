using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Vehicles;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Vehicles
{
    /// <summary>
    /// Tests for VehicleNavigator route management:
    ///   AddStop, RemoveStop, route state, NeedsPath/HasPath,
    ///   and station-tracking helpers (all on truck.Navigator).
    ///
    /// Note: GetLastArrivedStation, GetNextStation, GetLastArrivedStationIndex
    ///       are methods on VehicleNavigator, accessed via truck.Navigator.
    /// </summary>
    public class VehicleNavigatorTests
    {
        private static Station MakeStation(Vector<int> pos)
        {
            var city = new City(pos, 5);
            var station = new Station(new Vector<int>(pos.x + 1, pos.y));
            station.Initialize(city, new Economy());
            return station;
        }

        // ---------------------------------------------------------------
        // AddStop
        // ---------------------------------------------------------------

        [Fact]
        public void AddStop_NewStation_ReturnsTrue()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            bool result = truck.AddStop(MakeStation(new Vector<int>(0, 0)));
            Assert.True(result);
        }

        [Fact]
        public void AddStop_DuplicateStation_ReturnsFalse()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            var station = MakeStation(new Vector<int>(0, 0));
            truck.AddStop(station);
            Assert.False(truck.AddStop(station));
        }

        [Fact]
        public void AddStop_AddsToRoute()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            var station = MakeStation(new Vector<int>(0, 0));
            truck.AddStop(station);
            Assert.Contains(station, truck.Route);
        }

        [Fact]
        public void AddStop_MultipleStations_AllPresent()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            var s1 = MakeStation(new Vector<int>(0, 0));
            var s2 = MakeStation(new Vector<int>(5, 0));
            truck.AddStop(s1);
            truck.AddStop(s2);
            Assert.Equal(2, truck.Route.Count);
            Assert.Contains(s1, truck.Route);
            Assert.Contains(s2, truck.Route);
        }

        // ---------------------------------------------------------------
        // RemoveStop
        // ---------------------------------------------------------------

        [Fact]
        public void RemoveStop_ExistingStation_ReturnsTrue()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            var station = MakeStation(new Vector<int>(0, 0));
            truck.AddStop(station);
            Assert.True(truck.RemoveStop(station));
        }

        [Fact]
        public void RemoveStop_NonExistentStation_ReturnsFalse()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            bool result = truck.RemoveStop(MakeStation(new Vector<int>(0, 0)));
            Assert.False(result);
        }

        [Fact]
        public void RemoveStop_RemovesFromRoute()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            var station = MakeStation(new Vector<int>(0, 0));
            truck.AddStop(station);
            truck.RemoveStop(station);
            Assert.DoesNotContain(station, truck.Route);
        }

        [Fact]
        public void RemoveStop_LeavesOtherStationsIntact()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            var s1 = MakeStation(new Vector<int>(0, 0));
            var s2 = MakeStation(new Vector<int>(5, 0));
            truck.AddStop(s1);
            truck.AddStop(s2);
            truck.RemoveStop(s1);
            Assert.DoesNotContain(s1, truck.Route);
            Assert.Contains(s2, truck.Route);
        }

        // ---------------------------------------------------------------
        // Route initial state
        // ---------------------------------------------------------------

        [Fact]
        public void NewTruck_RouteIsEmpty()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            Assert.Empty(truck.Route);
        }

        // ---------------------------------------------------------------
        // NeedsPath / HasPath
        // NeedsPath = path empty AND route >= 1 stop AND not calculating
        // ---------------------------------------------------------------

        [Fact]
        public void NewTruck_NoStops_NeedsPath_IsFalse()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            Assert.False(truck.Navigator.NeedsPath);
        }

        [Fact]
        public void NewTruck_OneStop_NeedsPath_IsTrue()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            truck.AddStop(MakeStation(new Vector<int>(0, 0)));
            Assert.True(truck.Navigator.NeedsPath);
        }

        [Fact]
        public void NewTruck_HasPath_IsFalse()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            Assert.False(truck.Navigator.HasPath);
        }

        // ---------------------------------------------------------------
        // GetLastArrivedStation / GetNextStation
        // All accessed via truck.Navigator
        // ---------------------------------------------------------------

        [Fact]
        public void GetLastArrivedStation_BeforeAnyMovement_ReturnsNull()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            truck.AddStop(MakeStation(new Vector<int>(0, 0)));
            truck.AddStop(MakeStation(new Vector<int>(5, 0)));
            Assert.Null(truck.Navigator.GetLastArrivedStation());
        }

        [Fact]
        public void GetNextStation_WithOneStop_ReturnsThatStop()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            var station = MakeStation(new Vector<int>(0, 0));
            truck.AddStop(station);
            Assert.Equal(station, truck.Navigator.GetNextStation());
        }

        [Fact]
        public void GetNextStation_WithNoStops_ReturnsNull()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            Assert.Null(truck.Navigator.GetNextStation());
        }

        [Fact]
        public void GetNextStation_WithTwoStops_ReturnsFirstBeforeMoving()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            var s1 = MakeStation(new Vector<int>(0, 0));
            var s2 = MakeStation(new Vector<int>(5, 0));
            truck.AddStop(s1);
            truck.AddStop(s2);
            // _lastArrivedStationIndex = -1 → nextIndex = 0 → s1
            Assert.Equal(s1, truck.Navigator.GetNextStation());
        }

        [Fact]
        public void GetLastArrivedStationIndex_Default_IsNegativeOne()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            Assert.Equal(-1, truck.Navigator.GetLastArrivedStationIndex());
        }
    }
}
