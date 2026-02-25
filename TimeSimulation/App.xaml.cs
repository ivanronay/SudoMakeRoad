using System.Configuration;
using System.Data;
using System.Windows;

namespace TimeSimulation
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            Logic logic = new Logic();

            // small simulation
            for(int  i = 0; i < 5; i++)
            {
                System.Diagnostics.Debug.WriteLine($"{i+1}. epoch");
                logic.Refresh(0.2f);
                logic.PrintCars();
                System.Diagnostics.Debug.WriteLine("----");
            }
        }
    }

}
