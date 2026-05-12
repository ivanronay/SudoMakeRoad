using Sudo_Make_Road.Model.Types.Enums;
using System.Windows;
using System.Windows.Media;

namespace Sudo_Make_Road.Model.Audio
{
    public class AudioManager : IDisposable
    {
        // DEFINE ALL SOUNDS HERE
        private static readonly Uri THEME_SONG = new Uri("Assets/Audio/Theme.mp3", UriKind.Relative);
        private static readonly Uri RAIN_SOUND = new Uri("Assets/Audio/Rain.mp3", UriKind.Relative);
        private static readonly Uri HEAVY_RAIN_SOUND = new Uri("Assets/Audio/HeavyRain.mp3", UriKind.Relative);
        private static readonly Uri WIND_SOUND = new Uri("Assets/Audio/Wind.mp3", UriKind.Relative);
        private static readonly Uri HEAVY_WIND_SOUND = new Uri("Assets/Audio/HeavyWind.mp3", UriKind.Relative);

        // PLAYERS
        private MediaPlayer? _themePlayer;
        private Dictionary<WeatherType, MultiMediaPlayer> _weatherPlayers = new Dictionary<WeatherType, MultiMediaPlayer>();
        private Dictionary<WeatherType, double> _weatherVolumes = new Dictionary<WeatherType, double>();

        private WeatherType _currentWeatherState = WeatherType.Clear;
        private MultiMediaPlayer? _fadingOutPlayer = null;
        private MultiMediaPlayer? _fadingInPlayer = null;
        private double _fadeSpeed = 0.02; // Lower value = slower fade

        private bool _isHeadless = false;
        public AudioManager()
        {
            if (Application.Current == null)
            {
                _isHeadless = true;
                return;
            }

            // Must be called on the UI thread due to MediaPlayer creation
            Application.Current.Dispatcher?.Invoke(() =>
            {
                // Single player for theme music
                _themePlayer = new MediaPlayer();
                _themePlayer.Open(THEME_SONG);
                _themePlayer.MediaEnded += (s, e) => { _themePlayer.Position = TimeSpan.Zero; _themePlayer.Play(); };
                _themePlayer.Volume = 1.0;
     
                // Initialize Weather Players and their target volumes
                AddWeatherSound(WeatherType.Raining, RAIN_SOUND, 0.6);
                AddWeatherSound(WeatherType.HeavyRaining, HEAVY_RAIN_SOUND, 0.7);
                AddWeatherSound(WeatherType.Snowing, WIND_SOUND, 0.6);
                AddWeatherSound(WeatherType.HeavySnowing, HEAVY_WIND_SOUND, 0.6);
            });
        }
        // Helper to keep initialization clean
        private void AddWeatherSound(WeatherType type, Uri uri, double volume)
        {
            _weatherPlayers[type] = new MultiMediaPlayer(uri, 2, loop: true);
            _weatherVolumes[type] = volume;
            _weatherPlayers[type].Volume = 0; // Start all sounds silently
        }
        public void PlayTheme()
        {
            if (_isHeadless) return;
            Application.Current.Dispatcher.Invoke(() => _themePlayer?.Play());
        }

        public void Update(WeatherType newWeather)
        {
            // THREAD-SAFE: All audio commands must be dispatched to the UI thread
            Application.Current?.Dispatcher?.InvokeAsync(() =>
            {
                // Check if a new transition needs to start
                if (newWeather != _currentWeatherState && _fadingInPlayer == null)
                {
                    // The currently active sound must now fade out
                    if (_weatherPlayers.TryGetValue(_currentWeatherState, out var playerToFadeOut))
                    {
                        _fadingOutPlayer = playerToFadeOut;
                    }

                    // The new weather sound must now fade in
                    if (_weatherPlayers.TryGetValue(newWeather, out var playerToFadeIn))
                    {
                        _fadingInPlayer = playerToFadeIn;
                        _fadingInPlayer.Volume = 0; // Start silently
                        _fadingInPlayer.Play();
                    }
                    _currentWeatherState = newWeather;
                }

                // Process the fade-out every tick
                if (_fadingOutPlayer != null)
                {
                    _fadingOutPlayer.Volume -= _fadeSpeed;
                    if (_fadingOutPlayer.Volume <= 0)
                    {
                        _fadingOutPlayer.StopAll();
                        _fadingOutPlayer = null; // Fade complete
                    }
                }

                // Process the fade-in every tick
                if (_fadingInPlayer != null)
                {
                    double targetVolume = _weatherVolumes[_currentWeatherState];
                    _fadingInPlayer.Volume += _fadeSpeed;
                    if (_fadingInPlayer.Volume >= targetVolume)
                    {
                        _fadingInPlayer.Volume = targetVolume; // Clamp to target
                        _fadingInPlayer = null; // Fade complete
                    }
                }

                // Audio Ducking for the theme song
                if (_themePlayer == null) return;
                bool isWeatherActive = _currentWeatherState != WeatherType.Clear;
                double targetThemeVol = isWeatherActive ? 0.7 : 1.0;
                _themePlayer.Volume += (targetThemeVol - _themePlayer.Volume) * 0.05;
            });
        }

        public void Dispose()
        {
            if (_isHeadless) return;
            Application.Current?.Dispatcher?.Invoke(() =>
            {
                _themePlayer?.Stop();
                _themePlayer?.Close();
                foreach (var player in _weatherPlayers.Values) player.Close();
            });
        }
    }
}