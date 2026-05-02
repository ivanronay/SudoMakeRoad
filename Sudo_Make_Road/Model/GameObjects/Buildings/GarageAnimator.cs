namespace Sudo_Make_Road.Model.GameObjects.Buildings
{
    public class GarageAnimator
    {
        public int CurrentFrame { get; private set; } = 0;
        private double _timer = 0;
        private const double TIME_PER_FRAME = 0.15; // 150ms per frame. Decrease to make doors faster!

        public void Update(double deltaTime, bool shouldBeOpen)
        {
            if (shouldBeOpen && CurrentFrame == 3) return;  // 3 is Fully Open
            if (!shouldBeOpen && CurrentFrame == 0) return; // 0 is Fully Closed

            _timer += deltaTime;
            if (_timer >= TIME_PER_FRAME)
            {
                _timer -= TIME_PER_FRAME;

                if (shouldBeOpen)
                {
                    // OPENING SEQUENCE
                    if (CurrentFrame == 0 || CurrentFrame >= 4) CurrentFrame = 1;
                    else if (CurrentFrame == 1) CurrentFrame = 2;
                    else if (CurrentFrame == 2) CurrentFrame = 3; // Locks at Open
                }
                else
                {
                    // CLOSING SEQUENCE
                    if (CurrentFrame >= 1 && CurrentFrame <= 3) CurrentFrame = 4;
                    else if (CurrentFrame == 4) CurrentFrame = 5;
                    else if (CurrentFrame == 5) CurrentFrame = 0; // Locks at Closed
                }
            }
        }
    }
}
