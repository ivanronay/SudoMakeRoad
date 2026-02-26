using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TimeSimulation
{
    class Car
    {
        private Random rng = new Random();
        public Vector<float> Position { get; private set; }
        public Vector<float> Speed { get; private set; }

        public float X { get { return Position.x; } }
        public float Y { get { return Position.y; } }

        private SimulationSettings _settings;

        public Car(Vector<float> position, Vector<float> speed, SimulationSettings settings)
        {
            Position = position;
            Speed = speed;
            _settings = settings;
        }
        public Car(float x,float y,float vx, float vy, SimulationSettings settings)
        {
            Position = new Vector<float>(x, y);
            Speed = new Vector<float>(vx, vy);
            _settings = settings;
        }
        
        public void Move(float dtime)
        {
            // simple moving strategy: 66% chance to keep going, 16% chance to turn left or right
            int decision = rng.Next(0,7);
            switch (decision)
            {
                case 0:
                    // turn right
                    Speed = Speed.RotateRight(1);
                    break;
                case 1:
                    // turn left
                    Speed = Speed.RotateRight(3);
                    break;
            }

            // advance
            var newPos = Position + Speed * dtime;
            float x = Math.Clamp(newPos.x, 0, _settings.window_width);
            float y = Math.Clamp(newPos.y, 0, _settings.window_height - 2*_settings.car_height);
            Position = new Vector<float>(x, y);
        }

    }
}
