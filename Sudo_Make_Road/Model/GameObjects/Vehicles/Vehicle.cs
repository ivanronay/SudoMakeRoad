using MessagePack;
using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.Model.Types.Interfaces;


namespace Sudo_Make_Road.Model.GameObjects.Vehicles
{
    [MessagePackObject(AllowPrivate = true)]
    [Union(0, typeof(Bus))]
    [Union(1, typeof(AgriTruck))]
    [Union(2, typeof(MetallurgyTruck))]
    public abstract class Vehicle : IInteractive
    {
        // -- Pathfinding related --
        [Key(0)]
        public VehicleMotor Motor { get; protected set; }
        [Key(1)]
        public VehicleNavigator Navigator { get; protected set; } = new();
        [IgnoreMember]
        public VehicleAnimator Animator { get; protected set; } = new();
        // Cargo container
        [Key(3)]
        public CargoContainer Cargo { get; protected set; }
        // Color (default is dark blue)
        [Key(4)]
        public double HueColor { get; set; }

        // Waiting at station
        [Key(5)]
        protected int _waitUntilTick = -1;
        // currently repairing
        [Key(6)]
        public bool IsCurrentlyRepairing { get; set; } = false;

        // Continous cargo transfer timer
        [Key(7)]
        protected double _transferTimer = 0.0;
        [IgnoreMember]
        protected virtual double TransferInterval => 0.1;

        // -- Stats --
        [Key(8)]
        public double Condition { get; protected set; } = 100;
        [Key(9)]
        protected int _initialCost;
        public int ActualPrice() => _initialCost;
        [Key(10)]
        public VehicleType Type { get; protected set; }
        public event Action? ConditionChanged;

        // -- Animation --
        [IgnoreMember]
        public virtual int DriveFrames => 12;
        [IgnoreMember]
        public virtual int TurnFrames => 12;
        [IgnoreMember]
        public virtual int LoadFrames => 12;
        [Key(11)]
        public Vector<int>? PreviousGridPosition { get; protected set; } = null;
        public Vehicle(double speed = 3.0, double hueColor = 230)
        {
            Motor = new VehicleMotor(speed);
            Navigator = new VehicleNavigator();
            Condition = 100;
            Cargo = new CargoContainer(0);
            HueColor = hueColor;
        }
        public void Update(double deltaTime, Map map, int currentTick)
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
                Station current = Navigator.GetLastArrivedStation();
                Station next = Navigator.GetNextStation();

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
                // This is for dynamic turning speed
                double speedMod = 1.0;
                if (Animator.State == AnimState.Turning)
                {
                    // Turning fixes
                    if (Animator.CurrentTurn is TurnType.E_to_N or TurnType.N_to_W or TurnType.W_to_S or TurnType.S_to_E)
                        speedMod = 0.66;
                    else
                        speedMod = 1.5;
                }

                if (Navigator.IsHeadingToRepair)
                {
                    var staticObj = map.GetTile(nextTile).StaticObject;
                    if (staticObj is Garage garage && Motor.DistanceToTarget < 3.2)
                    {
                        garage.SetVehicleApproaching(true);
                    }
                }

                // Motor handles the float math and returns true when we hit the center of the tile
                bool arrivedAtTile = Motor.DriveTowards(nextTile, deltaTime * speedMod, map);

                if (arrivedAtTile)
                {
                    // Save previous position
                    PreviousGridPosition = Motor.GridPosition;
                    Navigator.PopTile();

                    if (!Navigator.HasPath)
                    {
                        Navigator.CheckArrival(this);

                        Navigator.UpdateArrivedStationFromPosition(Motor.GridPosition);

                        Station current = Navigator.GetLastArrivedStation();
                        Station next = Navigator.GetNextStation();

                        bool isPhysicallyAtStation = current != null &&
                                 current.Position.x == Motor.GridPosition.x &&
                                 current.Position.y == Motor.GridPosition.y;
                        if (current != null && next != null && isPhysicallyAtStation)
                        {
                            StartWaitTicks(currentTick, 100);
                            _transferTimer = 0;
                        }
                    }
                }
            }
            //Update the animator
            Animator.UpdateVisuals(this, false, deltaTime);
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
        public void IncreaseCondition(double amount)
        {
            Condition += amount;
            if (Condition > 100) Condition = 100;

            ConditionChanged?.Invoke();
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
        public double GetRepairCost()
        {
            double damage = 100 - Condition;
            return damage * 5;
        }
        public void SendToRepair(Garage garage, Queue<Vector<int>> path) => Navigator.SetRepairDetour(garage, path);
        #endregion
        #region HELPER METHODS FOR VM
        [Key(12)]
        public int Count { get; }
        [IgnoreMember]
        public IReadOnlyList<Station> Route => Navigator.Route;
        [IgnoreMember]
        public Vector<int> GridPosition
        {
            get => Motor.GridPosition;
            set
            {
                Motor.GridPosition = value;
                Motor.WorldPosition = Vector.IntToDouble(value);
            }
        }
        public bool AddStop(Station station) => Navigator.AddStop(station);
        public bool RemoveStop(Station station) => Navigator.RemoveStop(station);
        public abstract bool IsStationCompatible(Station station);
        #endregion
        public abstract Vehicle Clone();
    }

}
