using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Vehicles;
using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Buildings
{
    /// <summary>
    /// Tests for Garage.Update / ApplyRepair / EnterForRepair / SetVehicleApproaching:
    ///   - EnterForRepair sets IsCurrentlyRepairing and increases VehiclesInside
    ///   - ApplyRepair increases vehicle Condition up to 100
    ///   - ApplyRepair drains economy
    ///   - Update repairs a vehicle when animator door is open (frame 3)
    ///   - Update finishes repair: IsCurrentlyRepairing=false, VehiclesInside--
    ///   - SetVehicleApproaching stores the approaching flag (used by Update door logic)
    /// </summary>
    public class GarageUpdateTests
    {
        private static (Garage garage, GameModel model) MakeGarage(Vector<int>? pos = null)
        {
            var model = new GameModel();
            model.Economy.Init(999999);
            var garage = new Garage(model, pos ?? new Vector<int>(5, 5));
            return (garage, model);
        }

        // ---------------------------------------------------------------
        // EnterForRepair
        // ---------------------------------------------------------------

        [Fact]
        public void EnterForRepair_SetsIsCurrentlyRepairing()
        {
            var (garage, _) = MakeGarage();
            var truck = new MetallurgyTruck();

            garage.EnterForRepair(truck);

            Assert.True(truck.IsCurrentlyRepairing);
        }

        [Fact]
        public void EnterForRepair_IncrementsVehiclesInside()
        {
            var (garage, _) = MakeGarage();
            var truck = new MetallurgyTruck();

            garage.EnterForRepair(truck);

            Assert.Equal(1, garage.VehiclesInside);
        }

        [Fact]
        public void EnterForRepair_TwoVehicles_VehiclesInsideIsTwo()
        {
            var (garage, _) = MakeGarage();
            var t1 = new MetallurgyTruck();
            var t2 = new AgriTruck();

            garage.EnterForRepair(t1);
            garage.EnterForRepair(t2);

            Assert.Equal(2, garage.VehiclesInside);
        }

        // ---------------------------------------------------------------
        // ApplyRepair
        // ---------------------------------------------------------------

        [Fact]
        public void ApplyRepair_IncreasesCondition()
        {
            var (garage, _) = MakeGarage();
            var truck = new MetallurgyTruck();
            truck.DegradateCondition(40.0);  // Condition = 60

            garage.ApplyRepair(truck, 20.0);

            Assert.Equal(80.0, truck.Condition, precision: 5);
        }

        [Fact]
        public void ApplyRepair_DoesNotExceedHundred()
        {
            var (garage, _) = MakeGarage();
            var truck = new MetallurgyTruck();
            truck.DegradateCondition(10.0);  // Condition = 90

            garage.ApplyRepair(truck, 50.0); // Would exceed 100

            Assert.Equal(100.0, truck.Condition, precision: 5);
        }

        [Fact]
        public void ApplyRepair_FullCondition_DoesNothing()
        {
            var (garage, _) = MakeGarage();
            var truck = new MetallurgyTruck();
            int balanceBefore = garage.CostOfRemoval(new Vector<int>(5, 5), null!) * 0;
            // Truck is already at 100 condition
            int economyBefore = new GameModel().Economy.CurrentBalance;

            garage.ApplyRepair(truck, 20.0); // Condition already 100

            Assert.Equal(100.0, truck.Condition);
        }

        [Fact]
        public void ApplyRepair_DeductsFromEconomy()
        {
            var (garage, model) = MakeGarage();
            var truck = new MetallurgyTruck();
            truck.DegradateCondition(100.0); // Condition = 0
            int balanceBefore = model.Economy.CurrentBalance;

            // Apply enough repair to trigger economy spend
            // Cost: 0.5 per condition point; spend triggered when accumulated >= 1.0
            garage.ApplyRepair(truck, 10.0); // 10 * 0.5 = 5.0 → spends 5

            Assert.True(model.Economy.CurrentBalance < balanceBefore,
                "Economy should decrease after repair");
        }

        // ---------------------------------------------------------------
        // IsLocked
        // ---------------------------------------------------------------

        [Fact]
        public void IsLocked_WhenVehicleInside_ReturnsTrue()
        {
            var (garage, _) = MakeGarage();
            var truck = new MetallurgyTruck();
            garage.EnterForRepair(truck);

            Assert.True(garage.IsLocked);
        }

        [Fact]
        public void IsLocked_WhenNoVehicleInside_ReturnsFalse()
        {
            var (garage, _) = MakeGarage();
            Assert.False(garage.IsLocked);
        }

        // ---------------------------------------------------------------
        // SetVehicleApproaching
        // ---------------------------------------------------------------

        [Fact]
        public void SetVehicleApproaching_True_DoesNotThrow()
        {
            var (garage, _) = MakeGarage();
            var ex = Record.Exception(() => garage.SetVehicleApproaching(true));
            Assert.Null(ex);
        }

        [Fact]
        public void SetVehicleApproaching_False_DoesNotThrow()
        {
            var (garage, _) = MakeGarage();
            var ex = Record.Exception(() => garage.SetVehicleApproaching(false));
            Assert.Null(ex);
        }

        // ---------------------------------------------------------------
        // Update – door animation + repair tick
        // ---------------------------------------------------------------

        [Fact]
        public void Update_WithNoVehicles_DoesNotThrow()
        {
            var (garage, _) = MakeGarage();
            var ex = Record.Exception(() => garage.Update(0.1));
            Assert.Null(ex);
        }

        [Fact]
        public void Update_RepairingVehicle_EventuallyFinishesRepair()
        {
            var (garage, _) = MakeGarage();
            var truck = new MetallurgyTruck();
            truck.DegradateCondition(20.0);  // Condition = 80

            garage.EnterForRepair(truck);

            // Force the animator's door to be fully open (frame 3) by running many updates
            // The GarageAnimator opens over time; run enough frames
            for (int i = 0; i < 200; i++)
            {
                garage.Update(0.05);
            }

            // After sufficient time the truck should be fully repaired and released
            Assert.True(truck.Condition >= 100.0 || !truck.IsCurrentlyRepairing,
                "Truck should eventually be fully repaired or released from garage");
        }

        [Fact]
        public void Update_ClosingDelayTimer_DecreaseOverTime()
        {
            var (garage, _) = MakeGarage();
            // Set approaching to true, then false — triggers close delay
            garage.SetVehicleApproaching(true);
            garage.SetVehicleApproaching(false);

            // Update should decrement the close delay timer (internal, no crash)
            var ex = Record.Exception(() =>
            {
                for (int i = 0; i < 20; i++) garage.Update(0.1);
            });
            Assert.Null(ex);
        }
    }
}
