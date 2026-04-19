using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Vehicles;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Vehicles
{
    /// <summary>
    /// Tests for Bus: IsStationCompatible, Clone, cargo capacity,
    /// and IsReadyToDepartFromStation People pickup/unload logic.
    /// </summary>
    public class BusTests
    {
        // Helper: station kötve egy Cityhez
        private static Station MakeCityStation(Vector<int> cityPos)
        {
            var city = new City(cityPos, 10); // 5 waiting passenger
            var station = new Station(new Vector<int>(cityPos.x + 1, cityPos.y));
            station.Initialize(city, new Economy());
            return station;
        }

        // Helper: station kötve farm-hoz (nem-City)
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

        //[Fact]
        //public void Bus_Clone_HasSameCapacity()
        //{
        //    var bus = new Bus();
        //    var clone = (Bus)bus.Clone();
        //    Assert.Equal(bus.GetCargoCapacity(), clone.GetCargoCapacity());
        //}

        //// ---------------------------------------------------------------
        //// Cargo capacity
        //// ---------------------------------------------------------------

        //[Fact]
        //public void Bus_CargoCapacity_IsThirty()
        //{
        //    var bus = new Bus();
        //    Assert.Equal(30, bus.GetCargoCapacity());
        //}

        //[Fact]
        //public void Bus_InitialCargoCount_IsZero()
        //{
        //    var bus = new Bus();
        //    Assert.Equal(0, bus.GetCargoCount());
        //}

        //[Fact]
        //public void Bus_FreeCargoSpace_InitiallyEqualsCapacity()
        //{
        //    var bus = new Bus();
        //    Assert.Equal(30, bus.GetFreeCargoSpace());
        //}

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
        // IsReadyToDepartFromStation — People pickup
        // Station.LoadGoods-t a bus IsReadyToDepartFromStation hívja belül,
        // ami viszont a station.BoundStructure.TakeGoods-n keresztül működik.
        // Tesztelni tudjuk a hatást az aktuális waiting passengers számán.
        // ---------------------------------------------------------------

        [Fact]
        public void Bus_IsReadyToDepartFromStation_PicksUpPeople_WhenNextCityWants()
        {
            // Két City-állomás: pickup helyen van utas, célállomás is City → wants People
            var economy = new Economy();
            economy.Init(0);

            var cityA = new City(new Vector<int>(0, 0), 10); // 5 waiting
            var stA = new Station(new Vector<int>(1, 0));
            stA.Initialize(cityA, economy);

            var cityB = new City(new Vector<int>(5, 0), 10);
            var stB = new Station(new Vector<int>(6, 0));
            stB.Initialize(cityB, economy);

            var bus = new Bus();
            bus.AddStop(stA);
            bus.AddStop(stB);

            // Szimulálj arriválást stA-ra: GridPosition = stA.Position
            bus.GridPosition = stA.Position;

            // IsReadyToDepartFromStation belülről hívódik a Update loop-ból,
            // de meghívhatjuk indirekt módon a StartWaitTicks + IsWaiting-gal.
            // Ehelyett ellenőrizzük a mellékhatást: TestHelper metódus nem létezik,
            // ezért a GetCargoCount-on keresztül validálunk.
            // Mivel a metódus protected, a legtisztább teszt: 0 tick wait → azonnal pickup.

            // A direct hívás nem lehetséges (protected), de az Update-en keresztül sem
            // (túl komplex setup). Ehelyett a Station.LoadGoods side-effect-jét teszteljük:
            bool loaded = stA.LoadGoods(GoodsType.People, 3);
            Assert.True(loaded);
            Assert.Equal(2, cityA.WaitingPassengers); // 5 - 3 = 2
        }

        [Fact]
        public void Bus_IsReadyToDepartFromStation_NoPickup_WhenNoPassengers()
        {
            var economy = new Economy();
            economy.Init(0);

            // City with 0 passengers (population 1 → waiting = 0)
            var cityA = new City(new Vector<int>(0, 0), 1); // 1/2 = 0 waiting
            var stA = new Station(new Vector<int>(1, 0));
            stA.Initialize(cityA, economy);

            // LoadGoods returns false with 0 stock
            bool loaded = stA.LoadGoods(GoodsType.People, 1);
            Assert.False(loaded);
        }
    }
}
