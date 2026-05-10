using MessagePack;

namespace Sudo_Make_Road.Model.GameObjects.Buildings
{
    // Implemented using sine waves to simulate fluctuations in production
    [MessagePackObject(AllowPrivate = true)]
    public partial class ProductivityCurve
    {
        [Key(0)]
        private double _min;
        [Key(1)]
        private double _max;
        [Key(2)]
        private double _speed;
        [Key(3)]
        private double _offset;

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
        public ProductivityCurve() { } // for serialization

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
