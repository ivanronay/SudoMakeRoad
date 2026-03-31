using Sudo_Make_Road.Model.Structures;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudo_Make_Road.ViewModel.Popups
{
    public class TrafficLightPopup
    {
        private TrafficLight _trafficLight;
        public int GreenLightDurationInSeconds;
        public TrafficLightPopup(TrafficLight trafficLight)
        {
            _trafficLight = trafficLight;
            this.GreenLightDurationInSeconds = trafficLight.GreenLightDurationInSeconds;
        }
    }
}
