using System.Collections.ObjectModel;
using System.ComponentModel;

namespace TimeSimulation.ViewModel
{
    internal class VM : INotifyPropertyChanged
    {
        private Logic _logic;
        public ObservableCollection<VMCar> Cars { get; set; }

        public event PropertyChangedEventHandler? PropertyChanged;
        public VM(Logic logic)
        {
            _logic = logic;
            Cars = new ObservableCollection<VMCar>();
            foreach (var car in _logic.GetCars())
            {
                Cars.Add(new VMCar(car));
            }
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
