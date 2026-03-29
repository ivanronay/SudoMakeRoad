using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;


namespace Sudo_Make_Road.Model.GameObjects.Vehicles
{
    public abstract class Vehicle
    {
        public Vector<int> Position {  get; set; }
        protected Vector<double> _velocity; // should be a vector type
        protected int _condition;
        protected int _creationTime;
        protected int _initialCost;
        protected List<Station> _route;
        public VehicleType Type { get; protected set; }

        public void Move()
        {
            throw new NotImplementedException();
        }

        public int ActualPrice()
        {
            return _initialCost;
        }
    }

}
