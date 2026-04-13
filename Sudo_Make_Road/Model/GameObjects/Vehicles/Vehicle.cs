using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.Model.Types.Interfaces;


namespace Sudo_Make_Road.Model.GameObjects.Vehicles
{
    public abstract class Vehicle : IInteractive
    {
        Random rand = new Random();
        public Vector<int> Position { get; set; }
        protected Vector<double> _velocity; // should be a vector type
        public double Condition { get; protected set; } = 100;
        protected int _creationTime;
        protected int _initialCost;
        private List<Station> _route = new();
        public IReadOnlyList<Station> Route => _route; //To fix OOP leak
        public VehicleType Type { get; protected set; }
        public event Action ConditionChanged;
        // Prototype design pattern. This is needed when we place a truck
        public abstract Vehicle Clone();
        public Vehicle()
        {
            //Condition = rand.Next(40, 100);
            Condition = 100;
        }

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
        public void DegradateCondition(double amount)
        {
            Condition -= amount;
            if (Condition <= 0) Condition = 0;
            ConditionChanged?.Invoke();
        }
        public void ApplyRepair()
        {
            Condition = 100;//ECONOMY
            ConditionChanged?.Invoke();
        }
        public double GetRepairCost()
        {
            double damage = 100 - Condition;
            return damage * 5;
        }

        public abstract bool IsStationCompatible(Station station);
    }

}
