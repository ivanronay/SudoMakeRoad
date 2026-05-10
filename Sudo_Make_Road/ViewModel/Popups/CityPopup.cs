using Sudo_Make_Road.Model.GameObjects.Buildings;
using System.Windows.Automation;

namespace Sudo_Make_Road.ViewModel.Popups
{
    public class CityPopup : ViewModelBase, IPopup
    {
        private City _city;
        public string Name { get; set; }
        public string Population { get; set; }
        public string WaitingPassengers { get; set; }

        public CityPopup(City city)
        {
            Name = "City"; //We can use some random generated name
            Population = "Population: " + city.Population;
            WaitingPassengers = "Waiting Passengers: " + city.WaitingPassengers;
            _city = city;
            _city.StorageChanged += OnStorageChanged;
        }
        //This is only for the CityPopupWindow, so I can preview the popup window
        //public CityPopup()
        //{
        //    this.Name = "Budapest";
        //    this.Population = "Population: " + 123456789;
        //    this.WaitingPassengers = "Waiting Passengers: " + 50;
        //}

        private void OnStorageChanged()
        {
            OnPropertyChanged();
        }
        public void Cleanup()
        {
            _city.StorageChanged -= OnStorageChanged;
        }
    }
}
