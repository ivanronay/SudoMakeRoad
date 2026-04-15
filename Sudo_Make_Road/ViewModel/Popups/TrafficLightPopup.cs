using Sudo_Make_Road.Model.GameObjects.Infrastructure;

namespace Sudo_Make_Road.ViewModel.Popups
{
    public class TrafficLightPopup : ViewModelBase
    {
        private TrafficLightJunction _trafficLight;
        public string Name { get; set; }
        private int _greenLightDurationInSeconds;
        public int GreenLightDurationInSeconds
        {
            get => _greenLightDurationInSeconds;
            set
            {
                _greenLightDurationInSeconds = value;
                OnPropertyChanged();
                //_trafficLight.GreenLightDurationInSeconds = value;
                DecreaseDurationCommand.RaiseCanExecuteChanged();
            }
        }

        public DelegateCommand IncreaseDurationCommand { get; }
        public DelegateCommand DecreaseDurationCommand { get; }
        public TrafficLightPopup(TrafficLightJunction trafficLight)
        {
            IncreaseDurationCommand = new DelegateCommand(_ => GreenLightDurationInSeconds++);
            DecreaseDurationCommand = new DelegateCommand(
                _ => GreenLightDurationInSeconds--,
                _ => GreenLightDurationInSeconds > 1
            );
            _trafficLight = trafficLight;
            //_greenLightDurationInSeconds = _trafficLight.GreenLightDurationInSeconds;
            Name = "Traffic light";
            //this.GreenLightDurationInSeconds = trafficLight.GreenLightDurationInSeconds;
        }
        public TrafficLightPopup() //Just for the view.
        {
            _trafficLight = new TrafficLightJunction();
            Name = "Traffic light";
            IncreaseDurationCommand = new DelegateCommand(_ => GreenLightDurationInSeconds++);
            DecreaseDurationCommand = new DelegateCommand(
                _ => GreenLightDurationInSeconds--,
                _ => GreenLightDurationInSeconds > 1
            );
            this.GreenLightDurationInSeconds = 5;
        }
    }
}