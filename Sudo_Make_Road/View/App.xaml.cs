using Sudo_Make_Road.Model;
using Sudo_Make_Road.Persistence;
using Sudo_Make_Road.ViewModel.ViewModels;
using System.Windows;

namespace Sudo_Make_Road
{
    public partial class App : Application
    {
        public static event Action RequestNewGame;

        private MainWindow _mainWindow;

        public App()
        {
            Startup += App_Startup;
            RequestNewGame += App_RequestNewGame;
        }

        private void App_Startup(object sender, StartupEventArgs e)
        {
            // Start the very first game
            StartGameProcess();
        }

        private void App_RequestNewGame()
        {
            // 1. Show the settings window as a dialog
            var settingVM = new GenerationSettingsViewModel();
            var settingsView = new GenerationSettingsWindow
            {
                DataContext = settingVM,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Owner = _mainWindow // Keeps it centered over the game and blocks input to the game
            };

            bool? result = settingsView.ShowDialog();

            // 2. If result is true, the user clicked "Generate"
            if (result == true)
            {
                // Setup new game data
                int chosenSize = settingVM.MapSize;
                int chosenMoney = settingVM.StartingMoney;

                // CLEANUP: Remove old ViewModel references and stop timers
                if (_mainWindow.DataContext is GameViewModel oldVM)
                {
                    oldVM.Cleanup();
                }

                // Create new Model and ViewModel
                var gameModel = new GameModel();
                var viewModel = new GameViewModel(gameModel, chosenSize, chosenMoney);

                // SWAP: Replace the DataContext. 
                // This instantly updates the entire UI because of WPF Binding.
                _mainWindow.DataContext = viewModel;

                // Re-subscribe to Game Over event for the new model
                gameModel.GameOver += OnGameOver;
            }
            // If result is false/null, we do nothing. 
            // The settings window closes, and the player is back in their existing game.
        }

        private void OnGameOver(object? sender, EventArgs e)
        {
            MessageBox.Show("Game Over");
            _mainWindow.Dispatcher.Invoke(() => _mainWindow.Close());
        }

        private void SaveGame()
        {
            FileLoader.SaveModel((_mainWindow.DataContext as GameViewModel)!._model, "savegame.dat");
        }
        private void LoadGame()
        {
            if (_mainWindow.DataContext is GameViewModel oldVM)
            {
                oldVM._model.GameOver -= OnGameOver;
                oldVM.Cleanup();
            }
            var model = FileLoader.LoadModel("savegame.dat");
            var viewModel = new GameViewModel(model, true);
            _mainWindow.DataContext = viewModel;
        }

        private void StartGameProcess()
        {
            // This is the same logic as RequestNewGame but for the very first launch
            var settingVM = new GenerationSettingsViewModel();
            var settingsView = new GenerationSettingsWindow { DataContext = settingVM, WindowStartupLocation = WindowStartupLocation.CenterScreen };

            if (settingsView.ShowDialog() == true)
            {
                var gameModel = new GameModel();
                var viewModel = new GameViewModel(gameModel, settingVM.MapSize, settingVM.StartingMoney);

                _mainWindow = new MainWindow { DataContext = viewModel, WindowStartupLocation = WindowStartupLocation.CenterScreen };

                gameModel.GameOver += (s, args) =>
                {
                    MessageBox.Show("Game Over");
                    _mainWindow.Dispatcher.Invoke(() => _mainWindow.Close());
                };

                _mainWindow.Closed += (s, args) => Application.Current.Shutdown();
                _mainWindow.Show();
            }
            else
            {
                Application.Current.Shutdown();
            }
        }

        public static void TriggerNewGameRequest() => RequestNewGame?.Invoke();
        public static void TriggerSaveGameRequest() => Application.Current.Dispatcher.Invoke(() => ((App)Application.Current).SaveGame());
        public static void TriggerLoadGameRequest() => Application.Current.Dispatcher.Invoke(() => ((App)Application.Current).LoadGame());
    }
}