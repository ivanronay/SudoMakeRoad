using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.GameObjects.Vehicles;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.GameObjects.Buildings
{
    public class Garage : Structure, IRoutable, IPlaceable, IRemovable, IInteractive, IDeepCopy<Garage>
    {
        #region Fields And Properties
        private Economy _economy;
        public List<Vehicle> Vehicles { get; private set; }
        #endregion

        #region Constructors
        public Garage(GameModel model, Vector<int> position = default) : base(position)
        {
            _economy = model.Economy;
            Vehicles = new List<Vehicle>();
        }
        private Garage(Economy economy, List<Vehicle> vehicles, Vector<int> position) : base(position)
        {
            _economy = economy;
            Vehicles = new List<Vehicle>(vehicles); // Shallow copy
        }
        #endregion

        #region Garage Logic
        public void BuyVehicle(Vehicle vehicle)
        {
            if (vehicle == null) return;
            _economy.Spend(vehicle.ActualPrice());
            Vehicles.Add(vehicle);
            vehicle.GridPosition = Position;
        }
        public void SellVehicle(Vehicle vehicle)
        {
            _economy.Earn(vehicle.ActualPrice());
            Vehicles.Remove(vehicle);
        }
        public void Repair(Vehicle vehicle)
        {
            // vehicle.Repair();
            // or 
            // vehicle.Condition = input parameter
            // _economy.Spend(repairCost);
        }
        #endregion

        #region IPlaceable
        public bool CanPlaceOn(Vector<int> pos, Map map)
        {
            if (map.GetTile(pos).StaticObject is not Grass) return false;
            foreach (var dir in Vector.Directions)
            {
                if (map.GetTile(pos + dir).StaticObject is Road)
                {
                    return true;
                }
            }
            return false;
        }
        public int CostOfPlacement(Vector<int> pos, Map map) => 150;
        public void PlaceOn(Vector<int> pos, Map map)
        {
            map.SetTile(pos, this);
            foreach (var dir in Vector.Directions)
            {
                if (map.GetTile(pos + dir).StaticObject is Road road)
                {
                    road.Connect(-dir); // Connect the road to the garage
                }
            }
        }
        #endregion

        #region IRemoveable
        public bool IsLocked => Vehicles.Count != 0;
        public int CostOfRemoval(Vector<int> pos, Map map) => 20;
        public void RemoveFrom(Vector<int> pos, Map map)
        {
            map.SetTile(pos, new Grass());
        }
        #endregion
        #region IRoutable
        public string RouteName => "Garage";
        #endregion
        #region IDeepCopy
        public Garage DeepCopy() => new Garage(_economy, Vehicles, Position);
        #endregion
    }
}
