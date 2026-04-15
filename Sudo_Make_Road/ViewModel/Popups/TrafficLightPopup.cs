using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.Types.Enums;
using System.Collections.ObjectModel;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Sudo_Make_Road.ViewModel.Popups
{
    public class DirectionTimerViewModel : ViewModelBase
    {
        private readonly TrafficLightJunction _junction;
        private readonly int _index;

        public string DirectionName { get; }

        public int Duration
        {
            get => _junction.TimeControl[_index];
            set
            {
                _junction.SetTimeControl(_index, value);
                OnPropertyChanged();
            }
        }

        public DelegateCommand IncreaseCommand { get; }
        public DelegateCommand DecreaseCommand { get; }

        public DirectionTimerViewModel(string name, int index, TrafficLightJunction junction)
        {
            DirectionName = name;
            _index = index;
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
                Timers.Add(new DirectionTimerViewModel("North (Up)", 0, junction));
            }
            if (junction.Connections.HasFlag(Connection.RIGHT))
            {
                Timers.Add(new DirectionTimerViewModel("East (Right)", 3, junction));
            }
            if (junction.Connections.HasFlag(Connection.DOWN))
            {
                Timers.Add(new DirectionTimerViewModel("South (Down)", 2, junction));
            }
            if (junction.Connections.HasFlag(Connection.LEFT))
            {
                Timers.Add(new DirectionTimerViewModel("West (Left)", 1, junction));            
            }
        }
        public TrafficLightPopup() //Just for the view.
        {
            TrafficLightJunction junction = new TrafficLightJunction();
            Timers.Add(new DirectionTimerViewModel("North (Up)", 0, junction));
            Timers.Add(new DirectionTimerViewModel("West (Left)", 1, junction));
            Timers.Add(new DirectionTimerViewModel("South (Down)", 2, junction));
            Timers.Add(new DirectionTimerViewModel("East (Right)", 3, junction));
        }
    }
}
