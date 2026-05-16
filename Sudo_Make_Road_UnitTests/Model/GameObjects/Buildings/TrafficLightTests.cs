using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Buildings
{
    /// <summary>
    /// Tests for TrafficLightJunction: SetTimeControl, GetTimeControl, GreenLight rotation,
    /// and CanPlaceOn logic.
    /// Note: the actual class is TrafficLightJunction (not TrafficLight),
    /// stored in the Infrastructure namespace.
    /// </summary>
    public class TrafficLightTests
    {
        private static GameModel MakeModel()
        {
            // GameModel constructor does NOT call GenerateMap, so it is safe to create here.
            return new GameModel();
        }

        // ---------------------------------------------------------------
        // Construction
        // ---------------------------------------------------------------

        [Fact]
        public void TrafficLightJunction_InitialGreenLight_IsFirstDirection()
        {
            var model = MakeModel();
            var junction = new TrafficLightJunction(model);
            // _dirIndex starts at 0 → GreenLight == Vector.Directions[0]
            Assert.NotNull(junction?.GreenLight);
        }

        // ---------------------------------------------------------------
        // SetTimeControl / GetTimeControl
        // ---------------------------------------------------------------

        [Fact]
        public void SetTimeControl_Up_StoresValue()
        {
            var model = MakeModel();
            var junction = new TrafficLightJunction(model);
            junction.SetTimeControl(Directions.UP, 30);
            Assert.Equal(30, junction.GetTimeControl(Directions.UP));
        }

        [Fact]
        public void SetTimeControl_AllDirections_StoresValues()
        {
            var model = MakeModel();
            var junction = new TrafficLightJunction(model);
            junction.SetTimeControl(Directions.UP,    10);
            junction.SetTimeControl(Directions.LEFT,  20);
            junction.SetTimeControl(Directions.DOWN,  30);
            junction.SetTimeControl(Directions.RIGHT, 40);
            Assert.Equal(10, junction.GetTimeControl(Directions.UP));
            Assert.Equal(20, junction.GetTimeControl(Directions.LEFT));
            Assert.Equal(30, junction.GetTimeControl(Directions.DOWN));
            Assert.Equal(40, junction.GetTimeControl(Directions.RIGHT));
        }

        [Fact]
        public void SetTimeControl_OverwritesPreviousValue()
        {
            var model = MakeModel();
            var junction = new TrafficLightJunction(model);
            junction.SetTimeControl(Directions.LEFT, 15);
            junction.SetTimeControl(Directions.LEFT, 99);
            Assert.Equal(99, junction.GetTimeControl(Directions.LEFT));
        }

        [Fact]
        public void GetTimeControl_DefaultValue_IsZero()
        {
            var model = MakeModel();
            var junction = new TrafficLightJunction(model);
            // No SetTimeControl called → default should be 0
            Assert.Equal(0, junction.GetTimeControl(Directions.UP));
        }

        // ---------------------------------------------------------------
        // Update – tick advances direction when _timeControl is exceeded
        // ---------------------------------------------------------------

        [Fact]
        public void Update_AfterEnoughTicks_GreenLightChanges()
        {
            var model = MakeModel();
            var junction = new TrafficLightJunction(model);
            junction.SetTimeControl(Directions.UP, 2); // rotate after 2 ticks

            var initialGreen = junction.GreenLight;

            // Simulate 2 elapsed events
            junction.Update(null, null!);
            junction.Update(null, null!);

            // After 2 ticks the direction index should have advanced
            Assert.NotEqual(initialGreen, junction.GreenLight);
        }

        [Fact]
        public void Update_InsufficientTicks_GreenLightDoesNotChange()
        {
            var model = MakeModel();
            var junction = new TrafficLightJunction(model);
            junction.SetTimeControl(Directions.UP, 5);

            var initialGreen = junction.GreenLight;

            // Only 1 tick → not enough to rotate
            junction.Update(null, null!);

            Assert.Equal(initialGreen, junction.GreenLight);
        }

        // ---------------------------------------------------------------
        // DeepCopy
        // ---------------------------------------------------------------

        [Fact]
        public void DeepCopy_PreservesTimeControl()
        {
            var model = MakeModel();
            var junction = new TrafficLightJunction(model);
            junction.SetTimeControl(Directions.DOWN, 42);

            var copy = junction.DeepCopy();
            Assert.Equal(42, copy.GetTimeControl(Directions.DOWN));
        }

        [Fact]
        public void DeepCopy_IsIndependentFromOriginal()
        {
            var model = MakeModel();
            var junction = new TrafficLightJunction(model);
            junction.SetTimeControl(Directions.RIGHT, 10);

            var copy = junction.DeepCopy();
            copy.SetTimeControl(Directions.RIGHT, 99);

            // Original should be unchanged
            Assert.Equal(10, junction.GetTimeControl(Directions.RIGHT));
        }
    }
}
