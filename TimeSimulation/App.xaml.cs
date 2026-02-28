using System.Diagnostics;
using System.Windows;
using TimeSimulation.ViewModel;

namespace TimeSimulation
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private Logic _logic;
        private VM _viewModel;
        private MainWindow _view;

        // CancellationTokens are used for notifying a thread to stop.
        // CancellationTokenSources are a wrapper to manage these automatically
        private CancellationTokenSource _token_source;

        // A PeriodicTimer is a multithreading timer that is not reentrant (can be awaited)
        // It also interacts well with CancellationTokens automatically
        private PeriodicTimer _timer;
        private SimulationSettings _settings = new SimulationSettings();

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            _logic = new Logic(_settings);
            _viewModel = new VM(_logic, _settings);
            _view = new MainWindow();

            _view.DataContext = _viewModel;
            _view.Show();

            _token_source = new CancellationTokenSource();
            _timer = new PeriodicTimer(TimeSpan.FromSeconds(1f / _settings.fps));
            
            // Call main loop only after window is rendered
            _view.ContentRendered += (o, args) => { GameLoopAsync(_token_source.Token); };   
        }

        public void GameLoopAsync(CancellationToken token)
        {
            long last_time = Stopwatch.GetTimestamp();
            long now;
            Task.Run(async () =>
            {
                while (await _timer.WaitForNextTickAsync(token))
                {
                    try
                    {
                        now = Stopwatch.GetTimestamp();
                        float dtime = (float)(now - last_time) / Stopwatch.Frequency;
                        _logic.Update(dtime);
                        await Dispatcher.InvokeAsync(() => _viewModel.Update());
                        last_time = now;
                    }
                    catch (OperationCanceledException)
                    {
                        // Timer was cancelled, exit the loop
                        break;
                    }
                }
            });
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _token_source.Cancel(); // Notify the game loop to stop
            _token_source.Dispose();
            _timer.Dispose();
            base.OnExit(e);
        }
    }
}
