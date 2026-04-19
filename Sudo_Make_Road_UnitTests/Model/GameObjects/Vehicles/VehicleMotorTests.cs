using Sudo_Make_Road.Model.GameObjects.Vehicles;
using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Vehicles
{
    public class VehicleMotorTests
    {
        // ---------------------------------------------------------------
        // DriveTowards – arrival detection
        // ---------------------------------------------------------------

        [Fact]
        public void DriveTowards_AlreadyAtTarget_ArrivesImmediately()
        {
            var motor = new VehicleMotor(speed: 2.0);
            var target = new Vector<int>(3, 3);
            // Place the motor exactly on the target
            motor.GridPosition = target;
            motor.WorldPosition = Vector.IntToDouble(target);

            bool arrived = motor.DriveTowards(target, deltaTime: 0.016, null);
            Assert.True(arrived);
        }

        [Fact]
        public void DriveTowards_FarFromTarget_DoesNotArrive()
        {
            var motor = new VehicleMotor(speed: 2.0);
            motor.GridPosition = new Vector<int>(0, 0);
            motor.WorldPosition = new Vector<double>(0, 0);

            bool arrived = motor.DriveTowards(new Vector<int>(5, 0), deltaTime: 0.016, null);
            Assert.False(arrived);
        }

        [Fact]
        public void DriveTowards_AfterArrival_GridPositionSnapsToTarget()
        {
            var motor = new VehicleMotor(speed: 100.0); // very fast
            var target = new Vector<int>(1, 0);
            motor.GridPosition = new Vector<int>(0, 0);
            motor.WorldPosition = new Vector<double>(0.96, 0); // very close

            motor.DriveTowards(target, deltaTime: 0.016, null);

            Assert.Equal(target, motor.GridPosition);
        }

        [Fact]
        public void DriveTowards_MovesCloserToTarget()
        {
            var motor = new VehicleMotor(speed: 2.0);
            motor.GridPosition = new Vector<int>(0, 0);
            motor.WorldPosition = new Vector<double>(0, 0);

            var target = new Vector<int>(10, 0);
            motor.DriveTowards(target, deltaTime: 0.1, null);

            // World position should have advanced towards x=10
            Assert.True(motor.WorldPosition.x > 0);
        }

        // ---------------------------------------------------------------
        // FacingDirection
        // ---------------------------------------------------------------

        [Fact]
        public void DriveTowards_UpdatesFacingDirection()
        {
            var motor = new VehicleMotor(speed: 2.0);
            motor.GridPosition = new Vector<int>(0, 0);
            motor.WorldPosition = new Vector<double>(0, 0);

            motor.DriveTowards(new Vector<int>(1, 0), deltaTime: 0.016, null);

            // Moving right → x component of facing should be positive
            Assert.True(motor.FacingDirection.x > 0);
        }

        // ---------------------------------------------------------------
        // Speed impact
        // ---------------------------------------------------------------

        [Fact]
        public void DriveTowards_FasterMotor_MovesMorePerTick()
        {
            var slow = new VehicleMotor(speed: 1.0);
            slow.GridPosition = new Vector<int>(0, 0);
            slow.WorldPosition = new Vector<double>(0, 0);

            var fast = new VehicleMotor(speed: 4.0);
            fast.GridPosition = new Vector<int>(0, 0);
            fast.WorldPosition = new Vector<double>(0, 0);

            var target = new Vector<int>(10, 0);
            slow.DriveTowards(target, deltaTime: 0.1, null);
            fast.DriveTowards(target, deltaTime: 0.1, null);

            Assert.True(fast.WorldPosition.x > slow.WorldPosition.x);
        }
    }
}
