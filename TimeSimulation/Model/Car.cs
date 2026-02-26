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
        private Random rnd = new Random();
        public Vector<float> Position { get; private set; }
        public Vector<float> Speed { get; private set; }

        public float X { get { return Position.x; } }
        public float Y { get { return Position.y; } }

        public Car(Vector<float> position, Vector<float> speed)
        {
            Position = position;
            Speed = speed;
        }
        public Car(float x,float y,float vx, float vy)
        {
            Position = new Vector<float>(x, y);
            Speed = new Vector<float>(vx, vy);
        }
        
        public void Move(float dtime)
        {
            // simple moving strategy: 50% chance to keep going, 25% chance to turn left or right
            int decision = rnd.Next(0,5);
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
            Position += Speed * dtime;
        }

    }
}
