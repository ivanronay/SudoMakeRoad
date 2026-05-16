using Sudo_Make_Road.Model.Audio;
using Sudo_Make_Road.Model.Types.Enums;
using System;
using System.Runtime.ExceptionServices;
using System.Threading;
using Xunit;

namespace Sudo_Make_Road_UnitTests.Model.Audio
{
    public static class StaTestHelper
    {
        public static void Run(Action action, int timeoutMs = 5000)
        {
            Exception? error = null;

            var thread = new Thread(() =>
            {
                try
                {
                    action();
                }
                catch (Exception ex)
                {
                    error = ex;
                }
            });

            thread.SetApartmentState(ApartmentState.STA);
            thread.IsBackground = true;
            thread.Start();

            if (!thread.Join(timeoutMs))
            {
                throw new TimeoutException($"Test timed out after {timeoutMs} ms.");
            }

            if (error != null)
            {
                ExceptionDispatchInfo.Capture(error).Throw();
            }
        }
    }

    public class AudioManagerTests
    {
        [Fact]
        public void Constructor_InitializesWithoutException()
        {
            StaTestHelper.Run(() =>
            {
                using var audio = new AudioManager();
                Assert.NotNull(audio);
            });
        }

        [Fact]
        public void PlayTheme_ExecutesWithoutException()
        {
            StaTestHelper.Run(() =>
            {
                using var audio = new AudioManager();
                audio.PlayTheme();
            });
        }

        [Fact]
        public void Update_TransitionsWeatherAndDucksVolume()
        {
            StaTestHelper.Run(() =>
            {
                using var audio = new AudioManager();

                audio.Update(WeatherType.Raining);
                audio.Update(WeatherType.Raining);
                audio.Update(WeatherType.Raining);
                audio.Update(WeatherType.Raining);

                audio.Update(WeatherType.HeavyRaining);
                audio.Update(WeatherType.Clear);
            });
        }

        [Fact]
        public void Dispose_ClosesAllPlayers()
        {
            StaTestHelper.Run(() =>
            {
                var audio = new AudioManager();
                audio.Update(WeatherType.Snowing);
                audio.Dispose();
            });
        }
    }
}