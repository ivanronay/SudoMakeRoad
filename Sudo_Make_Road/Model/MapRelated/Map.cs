using Sudo_Make_Road.Model.MapRelated.Generators;
using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.Model.Types;
using System.Security.Cryptography;
using static System.Net.Mime.MediaTypeNames;

namespace Sudo_Make_Road.Model.MapRelated
{
    public class Map
    {
        public TileType[,] Tiles { get; private set; }
        public int Width { get; private set; }
        public int Height { get; private set; }
        public int Seed { get; private set; }
        public List<Structure> Structures { get; private set; } = new List<Structure>();
        private Random _rng;
        public Map(int width, int height)
        {
            Width = width;
            Height = height;
            Tiles = new TileType[Width, Height];
            Structures = new List<Structure>();
            Seed = 100;
            _rng = new Random(Seed);

            // # 1 Fill with grass 
            for (int y = 0; y < Height; y++)
                for (int x = 0; x < Width; x++)
                    this[x, y] = TileType.Grass;

            // # 2 Lakes: TODO
            // Random seed points for water and grow them into clumps (cellular approach)
            LakeGenerator lg = new LakeGenerator(new LakeConfig(rng: _rng, NumberOfLakes: 6, MinTiles: 15, MaxTiles: 60, MinDistanceFromLakes: 15, GrowthChance: 0.4));
            lg.Generate(this);


            // # 3 Rivers: Start at a lake / random map edge and "randomly" walk towards other water source?
            RiverGenerator.Generate(this,new RiverConfig(rng: _rng, MinNumberOfRivers: 5, MaxNumberOfRivers: 5, Width: 3, Speed: 1.5, directionMaxDeltaTheta: 0.7));

            // # 4 Forests: Scatter forests across the map (can be in clusters)
            ForestGenerator fg = new ForestGenerator(new ForestConfig(Rng: _rng, Density: 0.005, BaseSize: 20, SizeVariance: 10,ClusterRadius:10));
            fg.Generate(this);

            // # 5 Cities: Place them on open grass terrain spaced apart
            CityGenerator cityGen = new CityGenerator(new CityConfig(rng: _rng, numberOfCities: 10));
            var placedCities = cityGen.GenerateCities(this); // We take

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
        public void SetTile(int x, int y, TileType type)
        {
            if (OutOfBounds(x,y)) throw new ArgumentOutOfRangeException("Tile position is out of bounds.");
            Tiles[x, y] = type;
        }
        public void SetTile(Vector<int> pos, TileType type)
        {
                SetTile(pos.x, pos.y, type);
        }
        public TileType GetTile(int x, int y)
        {
            if (OutOfBounds(x,y)) throw new ArgumentOutOfRangeException("Tile position is out of bounds.");
            return Tiles[x, y];
        }
        public TileType GetTile(Vector<int> pos)
        {
            return GetTile(pos.x, pos.y);
        }
        public TileType this[int x, int y]
        {
            get => GetTile(x, y);
            set => SetTile(x, y, value);
        }
    }
}