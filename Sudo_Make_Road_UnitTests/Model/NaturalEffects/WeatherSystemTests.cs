using Sudo_Make_Road.Model.NaturalEffects;
using Sudo_Make_Road.Model.Types.Enums;
using Xunit;

namespace Sudo_Make_Road_UnitTests.Model.NaturalEffects
{
    public class WeatherSystemTests
    {
        [Fact]
        public void InitialWeather_IsClear()
        {
            var weather = new WeatherSystem();
            Assert.Equal(WeatherType.Clear, weather.CurrentWeather);
        }

        [Fact]
        public void Update_AdvancesWeatherAfterDuration()
        {
            var weather = new WeatherSystem();
            weather.SetWeatherDuratiuonSeconds(1.0); // 1 second duration

            // Advance by 0.5 seconds, should not change
            weather.Update(0.5);
            Assert.Equal(WeatherType.Clear, weather.CurrentWeather);

            // Advance by another 0.6 seconds (total 1.1), should change
            weather.Update(0.6);
            Assert.Equal(WeatherType.Raining, weather.CurrentWeather);
        }

        [Fact]
        public void Update_CyclesThroughAllWeatherTypes()
        {
            var weather = new WeatherSystem();
            weather.SetWeatherDuratiuonSeconds(1.0);

            // Initial: Clear
            Assert.Equal(WeatherType.Clear, weather.CurrentWeather);

            // Advance to next: Raining
            weather.Update(1.1);
            Assert.Equal(WeatherType.Raining, weather.CurrentWeather);

            // Advance to next: HeavyRaining
            weather.Update(1.1);
            Assert.Equal(WeatherType.HeavyRaining, weather.CurrentWeather);

            // Advance to next: Snowing
            weather.Update(1.1);
            Assert.Equal(WeatherType.Snowing, weather.CurrentWeather);

            // Advance to next: HeavySnowing
            weather.Update(1.1);
            Assert.Equal(WeatherType.HeavySnowing, weather.CurrentWeather);

            // Advance to next: Clear (wraps around)
            weather.Update(1.1);
            Assert.Equal(WeatherType.Clear, weather.CurrentWeather);
        }

        [Fact]
        public void SetWeatherDuratiuonSeconds_ChangesDuration()
        {
            var weather = new WeatherSystem();
            weather.SetWeatherDuratiuonSeconds(10.0); // 10 seconds duration

            weather.Update(5.0); // Halfway
            Assert.Equal(WeatherType.Clear, weather.CurrentWeather);

            weather.Update(5.1); // Exceeds duration
            Assert.Equal(WeatherType.Raining, weather.CurrentWeather);
        }
    }
}
