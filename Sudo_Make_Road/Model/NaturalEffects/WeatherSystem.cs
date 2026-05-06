using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road.Model.NaturalEffects
{
    public class WeatherSystem
    {
        public WeatherType CurrentWeather { get; private set; } = WeatherType.Clear;

        private double _weatherTimer = 0;
        private double weatherDuratiuonSeconds = 60.0;

        public void Update(double deltaTime)
        {
            _weatherTimer += deltaTime;
            if (_weatherTimer >= weatherDuratiuonSeconds)
            {
                _weatherTimer -= weatherDuratiuonSeconds;
                AdvanceWeather();
            }
        }

        private void AdvanceWeather()
        {
            CurrentWeather = CurrentWeather switch
            {
                WeatherType.Clear => WeatherType.Raining,
                WeatherType.Raining => WeatherType.HeavyRaining,
                WeatherType.HeavyRaining => WeatherType.Snowing,
                WeatherType.Snowing => WeatherType.HeavySnowing,
                WeatherType.HeavySnowing => WeatherType.Clear,
                _ => WeatherType.Clear
            };
        }

        public void SetWeatherDuratiuonSeconds(double weatherDuratiuonSeconds)
        {
            this.weatherDuratiuonSeconds = weatherDuratiuonSeconds;
        }
    }
}
