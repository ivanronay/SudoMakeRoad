using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TimeSimulation
{
    class Logic
    {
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
        }
        public Car[] GetCars()
        {
            return _cars;
        }

        public void Update(float dtime)
        {
            // simple refresh strategy: just move all cars given delte time
            foreach (var car in _cars)
            {
                car.Move(dtime);
            }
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
