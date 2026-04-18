using Sudo_Make_Road.Model;
using Sudo_Make_Road.ViewModel.ViewModels;
using System.Windows;

namespace Sudo_Make_Road
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private GameModel gameModel;
        private GenerationSettingsViewModel settingVM;
        private GameViewModel viewModel;
        private MainWindow view;
        public App()
        {
            Startup += new StartupEventHandler(App_Startup);
        }

        private void App_Startup(object sender, StartupEventArgs e)
        {
            settingVM = new GenerationSettingsViewModel();
            var settingsView = new GenerationSettingsWindow
            {
                DataContext = settingVM
            };

            settingsView.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            bool? result = settingsView.ShowDialog();
            if (result == true)
            {
                int chosenSize = settingVM.MapSize;
                int chosenMoney = settingVM.StartingMoney;
                bool isSandbox = settingVM.IsSandboxSelected;


                gameModel = new GameModel();
                viewModel = new GameViewModel(gameModel, chosenSize, chosenMoney);
                view = new MainWindow
                {
                    DataContext = viewModel
                };
                view.WindowStartupLocation = WindowStartupLocation.CenterScreen;

                //MAGIC TO CLOSE SETUP WINDOW, BUT DO NOT END THE PROGRAM (Other part is in app.xaml)
                gameModel.GameOver += _model_GameOver;

                view.Closed += (s, args) => Application.Current.Shutdown();

                view.Show();
            }
            else
            {
                Application.Current.Shutdown();
            }

            //GameViewModel mainVM = new GameViewModel(100, 100);
            //MainWindow mainView = new MainWindow
            //{
            //    DataContext = mainVM
            //};
            //mainView.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            //mainView.Show();
        }
        private void _model_GameOver(object? sender, EventArgs e)
        {
            MessageBox.Show("Game Over");
            view.Dispatcher.Invoke(() => view.Close());
        }
    }

}
