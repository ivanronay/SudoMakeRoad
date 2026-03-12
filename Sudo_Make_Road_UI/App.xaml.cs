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
            var settingsWindow = new GenerationSettingsWindow
            {
                DataContext = settingVM
            };
            bool? result = settingsWindow.ShowDialog();
            if (result == true)
            {
                int chosenSize = settingVM.MapSize;
                int chosenMoney = settingVM.StartingMoney;

                GameViewModel mainVM = new GameViewModel(chosenSize, chosenMoney);
                MainWindow mainWindow = new MainWindow
                {
                    DataContext = mainVM
                };

                mainWindow.Show();
            }
            else
            {
                Application.Current.Shutdown();
            }

            
        }
    }

}
