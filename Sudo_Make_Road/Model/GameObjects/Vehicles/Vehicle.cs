using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Vehicles;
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
        public virtual int DriveFrames => 12;
        public virtual int TurnFrames => 12;
        public virtual int LoadFrames => 12;

        // Waiting at station
        private int _waitUntilTick = -1;

        // -- Stats --
        public double Condition { get; protected set; } = 100;
        protected int _initialCost;
        public int ActualPrice() => _initialCost;
        public VehicleType Type { get; protected set; }
        public event Action? ConditionChanged;

        // -- Animation --
        public Vector<int>? PreviousGridPosition { get; private set; } = null;
        Random random = new();
        public Vehicle()
        {
            Motor = new VehicleMotor(random.Next(1,5));
            Navigator = new VehicleNavigator();
            Condition = 100;
            Cargo = new CargoContainer(0);
            HueColor = random.Next(0, 360);
        }
        //public Vehicle(double speed = 5.0, double hueColor = 230)
        //{
        //    Motor = new VehicleMotor(speed);
        //    Navigator = new VehicleNavigator();
        //    Condition = 100;
        //    Cargo = new CargoContainer(0);
        //}

        public void Update(double deltaTime, Map map, int currentTick)
        {
            // If we're waiting at a station, re-check readiness every tick.
            if (_waitUntilTick >= 0)
            {
                Navigator.UpdateArrivedStationFromPosition(Motor.GridPosition);
                Station current = Navigator.GetLastArrivedStation();
                Station next = Navigator.GetNextStation();

                if (current != null && next != null)
                {
                    IsReadyToDepartFromStation(current, next);
                }

                if (IsWaiting(currentTick))
                {
                    // loading animation
                    Animator.UpdateVisuals(this, true, deltaTime);
                    return;
                }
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
                // Motor handles the float math and returns true when we hit the center of the tile
                bool arrivedAtTile = Motor.DriveTowards(nextTile, deltaTime * speedMod, map);

                if (arrivedAtTile)
                {
                    // Save previous position
                    PreviousGridPosition = Motor.GridPosition;
                    Navigator.PopTile();

                    if (!Navigator.HasPath)
                    {
                        Navigator.CheckArrival(this, 5.0);

                        Navigator.UpdateArrivedStationFromPosition(Motor.GridPosition);

                        Station current = Navigator.GetLastArrivedStation();
                        Station next = Navigator.GetNextStation();
                        if (current != null && next != null)
                        {
                            StartWaitTicks(currentTick, 250);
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
            if (currentTick >= _waitUntilTick)
            {
                _waitUntilTick = -1;
                return false;
            }
            return currentTick >= 0;
        }

        protected virtual bool IsReadyToDepartFromStation(Station currentStation, Station nextStation)
        {
            return true;
        }
        #endregion
        #region HELPER METHODS FOR MODEL
        public void DegradateCondition(double amount)
        {
            Condition -= amount;
            if (Condition <= 0) Condition = 0;
            ConditionChanged?.Invoke();
        }
        public void ApplyRepair()
        {
            Condition = 100;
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
        public bool AddStop(Station station) => Navigator.AddStop(station);
        public bool RemoveStop(Station station) => Navigator.RemoveStop(station);
        public abstract bool IsStationCompatible(Station station);
        #endregion
        public abstract Vehicle Clone();
    }

}
