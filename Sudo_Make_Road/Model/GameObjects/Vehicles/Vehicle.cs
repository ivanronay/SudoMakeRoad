using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.Model.Types.Interfaces;


namespace Sudo_Make_Road.Model.GameObjects.Vehicles
{
    public abstract class Vehicle : IInteractive
    {
        // -- Pathfinding related --
        public VehicleMotor Motor { get; }
        public VehicleNavigator Navigator { get; } = new();
        public VehicleAnimator Animator { get; } = new();
        // Cargo container
        public CargoContainer Cargo { get; protected set; }
        // Color (default is dark blue)
        public double HueColor { get; set; }

        // Waiting at station
        private int _waitUntilTick = -1;
        // currently repairing
        public bool IsCurrentlyRepairing { get; set; } = false;
        public bool IsParked => _waitUntilTick >= 0 || IsCurrentlyRepairing;

        // Continous cargo transfer timer
        protected double _transferTimer = 0.0;
        protected virtual double TransferInterval => 0.5;

        // -- Stats --
        public double Condition { get; protected set; } = 100;
        protected int _initialCost = 50;
        public int ActualPrice() => _initialCost;
        public VehicleType Type { get; protected set; }
        public event Action? ConditionChanged;

        // -- Animation --
        public virtual int DriveFrames => 12;
        public virtual int TurnFrames => 12;
        public virtual int LoadFrames => 12;

        public Vector<int>? PreviousGridPosition { get; private set; } = null;
        public Vehicle(double hueColor = 230)
        {
            double speed = Random.Shared.NextDouble() * 3.0 + 2.0;
            Motor = new VehicleMotor(speed);
            Navigator = new VehicleNavigator();
            Condition = 100;
            Cargo = new CargoContainer(Random.Shared.Next(15, 30));
            HueColor = hueColor;
        }

        public void Update(double deltaTime, Map map, int currentTick, TrafficRegistry? traffic = null)
        {
            if (IsCurrentlyRepairing)
            {
                Animator.UpdateVisuals(this, true, deltaTime);
                return;
            }
            // If we're waiting at a station, re-check readiness every tick.
            if (_waitUntilTick >= 0)
            {
                Navigator.UpdateArrivedStationFromPosition(Motor.GridPosition);
                Station? current = Navigator.LastArrivedStation;
                Station? next = Navigator.NextStation;

                bool activelyTransferring = false;
                if (current != null && next != null)
                {
                    activelyTransferring = TransferCargo(current, next, deltaTime);
                }

                if (IsWaiting(currentTick) || activelyTransferring)
                {
                    // loading animation
                    Animator.UpdateVisuals(this, true, deltaTime);
                    return;
                }

                // Both conditions satisfied: time elapsed AND no more cargo to transfer.
                _waitUntilTick = -1;
            }

            // If we dont created pathfinder yet, we make one
            if (Navigator.NeedsPath)
            {
                _ = Navigator.CalculateNextRouteSegmentAsync(map, Motor.GridPosition);
                return;
            }

            if (Navigator.HasPath)
            {
                Vector<int> nextTile = Navigator.PeekNextTile();

                // Check occupancy if this is our destination station
                if (Navigator.IsApproachingDestination && !Navigator.IsHeadingToRepair)
                {
                    var staticObj = map.GetTile(nextTile).StaticObject;
                    if (staticObj is Station destStation)
                    {
                        if (!destStation.TryEnter(this))
                        {
                            // Station is full, wait here
                            Animator.UpdateVisuals(this, false, deltaTime);
                            return;
                        }
                    }
                }

                // Speed matching logic
                double followSpeedMod = 1.0;
                if (traffic != null)
                {
                    Vector<int> myDirection = nextTile - Motor.GridPosition;
                    if (traffic.TryGetBlockingVehicle(nextTile, myDirection, this, out Vehicle? blocker) && blocker != null)
                    {
                        // If the blocker is going in the exact same direction, match its speed
                        if (blocker.Motor.CurrentGridDirection == myDirection)
                        {
                            if (blocker.Motor.BaseSpeed < Motor.BaseSpeed)
                                followSpeedMod = blocker.Motor.BaseSpeed / Motor.BaseSpeed;
                        }
                    }
                }

                // This is for dynamic turning speed
                double speedMod = followSpeedMod;
                if (Animator.State == AnimState.Turning)
                {
                    // Turning fixes
                    if (Animator.CurrentTurn is TurnType.E_to_N or TurnType.N_to_W or TurnType.W_to_S or TurnType.S_to_E)
                        speedMod *= 0.66; // Multiplying now for speed matching !!!
                    else
                        speedMod *= 1.5;
                }

                var currentObj = map.GetTile(Motor.GridPosition).StaticObject;
                var nextObj = map.GetTile(nextTile).StaticObject;


                Bridge? activeBridge = currentObj as Bridge ?? nextObj as Bridge;

                if (activeBridge != null)
                {
                    double maxSpeed = activeBridge.BridgeType switch
                    {
                        BridgeType.WEAK_SHORT => 1.0,
                        BridgeType.STRONG_SHORT => 2.0,
                        BridgeType.STRONG_LONG => 5.0,
                        _ => 999.0 // Fallback
                    };

                    // If the car is too fast for the bridge, calculate the slow-down ratio
                    if (Motor.BaseSpeed > maxSpeed)
                    {
                        speedMod *= (maxSpeed / Motor.BaseSpeed);
                    }
                }

                if (Navigator.IsHeadingToRepair)
                {
                    var staticObj = map.GetTile(nextTile).StaticObject;
                    if (staticObj is Garage garage && Motor.DistanceToTarget < 3.2)
                    {
                        garage.SetVehicleApproaching(true);
                    }
                }

                Vector<int> oldGridPos = Motor.GridPosition;

                // Motor handles the float math and returns true when we hit the center of the tile
                bool arrivedAtTile = Motor.DriveTowards(nextTile, deltaTime * speedMod, map, this, traffic);

                if (arrivedAtTile)
                {
                    // Save previous position
                    PreviousGridPosition = oldGridPos;
                    Navigator.PopTile();

                    // If we just left a station, we need to physically exit it so others can enter
                    var oldStaticObj = map.GetTile(oldGridPos).StaticObject;
                    if (oldStaticObj is Station oldStation)
                    {
                        oldStation.Exit(this);
                    }

                    if (!Navigator.HasPath)
                    {
                        Navigator.CheckArrival(this);

                        Navigator.UpdateArrivedStationFromPosition(Motor.GridPosition);

                        Station? current = Navigator.LastArrivedStation;
                        Station? next = Navigator.NextStation;

                        bool isPhysicallyAtStation = current != null &&
                                 current.Position.x == Motor.GridPosition.x &&
                                 current.Position.y == Motor.GridPosition.y;
                        if (current != null && next != null && isPhysicallyAtStation)
                        {
                            StartWaitTicks(currentTick, 100);
                            _transferTimer = 0;

                            // Release our reservation when parked at a station
                            if (traffic != null)
                                traffic.Release(Motor.GridPosition, this);
                        }
                    }
                }
            }
            //Update the animator
            Animator.UpdateVisuals(this, false, deltaTime);
        }

