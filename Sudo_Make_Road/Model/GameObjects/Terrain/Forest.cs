using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.GameObjects.Terrain
{
    public sealed class Forest : IStaticObject, IRemovable
    {
        #region Static Fields and Properties
        private static GameModel? _model;
        private static Random? _rng;
        private static int _spreadAfterTicks;
        private static int _ticks;
        private static double _maxPercentOfMap;
        public static bool IsInitialized { get; private set; } = false;
        public static HashSet<Forest> Forests { get; private set; }
        #endregion

        #region Fields and Properties
        public Vector<int> Position { get; private set; }
        #endregion

        #region Constructor
        public Forest(Vector<int> position)
        {
            Position = position;
            Forests?.Add(this);
        }
        #endregion

        #region IRemovable
        public bool IsLocked => false;
        public int CostOfRemoval(Vector<int> pos, Map map) => 5;
        public void RemoveFrom(Vector<int> pos, Map map)
        {
            map.SetTile(pos, new Grass());
            Forests.Remove(this);
        }
        #endregion

        #region Static Methods
        public static void Initialize(GameModel model, Random rng, int spreadAfterTicks, double maxPercentOfMap)
        {
            _model = model;
            _rng = rng;
            _spreadAfterTicks = spreadAfterTicks;
            _maxPercentOfMap = maxPercentOfMap;
            _ticks = 0;
            IsInitialized = true;
            Forests = new HashSet<Forest>();
        }
        public static void Update()
        {
            if (!IsInitialized && _model != null && _model.Map != null) return;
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
        private static void Spread(Map map)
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
                int directionIndex = _rng.Next(4);
                Vector<int> newPos = randomForest.Position + Vector.Directions[directionIndex];
                if (!map.OutOfBounds(newPos) && map.GetTile(newPos).StaticObject is Grass)
                {
                    Forest newForest = new Forest(newPos);
                    map.SetTile(newPos, newForest);
                }
            }
        }
        #endregion
    }
}
