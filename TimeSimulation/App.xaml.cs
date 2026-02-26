using System.Configuration;
using System.Data;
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

        private PeriodicTimer _timer;
        private SimulationSettings _settings = new SimulationSettings();
        public App()
        {
            _logic = new Logic(_settings);
            _viewModel = new VM(_logic, _settings);
            _view = new MainWindow();

            _view.DataContext = _viewModel;
            _view.Show();

            _timer = new PeriodicTimer(TimeSpan.FromMilliseconds(32)); // ~30 FPS
            GameLoop();
        }

        public void GameLoop()
        {
            Task.Run(async () =>
            {
                while (await _timer.WaitForNextTickAsync())
                {
                    _logic.Update(0.032f);
                    _viewModel.Update();
                }
            });
        }
    }

}
