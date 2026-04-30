using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road.Model.MapRelated
{
    public class ForestCollection
    {
        private GameModel _model;
        private Random _rng;
        private int _spreadAfterTicks;
        private int _ticks;
        private double _maxPercentOfMap;
        public HashSet<Forest> Forests { get; private set; }
        public ForestCollection(GameModel model, Random rng, int spreadAfterTicks, double maxPercentOfMap)
        {
            _model = model;
            _rng = rng;
            _spreadAfterTicks = spreadAfterTicks;
            _maxPercentOfMap = maxPercentOfMap;
            _ticks = 0;
            Forests = new HashSet<Forest>();
        }
        public void Update()
        {
            if (_model == null || _model.Map == null) return;
            lock (Forests)
            {
                _ticks++;
                if (_ticks >= _spreadAfterTicks)
                {
                    if ((double)Forests.Count / (_model.Map.Width * _model.Map.Height) >= _maxPercentOfMap / 100d) return;
                    Spread(_model.Map); // IsInitialized == true
                    _ticks = 0;
                }
            }
        }
        private void Spread(Map map)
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
