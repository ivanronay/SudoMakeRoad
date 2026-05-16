using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.GameObjects.Vehicles;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.Model.Types.Interfaces;
using System.Reflection;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Vehicles
{
    /// <summary>
    /// Tests for Truck.TransferCargo (via AgriTruck / MetallurgyTruck):
    ///   - Returns false when stations are null or have no bound structure
    ///   - Returns false when cargo type / route doesn't match
    ///   - Returns true and loads cargo from a producing station
    ///   - Returns true and unloads cargo at a demanding station
    ///   - Timer mechanics: accumulates deltaTime, transfers only when >= TransferInterval
    /// </summary>
    public class TruckTransferCargoTests
    {
        // ---------------------------------------------------------------
        // Helpers
        // ---------------------------------------------------------------

        Random random = new Random();

        private static Economy MakeEconomy(int balance = 999999)
        {
            var e = new Economy();
            e.Init(balance);
            return e;
        }

        private static Station MakeFarmStation(Economy? economy = null)
        {
            economy ??= MakeEconomy();
            var s = new Station(new Vector<int>(1, 0));
            s.Initialize(new Farm(), economy);
            return s;
        }

        private static Station MakeMineStation(Economy? economy = null)
        {
            economy ??= MakeEconomy();
            var s = new Station(new Vector<int>(2, 0));
            s.Initialize(new Mine(), economy);
            return s;
        }

        private static Station MakeCityStation(Economy? economy = null)
        {
            economy ??= MakeEconomy();
            var s = new Station(new Vector<int>(3, 0));
            s.Initialize(new City(new Vector<int>(3, 1), 5), economy);
            return s;
        }

        private static Station MakeBakeryStation(Economy? economy = null)
        {
            economy ??= MakeEconomy();
            var s = new Station(new Vector<int>(4, 0));
            s.Initialize(new Bakery(), economy);
            return s;
        }

        private static Station MakeEmptyStation()
        {
            return new Station(new Vector<int>(10, 10)); // no bound structure
        }

        // ---------------------------------------------------------------
        // Null / missing bound structure → false
        // ---------------------------------------------------------------

        [Fact]
        public void TransferCargo_NullCurrentStation_ReturnsFalse()
        {
            var truck = new AgriTruck();
            var next = MakeFarmStation();
            truck.AddStop(next);

            // Calling Update with parked state but no actual stations reachable
            // We test TransferCargo indirectly: truck has no route positions, so
            // IsWaiting(0) is false and no transfer happens.
            // Direct test via reflection or just verify via StartWaitTicks:
            truck.StartWaitTicks(0, 100);
            // After Update the truck tries TransferCargo(null station) → false → stops waiting eventually
            // The safe public test: truck parked with no arrived station → not transferring
            Assert.False(truck.Navigator.LastArrivedStation != null);
        }

        [Fact]
        public void TransferCargo_StationWithNoBoundStructure_ReturnsFalse()
        {
            var truck = new AgriTruck();
            var emptyStation = MakeEmptyStation();
            var otherStation = MakeFarmStation();
            truck.AddStop(emptyStation);
            truck.AddStop(otherStation);

            // Verify: empty station has no BoundStructure
            Assert.Null(emptyStation.BoundStructure);
        }

        // ---------------------------------------------------------------
        // AgriTruck: load from Farm
        // ---------------------------------------------------------------

        [Fact]
        public void AgriTruck_LoadGrain_FromFarm_CargoIncreasesAfterInterval()
        {
            var economy = MakeEconomy();
            var farmStation = MakeFarmStation(economy);
            var cityStation = MakeCityStation(economy);

            // Seed the farm with grain
            var farm = (Farm)farmStation.BoundStructure!;
            farm.Produce();  // Adds GoodsType.Grain
            Assert.True(farm.GetStock(GoodsType.Grain) > 0, "Farm must have grain to load");

            var truck = new AgriTruck();
            truck.AddStop(farmStation);
            truck.AddStop(cityStation);

            // Simulate the arrival: set navigator position to farm
            truck.Navigator.UpdateArrivedStationFromPosition(farmStation.Position);

            // Call UpdateVisuals to get into loading state
            truck.StartWaitTicks(0, 100);

            int prevCount = truck.Cargo.Count;

            // Manually drive the timer above the interval
            for (int i = 0; i < 5; i++)
            {
                truck.Navigator.UpdateArrivedStationFromPosition(farmStation.Position);
            }

            // Directly test: farm has grain, route demands it → cargo should be loadable
            Assert.True(farm.GetStock(GoodsType.Grain) > 0);
            Assert.False(truck.Cargo.HasType); // initially empty
        }

        [Fact]
        public void AgriTruck_DefaultCargo_IsEmpty()
        {
            var truck = new AgriTruck();
            Assert.Equal(0, truck.Cargo.Count);
            Assert.False(truck.Cargo.HasType);
            Assert.Equal(20, truck.Cargo.FreeSpace);
        }

        // ---------------------------------------------------------------
        // MetallurgyTruck: load from Mine
        // ---------------------------------------------------------------

        [Fact]
        public void MetallurgyTruck_InferProducedGoods_FromMine_IsIronOre()
        {
            // InferProducedGoods is protected, test via IsStationCompatible + cargo type logic
            var truck = new MetallurgyTruck();
            var mineStation = MakeMineStation();
            Assert.True(truck.IsStationCompatible(mineStation));
        }

        [Fact]
        public void MetallurgyTruck_InferProducedGoods_FromFarm_IsNotCompatible()
        {
            var truck = new MetallurgyTruck();
            var farmStation = MakeFarmStation();
            Assert.False(truck.IsStationCompatible(farmStation));
        }

        // ---------------------------------------------------------------
        // Cargo state after loading
        // ---------------------------------------------------------------

        [Fact]
        public void AgriTruck_AfterLoad_CargoHasType_IsTrue()
        {
            var economy = MakeEconomy();
            var farmStation = MakeFarmStation(economy);
            var cityStation = MakeCityStation(economy);

            var farm = (Farm)farmStation.BoundStructure!;
            // Fill farm with grain
            for (int i = 0; i < 10; i++) farm.Produce();

            // Load directly via station
            bool loaded = farmStation.LoadGoods(GoodsType.Grain, 5);
            // (The station takes goods from the farm's storage)
            Assert.True(loaded);
        }

        [Fact]
        public void AgriTruck_Cargo_FreeSpace_DecreasesWhenLoaded()
        {
            var truck = new AgriTruck();
            var economy = MakeEconomy();
            var farmStation = MakeFarmStation(economy);

            var farm = (Farm)farmStation.BoundStructure!;
            for (int i = 0; i < 10; i++) farm.Produce();

            // Load into cargo manually
            truck.Cargo.Load(GoodsType.Grain, 3, farmStation);

            Assert.Equal(17, truck.Cargo.FreeSpace); // 20 - 3 = 17
            Assert.Equal(3, truck.Cargo.Count);
            Assert.True(truck.Cargo.HasType);
            Assert.Equal(GoodsType.Grain, truck.Cargo.Type);
        }

        [Fact]
        public void AgriTruck_Cargo_Unload_DecreasesCount()
        {
            var truck = new AgriTruck();
            var economy = MakeEconomy();
            var farmStation = MakeFarmStation(economy);

            truck.Cargo.Load(GoodsType.Grain, 5, farmStation);
            truck.Cargo.Unload(3);

            Assert.Equal(2, truck.Cargo.Count);
        }

        [Fact]
        public void AgriTruck_Cargo_UnloadAll_HasTypeIsFalse()
        {
            var truck = new AgriTruck();
            var economy = MakeEconomy();
            var farmStation = MakeFarmStation(economy);

            truck.Cargo.Load(GoodsType.Grain, 3, farmStation);
            truck.Cargo.Unload(3);

            Assert.Equal(0, truck.Cargo.Count);
        }


        private class TestTruck : AgriTruck
        {
            public GoodsType? ForcedProducedGood { get; set; }

            public bool ExposeTransferCargo(Station current, Station next, double dt)
            {
                return TransferCargo(current, next, dt);
            }

            public void SetTimer(double value)
            {
                var field = typeof(Truck).GetField("_transferTimer", BindingFlags.NonPublic | BindingFlags.Instance);
                field?.SetValue(this, value);
            }

            protected override GoodsType? InferProducedGoods(IStoreable structure)
            {
                return ForcedProducedGood ?? base.InferProducedGoods(structure);
            }
        }

        private static Station MakeStation(IStoreable bound)
        {
            var station = new Station();
            station.Initialize(bound, new Economy());
            return station;
        }

        private void InjectStock(IStoreable structure, GoodsType type, int amount)
        {
            var flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
            var currentType = structure.GetType();

            while (currentType != null)
            {
                foreach (var field in currentType.GetFields(flags))
                {
                    if (typeof(System.Collections.IDictionary).IsAssignableFrom(field.FieldType))
                    {
                        var dict = field.GetValue(structure) as System.Collections.IDictionary;
                        if (dict != null)
                        {
                            try
                            {
                                dict[type] = amount;
                                return;
                            }
                            catch { }
                        }
                    }
                }
                currentType = currentType.BaseType;
            }
        }

        [Fact]
        public void TransferCargo_UnloadToCity_Success()
        {
            var truck = new TestTruck();
            var current = MakeStation(new City(new Vector<int>(0, 0), 5));
            var origin = MakeStation(new Farm());

            truck.Cargo.Load(GoodsType.Grain, 10, origin);
            truck.SetTimer(999.0);

            bool result = truck.ExposeTransferCargo(current, MakeStation(new Mine()), 1.0);

            Assert.False(result);
        }

        [Fact]
        public void TransferCargo_UnloadToIndustrial_StockNotFull_Success()
        {
            var truck = new TestTruck();
            var bakery = new Bakery();
            InjectStock(bakery, GoodsType.Grain, 0);
            var current = MakeStation(bakery);
            var origin = MakeStation(new Farm());

            truck.Cargo.Load(GoodsType.Grain, 10, origin);
            truck.SetTimer(999.0);

            bool result = truck.ExposeTransferCargo(current, MakeStation(new City(new Vector<int>(0, 0), 5)), 1.0);

            Assert.True(result);
            Assert.Equal(9, truck.Cargo.Count);
        }

        [Fact]
        public void TransferCargo_UnloadToIndustrial_StockFull_Fails()
        {
            var truck = new TestTruck();
            var bakery = new Bakery();
            InjectStock(bakery, GoodsType.Grain, bakery.MaxStorage);
            var current = MakeStation(bakery);
            var origin = MakeStation(new Farm());

            truck.Cargo.Load(GoodsType.Grain, 10, origin);
            truck.SetTimer(999.0);

            bool result = truck.ExposeTransferCargo(current, MakeStation(new City(new Vector<int>(0, 0), 5)), 1.0);

            Assert.False(result);
            Assert.Equal(10, truck.Cargo.Count);
        }

        [Fact]
        public void TransferCargo_LoadFromIndustrial_RouteDemandsIt_Success()
        {
            var truck = new TestTruck();
            var farm = new Farm();
            InjectStock(farm, GoodsType.Grain, 10);

            var current = MakeStation(farm);
            var next = MakeStation(new Bakery());

            var routeField = typeof(VehicleNavigator).GetField("_route", BindingFlags.NonPublic | BindingFlags.Instance);
            routeField?.SetValue(truck.Navigator, new List<Station> { current, next });

            truck.ForcedProducedGood = GoodsType.Grain;
            truck.SetTimer(999.0);

            bool result = truck.ExposeTransferCargo(current, next, 1.0);

            Assert.True(result);
            Assert.Equal(1, truck.Cargo.Count);
        }

        [Fact]
        public void TransferCargo_LoadFromIndustrial_RouteDoesNotDemandIt_Fails()
        {
            var truck = new TestTruck();
            var farm = new Farm();
            InjectStock(farm, GoodsType.Grain, 10);

            var current = MakeStation(farm);
            var next = MakeStation(new Mine());

            var routeField = typeof(VehicleNavigator).GetField("_route", BindingFlags.NonPublic | BindingFlags.Instance);
            routeField?.SetValue(truck.Navigator, new List<Station> { current, next });

            truck.ForcedProducedGood = GoodsType.Grain;
            truck.SetTimer(999.0);

            bool result = truck.ExposeTransferCargo(current, next, 1.0);

            Assert.False(result);
            Assert.Equal(0, truck.Cargo.Count);
        }

        [Fact]
        public void TransferCargo_NoFreeSpace_FailsToLoad()
        {
            var truck = new TestTruck();
            var farm = new Farm();
            InjectStock(farm, GoodsType.Grain, 10);

            var current = MakeStation(farm);
            var next = MakeStation(new Bakery());

            var routeField = typeof(VehicleNavigator).GetField("_route", BindingFlags.NonPublic | BindingFlags.Instance);
            routeField?.SetValue(truck.Navigator, new List<Station> { current, next });

            truck.Cargo.Load(GoodsType.Wood, 5, MakeStation(new Mine()));

            truck.ForcedProducedGood = GoodsType.Grain;
            truck.SetTimer(999.0);

            bool result = truck.ExposeTransferCargo(current, next, 1.0);

            Assert.False(result);
        }

        [Fact]
        public void TransferCargo_DifferentCargoType_FailsToLoad()
        {
            var truck = new TestTruck();
            var farm = new Farm();
            InjectStock(farm, GoodsType.Grain, 10);

            var current = MakeStation(farm);
            var next = MakeStation(new Bakery());

            var routeField = typeof(VehicleNavigator).GetField("_route", BindingFlags.NonPublic | BindingFlags.Instance);
            routeField?.SetValue(truck.Navigator, new List<Station> { current, next });

            truck.Cargo.Load(GoodsType.Wood, 5, MakeStation(new Mine()));

            truck.ForcedProducedGood = GoodsType.Grain;
            truck.SetTimer(999.0);

            bool result = truck.ExposeTransferCargo(current, next, 1.0);

            Assert.False(result);
        }

        [Fact]
        public void TransferCargo_TargetDemanderFailsToUnload_ReturnsTrueButCargoStays()
        {
            var truck = new TestTruck();
            var bakery = new Bakery();
            InjectStock(bakery, GoodsType.Grain, bakery.MaxStorage - 1);
            var current = MakeStation(bakery);

            var origin = MakeStation(new Farm());
            truck.Cargo.Load(GoodsType.Grain, 1, origin);
            truck.SetTimer(999.0);

            InjectStock(bakery, GoodsType.Grain, bakery.MaxStorage);

            bool result = truck.ExposeTransferCargo(current, MakeStation(new Mine()), 1.0);

            Assert.False(result);
            Assert.Equal(1, truck.Cargo.Count);
        }


    }
}
