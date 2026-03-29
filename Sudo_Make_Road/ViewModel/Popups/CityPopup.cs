using Sudo_Make_Road.Model.Structures;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudo_Make_Road.ViewModel.Popups
{
    public class CityPopup : IPopup
    {
        public string CityName { get; set; }
        public string Population { get; set; }
        public CityPopup(City city)
        {
            CityName = "City"; //We can use some random generated name
            Population = "Population: " + city.Population;
        }
        //This is only for the CityPopupWindow, so I can preview the popup window
        public CityPopup()
        {
            this.CityName = "Budapest";
            this.Population = "Population: " + 123456789;
        }
    }
}
