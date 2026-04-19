using Sudo_Make_Road.Model;
using Sudo_Make_Road.ViewModel.ViewModels;
using System;
using System.Windows;

namespace Sudo_Make_Road
{
    public partial class App : Application
    {
        public static event Action RequestNewGame;

        private MainWindow _currentMainWindow;

        public App()
        {
            Startup += App_Startup;

            // Subscribe to the new game request event.
            RequestNewGame += App_RequestNewGame;
        }

        private void App_Startup(object sender, StartupEventArgs e)
        {
            StartNewGame();
        }

        private void App_RequestNewGame()
        {
            // When a new game is requested, close the current window and start the process again.
            _currentMainWindow?.Close();
            StartNewGame();
        }

        private void StartNewGame()
        {
            var settingVM = new GenerationSettingsViewModel();
            var settingsView = new GenerationSettingsWindow
            {
                DataContext = settingVM,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };

            bool? result = settingsView.ShowDialog();

            if (result == true)
            {
                int chosenSize = settingVM.MapSize;
                int chosenMoney = settingVM.StartingMoney;

                var gameModel = new GameModel();
                var viewModel = new GameViewModel(gameModel, chosenSize, chosenMoney);
                _currentMainWindow = new MainWindow
                {
                    DataContext = viewModel,
                    WindowStartupLocation = WindowStartupLocation.CenterScreen
                };

                gameModel.GameOver += (s, args) =>
                {
                    MessageBox.Show("Game Over");
                    _currentMainWindow.Dispatcher.Invoke(() => _currentMainWindow.Close());
                };

                // Ensure the application shuts down when the main window is closed.
                _currentMainWindow.Closed += (s, args) =>
                {
                    // Unsubscribe to prevent memory leaks
                    if (s is MainWindow mw && mw.DataContext is GameViewModel gvm)
                    {
                        gvm.Cleanup();
                    }
                    Application.Current.Shutdown();
                };
                _currentMainWindow.Show();
            }
            else
            {
                // If this is the initial startup and the user cancels, shut down.
                // If a game is already running, canceling will just close the dialog
                // and the current game will continue, so we only shut down if there's no main window.
                if (_currentMainWindow == null || !_currentMainWindow.IsVisible)
                {
                    Application.Current.Shutdown();
                }
            }
        }
        public static void TriggerNewGameRequest()
        {
            RequestNewGame?.Invoke();
        }
        protected override void OnExit(ExitEventArgs e)
        {
            RequestNewGame -= App_RequestNewGame;
            base.OnExit(e);
        }
    }
}