using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Vehicles;
using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Vehicles
{
    /// <summary>
    /// Tests for Vehicle base class behaviour via the concrete Truck implementation:
    ///   - Condition / DegradateCondition / ApplyRepair
    ///   - GetRepairCost  (formula: damage * 5)
    ///   - Cargo helpers  (via truck.Cargo – CargoContainer)
    ///   - Waiting helpers (StartWaitTicks / IsWaiting)
    ///   - IsStationCompatible / Clone
    ///   - Route management (AddStop / RemoveStop)
    ///   - GameModel.TryRepairVehicle integration
    ///   - GridPosition setter
    /// </summary>
    public class VehicleTests
    {
        // ---------------------------------------------------------------
        // Condition / DegradateCondition / ApplyRepair
        // ---------------------------------------------------------------

        [Fact]
        public void NewTruck_Condition_IsOneHundred()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            Assert.Equal(100.0, truck.Condition);
        }

        [Fact]
        public void DegradateCondition_ReducesCondition()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            truck.DegradateCondition(20.0);
            Assert.Equal(80.0, truck.Condition);
        }

        [Fact]
        public void DegradateCondition_DoesNotGoBelowZero()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            truck.DegradateCondition(150.0);
            Assert.Equal(0.0, truck.Condition);
        }

        [Fact]
        public void ApplyRepair_RestoresConditionToHundred()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            truck.DegradateCondition(50.0);
            truck.ApplyRepair();
            Assert.Equal(100.0, truck.Condition);
        }

        [Fact]
        public void DegradateCondition_FiresConditionChangedEvent()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            bool fired = false;
            truck.ConditionChanged += () => fired = true;
            truck.DegradateCondition(10);
            Assert.True(fired);
        }

        [Fact]
        public void ApplyRepair_FiresConditionChangedEvent()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            bool fired = false;
            truck.ConditionChanged += () => fired = true;
            truck.ApplyRepair();
            Assert.True(fired);
        }

        // ---------------------------------------------------------------
        // GetRepairCost  (damage * 5)
        // ---------------------------------------------------------------

        [Fact]
        public void GetRepairCost_FullCondition_ReturnsZero()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            Assert.Equal(0.0, truck.GetRepairCost());
        }

        [Fact]
        public void GetRepairCost_HalfCondition_IsCorrect()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            truck.DegradateCondition(50.0); // damage = 50 → cost = 250
            Assert.Equal(250.0, truck.GetRepairCost());
        }

        [Fact]
        public void GetRepairCost_ZeroCondition_IsMaximum()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            truck.DegradateCondition(100.0); // damage = 100 → cost = 500
            Assert.Equal(500.0, truck.GetRepairCost());
        }

        [Fact]
        public void NewTruck_CargoCount_IsZero()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            Assert.Equal(0, truck.Cargo.Count);
        }

        [Fact]
        public void Truck_CargoCapacity_IsTwenty()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            Assert.Equal(20, truck.Cargo.Capacity);
        }

        [Fact]
        public void NewTruck_FreeCargoSpace_EqualsCapacity()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            Assert.Equal(20, truck.Cargo.FreeSpace);
        }

        [Fact]
        public void NewTruck_CargoHasType_IsFalse()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            Assert.False(truck.Cargo.HasType);
        }

        // ---------------------------------------------------------------
        // Waiting helpers
        // IsWaiting: returns false if _waitUntilTick < 0 OR currentTick >= _waitUntilTick.
        // ---------------------------------------------------------------

        [Fact]
        public void IsWaiting_WithoutStarting_ReturnsFalse()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            Assert.False(truck.IsWaiting(0));
        }

        [Fact]
        public void IsWaiting_AfterStartWaitTicks_ReturnsTrue()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            truck.StartWaitTicks(currentTick: 0, ticksToWait: 10);
            // currentTick=5 < _waitUntilTick=10 AND 5 >= 0 → true
            Assert.True(truck.IsWaiting(5));
        }

        [Fact]
        public void IsWaiting_AtExactEndTick_ReturnsFalse()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            truck.StartWaitTicks(currentTick: 0, ticksToWait: 5);
            // currentTick=5 >= _waitUntilTick=5 → not waiting (and resets to -1)
            Assert.False(truck.IsWaiting(5));
        }

        [Fact]
        public void IsWaiting_PastEndTick_ReturnsFalse()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            truck.StartWaitTicks(currentTick: 0, ticksToWait: 5);
            Assert.False(truck.IsWaiting(10));
        }

        [Fact]
        public void StartWaitTicks_ZeroTicks_DoesNotSetWait()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            truck.StartWaitTicks(currentTick: 0, ticksToWait: 0);
            Assert.False(truck.IsWaiting(0));
        }

        [Fact]
        public void StartWaitTicks_NegativeCurrentTick_ClampedToZero()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            truck.StartWaitTicks(currentTick: -5, ticksToWait: 10);
            // currentTick clamped to 0 → _waitUntilTick = 10
            Assert.True(truck.IsWaiting(5));
        }

        // ---------------------------------------------------------------
        // Truck.IsStationCompatible
        // ---------------------------------------------------------------

        [Fact]
        public void Truck_AgriFood_IsCompatibleWithFarmStation()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            var station = new Station();
            station.Initialize(new Farm(), new Economy());
            Assert.True(truck.IsStationCompatible(station));
        }

        [Fact]
        public void Truck_AgriFood_IsCompatibleWithBakeryStation()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            var station = new Station();
            station.Initialize(new Bakery(), new Economy());
            Assert.True(truck.IsStationCompatible(station));
        }

        [Fact]
        public void Truck_AgriFood_IsCompatibleWithCityStation()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            var station = new Station(new Vector<int>(1, 0));
            station.Initialize(new City(new Vector<int>(0, 0), 5), new Economy());
            Assert.True(truck.IsStationCompatible(station));
        }

        [Fact]
        public void Truck_Metallurgy_IsCompatibleWithMineStation()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Metallurgy);
            var station = new Station();
            station.Initialize(new Mine(), new Economy());
            Assert.True(truck.IsStationCompatible(station));
        }

        [Fact]
        public void Truck_Metallurgy_IsCompatibleWithIronSmelterStation()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Metallurgy);
            var station = new Station();
            station.Initialize(new IronSmelter(), new Economy());
            Assert.True(truck.IsStationCompatible(station));
        }

        [Fact]
        public void Truck_Metallurgy_IsCompatibleWithRailFactoryStation()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Metallurgy);
            var station = new Station();
            station.Initialize(new RailFactory(), new Economy());
            Assert.True(truck.IsStationCompatible(station));
        }

        [Fact]
        public void Truck_AgriFood_IsNotCompatibleWithMineStation()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            var station = new Station();
            station.Initialize(new Mine(), new Economy());
            Assert.False(truck.IsStationCompatible(station));
        }

        [Fact]
        public void Truck_Metallurgy_IsNotCompatibleWithFarmStation()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Metallurgy);
            var station = new Station();
            station.Initialize(new Farm(), new Economy());
            Assert.False(truck.IsStationCompatible(station));
        }

        // ---------------------------------------------------------------
        // Truck.Clone
        // ---------------------------------------------------------------

        [Fact]
        public void Truck_Clone_ReturnsNewInstance()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            var clone = truck.Clone();
            Assert.NotSame(truck, clone);
            Assert.IsType<MetallurgyTruck>(clone);
        }

        [Fact]
        public void Truck_Clone_HasSameCapacity()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            var clone = (MetallurgyTruck)truck.Clone();
            Assert.Equal(truck.Cargo.Capacity, clone.Cargo.Capacity);
        }

        // ---------------------------------------------------------------
        // Route management (AddStop / RemoveStop)
        // ---------------------------------------------------------------

        [Fact]
        public void AddStop_StationIsPresentInRoute()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            var station = new Station(new Vector<int>(1, 0));
            station.Initialize(new City(new Vector<int>(0, 0), 5), new Economy());
            truck.AddStop(station);
            Assert.Contains(station, truck.Route);
        }

        [Fact]
        public void RemoveStop_StationIsRemovedFromRoute()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            var station = new Station(new Vector<int>(1, 0));
            station.Initialize(new City(new Vector<int>(0, 0), 5), new Economy());
            truck.AddStop(station);
            truck.RemoveStop(station);
            Assert.DoesNotContain(station, truck.Route);
        }

        // ---------------------------------------------------------------
        // GameModel.TryRepairVehicle
        // Cost formula: (int)(100 - condition) * 5
        // ---------------------------------------------------------------

        [Fact]
        public void GameModel_TryRepairVehicle_SufficientFunds_Succeeds()
        {
            var model = new GameModel();
            model.Economy.Init(10000);
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            truck.DegradateCondition(50.0); // repair cost = 50 * 5 = 250

            bool result = model.TryRepairVehicle(truck);

            Assert.True(result);
            Assert.Equal(100.0, truck.Condition);
            Assert.Equal(9750, model.Economy.CurrentBalance);
        }

        [Fact]
        public void GameModel_TryRepairVehicle_InsufficientFunds_Fails()
        {
            var model = new GameModel();
            model.Economy.Init(10);
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            truck.DegradateCondition(50.0); // repair cost = 250 > 10

            bool result = model.TryRepairVehicle(truck);

            Assert.False(result);
            Assert.Equal(50.0, truck.Condition); // unchanged
        }

        [Fact]
        public void GameModel_TryRepairVehicle_AlreadyFullCondition_ReturnsFalse()
        {
            var model = new GameModel();
            model.Economy.Init(10000);
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food); // Condition = 100

            bool result = model.TryRepairVehicle(truck);

            Assert.False(result); // Condition < 100 is required
        }

        // ---------------------------------------------------------------
        // GridPosition setter
        // ---------------------------------------------------------------

        [Fact]
        public void GridPosition_Set_UpdatesGridPosition()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            var pos = new Vector<int>(4, 7);
            truck.GridPosition = pos;
            Assert.Equal(pos, truck.GridPosition);
        }

        [Fact]
        public void GridPosition_Set_UpdatesMotorWorldPosition()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            var pos = new Vector<int>(4, 7);
            truck.GridPosition = pos;
            // Vehicle.GridPosition setter: Motor.WorldPosition = Vector.IntToDouble(value)
            Assert.Equal(4.0, truck.Motor.WorldPosition.x);
            Assert.Equal(7.0, truck.Motor.WorldPosition.y);
        }

        // ---------------------------------------------------------------
        // ActualPrice
        // ---------------------------------------------------------------

        [Fact]
        public void ActualPrice_ReturnsNonNegativeNumber()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            Assert.True(truck.ActualPrice() >= 0);
        }

        // ---------------------------------------------------------------
        // GetLastArrivedStationIndex (on Navigator)
        // ---------------------------------------------------------------

        [Fact]
        public void NewTruck_Navigator_GetLastArrivedStationIndex_IsNegativeOne()
        {
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            Assert.Equal(-1, truck.Navigator.GetLastArrivedStationIndex());
        }
    }
}
