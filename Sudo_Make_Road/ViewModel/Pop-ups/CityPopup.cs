using Sudo_Make_Road.Model.Structures;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudo_Make_Road.ViewModel.Pop_ups
{
    public class CityPopup : IPopup
    {
        public string CityName { get; set; }
        public String Population { get; set; }
        public CityPopup(City city)
        {
            CityName = "City"; //We can use some random generated name
            Population = "Population: " + city.Population;
        }
    }
}
