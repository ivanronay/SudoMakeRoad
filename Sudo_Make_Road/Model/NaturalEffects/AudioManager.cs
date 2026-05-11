using Sudo_Make_Road.Model.Types.Enums;
using System.Windows.Media;

namespace Sudo_Make_Road.Model.Systems
{
    public class AudioManager
    {
        // The Theme Song
        private MediaPlayer _themePlayer = new MediaPlayer();

        private Dictionary<string, MediaPlayer> _weatherPlayers = new Dictionary<string, MediaPlayer>();
        private string _currentActiveWeatherSound = "";

        public AudioManager()
        {
            InitializeWeatherPlayers();
        }

        private void InitializeWeatherPlayers()
        {
            // Setup your loopable weather files here
            string[] sounds = { "Light_rain", "Heavy_rain", "Light_wind", "Heavy_wind" };
            foreach (var sound in sounds)
            {
                var player = new MediaPlayer();
                player.Open(new Uri($"pack://application:,,,/Assets/Audio/{sound}.mp3"));
                player.Volume = 0; // Start silent
                _weatherPlayers.Add(sound, player);
            }
        }

        public void PlayTheme()
        {
            _themePlayer.Open(new Uri("pack://application:,,,/Assets/Audio/Game_theme_song.mp3"));
            _themePlayer.Volume = 0.6;

            // When the song ends, play it again
            _themePlayer.MediaEnded += (s, e) => _themePlayer.Play();
            _themePlayer.Play();
        }

        public void UpdateWeatherAudio(WeatherType weather)
        {
            string targetSound = weather switch
            {
                WeatherType.Clear => "",
                WeatherType.Raining => "Light_rain",
                WeatherType.HeavyRaining => "Heavy_rain",
                WeatherType.Snowing => "Light_wind",
                WeatherType.HeavySnowing => "Heavy_wind",
                _ => ""
            };

            // If it's raining or snowing, lower music to 30%. If clear, 60%.
            double themeVol = (weather == WeatherType.Clear) ? 0.6 : 0.4;
            _themePlayer.Volume = themeVol;

            // Handle the Weather Sound Transitions
            if (_currentActiveWeatherSound != targetSound)
            {
                // Stop the old sound
                if (!string.IsNullOrEmpty(_currentActiveWeatherSound))
                {
                    _weatherPlayers[_currentActiveWeatherSound].Stop();
                    _weatherPlayers[_currentActiveWeatherSound].Volume = 0;
                }

                _currentActiveWeatherSound = targetSound;

                // Start the new sound
                if (!string.IsNullOrEmpty(_currentActiveWeatherSound))
                {
                    var player = _weatherPlayers[_currentActiveWeatherSound];
                    player.Volume = 0.4; // Set a comfortable weather volume
                    player.Play();

                    // Loop the weather sound too!
                    player.MediaEnded += (s, e) => player.Position = TimeSpan.Zero; // Reset to start
                    player.Play();
                }
            }
        }
    }
}