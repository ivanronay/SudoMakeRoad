namespace Sudo_Make_Road.Model.GameObjects.Buildings
{
    // Implemented using sine waves to simulate fluctuations in production
    public class ProductivityCurve
    {
        private readonly double _min;
        private readonly double _max;
        private readonly double _speed;
        private readonly double _offset; 

        public ProductivityCurve(
            double min = 0.9,
            double max = 1.1,
            double speed = 0.001)
        {
            _min = min;
            _max = max;
            _speed = speed;
            _offset = new Random().NextDouble() * Math.PI * 2;
        }

// How it works:
// Sine creates a value between -1 and 1, then we map it to 0..1
// then we scale it to the desired min/max range
        public double GetMultiplier(int elapsedTick)
        {
            double sinValue = Math.Sin(elapsedTick * _speed + _offset);
            double normalized = (sinValue + 1.0) / 2.0; 
            return _min + normalized * (_max - _min);
        }
    }
}
