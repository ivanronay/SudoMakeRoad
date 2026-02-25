using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TimeSimulation
{
    internal class ViewModel
    {
        private Logic _logic;
        public ObservableCollection<Car> Cars { get; set; }
        public ViewModel(Logic logic)
        {
            _logic = logic;
            Cars = new ObservableCollection<Car>(_logic.GetCars());
        }

    }
}
