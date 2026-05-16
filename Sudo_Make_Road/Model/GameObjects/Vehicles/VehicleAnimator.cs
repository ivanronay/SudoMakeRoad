using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road.Model.GameObjects.Vehicles
{
    public class VehicleAnimator
    {
        public AnimState State { get; private set; } = AnimState.Idle;
        public Direction CurrentDirection { get; private set; } = Direction.North;
        public TurnType CurrentTurn { get; private set; } = TurnType.None;
        public int CurrentFrame { get; private set; } = 0;

        // THE RENDERER MUST BIND TO THIS POSITION!
        public Vector<double> VisualPosition { get; private set; }

        // Memory for the curve
        private TurnType _activeTurn = TurnType.None;
        private Vector<double> _turnCenter;
        private Vector<double> _turnDirIn;
        private Vector<double> _turnDirOut;

        // This happens when loading at station
        private double _loadingTimer = 0;
        private bool _isInitialized = false;

        public void UpdateVisuals(Vehicle vehicle, bool isWaiting, double deltaTime)
        {
            VehicleMotor _motor = vehicle.Motor;
            VehicleNavigator _navigator = vehicle.Navigator;
            if (!_isInitialized)
            {
                VisualPosition = _motor.WorldPosition;
                _isInitialized = true;
            }

            if (isWaiting)
            {
                State = AnimState.Loading;
                _activeTurn = TurnType.None;
                _loadingTimer += deltaTime;
                CurrentFrame = (int)(_loadingTimer * 8) % vehicle.LoadFrames; // '8' controls animation speed
                return;
            }

            if (!_navigator.HasPath)
            {
                State = AnimState.Idle;
                _activeTurn = TurnType.None;
                CurrentFrame = 0;
                VisualPosition = _motor.WorldPosition; // Keep it exactly where it parked
                return;
            }

            Vector<int> currentGrid = _motor.GridPosition;
            Vector<int> targetGrid = _navigator.PeekNextTile();
            Vector<int>? nextTargetGrid = _navigator.PeekNextNextTile();

            // 1. Recalculate exact distance to avoid floating point drift
            Vector<double> targetWorld = Vector.IntToDouble(targetGrid);
            Vector<double> rawDir = targetWorld - _motor.WorldPosition;
            double distance = Vector.TwoNorm(rawDir);

            // 2. Pure Integer direction for the current segment (Removes ALL Jitter!)
            Vector<double> travelDir = GetDirectionVector(targetGrid - currentGrid);
            CurrentDirection = DirectionHelper.GetDirection(travelDir);

            // Reset turn state if we entered the second half of a straight tile
            if (distance <= 0.5 && _activeTurn != TurnType.None && !IsTurnApproaching(travelDir, targetGrid, nextTargetGrid))
            {
                _activeTurn = TurnType.None;
            }

            // PHASE 1: ENTRY -> Entering an intersection
            if (distance <= 0.5 && nextTargetGrid.HasValue)
            {
                Vector<double> nextDir = GetDirectionVector(nextTargetGrid.Value - targetGrid);
                TurnType upcomingTurn = DirectionHelper.GetTurn(CurrentDirection, DirectionHelper.GetDirection(nextDir));

                if (upcomingTurn != TurnType.None)
                {
                    _activeTurn = upcomingTurn;
                    _turnCenter = targetWorld;
                    _turnDirIn = travelDir;
                    _turnDirOut = nextDir;

                    // Maps distance 0.5 -> 0.0 into t = 0.0 -> 0.5
                    ProcessTurnCurve(0.5 - distance, vehicle.TurnFrames);
                    return;
                }
            }

            // PHASE 2: EXIT -> Leaving an intersection we started turning in on the previous tile
            if (distance > 0.5 && _activeTurn != TurnType.None)
            {
                // Maps distance 1.0 -> 0.5 into t = 0.5 -> 1.0
                ProcessTurnCurve(1.5 - distance, vehicle.TurnFrames);
                return;
            }

            // PHASE 3: DRIVING STRAIGHT (Right-Side of Road)
            _activeTurn = TurnType.None;
            State = AnimState.Driving;
            CurrentTurn = TurnType.None;

            double offsetX = -travelDir.y;
            double offsetY = travelDir.x;
            Vector<double> rightOffset = new Vector<double>(offsetX, offsetY) * 0.25;
            VisualPosition = _motor.WorldPosition + rightOffset;

            // Rolling wheels animation based on pure map distance covered
            double odometer = Math.Abs(_motor.WorldPosition.x) + Math.Abs(_motor.WorldPosition.y);
            CurrentFrame = (int)(odometer * 4) % vehicle.DriveFrames;
        }

        private void ProcessTurnCurve(double t, int totalTurnFrames)
        {
            State = AnimState.Turning;
            CurrentTurn = _activeTurn;
            t = Math.Clamp(t, 0.0, 1.0);

            // Calculate Right-Side lanes for entry and exit
            double inX = -_turnDirIn.y;
            double inY = _turnDirIn.x;
            Vector<double> rightIn = new Vector<double>(inX, inY) * 0.25;

            double outX = -_turnDirOut.y;
            double outY = _turnDirOut.x;
            Vector<double> rightOut = new Vector<double>(outX, outY) * 0.25;

            // Define Bezier Control Points
            Vector<double> P0 = _turnCenter - (_turnDirIn * 0.5) + rightIn;   // Entry point
            Vector<double> P2 = _turnCenter + (_turnDirOut * 0.5) + rightOut; // Exit point
            Vector<double> P1 = _turnCenter + rightIn + rightOut;             // Inner corner apex

            // Apply Quadratic Bezier Formula
            double u = 1 - t;
            VisualPosition = (P0 * (u * u)) + (P1 * (2 * u * t)) + (P2 * (t * t));

            // Perfectly map the frames to the physical curve progress!
            CurrentFrame = Math.Clamp((int)(t * totalTurnFrames), 0, totalTurnFrames - 1);
        }

        private Vector<double> GetDirectionVector(Vector<int> diff)
        {
            if (Math.Abs(diff.x) > Math.Abs(diff.y))
                return new Vector<double>(diff.x > 0 ? 1 : -1, 0);
            return new Vector<double>(0, diff.y > 0 ? 1 : -1);
        }

        private bool IsTurnApproaching(Vector<double> currentDir, Vector<int> target, Vector<int>? nextTarget)
        {
            if (!nextTarget.HasValue) return false;
            Vector<double> nextDir = GetDirectionVector(nextTarget.Value - target);
            return DirectionHelper.GetTurn(DirectionHelper.GetDirection(currentDir), DirectionHelper.GetDirection(nextDir)) != TurnType.None;
        }
    }
}
