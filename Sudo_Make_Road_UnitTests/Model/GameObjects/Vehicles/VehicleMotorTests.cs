using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Vehicles;
using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Vehicles
{
    /// <summary>
    /// Tests for VehicleMotor.DriveTowards:
    ///   - Arrival detection (distance threshold 0.05)
    ///   - WorldPosition advancement
    ///   - FacingDirection update
    ///   - Speed effect on movement per tick
    /// </summary>
    public class VehicleMotorTests
    {
        private class TestVehicle : Vehicle
        {
            public TestVehicle() : base(3.0) { }
            public override bool IsStationCompatible(Station s) => true;
            public override Vehicle Clone() => new TestVehicle();
        }

        // ---------------------------------------------------------------
        // DriveTowards – arrival detection
        // ---------------------------------------------------------------

        [Fact]
        public void DriveTowards_AlreadyAtTarget_ArrivesImmediately()
        {
            // When WorldPosition is exactly on the target, distance = 0 < 0.05 → true
            var motor = new VehicleMotor(speed: 2.0);
            var target = new Vector<int>(3, 3);
            motor.GridPosition  = target;
            motor.WorldPosition = Vector.IntToDouble(target);

            bool arrived = motor.DriveTowards(target, 0.016, null!, new TestVehicle());
            Assert.True(arrived);
        }

        [Fact]
        public void DriveTowards_VeryClose_ArrivesInOneTick()
        {
            // WorldPosition within the 0.05 threshold → arrives immediately
            var motor = new VehicleMotor(speed: 2.0);
            var target = new Vector<int>(1, 0);
            motor.GridPosition  = new Vector<int>(0, 0);
            motor.WorldPosition = new Vector<double>(0.96, 0); // distance = 0.04 < 0.05

            bool arrived = motor.DriveTowards(target, 0.016, null!, new TestVehicle());
            Assert.True(arrived);
        }

        [Fact]
        public void DriveTowards_FarFromTarget_DoesNotArrive()
        {
            // 5 tiles away with speed=2 → definitely not there in one tick
            var motor = new VehicleMotor(speed: 2.0);
            motor.GridPosition  = new Vector<int>(0, 0);
            motor.WorldPosition = new Vector<double>(0, 0);

            bool arrived = motor.DriveTowards(new Vector<int>(5, 0), 0.016, null!, new TestVehicle());
            Assert.False(arrived);
        }

        [Fact]
        public void DriveTowards_AfterArrival_GridPositionSnapsToTarget()
        {
            // Motor is within threshold → arrival, GridPosition must snap
            var motor = new VehicleMotor(speed: 100.0);
            var target = new Vector<int>(1, 0);
            motor.GridPosition  = new Vector<int>(0, 0);
            motor.WorldPosition = new Vector<double>(0.96, 0); // close enough

            motor.DriveTowards(target, 0.016, null!, new TestVehicle());

            Assert.Equal(target, motor.GridPosition);
        }

        [Fact]
        public void DriveTowards_AfterArrival_WorldPositionSnapsToTarget()
        {
            var motor = new VehicleMotor(speed: 100.0);
            var target = new Vector<int>(2, 3);
            motor.GridPosition  = new Vector<int>(2, 3);
            motor.WorldPosition = Vector.IntToDouble(target);

            motor.DriveTowards(target, 0.016, null!, new TestVehicle());

            Assert.Equal(2.0, motor.WorldPosition.x);
            Assert.Equal(3.0, motor.WorldPosition.y);
        }

        [Fact]
        public void DriveTowards_MovesCloserToTarget()
        {
            var motor = new VehicleMotor(speed: 2.0);
            motor.GridPosition  = new Vector<int>(0, 0);
            motor.WorldPosition = new Vector<double>(0, 0);

            var target = new Vector<int>(10, 0);
            motor.DriveTowards(target, 0.1, null!, new TestVehicle());

            // WorldPosition.x must have increased towards x = 10
            Assert.True(motor.WorldPosition.x > 0);
        }

        // ---------------------------------------------------------------
        // FacingDirection
        // ---------------------------------------------------------------

        [Fact]
        public void DriveTowards_MovingRight_FacingDirectionXIsPositive()
        {
            var motor = new VehicleMotor(speed: 2.0);
            motor.GridPosition  = new Vector<int>(0, 0);
            motor.WorldPosition = new Vector<double>(0, 0);

            motor.DriveTowards(new Vector<int>(5, 0), 0.016, null!, new TestVehicle());

            Assert.True(motor.FacingDirection.x > 0);
        }

        [Fact]
        public void DriveTowards_MovingDown_FacingDirectionYIsPositive()
        {
            var motor = new VehicleMotor(speed: 2.0);
            motor.GridPosition  = new Vector<int>(0, 0);
            motor.WorldPosition = new Vector<double>(0, 0);

            motor.DriveTowards(new Vector<int>(0, 5), 0.016, null!, new TestVehicle());

            Assert.True(motor.FacingDirection.y > 0);
        }

        [Fact]
        public void DriveTowards_FacingDirection_IsNormalised()
        {
            var motor = new VehicleMotor(speed: 3.0);
            motor.GridPosition  = new Vector<int>(0, 0);
            motor.WorldPosition = new Vector<double>(0, 0);

            motor.DriveTowards(new Vector<int>(3, 4), 0.01, null!, new TestVehicle());

            double length = Vector.TwoNorm(motor.FacingDirection);
            Assert.InRange(length, 0.99, 1.01); // unit vector
        }

        // ---------------------------------------------------------------
        // Speed impact
        // ---------------------------------------------------------------

        [Fact]
        public void DriveTowards_FasterMotor_MovesMorePerTick()
        {
            var slow = new VehicleMotor(speed: 1.0);
            slow.GridPosition  = new Vector<int>(0, 0);
            slow.WorldPosition = new Vector<double>(0, 0);

            var fast = new VehicleMotor(speed: 4.0);
            fast.GridPosition  = new Vector<int>(0, 0);
            fast.WorldPosition = new Vector<double>(0, 0);

            var target = new Vector<int>(10, 0);
            var vehicle = new TestVehicle();
            slow.DriveTowards(target, 0.1, null!, vehicle);
            fast.DriveTowards(target, 0.1, null!, vehicle);

            Assert.True(fast.WorldPosition.x > slow.WorldPosition.x);
        }
    }
}
