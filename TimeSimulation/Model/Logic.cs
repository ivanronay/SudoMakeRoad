using TimeSimulation.Model;

namespace TimeSimulation
{
    class Logic
    {
        // These buffers are used for double buffering
        // The front buffer is exposed to the ViewModel (atomic, read-only)
        // The back buffer is used for writing the new state of the cars
        // After the back buffer is updated, the two buffers are swapped atomically
        private CarState[] _carStateFrontBuffer;
        private CarState[] _carStateBackBuffer;
        
        private Car[] _cars;
        private Random rng = new Random();
        public Logic(SimulationSettings _settings)
        {
            int n = _settings.number_of_cars;
            _cars = new Car[n];
            for(int i = 0; i < n; i++)
            {
                // Generate random position
                float x = (float)rng.NextDouble() * _settings.window_width;
                float y = (float)rng.NextDouble() * _settings.window_height;
                // Generate random velocity
                float vx = ((float)rng.NextDouble()) * _settings.car_max_speed * 2 - _settings.car_max_speed;
                float vy = ((float)rng.NextDouble()) * _settings.car_max_speed * 2 - _settings.car_max_speed;
                _cars[i] = new Car(x,y,vx,vy, _settings);
            }

            _carStateFrontBuffer = new CarState[n];
            _carStateBackBuffer = new CarState[n];
        }
        public Car[] GetCars()
        {
            return _cars;
        }

        public void Update(float dtime)
        {
            // simple refresh strategy: just move all cars given delte time
            for(int i = 0; i < _cars.Length; i++)
            {
                _cars[i].Move(dtime);
                _carStateBackBuffer[i] = new CarState(_cars[i].X, _cars[i].Y);
            }

            // Atomic swap
            Interlocked.Exchange(ref _carStateFrontBuffer, _carStateBackBuffer);
        }
        public CarState[] AtomicGetCarState()
        {
            // Atomic read
            return Volatile.Read(ref _carStateFrontBuffer);
        }
        public void PrintCars()
        {
            for(int i = 0; i < 3; i++)
            {
                // Writing to Output window in Visual Studio, since Console is repressed
                System.Diagnostics.Debug.WriteLine($"Position: {_cars[i].Position.ToString()}, Speed: {_cars[i].Speed.ToString()}");
            }
        }
    }
}
