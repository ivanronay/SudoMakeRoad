namespace TimeSimulation.Model
{
    internal struct CarState
    {
        public float x { get; private set; }
        public float y { get; private set; }
        public CarState(float x, float y)
        {
            this.x = x;
            this.y = y;
        }
    }
}
