using System.ComponentModel;
using System.Runtime.CompilerServices;


namespace TimeSimulation.ViewModel
{
    internal class VMCar : INotifyPropertyChanged
    {
        public SimulationSettings Settings { get; }
        private Car _car;
        public float X => _car.Position.x;
        public float Y => _car.Position.y;

        public event PropertyChangedEventHandler? PropertyChanged;

        public VMCar(Car car, SimulationSettings settings)
        {
            _car = car;
            Settings = settings;
        }
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
        public void Update()
        {
            OnPropertyChanged(nameof(X));
            OnPropertyChanged(nameof(Y));
        }

    }
}
