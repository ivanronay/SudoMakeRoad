using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Vehicles;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Vehicles
{
    /// <summary>
    /// Tests specific to AgriTruck and MetallurgyTruck:
    ///   - IsStationCompatible: which building types are compatible / not compatible
    ///   - Default cargo state (capacity = 20, empty)
    ///   - Clone returns correct concrete type
    /// </summary>
    public class TruckTests
    {
        private static Station MakeStation(IStoreable bound)
        {
            var station = new Station();
            station.Initialize(bound, new Economy());
            return station;
        }

        // ---------------------------------------------------------------
        // AgriTruck – IsStationCompatible
        // ---------------------------------------------------------------

        [Fact]
        public void AgriTruck_IsCompatible_WithFarm()
        {
            var truck = new AgriTruck();
            Assert.True(truck.IsStationCompatible(MakeStation(new Farm())));
        }

        [Fact]
        public void AgriTruck_IsCompatible_WithBakery()
        {
            var truck = new AgriTruck();
            Assert.True(truck.IsStationCompatible(MakeStation(new Bakery())));
        }

        [Fact]
        public void AgriTruck_IsCompatible_WithCity()
        {
            var truck = new AgriTruck();
            var station = new Station(new Vector<int>(1, 0));
            station.Initialize(new City(new Vector<int>(0, 0), 5), new Economy());
            Assert.True(truck.IsStationCompatible(station));
        }

        [Fact]
        public void AgriTruck_IsNotCompatible_WithMine()
        {
            var truck = new AgriTruck();
            Assert.False(truck.IsStationCompatible(MakeStation(new Mine())));
        }

        [Fact]
        public void AgriTruck_IsNotCompatible_WithIronSmelter()
        {
            var truck = new AgriTruck();
            Assert.False(truck.IsStationCompatible(MakeStation(new IronSmelter())));
        }

        [Fact]
        public void AgriTruck_IsNotCompatible_WithRailFactory()
        {
            var truck = new AgriTruck();
            Assert.False(truck.IsStationCompatible(MakeStation(new RailFactory())));
        }

        // ---------------------------------------------------------------
        // MetallurgyTruck – IsStationCompatible
        // ---------------------------------------------------------------

        [Fact]
        public void MetallurgyTruck_IsCompatible_WithMine()
        {
            var truck = new MetallurgyTruck();
            Assert.True(truck.IsStationCompatible(MakeStation(new Mine())));
        }

        [Fact]
        public void MetallurgyTruck_IsCompatible_WithIronSmelter()
        {
            var truck = new MetallurgyTruck();
            Assert.True(truck.IsStationCompatible(MakeStation(new IronSmelter())));
        }

        [Fact]
        public void MetallurgyTruck_IsCompatible_WithRailFactory()
        {
            var truck = new MetallurgyTruck();
            Assert.True(truck.IsStationCompatible(MakeStation(new RailFactory())));
        }

        [Fact]
        public void MetallurgyTruck_IsCompatible_WithCity()
        {
            var truck = new MetallurgyTruck();
            var station = new Station(new Vector<int>(1, 0));
            station.Initialize(new City(new Vector<int>(0, 0), 5), new Economy());
            Assert.True(truck.IsStationCompatible(station));
        }

        [Fact]
        public void MetallurgyTruck_IsNotCompatible_WithFarm()
        {
            var truck = new MetallurgyTruck();
            Assert.False(truck.IsStationCompatible(MakeStation(new Farm())));
        }

        [Fact]
        public void MetallurgyTruck_IsNotCompatible_WithBakery()
        {
            var truck = new MetallurgyTruck();
            Assert.False(truck.IsStationCompatible(MakeStation(new Bakery())));
        }

        // ---------------------------------------------------------------
        // Default cargo state
        // ---------------------------------------------------------------

        [Fact]
        public void AgriTruck_DefaultCargoCapacity_IsTwenty()
        {
            var truck = new AgriTruck();
            Assert.Equal(20, truck.Cargo.Capacity);
        }

        [Fact]
        public void AgriTruck_DefaultCargoCount_IsZero()
        {
            var truck = new AgriTruck();
            Assert.Equal(0, truck.Cargo.Count);
        }

        [Fact]
        public void MetallurgyTruck_DefaultCargoCapacity_IsTwenty()
        {
            var truck = new MetallurgyTruck();
            Assert.Equal(20, truck.Cargo.Capacity);
        }

        // ---------------------------------------------------------------
        // Clone
        // ---------------------------------------------------------------

        [Fact]
        public void AgriTruck_Clone_ReturnsNewAgriTruckInstance()
        {
            var truck = new AgriTruck();
            var clone = truck.Clone();
            Assert.IsType<AgriTruck>(clone);
            Assert.NotSame(truck, clone);
        }

        [Fact]
        public void MetallurgyTruck_Clone_ReturnsNewMetallurgyTruckInstance()
        {
            var truck = new MetallurgyTruck();
            var clone = truck.Clone();
            Assert.IsType<MetallurgyTruck>(clone);
            Assert.NotSame(truck, clone);
        }

        [Fact]
        public void AgriTruck_Clone_HasSameCapacity()
        {
            var truck = new AgriTruck();
            var clone = (AgriTruck)truck.Clone();
            Assert.Equal(truck.Cargo.Capacity, clone.Cargo.Capacity);
        }
    }
}
