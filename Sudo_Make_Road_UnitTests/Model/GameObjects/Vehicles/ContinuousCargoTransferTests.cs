using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Vehicles;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;
using Xunit;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Vehicles
{
    public class ContinuousCargoTransferTests
    {
        // Wrapper class to expose the protected TransferCargo method for direct testing
        private class TestBus : Bus
        {
            public bool CallTransferCargo(Station current, Station next, double deltaTime)
            {
                return TransferCargo(current, next, deltaTime);
            }
        }

        private static Station MakeCityStation(Vector<int> pos, int population)
        {
            var city = new City(pos, population); 
            var station = new Station(new Vector<int>(pos.x + 1, pos.y));
            station.Initialize(city, new Economy());
            return station;
        }

        [Fact]
        public void TestOneByOneLoading()
        {
            var bus = new TestBus();
            var city1 = MakeCityStation(new Vector<int>(0, 0), 20); // population 20 -> 10 waiting
            var city2 = MakeCityStation(new Vector<int>(5, 0), 20);
            
            // At start, bus is empty
            Assert.Equal(0, bus.Cargo.Count);

            // deltaTime = 0.4, not enough to trigger TransferInterval (0.5)
            bool isWaiting = bus.CallTransferCargo(city1, city2, 0.4);
            
            Assert.True(isWaiting); // Still working
            Assert.Equal(0, bus.Cargo.Count); // Nothing loaded yet

            // Another 0.1, timer hits 0.5, exactly 1 unit should load
            isWaiting = bus.CallTransferCargo(city1, city2, 0.1);

            Assert.True(isWaiting);
            Assert.Equal(1, bus.Cargo.Count);
            Assert.Equal(9, city1?.BoundStructure?.GetStock(GoodsType.People)); // Stock reduced
        }

        [Fact]
        public void TestOneByOneUnloading()
        {
            var bus = new TestBus();
            var city1 = MakeCityStation(new Vector<int>(0, 0), 20); // Wants people
            var city2 = MakeCityStation(new Vector<int>(5, 0), 20);
            
            // Force load the bus with 5 people
            bus.Cargo.Load(GoodsType.People, 5, city2);
            Assert.Equal(5, bus.Cargo.Count);

            // deltaTime = 0.5, enough to trigger one unload (TransferInterval = 0.5)
            bool isWaiting = bus.CallTransferCargo(city1, city2, 0.5);
            
            Assert.True(isWaiting); 
            Assert.Equal(4, bus.Cargo.Count); // Exactly 1 unloaded
        }

        [Fact]
        public void TestUnloadToLoadDelay()
        {
            var bus = new TestBus();
            // City 1 wants people AND has people waiting
            var city1 = MakeCityStation(new Vector<int>(0, 0), 20); 
            var city2 = MakeCityStation(new Vector<int>(5, 0), 20);
            
            // Bus has exactly 1 person
            bus.Cargo.Load(GoodsType.People, 1, city2);

            // 1. Unload the 1 person
            bus.CallTransferCargo(city1, city2, 0.5);
            Assert.Equal(0, bus.Cargo.Count); // Bus is now empty!
            
            // Since it became empty, timer should be -0.5
            // So if we pass 0.5 seconds, it should NOT load yet (timer hits 0.0)
            bus.CallTransferCargo(city1, city2, 0.5);
            Assert.Equal(0, bus.Cargo.Count); // Still empty due to delay

            // Pass another 0.5s to trigger the actual load (TransferInterval = 0.5)
            bus.CallTransferCargo(city1, city2, 0.5);
            Assert.Equal(1, bus.Cargo.Count); // Loaded 1 person!
        }

        [Fact]
        public void TestDepartureOnCompletion()
        {
            var bus = new TestBus();
            // City 1 has NO people waiting
            var city1 = MakeCityStation(new Vector<int>(0, 0), 1); // pop 1 -> 0 waiting
            var city2 = MakeCityStation(new Vector<int>(5, 0), 20);
            
            // Empty bus arrives at empty city
            bool isWaiting = bus.CallTransferCargo(city1, city2, 0.5);
            
            // Should return false because there is nothing to unload and nothing to load
            Assert.False(isWaiting); 
        }
    }
}
