using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Vehicles;
using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Vehicles
{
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
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            var station = MakeStation(new Vector<int>(0, 0));
            bool result = truck.AddStop(station);
            Assert.True(result);
        }

        [Fact]
        public void AddStop_DuplicateStation_ReturnsFalse()
        {
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            var station = MakeStation(new Vector<int>(0, 0));
            truck.AddStop(station);
            bool result = truck.AddStop(station);
            Assert.False(result);
        }

        [Fact]
        public void AddStop_AddsToRoute()
        {
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            var station = MakeStation(new Vector<int>(0, 0));
            truck.AddStop(station);
            Assert.Contains(station, truck.Route);
        }

        [Fact]
        public void AddStop_MultipleStations_AllPresent()
        {
            var truck = new Truck(VehicleIndustryType.Agri_Food);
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
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            var station = MakeStation(new Vector<int>(0, 0));
            truck.AddStop(station);
            bool result = truck.RemoveStop(station);
            Assert.True(result);
        }

        [Fact]
        public void RemoveStop_NonExistentStation_ReturnsFalse()
        {
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            var station = MakeStation(new Vector<int>(0, 0));
            bool result = truck.RemoveStop(station);
            Assert.False(result);
        }

        [Fact]
        public void RemoveStop_RemovesFromRoute()
        {
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            var station = MakeStation(new Vector<int>(0, 0));
            truck.AddStop(station);
            truck.RemoveStop(station);
            Assert.DoesNotContain(station, truck.Route);
        }

        [Fact]
        public void RemoveStop_LeavesOtherStationsIntact()
        {
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            var s1 = MakeStation(new Vector<int>(0, 0));
            var s2 = MakeStation(new Vector<int>(5, 0));
            truck.AddStop(s1);
            truck.AddStop(s2);
            truck.RemoveStop(s1);
            Assert.DoesNotContain(s1, truck.Route);
            Assert.Contains(s2, truck.Route);
        }

        // ---------------------------------------------------------------
        // NeedsPath / HasPath via Route state
        // ---------------------------------------------------------------

        [Fact]
        public void NewTruck_RouteIsEmpty()
        {
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            Assert.Empty(truck.Route);
        }

        // ---------------------------------------------------------------
        // GetLastArrivedStation / GetNextStation
        // ---------------------------------------------------------------

        //[Fact]
        //public void GetLastArrivedStation_BeforeAnyMovement_ReturnsNull()
        //{
        //    var truck = new Truck(VehicleIndustryType.Agri_Food);
        //    var s1 = MakeStation(new Vector<int>(0, 0));
        //    var s2 = MakeStation(new Vector<int>(5, 0));
        //    truck.AddStop(s1);
        //    truck.AddStop(s2);
        //    Assert.Null(truck.GetLastArrivedStation());
        //}

        //[Fact]
        //public void GetNextStation_WithOneStop_ReturnsThatStop()
        //{
        //    var truck = new Truck(VehicleIndustryType.Agri_Food);
        //    var station = MakeStation(new Vector<int>(0, 0));
        //    truck.AddStop(station);
        //    Assert.Equal(station, truck.GetNextStation());
        //}

        //[Fact]
        //public void GetNextStation_WithNoStops_ReturnsNull()
        //{
        //    var truck = new Truck(VehicleIndustryType.Agri_Food);
        //    Assert.Null(truck.GetNextStation());
        //}

        //[Fact]
        //public void GetNextStation_WithTwoStops_ReturnsFirstBeforeMoving()
        //{
        //    var truck = new Truck(VehicleIndustryType.Agri_Food);
        //    var s1 = MakeStation(new Vector<int>(0, 0));
        //    var s2 = MakeStation(new Vector<int>(5, 0));
        //    truck.AddStop(s1);
        //    truck.AddStop(s2);
        //    // _lastArrivedStationIndex = -1 → nextIndex = 0 → s1
        //    Assert.Equal(s1, truck.GetNextStation());
        //}
    }
}
