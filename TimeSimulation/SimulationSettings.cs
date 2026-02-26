using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TimeSimulation
{
    internal class SimulationSettings
    {
        public int number_of_cars { get; set; } = 500;
        public int car_width { get; set; } = 32;
        public int car_height { get; set; } = 32;
        public int car_max_speed { get; set; } = 100;
        public int window_width { get; set; } = 900;
        public int window_height { get; set; } = 600;
        public int tile_width { get; set; } = 64;
        public int tile_height { get; set; } = 64;
        public int fps { get; set; } = 75;
    }
}
