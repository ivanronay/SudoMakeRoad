using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Vehicles;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Vehicles
{
    /// <summary>
    /// Tests for Bus: IsStationCompatible, Clone, cargo capacity,
    /// and cargo pickup/unload logic via Station.LoadGoods.
    /// Note: cargo helpers live on bus.Cargo (CargoContainer), not directly on Bus.
    /// </summary>
    public class BusTests
    {
        // Helper: station bound to a City
        private static Station MakeCityStation(Vector<int> pos)
        {
            var city = new City(pos, 10); // population=10 → WaitingPassengers = 5
            var station = new Station(new Vector<int>(pos.x + 1, pos.y));
            station.Initialize(city, new Economy());
            return station;
        }

        // Helper: station bound to a Farm (non-City)
        private static Station MakeFarmStation()
        {
            var farm = new Farm();
            var station = new Station();
            station.Initialize(farm, new Economy());
            return station;
        }

        // ---------------------------------------------------------------
        // IsStationCompatible
        // ---------------------------------------------------------------

        [Fact]
        public void Bus_IsCompatible_WithCityStation()
        {
            var bus = new Bus();
            var station = MakeCityStation(new Vector<int>(0, 0));
            Assert.True(bus.IsStationCompatible(station));
        }

        [Fact]
        public void Bus_IsNotCompatible_WithFarmStation()
        {
            var bus = new Bus();
            var station = MakeFarmStation();
            Assert.False(bus.IsStationCompatible(station));
        }

        [Fact]
        public void Bus_IsNotCompatible_WithMineStation()
        {
            var bus = new Bus();
            var mine = new Mine();
            var station = new Station();
            station.Initialize(mine, new Economy());
            Assert.False(bus.IsStationCompatible(station));
        }

        // ---------------------------------------------------------------
        // Clone
        // ---------------------------------------------------------------

        [Fact]
        public void Bus_Clone_ReturnsNewInstance()
        {
            var bus = new Bus();
            var clone = bus.Clone();
            Assert.NotSame(bus, clone);
            Assert.IsType<Bus>(clone);
        }

        [Fact]
        public void Bus_Clone_HasSameCapacity()
        {
            var bus = new Bus();
            var clone = (Bus)bus.Clone();
            Assert.Equal(bus.Cargo.Capacity, clone.Cargo.Capacity);
        }

        // ---------------------------------------------------------------
        // Cargo capacity (accessed via bus.Cargo)
        // ---------------------------------------------------------------

        [Fact]
        public void Bus_CargoCapacity_IsThirty()
        {
            var bus = new Bus();
            Assert.Equal(30, bus.Cargo.Capacity);
        }

        [Fact]
        public void Bus_InitialCargoCount_IsZero()
        {
            var bus = new Bus();
            Assert.Equal(0, bus.Cargo.Count);
        }

        [Fact]
        public void Bus_FreeCargoSpace_InitiallyEqualsCapacity()
        {
            var bus = new Bus();
            Assert.Equal(30, bus.Cargo.FreeSpace);
        }

        [Fact]
        public void Bus_InitialCargoHasType_IsFalse()
        {
            var bus = new Bus();
            Assert.False(bus.Cargo.HasType);
        }

        // ---------------------------------------------------------------
        // VehicleType
        // ---------------------------------------------------------------

        [Fact]
        public void Bus_Type_IsBus()
        {
            var bus = new Bus();
            Assert.Equal(VehicleType.BUS, bus.Type);
        }

        // ---------------------------------------------------------------
        // AddStop / RemoveStop (route management)
        // ---------------------------------------------------------------

        [Fact]
        public void Bus_AddStop_CityStation_ReturnsTrue()
        {
            var bus = new Bus();
            var station = MakeCityStation(new Vector<int>(0, 0));
            Assert.True(bus.AddStop(station));
        }

        [Fact]
        public void Bus_AddStop_Duplicate_ReturnsFalse()
        {
            var bus = new Bus();
            var station = MakeCityStation(new Vector<int>(0, 0));
            bus.AddStop(station);
            Assert.False(bus.AddStop(station));
        }

        [Fact]
        public void Bus_RemoveStop_ExistingStation_ReturnsTrue()
        {
            var bus = new Bus();
            var station = MakeCityStation(new Vector<int>(0, 0));
            bus.AddStop(station);
            Assert.True(bus.RemoveStop(station));
        }

        [Fact]
        public void Bus_RemoveStop_NonExistent_ReturnsFalse()
        {
            var bus = new Bus();
            var station = MakeCityStation(new Vector<int>(0, 0));
            Assert.False(bus.RemoveStop(station));
        }

        // ---------------------------------------------------------------
        // Station.LoadGoods side-effect: City.TakeGoods reduces WaitingPassengers
        // ---------------------------------------------------------------

        [Fact]
        public void Station_LoadGoods_People_ReducesWaitingPassengers()
        {
            // City(population=10) → WaitingPassengers = 10/2 = 5
            var economy = new Economy();
            economy.Init(0);

            var city = new City(new Vector<int>(0, 0), 10);
            var station = new Station(new Vector<int>(1, 0));
            station.Initialize(city, economy);

            Assert.Equal(5, city.WaitingPassengers);

            bool loaded = station.LoadGoods(GoodsType.People, 3);
            Assert.True(loaded);
            Assert.Equal(2, city.WaitingPassengers); // 5 - 3 = 2
        }

        [Fact]
        public void Station_LoadGoods_People_ReturnsFalse_WhenNoPassengers()
        {
            var economy = new Economy();
            economy.Init(0);

            // population=1 → WaitingPassengers = 1/2 = 0
            var city = new City(new Vector<int>(0, 0), 1);
            var station = new Station(new Vector<int>(1, 0));
            station.Initialize(city, economy);

            Assert.Equal(0, city.WaitingPassengers);

            bool loaded = station.LoadGoods(GoodsType.People, 1);
            Assert.False(loaded);
        }

        [Fact]
        public void Station_LoadGoods_People_ReturnsFalse_WhenRequestExceedsStock()
        {
            var economy = new Economy();
            economy.Init(0);

            var city = new City(new Vector<int>(0, 0), 4); // WaitingPassengers = 2
            var station = new Station(new Vector<int>(1, 0));
            station.Initialize(city, economy);

            // Requesting more than available
            bool loaded = station.LoadGoods(GoodsType.People, 5);
            Assert.False(loaded);
            Assert.Equal(2, city.WaitingPassengers); // unchanged
        }
    }
}
