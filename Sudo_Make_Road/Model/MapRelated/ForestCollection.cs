using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road.Model.MapRelated
{
    public class ForestCollection
    {
        private Map map;
        private Random _rng;
        private int _spreadAfterTicks;
        private int _ticks;
        private double _maxPercentOfMap;
        public HashSet<Forest> Forests { get; private set; }
        public ForestCollection(Map map, Random rng, int spreadAfterTicks, double maxPercentOfMap)
        {
            this.map = map;
            _rng = rng;
            _spreadAfterTicks = spreadAfterTicks;
            _maxPercentOfMap = maxPercentOfMap;
            _ticks = 0;
            Forests = new HashSet<Forest>();
        }
        public void Add(Forest forest)
        {
            lock (Forests)
            {
                Forests.Add(forest);
            }
        }
        public void Remove(Forest forest)
        {
            lock (Forests)
            {
                Forests.Remove(forest);
            }
        }
        public int Count => Forests.Count;
        public void Update()
        {
            if (map == null) return;
            lock (Forests)
            {
                _ticks++;
                if (_ticks >= _spreadAfterTicks)
                {
                    if ((double)Forests.Count / (map.Width * map.Height) >= _maxPercentOfMap / 100d) return;
                    Spread(); // IsInitialized == true
                    _ticks = 0;
                }
            }
        }
        private void Spread()
        {

            int numberOfNewTrees = Forests.Count / 5;
            int forestCount = Forests.Count; // Save original Count
            var forestsList = Forests.ToList();

            for (int i = 0; i < numberOfNewTrees; i++)
            {
                // Clamp number of trees
                if ((double)Forests.Count / (map.Width * map.Height) >= _maxPercentOfMap / 100d) return;

                // Spread
                Forest randomForest = forestsList[_rng!.Next(forestCount)]; // private method called by Update -> IsInitialized == true

                if (randomForest.NumberOfTrees == Forest.MaxTrees)
                {
                    // Spread to a new tile
                    int directionIndex = _rng.Next(4);
                    Vector<int> newPos = randomForest.Position + Vector.Directions[directionIndex];
                    if (!map.OutOfBounds(newPos) && map.GetTile(newPos).StaticObject is Grass)
                    {
                        Forest newForest = new Forest(map, newPos);
                        map.SetTile(newPos, newForest);
                    }
                }
                else
                {
                    // Just grow
                    randomForest.Grow();
                }
            }
        }
    }
}
