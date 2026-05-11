using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.GameObjects.Vehicles;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.GameObjects.Buildings
{
    public class Garage : Structure, IPlaceable, IRemovable, IInteractive, IDeepCopy<Garage>
    {
        private GameModel? _model;
        #region Fields And Properties
        private Economy _economy;

        private readonly HashSet<Vehicle> _repairingVehicles = new();
        private double _accumulatedCost = 0;
        // Helpers for animation
        public int VehiclesInside { get; set; } = 0;
        public GarageAnimator Animator { get; } = new();
        // TIMING HELPERS
        private bool _isVehicleApproaching = false;
        private double _closeDelayTimer = 0;
        #endregion

        #region Constructors
        public Garage(GameModel model, Vector<int> position = default) : base(position)
        {
            _model = model;
            _economy = model.Economy;
        }
        private Garage(Economy economy, Vector<int> position) : base(position)
        {
            _economy = economy;
        }
        #endregion

        #region Garage Logic
        public void BuyVehicle(Vehicle vehicle)
        {
            if (vehicle == null) return;
            Vector<double> worldPosition = Vector.IntToDouble(vehicle.GridPosition);
            _economy.Spend(vehicle.ActualPrice(), worldPosition);
            vehicle.GridPosition = Position;
        }
        public void SellVehicle(Vehicle vehicle)
        {
            Vector<double> worldPosition = Vector.IntToDouble(vehicle.GridPosition);
            _economy.Earn(vehicle.ActualPrice(), worldPosition);
            _isVehicleApproaching = false;
            _closeDelayTimer = 2.0;
        }
        // A car reached the grage, starts to repair.
        public void EnterForRepair(Vehicle vehicle)
        {
            VehiclesInside++;
            _repairingVehicles.Add(vehicle);
            vehicle.IsCurrentlyRepairing = true;
            _isVehicleApproaching = false;
        }
        public void SetVehicleApproaching(bool approaching)
        {
            _isVehicleApproaching = approaching;
        }

        public void Update(double deltaTime)
        {
            // Count down the exit buffer
            if (_closeDelayTimer > 0)
            {
                _closeDelayTimer -= deltaTime;
            }
            // Determine if the door should be open
            bool shouldBeOpen = VehiclesInside > 0 || _isVehicleApproaching || _closeDelayTimer > 0;

            // Update the Door Animation based on VehiclesInside
            Animator.Update(deltaTime, shouldBeOpen);

            if (_repairingVehicles.Count == 0) return;

            // 20 condition per second (Takes 5 seconds to fully repair from 0 to 100)
            double repairRatePerSec = 20.0;
            double amountToRepair = repairRatePerSec * deltaTime;

            // Loop backwards or ToList() to allow removing cars safely
            foreach (var vehicle in _repairingVehicles.ToList())
            {
                if (Animator.CurrentFrame == 3) // ONLY repair if door is fully open!
                {
                    ApplyRepair(vehicle, amountToRepair);
                    // Kick the car out when fully repaired!
                    if (vehicle.Condition >= 100)
                    {
                        vehicle.IsCurrentlyRepairing = false; // Frees the car to drive again
                        _repairingVehicles.Remove(vehicle);
                        VehiclesInside--;
                        // WAIT 1.5 SECONDS before starting to close the door, so car goes out THEN closes
                        _closeDelayTimer = 2.0;
                    }
                }
            }
        }

        public void ApplyRepair(Vehicle vehicle, double amountToRepair = 100)
        {
            if (vehicle.Condition < 100)
            {
                double actualRepair = Math.Min(amountToRepair, 100 - vehicle.Condition);

                // Increase health
                vehicle.IncreaseCondition(actualRepair);

                // Drain economy smoothly (Cost is 0.5 per 1 Condition)
                _accumulatedCost += actualRepair * 0.5;

                if (_accumulatedCost >= 1.0)
                {
                    int costToSpend = (int)_accumulatedCost;
                    _accumulatedCost -= costToSpend; // Keep remainder!

                    Vector<double> garageWorldPos = Vector.IntToDouble(this.Position);
                    _economy.Spend(costToSpend, garageWorldPos);

                }
            }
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
        public bool IsLocked => VehiclesInside != 0;
        public int CostOfRemoval(Vector<int> pos, Map map) => 20;
        public void RemoveFrom(Vector<int> pos, Map map)
        {
            map.SetTile(pos, new Grass());
        }
        #endregion

        #region IDeepCopy
        public Garage DeepCopy() => new Garage(_economy, Position);
        #endregion
    }
}
