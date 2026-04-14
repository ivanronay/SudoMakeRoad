using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.MapRelated.Generators;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.MapRelated
{
    public sealed class Map
    {
        public Tile[,] Tiles { get; private set; }
        public int Width { get; private set; }
        public int Height { get; private set; }
        public List<Structure> Structures { get; private set; } = new List<Structure>();

        //private Dictionary<Vector<int>, IStaticObject> _dirtyTiles = new();
        public event Action<List<Vector<int>>> BulkTilesChanged;
        private HashSet<Vector<int>> _dirtyTilesAtTick = new();
        private Random _rng;
        public Map(int width, int height, Random rng)
        {
            Width = width;
            Height = height;
            Tiles = new Tile[Width, Height];
            Structures = new List<Structure>();
            _rng = rng;
            int area = Width * Height;

            // Pálya feltöltése fűvel
            for (int y = 0; y < Height; y++)
                for (int x = 0; x < Width; x++)
                    this[x, y] = new Tile(new Grass());

            // # 3 Rivers: Start at a lake / random map edge and "randomly" walk towards other water source?
            int riverCount = Math.Max(1, area / 2500);
            RiverGenerator.Generate(this, new RiverConfig(rng: _rng, MinNumberOfRivers: 3, MaxNumberOfRivers: riverCount, Width: 3));

            // Random seed points for water and grow them into clumps (cellular approach)
            int lakeCount = Math.Max(1, area / 1300);
            LakeGenerator lg = new LakeGenerator(new LakeConfig(rng: _rng, NumberOfLakes: lakeCount, MinTiles: 15, MaxTiles: 60, MinDistanceFromLakes: 15, GrowthChance: 0.6));
            lg.Generate(this);


            // # 4 Forests: Scatter forests across the map (can be in clusters)
            ForestGenerator fg = new ForestGenerator(new ForestConfig(Rng: _rng, Density: 0.005, BaseSize: 20, SizeVariance: 10, ClusterRadius: 10));
            fg.Generate(this);

            // # 5 Cities: Place them on open grass terrain spaced apart
            int cityCount = Math.Max(2, area / 840);
            CityGenerator cityGen = new CityGenerator(new CityConfig(rng: _rng, numberOfCities: cityCount));
            var placedCities = cityGen.GenerateCities(this); // We take

            int industrialCount = Math.Max(2, area / 730);
            // # 6 Resource Structures: Scattered across the map
            IndustrialGenerator industrialGen = new IndustrialGenerator(new IndustrialConfig(rng: _rng, numberOfBuildings: 12));
            industrialGen.Generate(this, placedCities);
            // Néhány város lerakása véletlenszerűen

        }

        public bool OutOfBounds(Vector<int> pos)
        {
            return pos.x < 0 || pos.x >= Width || pos.y < 0 || pos.y >= Height;
        }
        public bool OutOfBounds(int x, int y)
        {
            return x < 0 || x >= Width || y < 0 || y >= Height;
        }
        public void SetTile(int x, int y, IStaticObject type, Vector<int> relativeOffset = default)
        {
            if (OutOfBounds(x, y)) throw new ArgumentOutOfRangeException("Tile position is out of bounds.");
            Tiles[x, y] = new Tile(type, relativeOffset);
            _dirtyTilesAtTick.Add(new Vector<int>(x, y));

            if (type is Structure s)
            {
                if (!Structures.Contains(s))
                {
                    Structures.Add(s);
                }
                if (relativeOffset.x == 0 && relativeOffset.y == 0)
                {
                    s.SetPosition(new Vector<int>(x, y));
                }
            }
        }
        public void SetTile(Vector<int> pos, IStaticObject type, Vector<int> relativeOffset = default)
        {
            SetTile(pos.x, pos.y, type, relativeOffset);
        }
        public void SetTile(int x, int y, Tile tile)
        {
            SetTile(x, y, tile.StaticObject, tile.RelativeOffset);
        }
        public Tile GetTile(int x, int y)
        {
            if (OutOfBounds(x, y)) throw new ArgumentOutOfRangeException("Tile position is out of bounds.");
            return Tiles[x, y];
        }
        public Tile GetTile(Vector<int> pos)
        {
            return GetTile(pos.x, pos.y);
        }
        public Tile this[int x, int y]
        {
            get => GetTile(x, y);
            set => SetTile(x, y, value);
        }

        public void FlushChanges()
        {
            if (_dirtyTilesAtTick.Count > 0)
            {
                BulkTilesChanged?.Invoke(_dirtyTilesAtTick.ToList());
                _dirtyTilesAtTick.Clear();
            }
        }
    }
}
