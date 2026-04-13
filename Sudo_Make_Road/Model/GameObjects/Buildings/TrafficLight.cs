using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudo_Make_Road.Model.GameObjects.Buildings
{
    public class TrafficLight
    {
        public int GreenLightDurationInSeconds { get; set; }
        public TrafficLight()
        {
            GreenLightDurationInSeconds = 5;
        }
    }
}
