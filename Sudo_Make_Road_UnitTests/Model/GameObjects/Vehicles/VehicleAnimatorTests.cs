using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Vehicles;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;
using System.Reflection;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Vehicles
{
    /// <summary>
    /// Tests for VehicleAnimator (tested indirectly via Vehicle.Animator):
    ///   - Initial state is Idle
    ///   - State becomes Loading when vehicle is waiting (isWaiting = true)
    ///   - State returns to Idle when there is no path
    ///   - VisualPosition is updated to WorldPosition on first update
    ///   - CurrentFrame advances during Loading animation
    ///   - CurrentFrame resets on Idle
    /// </summary>
    public class VehicleAnimatorTests
    {
        // ---------------------------------------------------------------
        // Helpers
        // ---------------------------------------------------------------

        /// <summary>Creates a concrete truck for testing the animator.</summary>
        private static MetallurgyTruck MakeTruck()
        {
            var truck = new MetallurgyTruck();
            truck.GridPosition = new Vector<int>(0, 0);
            return truck;
        }

        // ---------------------------------------------------------------
        // Initial state
        // ---------------------------------------------------------------

        [Fact]
        public void InitialAnimState_IsIdle()
        {
            var truck = MakeTruck();
            Assert.Equal(AnimState.Idle, truck.Animator.State);
        }

        [Fact]
        public void InitialCurrentFrame_IsZero()
        {
            var truck = MakeTruck();
            Assert.Equal(0, truck.Animator.CurrentFrame);
        }

        // ---------------------------------------------------------------
        // Loading state (isWaiting = true)
        // ---------------------------------------------------------------

        [Fact]
        public void UpdateVisuals_WhenWaiting_StateIsLoading()
        {
            var truck = MakeTruck();
            truck.Animator.UpdateVisuals(truck, isWaiting: true, deltaTime: 0.1);
            Assert.Equal(AnimState.Loading, truck.Animator.State);
        }

        [Fact]
        public void UpdateVisuals_WhenWaiting_CurrentFrameAdvancesOverTime()
        {
            var truck = MakeTruck();
            // Call with enough time that (totalTimer * 8) % LoadFrames should change
            truck.Animator.UpdateVisuals(truck, isWaiting: true, deltaTime: 0.5);
            // frame = (int)(0.5 * 8) % 12 = 4
            Assert.Equal(4, truck.Animator.CurrentFrame);
        }

        [Fact]
        public void UpdateVisuals_WhenWaiting_CurrentFrameWrapsAtLoadFrames()
        {
            var truck = MakeTruck();
            // total time = 1.5s → (int)(1.5 * 8) % 12 = 12 % 12 = 0
            truck.Animator.UpdateVisuals(truck, isWaiting: true, deltaTime: 1.5);
            Assert.Equal(0, truck.Animator.CurrentFrame);
        }

        // ---------------------------------------------------------------
        // Idle state (no path)
        // ---------------------------------------------------------------

        [Fact]
        public void UpdateVisuals_NoPath_StateIsIdle()
        {
            var truck = MakeTruck();
            // No route added → HasPath is false → should be Idle
            truck.Animator.UpdateVisuals(truck, isWaiting: false, deltaTime: 0.1);
            Assert.Equal(AnimState.Idle, truck.Animator.State);
        }

        [Fact]
        public void UpdateVisuals_Idle_CurrentFrameIsZero()
        {
            var truck = MakeTruck();
            // Force a loading state first, then switch back to idle
            truck.Animator.UpdateVisuals(truck, isWaiting: true, deltaTime: 0.5);
            truck.Animator.UpdateVisuals(truck, isWaiting: false, deltaTime: 0.1);
            Assert.Equal(0, truck.Animator.CurrentFrame);
        }

        // ---------------------------------------------------------------
        // VisualPosition initialization
        // ---------------------------------------------------------------

        [Fact]
        public void UpdateVisuals_FirstCall_VisualPositionMatchesWorldPosition()
        {
            var truck = MakeTruck();
            truck.GridPosition = new Vector<int>(3, 7);

            truck.Animator.UpdateVisuals(truck, isWaiting: false, deltaTime: 0.1);

            // After idle update, VisualPosition is snapped to WorldPosition
            Assert.Equal(truck.Motor.WorldPosition.x, truck.Animator.VisualPosition.x, precision: 5);
            Assert.Equal(truck.Motor.WorldPosition.y, truck.Animator.VisualPosition.y, precision: 5);
        }

        [Fact]
        public void UpdateVisuals_Idle_VisualPositionStaysAtWorldPosition()
        {
            var truck = MakeTruck();
            truck.GridPosition = new Vector<int>(5, 2);
            truck.Animator.UpdateVisuals(truck, isWaiting: false, deltaTime: 0.1);
            truck.Animator.UpdateVisuals(truck, isWaiting: false, deltaTime: 0.1);

            Assert.Equal(5.0, truck.Animator.VisualPosition.x, precision: 5);
            Assert.Equal(2.0, truck.Animator.VisualPosition.y, precision: 5);
        }

        // ---------------------------------------------------------------
        // Testing turning
        // ---------------------------------------------------------------

        private class TestVehicle : Vehicle
        {
            public override Vehicle Clone() => new TestVehicle();
            public override bool IsStationCompatible(Sudo_Make_Road.Model.GameObjects.Buildings.Station station) => true;
            public override int DriveFrames => 6;
            public override int TurnFrames => 6;
            public override int LoadFrames => 6;
        }

        [Fact]
        public void UpdateVisuals_IsWaitingTrue_SetsLoadingState()
        {
            var vehicle = new TestVehicle();
            var animator = new VehicleAnimator();

            animator.UpdateVisuals(vehicle, true, 0.1);

            Assert.Equal(AnimState.Loading, animator.State);
            Assert.Equal(TurnType.None, animator.CurrentTurn);
        }

        [Fact]
        public void UpdateVisuals_NoPath_SetsIdleState()
        {
            var vehicle = new TestVehicle();
            var animator = new VehicleAnimator();

            animator.UpdateVisuals(vehicle, false, 0.1);

            Assert.Equal(AnimState.Idle, animator.State);
            Assert.Equal(TurnType.None, animator.CurrentTurn);
            Assert.Equal(0, animator.CurrentFrame);
        }

        [Fact]
        public void UpdateVisuals_DrivingStraight_SetsDrivingState()
        {
            var vehicle = new TestVehicle();
            var animator = new VehicleAnimator();

            SetHasPath(vehicle.Navigator, true);
            SetPathQueue(vehicle.Navigator, new Queue<Vector<int>>(new[] { new Vector<int>(0, 1) }));
            vehicle.Motor.GridPosition = new Vector<int>(0, 0);
            vehicle.Motor.WorldPosition = new Vector<double>(0, 0);

            animator.UpdateVisuals(vehicle, false, 0.1);

            Assert.Equal(AnimState.Driving, animator.State);
            Assert.Equal(TurnType.None, animator.CurrentTurn);
            Assert.Equal(Direction.South, animator.CurrentDirection);
        }

        [Fact]
        public void UpdateVisuals_EnteringIntersection_SetsTurningState()
        {
            var vehicle = new TestVehicle();
            var animator = new VehicleAnimator();

            SetHasPath(vehicle.Navigator, true);
            SetPathQueue(vehicle.Navigator, new Queue<Vector<int>>(new[] { new Vector<int>(0, 1), new Vector<int>(1, 1) }));
            vehicle.Motor.GridPosition = new Vector<int>(0, 0);
            vehicle.Motor.WorldPosition = new Vector<double>(0, 0.6);

            animator.UpdateVisuals(vehicle, false, 0.1);

            Assert.Equal(AnimState.Turning, animator.State);
            Assert.Equal(TurnType.S_to_E, animator.CurrentTurn);
        }

        private void SetHasPath(VehicleNavigator navigator, bool hasPath)
        {
            if (hasPath)
            {
                SetPathQueue(navigator, new Queue<Vector<int>>(new[] { new Vector<int>(1, 1) }));
            }
            else
            {
                SetPathQueue(navigator, new Queue<Vector<int>>());
            }
        }

        private void SetPathQueue(VehicleNavigator navigator, Queue<Vector<int>> queue)
        {
            var field = typeof(VehicleNavigator).GetField("_currentPath", BindingFlags.NonPublic | BindingFlags.Instance);
            field?.SetValue(navigator, queue);
        }
    }
}