        public void IncreaseCondition(double amount)
        {
            Condition += amount;
            if (Condition > 100) Condition = 100;

            ConditionChanged?.Invoke();
        }

        # region WAITING HELPERS
        public void StartWaitTicks(int currentTick, int ticksToWait)
        {
            if (ticksToWait <= 0) return;
            if (currentTick < 0) currentTick = 0;
            _waitUntilTick = currentTick + ticksToWait;
        }

        public bool IsWaiting(int currentTick)
        {
            if (_waitUntilTick < 0) return false;
            return currentTick < _waitUntilTick;
        }

        protected virtual bool TransferCargo(Station currentStation, Station nextStation, double deltaTime)
        {
            return false;
        }
        #endregion
        #region HELPER METHODS FOR MODEL
        public void DegradateCondition(double amount)
        {
            Condition -= amount;
            if (Condition <= 0) Condition = 0;
            ConditionChanged?.Invoke();
        }
        public double RepairCost
        {
            get
            {
                double damage = 100 - Condition;
                return damage * 5;
            }
        }

        public void SendToRepair(Garage garage, Queue<Vector<int>> path) => Navigator.SetRepairDetour(garage, path);
        #endregion
        #region HELPER METHODS FOR VM
        public int Count { get; }
        public IReadOnlyList<Station> Route => Navigator.Route;
        public Vector<int> GridPosition
        {
            get => Motor.GridPosition;
            set
            {
                Motor.GridPosition = value;
                Motor.WorldPosition = Vector.IntToDouble(value);
            }
        }
        public bool AddStop(Station station)
        {
            if (Navigator.AddStop(station))
            {
                if (_waitUntilTick >= 0)
                {
                    _waitUntilTick = 0;
                }
                return true;
            }
            return false;
        }
        public bool RemoveStop(Station station) => Navigator.RemoveStop(station);
        public abstract bool IsStationCompatible(Station station);
        #endregion
        public abstract Vehicle Clone();
    }

}
