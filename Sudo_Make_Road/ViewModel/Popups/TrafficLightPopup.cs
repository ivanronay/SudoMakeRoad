using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.ViewModel.Core;

namespace Sudo_Make_Road.ViewModel.Popups
{
    public class TrafficLightPopup : ViewModelBase
    {
        private TrafficLight _trafficLight;
        public string Name { get; set; }
        private int _greenLightDurationInSeconds;
        public int GreenLightDurationInSeconds
        {
            get => _greenLightDurationInSeconds;
            set
            {
                _greenLightDurationInSeconds = value;
                OnPropertyChanged();
                _trafficLight.GreenLightDurationInSeconds = value;
                DecreaseDurationCommand.RaiseCanExecuteChanged();
            }
        }

        public DelegateCommand IncreaseDurationCommand { get; }
        public DelegateCommand DecreaseDurationCommand { get; }
        public TrafficLightPopup(TrafficLight trafficLight)
        {
            IncreaseDurationCommand = new DelegateCommand(_ => GreenLightDurationInSeconds++);
            DecreaseDurationCommand = new DelegateCommand(
                _ => GreenLightDurationInSeconds--,
                _ => GreenLightDurationInSeconds > 1
            );
            _trafficLight = trafficLight;
            _greenLightDurationInSeconds = _trafficLight.GreenLightDurationInSeconds;
            Name = "Traffic light";
            this.GreenLightDurationInSeconds = trafficLight.GreenLightDurationInSeconds;
        }
        public TrafficLightPopup() //Just for the view.
        {
            _trafficLight = new TrafficLight();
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