using Sudo_Make_Road.Model.GameObjects.Buildings;

namespace Sudo_Make_Road.ViewModel.Popups
{
    public class CityPopup : IPopup
    {
        public string Name { get; set; }
        public string Population { get; set; }
        public string WaitingPassengers { get; set; }

        public CityPopup(City city)
        {
            Name = "City"; //We can use some random generated name
            Population = "Population: " + city.Population;
            WaitingPassengers = "Waiting Passengers: " + city.WaitingPassengers;
        }
        //This is only for the CityPopupWindow, so I can preview the popup window
        public CityPopup()
        {
            this.Name = "Budapest";
            this.Population = "Population: " + 123456789;
            this.WaitingPassengers = "Waiting Passengers: " + 50;
        }
    }
}
