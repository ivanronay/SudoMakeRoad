using System.Configuration;
using System.Data;
using System.Windows;
using Timer = System.Timers.Timer;

namespace TimeSimulation
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            Logic logic = new Logic(30, 1200, 800);
            ViewModel viewModel = new ViewModel(logic);
            MainWindow view = new MainWindow();

            view.DataContext = viewModel;
            view.Show();
        }
    }

}
