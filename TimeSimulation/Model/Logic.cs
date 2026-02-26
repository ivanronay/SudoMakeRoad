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

        // n is the number of cars, width and height are the dimensions of the window
        public Logic(int n = 5, int width = 800, int height = 600)
        {
            
            _cars = new Car[n];
            for(int i = 0; i < n; i++)
            {
                float x = (float)rng.NextDouble() * width;
                float y = (float)rng.NextDouble() * height;
                float vx = ((float)rng.NextDouble()+5f) * 10 - 5;
                float vy = ((float)rng.NextDouble()+5f) * 10 - 5;
                _cars[i] = new Car(x,y,vx,vy);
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
