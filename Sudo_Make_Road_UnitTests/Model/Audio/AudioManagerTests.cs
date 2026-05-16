//using Sudo_Make_Road.Model.Audio;
//using Sudo_Make_Road.Model.Types.Enums;
//using Sudo_Make_Road.ViewModel.Renderers;
//using System;
//using System.Threading;
//using System.Windows;
//using System.Windows.Threading;
//using Xunit;

//namespace Sudo_Make_Road_UnitTests.Model.Audio
//{
//    public class AudioManagerTests
//    {
//        private static readonly object _appLock = new object();
//        private void RunOnUIThread(Action action)
//        {
//            Exception? exception = null;
//            var thread = new Thread(() =>
//            {
//                try
//                {
//                    lock (_appLock)
//                    {
//                        if (Application.Current == null)
//                        {
//                            new Application();
//                        }
//                    }
//                    action();
//                }
//                catch (Exception ex)
//                {
//                    exception = ex;
//                }
//            });
//            thread.SetApartmentState(ApartmentState.STA);
//            thread.Start();
//            thread.Join();

//            if (exception != null)
//            {
//                throw exception;
//            }
//        }
//        private void FlushDispatcher()
//        {
//            Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.Background);
//        }

//        private void DoEvents()
//        {
//            DispatcherFrame frame = new DispatcherFrame();
//            Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, new DispatcherOperationCallback(ExitFrame), frame);
//            Dispatcher.PushFrame(frame);
//        }

//        private object? ExitFrame(object frame)
//        {
//            ((DispatcherFrame)frame).Continue = false;
//            return null;
//        }

//        [Fact]
//        public void Constructor_InitializesWithoutException()
//        {
//            RunOnUIThread(() =>
//            {
//                using var audio = new AudioManager();
//                Assert.NotNull(audio);
//            });
//        }

//        [Fact]
//        public void PlayTheme_ExecutesWithoutException()
//        {
//            RunOnUIThread(() =>
//            {
//                using var audio = new AudioManager();
//                audio.PlayTheme();
//                DoEvents();
//            });
//        }

//        [Fact]
//        public void Update_TransitionsWeatherAndDucksVolume()
//        {
//            RunOnUIThread(() =>
//            {
//                using var audio = new AudioManager();

//                // 1. Switch to Rain
//                audio.Update(WeatherType.Raining);
//                FlushDispatcher();

//                // Process a few ticks of fading
//                for (int i = 0; i < 3; i++)
//                {
//                    audio.Update(WeatherType.Raining);
//                    FlushDispatcher();
//                }

//                // 2. Switch to Heavy Rain
//                audio.Update(WeatherType.HeavyRaining);
//                FlushDispatcher();

//                for (int i = 0; i < 3; i++)
//                {
//                    audio.Update(WeatherType.HeavyRaining);
//                    FlushDispatcher();
//                }

//                // 3. Switch to Clear
//                audio.Update(WeatherType.Clear);
//                FlushDispatcher();

//                for (int i = 0; i < 3; i++)
//                {
//                    audio.Update(WeatherType.Clear);
//                    FlushDispatcher();
//                }
//            });
//        }

//        [Fact]
//        public void Dispose_ClosesAllPlayers()
//        {
//            RunOnUIThread(() =>
//            {
//                var audio = new AudioManager();
//                audio.Update(WeatherType.Snowing);
//                DoEvents();

//                audio.Dispose();
//                DoEvents();
//            });
//        }
//    }
//}