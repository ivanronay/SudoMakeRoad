using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road.Model.GameObjects.Vehicles
{
    public class VehicleAnimator
    {
        public AnimState State { get; private set; } = AnimState.Idle;
        public Direction CurrentDirection { get; private set; } = Direction.North;
        public TurnType CurrentTurn { get; private set; } = TurnType.None;
        public int CurrentFrame { get; private set; } = 0;

        private double _animationTimer = 0;
        private const double TIME_PER_FRAME = 0.05; // 100ms per frame
        private const int FRAMES_PER_ANIM = 12;

        public void Update(double deltaTime, Vector<double> facingDir, bool isWaitingAtStation)
        {
            if (isWaitingAtStation)
            {
                SetState(AnimState.Loading);
            }
            else if (facingDir.x == 0 && facingDir.y == 0)
            {
                SetState(AnimState.Idle);
            }
            else
            {
                Direction newDir = DirectionHelper.GetDirection(facingDir);

                // If direction changed, we trigger a Turn State!
                if (newDir != CurrentDirection && State != AnimState.Turning)
                {
                    CurrentTurn = DirectionHelper.GetTurn(CurrentDirection, newDir);
                    CurrentDirection = newDir;
                    SetState(AnimState.Turning);
                }
                else if (State != AnimState.Turning)
                {
                    CurrentDirection = newDir;
                    SetState(AnimState.Driving);
                }
            }

            ProcessAnimation(deltaTime);
        }

        private void SetState(AnimState newState)
        {
            if (State == newState) return;

            State = newState;
            if (newState != AnimState.Idle)
            {
                _animationTimer = 0; // Reset timer on state change
                CurrentFrame = 0;
            }
        }

        private void ProcessAnimation(double deltaTime)
        {
            if (State == AnimState.Idle) return; // Leave last frame frozen

            _animationTimer += deltaTime;

            // Calculate current frame index (0 to 5)
            CurrentFrame = (int)(_animationTimer / TIME_PER_FRAME) % FRAMES_PER_ANIM;

            //If a turn animation completes its 6 frames, revert to Driving
            if (State == AnimState.Turning && _animationTimer >= (TIME_PER_FRAME * FRAMES_PER_ANIM))
            {
                State = AnimState.Driving;
                CurrentTurn = TurnType.None;
                _animationTimer = 0;
                CurrentFrame = 0;
            }
        }
    }
}
