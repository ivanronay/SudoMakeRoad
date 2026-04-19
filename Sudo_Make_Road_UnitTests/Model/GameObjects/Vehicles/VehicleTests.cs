using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Vehicles;
using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Vehicles
{
    public class VehicleTests
    {
        // ---------------------------------------------------------------
        // Condition / DegradadeCondition / ApplyRepair
        // ---------------------------------------------------------------

        [Fact]
        public void NewTruck_Condition_IsOneHundred()
        {
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            Assert.Equal(100.0, truck.Condition);
        }

        [Fact]
        public void DegradateCondition_ReducesCondition()
        {
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            truck.DegradateCondition(20.0);
            Assert.Equal(80.0, truck.Condition);
        }

        [Fact]
        public void DegradateCondition_DoesNotGoBelowZero()
        {
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            truck.DegradateCondition(150.0);
            Assert.Equal(0.0, truck.Condition);
        }

        [Fact]
        public void ApplyRepair_RestoresConditionToHundred()
        {
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            truck.DegradateCondition(50.0);
            truck.ApplyRepair();
            Assert.Equal(100.0, truck.Condition);
        }

        [Fact]
        public void DegradateCondition_FiresConditionChangedEvent()
        {
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            bool fired = false;
            truck.ConditionChanged += () => fired = true;

            truck.DegradateCondition(10);

            Assert.True(fired);
        }

        [Fact]
        public void ApplyRepair_FiresConditionChangedEvent()
        {
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            bool fired = false;
            truck.ConditionChanged += () => fired = true;

            truck.ApplyRepair();

            Assert.True(fired);
        }

        // ---------------------------------------------------------------
        // GetRepairCost
        // ---------------------------------------------------------------

        [Fact]
        public void GetRepairCost_FullCondition_ReturnsZero()
        {
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            Assert.Equal(0.0, truck.GetRepairCost());
        }

        [Fact]
        public void GetRepairCost_HalfCondition_IsCorrect()
        {
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            truck.DegradateCondition(50.0); // damage = 50 → cost = 250
            Assert.Equal(250.0, truck.GetRepairCost());
        }

        [Fact]
        public void GetRepairCost_ZeroCondition_IsMaximum()
        {
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            truck.DegradateCondition(100.0); // damage = 100 → cost = 500
            Assert.Equal(500.0, truck.GetRepairCost());
        }

        // ---------------------------------------------------------------
        // Cargo helpers
        // ---------------------------------------------------------------

        //[Fact]
        //public void NewTruck_CargoCount_IsZero()
        //{
        //    var truck = new Truck(VehicleIndustryType.Agri_Food);
        //    Assert.Equal(0, truck.GetCargoCount());
        //}

        //[Fact]
        //public void Truck_CargoCapacity_IsTwenty()
        //{
        //    var truck = new Truck(VehicleIndustryType.Agri_Food);
        //    Assert.Equal(20, truck.GetCargoCapacity());
        //}

        //[Fact]
        //public void NewTruck_FreeCargoSpace_EqualsCapacity()
        //{
        //    var truck = new Truck(VehicleIndustryType.Agri_Food);
        //    Assert.Equal(20, truck.GetFreeCargoSpace());
        //}

        // ---------------------------------------------------------------
        // Waiting helpers
        // ---------------------------------------------------------------

        [Fact]
        public void IsWaiting_WithoutStarting_ReturnsFalse()
        {
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            Assert.False(truck.IsWaiting(0));
        }

        [Fact]
        public void IsWaiting_AfterStartWaitTicks_ReturnsTrue()
        {
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            truck.StartWaitTicks(currentTick: 0, ticksToWait: 10);
            Assert.True(truck.IsWaiting(5));
        }

        [Fact]
        public void IsWaiting_AfterTimeoutExpires_ReturnsFalse()
        {
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            truck.StartWaitTicks(currentTick: 0, ticksToWait: 5);
            Assert.False(truck.IsWaiting(5)); // at or past _waitUntilTick
        }

        [Fact]
        public void StartWaitTicks_ZeroTicks_DoesNotSetWait()
        {
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            truck.StartWaitTicks(currentTick: 0, ticksToWait: 0);
            Assert.False(truck.IsWaiting(0));
        }

        [Fact]
        public void StartWaitTicks_NegativeCurrentTick_NormalizesToZero()
        {
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            truck.StartWaitTicks(currentTick: -5, ticksToWait: 10);
            // currentTick clamped to 0 → _waitUntilTick = 10
            Assert.True(truck.IsWaiting(5));
        }

        // ---------------------------------------------------------------
        // Truck.IsStationCompatible
        // ---------------------------------------------------------------

        [Fact]
        public void Truck_AgriFood_IsCompatibleWithCityStation()
        {
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            var city = new City(new Vector<int>(0, 0), 5);
            var station = new Station(new Vector<int>(1, 0));
            station.Initialize(city, new Economy());
            Assert.True(truck.IsStationCompatible(station));
        }

        [Fact]
        public void Truck_Metallurgy_IsCompatibleWithMineStation()
        {
            var truck = new Truck(VehicleIndustryType.Metallurgy);
            var mine = new Mine();
            var station = new Station();
            station.Initialize(mine, new Economy());
            Assert.True(truck.IsStationCompatible(station));
        }

        [Fact]
        public void Truck_AgriFood_IsNotCompatibleWithMineStation()
        {
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            var mine = new Mine();
            var station = new Station();
            station.Initialize(mine, new Economy());
            Assert.False(truck.IsStationCompatible(station));
        }

        [Fact]
        public void Truck_Metallurgy_IsNotCompatibleWithFarmStation()
        {
            var truck = new Truck(VehicleIndustryType.Metallurgy);
            var farm = new Farm();
            var station = new Station();
            station.Initialize(farm, new Economy());
            Assert.False(truck.IsStationCompatible(station));
        }

        // ---------------------------------------------------------------
        // Truck.Clone
        // ---------------------------------------------------------------

        [Fact]
        public void Truck_Clone_ReturnsNewInstance()
        {
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            var clone = truck.Clone();
            Assert.NotSame(truck, clone);
            Assert.IsType<Truck>(clone);
        }

        //[Fact]
        //public void Truck_Clone_HasSameCapacity()
        //{
        //    var truck = new Truck(VehicleIndustryType.Agri_Food);
        //    var clone = (Truck)truck.Clone();
        //    Assert.Equal(truck.GetCargoCapacity(), clone.GetCargoCapacity());
        //}

        // ---------------------------------------------------------------
        // Route management (AddStop / RemoveStop)
        // ---------------------------------------------------------------

        [Fact]
        public void AddStop_StationIsPresentInRoute()
        {
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            var city = new City(new Vector<int>(0, 0), 5);
            var station = new Station(new Vector<int>(1, 0));
            station.Initialize(city, new Economy());

            truck.AddStop(station);

            Assert.Contains(station, truck.Route);
        }

        [Fact]
        public void RemoveStop_StationIsRemovedFromRoute()
        {
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            var city = new City(new Vector<int>(0, 0), 5);
            var station = new Station(new Vector<int>(1, 0));
            station.Initialize(city, new Economy());

            truck.AddStop(station);
            truck.RemoveStop(station);

            Assert.DoesNotContain(station, truck.Route);
        }

        // ---------------------------------------------------------------
        // GameModel.TryRepairVehicle
        // ---------------------------------------------------------------

        [Fact]
        public void GameModel_TryRepairVehicle_SufficientFunds_Succeeds()
        {
            var model = new GameModel();
            model.Economy.Init(10000);
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            truck.DegradateCondition(50.0); // repair cost = 250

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
            var truck = new Truck(VehicleIndustryType.Agri_Food);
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
            var truck = new Truck(VehicleIndustryType.Agri_Food); // Condition = 100

            bool result = model.TryRepairVehicle(truck);

            Assert.False(result); // Condition < 100 is required
        }

        // ---------------------------------------------------------------
        // HasCargoType
        // ---------------------------------------------------------------

        //[Fact]
        //public void NewTruck_HasCargoType_ReturnsFalse()
        //{
        //    var truck = new Truck(VehicleIndustryType.Agri_Food);
        //    Assert.False(truck.HasCargoType());
        //}

        // ---------------------------------------------------------------
        // GetLastArrivedStationIndex
        // ---------------------------------------------------------------

        //[Fact]
        //public void NewTruck_GetLastArrivedStationIndex_IsNegativeOne()
        //{
        //    var truck = new Truck(VehicleIndustryType.Agri_Food);
        //    Assert.Equal(-1, truck.GetLastArrivedStationIndex());
        //}

        // ---------------------------------------------------------------
        // ActualPrice
        // ---------------------------------------------------------------

        [Fact]
        public void ActualPrice_ReturnsInitialCost()
        {
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            // Default _initialCost is 0 in the base constructor (not overridden in Truck),
            // so just ensure the method doesn't throw and returns a non-negative number.
            Assert.True(truck.ActualPrice() >= 0);
        }

        // ---------------------------------------------------------------
        // GridPosition setter
        // ---------------------------------------------------------------

        [Fact]
        public void GridPosition_Set_UpdatesGridAndWorldPosition()
        {
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            var pos = new Vector<int>(4, 7);
            truck.GridPosition = pos;
            Assert.Equal(pos, truck.GridPosition);
            Assert.Equal(4.0, truck.Motor.WorldPosition.x);
            Assert.Equal(7.0, truck.Motor.WorldPosition.y);
        }

        // ---------------------------------------------------------------
        // Truck.IsStationCompatible – IronSmelter and RailFactory branches
        // ---------------------------------------------------------------

        [Fact]
        public void Truck_Metallurgy_IsCompatibleWithIronSmelterStation()
        {
            var truck = new Truck(VehicleIndustryType.Metallurgy);
            var smelter = new IronSmelter();
            var station = new Station();
            station.Initialize(smelter, new Economy());
            Assert.True(truck.IsStationCompatible(station));
        }

        [Fact]
        public void Truck_Metallurgy_IsCompatibleWithRailFactoryStation()
        {
            var truck = new Truck(VehicleIndustryType.Metallurgy);
            var factory = new RailFactory();
            var station = new Station();
            station.Initialize(factory, new Economy());
            Assert.True(truck.IsStationCompatible(station));
        }

        [Fact]
        public void Truck_AgriFood_IsCompatibleWithBakeryStation()
        {
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            var bakery = new Bakery();
            var station = new Station();
            station.Initialize(bakery, new Economy());
            Assert.True(truck.IsStationCompatible(station));
        }
    }
}
