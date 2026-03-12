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
        private MainWindow view = null!;
        public App()
        {
            Startup += new StartupEventHandler(App_Startup);
        }

        private void App_Startup(object sender, StartupEventArgs e)
        {
            viewModel = new GameViewModel();
            view = new MainWindow
            {
                DataContext = viewModel,
            };
            var generationSettingsWindow = new GenerationSettingsWindow
            {
                DataContext = viewModel
            };
            bool? result = generationSettingsWindow.ShowDialog();
            if (result == true)
            {
               
            }

            view.Show();
        }
    }

}
