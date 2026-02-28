using System.ComponentModel;
using System.Runtime.CompilerServices;
using TimeSimulation.Model;


namespace TimeSimulation.ViewModel
{
    internal class VMCar : INotifyPropertyChanged
    {
        public SimulationSettings Settings { get; }
        public float X { get; private set; }
        public float Y { get; private set; }

        public event PropertyChangedEventHandler? PropertyChanged;

        public VMCar(SimulationSettings settings)
        {
            Settings = settings;
        }
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
        public void Update(CarState car_state)
        {
            X = car_state.x;
            Y = car_state.y;
            OnPropertyChanged(nameof(X));
            OnPropertyChanged(nameof(Y));
        }

    }
}
