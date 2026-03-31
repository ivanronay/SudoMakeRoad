using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;


namespace Sudo_Make_Road.Model.Vehicles
{
    public abstract class Vehicle : IInteractive
    {
        public Vector<int> Position {  get; set; }
        protected Vector<double> _velocity; // should be a vector type
        protected int _condition;
        protected int _creationTime;
        protected int _initialCost;
        private List<Station> _route = new();
        public IReadOnlyList<Station> Route => _route; //To fix OOP leak
        public VehicleType Type { get; protected set; }

        public void Move()
        {
            throw new NotImplementedException();
        }

        public int ActualPrice()
        {
            return _initialCost;
        }
        public bool AddStop(Station station)
        {
            if (_route.Contains(station)) return false;
            _route.Add(station);
            return true;
        }
        public bool RemoveStop(Station station)
        {
            if (!_route.Contains(station)) return false;
            _route.Remove(station);
            return true;
        }

        public void Interact()
        {
            throw new NotImplementedException();
        }
    }

}
