using Sudo_Make_Road.Model.GameObjects.Buildings;
using System;
using Xunit;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Buildings
{
    public class ProductivityCurveTests
    {
        [Fact]
        public void GetMultiplier_ReturnsValueWithinMinAndMax()
        {
            double min = 0.5;
            double max = 1.5;
            var curve = new ProductivityCurve(min, max, 0.1);

            // Test across multiple ticks to ensure it stays within bounds
            for (int tick = 0; tick < 100; tick++)
            {
                double multiplier = curve.GetMultiplier(tick);
                Assert.True(multiplier >= min, $"Multiplier {multiplier} is less than min {min}");
                Assert.True(multiplier <= max, $"Multiplier {multiplier} is greater than max {max}");
            }
        }

        [Fact]
        public void GetMultiplier_WithDefaultParameters_ReturnsValueWithinDefaultBounds()
        {
            var curve = new ProductivityCurve(); // Default min = 0.9, max = 1.1

            for (int tick = 0; tick < 100; tick++)
            {
                double multiplier = curve.GetMultiplier(tick);
                Assert.True(multiplier >= 0.9);
                Assert.True(multiplier <= 1.1);
            }
        }

        [Fact]
        public void GetMultiplier_ChangesOverTime()
        {
            var curve = new ProductivityCurve(0.5, 1.5, 0.1);

            double value1 = curve.GetMultiplier(0);
            double value2 = curve.GetMultiplier(10); // 10 ticks later

            // Because it's a sine wave, the value should change over time (unless speed is 0 or offset aligns perfectly, which is extremely rare for speed=0.1 over 10 ticks)
            Assert.NotEqual(value1, value2);
        }
    }
}
