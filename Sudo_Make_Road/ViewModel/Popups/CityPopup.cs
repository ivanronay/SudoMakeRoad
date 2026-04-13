using Sudo_Make_Road.Model.GameObjects.Buildings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudo_Make_Road.ViewModel.Popups
{
    public class CityPopup : IPopup
    {
        public string Name { get; set; }
        public string Population { get; set; }
        public CityPopup(City city)
        {
            Name = "City"; //We can use some random generated name
            Population = "Population: " + city.Population;
        }
        //This is only for the CityPopupWindow, so I can preview the popup window
        public CityPopup()
        {
            this.Name = "Budapest";
            this.Population = "Population: " + 123456789;
        }
    }
}
