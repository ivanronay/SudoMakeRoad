using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.Types.Enums;
using System.Collections.ObjectModel;

namespace Sudo_Make_Road.ViewModel.Popups
{
    public class DirectionTimerViewModel : ViewModelBase
    {
        private readonly TrafficLightJunction _junction;
        private readonly Directions _direction;

        public string DirectionName { get; }

        public int Duration
        {
            get => _junction.GetTimeControl(_direction);
            set
            {
                _junction.SetTimeControl(_direction, value);
                OnPropertyChanged();
            }
        }

        public DelegateCommand IncreaseCommand { get; }
        public DelegateCommand DecreaseCommand { get; }

        public DirectionTimerViewModel(string name, Directions direction, TrafficLightJunction junction)
        {
            DirectionName = name;
            _direction = direction;
            _junction = junction;

            IncreaseCommand = new DelegateCommand(_ => Duration += 10);
            DecreaseCommand = new DelegateCommand(_ =>
            {
                if (Duration > 10) Duration -= 10;
            });
        }
    }

    public class TrafficLightPopup : ViewModelBase, IPopup
    {
        public string Name => "Intersection Controls";

        public ObservableCollection<DirectionTimerViewModel> Timers { get; } = new();

        public TrafficLightPopup(TrafficLightJunction junction)
        {
            if (junction.Connections.HasFlag(Connection.UP)) //Have to discuss indexing
            {
                Timers.Add(new DirectionTimerViewModel("North (Up)", Directions.UP, junction));
            }
            if (junction.Connections.HasFlag(Connection.RIGHT))
            {
                Timers.Add(new DirectionTimerViewModel("East (Right)", Directions.RIGHT, junction));
            }
            if (junction.Connections.HasFlag(Connection.DOWN))
            {
                Timers.Add(new DirectionTimerViewModel("South (Down)", Directions.DOWN, junction));
            }
            if (junction.Connections.HasFlag(Connection.LEFT))
            {
                Timers.Add(new DirectionTimerViewModel("West (Left)", Directions.LEFT, junction));
            }
        }
        public TrafficLightPopup() //Just for the view. (for xaml design time)
        {
            TrafficLightJunction junction = new TrafficLightJunction(new Model.GameModel());
            Timers.Add(new DirectionTimerViewModel("North (Up)", Directions.UP, junction));
            Timers.Add(new DirectionTimerViewModel("West (Left)", Directions.LEFT, junction));
            Timers.Add(new DirectionTimerViewModel("South (Down)", Directions.DOWN, junction));
            Timers.Add(new DirectionTimerViewModel("East (Right)", Directions.RIGHT, junction));
        }
    }
}
