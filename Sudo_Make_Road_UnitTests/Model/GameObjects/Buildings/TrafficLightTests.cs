using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Infrastructure;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Buildings
{
    public class TrafficLightTests
    {
        [Fact]
        public void TrafficLight_DefaultGreenLightDuration_IsFive()
        {
            var light = new TrafficLightJunction();
            Assert.Equal(5, light.GreenLightDurationInSeconds);
        }

        [Fact]
        public void TrafficLight_SetGreenLightDuration_UpdatesValue()
        {
            var light = new TrafficLightJunction();
            light.GreenLightDurationInSeconds = 10;
            Assert.Equal(10, light.GreenLightDurationInSeconds);
        }

        [Fact]
        public void TrafficLight_MultipleInstances_AreIndependent()
        {
            var a = new TrafficLightJunction();
            var b = new TrafficLightJunction();
            b.GreenLightDurationInSeconds = 15;
            Assert.Equal(5, a.GreenLightDurationInSeconds);
        }
    }
}
