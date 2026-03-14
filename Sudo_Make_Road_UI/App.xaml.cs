using Sudo_Make_Road_UI.ViewModel;
using System.Windows;

namespace Sudo_Make_Road_UI
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private GameViewModel viewModel = null!;
        private GenerationSettingsViewModel settingVM = null!;
        private MainWindow view = null!;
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

                GameViewModel mainVM = new GameViewModel(chosenSize, chosenMoney);
                MainWindow mainView = new MainWindow
                {
                    DataContext = mainVM
                };
                mainView.WindowStartupLocation = WindowStartupLocation.CenterScreen;

                //MAGIC TO CLOSE SETUP WINDOW, BUT DO NOT END THE PROGRAM (Other part is in app.xaml)
                MainWindow.Closed += (s, args) => Application.Current.Shutdown();

                mainView.Show();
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
    }

}
