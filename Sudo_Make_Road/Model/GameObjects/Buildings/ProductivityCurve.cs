namespace Sudo_Make_Road.Model.GameObjects.Buildings
{
    // Slowly wanders a value between a min and max — no abrupt jumps.
    // Call Tick() every game tick; read CurrentValue to get the current multiplier.
    public class ProductivityCurve
    {
        public double CurrentValue { get; private set; }

        private readonly double _min;
        private readonly double _max;
        private readonly double _smoothing;
        private readonly int _updateInterval;
        private readonly double _maxDrift;
        private readonly Random _rng;

        private double _target;
        private int _ticks;

        public ProductivityCurve(
            double min          = 0.5, // minimum multiplier value
            double max          = 1.5, // maximum multiplier value
            double smoothing    = 0.003, // follow the goal more smoothly
            int    updateEvery  = 300, // how often the goal updates
            double maxDrift     = 0.2, // maximum drift per update
            Random? rng         = null)
        {
            _min            = min;
            _max            = max;
            _smoothing      = smoothing;
            _updateInterval = updateEvery;
            _maxDrift       = maxDrift;
            _rng            = rng ?? new Random();

            CurrentValue = _min + _rng.NextDouble() * (_max - _min);
            _target      = CurrentValue;
        }

        public void Tick(int elapsedTick)
        {
            _ticks++;

            if (_ticks >= _updateInterval) // Updating the goal value
            {
                _ticks  = 0;
                double drift = (_rng.NextDouble() * 2.0 - 1.0) * _maxDrift;
                _target = Math.Clamp(_target + drift, _min, _max);
            }

            CurrentValue += (_target - CurrentValue) * _smoothing; // Moves towards the goal
            CurrentValue  = Math.Clamp(CurrentValue, _min, _max); // Clamping for readable and reasonable multipliers
        }
    }
}
