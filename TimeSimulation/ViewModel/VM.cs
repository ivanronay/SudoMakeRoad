using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using TimeSimulation.Model;

namespace TimeSimulation.ViewModel
{
    internal class VM : INotifyPropertyChanged
    {
        private Logic _logic;
        private CarState[] _carStateBuffer;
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
                Cars.Add(new VMCar(settings));
            }

            Settings = settings;
        }

        public void Update()
        {
            _carStateBuffer = _logic.AtomicGetCarState();
            for (int i = 0; i < Cars.Count; i++)
            {
                Cars[i].Update(_carStateBuffer[i]);
            }
        }

    }
}
