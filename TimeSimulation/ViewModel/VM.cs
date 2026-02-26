using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;

namespace TimeSimulation.ViewModel
{
    internal class VM : INotifyPropertyChanged
    {
        private Logic _logic;
        public SimulationSettings Settings { get; }
        public ObservableCollection<VMCar> Cars { get; set; }

        public Rect Viewport => new Rect(0, 0, Settings.tile_width, Settings.tile_height);

        public event PropertyChangedEventHandler? PropertyChanged;
        public VM(Logic logic, SimulationSettings settings)
        {
            _logic = logic;
            Cars = new ObservableCollection<VMCar>();
            foreach (var car in _logic.GetCars())
            {
                Cars.Add(new VMCar(car,settings));
            }

            Settings = settings;
        }

        public void Update()
        {
            foreach(var car in Cars)
            {
                car.Update();
            }
        }

    }
}
