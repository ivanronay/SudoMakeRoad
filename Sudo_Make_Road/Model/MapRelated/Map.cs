using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road.Model.MapRelated
{
    public class Map
    {
        public TileType[,] Tiles { get; private set; }
        public int Width { get; private set; }
        public int Height { get; private set; }
        public List<Structure> Structures { get; private set; } = new List<Structure>();
        public Map(int width, int height)
        {
            Width = width;
            Height = height;
            Tiles = new TileType[Width, Height];
            Structures = new List<Structure>();

            // Pálya feltöltése fűvel
            for (int y = 0; y < Height; y++)
                for (int x = 0; x < Width; x++)
                    this[x, y] = TileType.Grass;

            // Néhány város lerakása véletlenszerűen
            Random rnd = new Random();
            int numberOfCities = (width + height) / 10;

            for (int i = 0; i < numberOfCities; i++)
            {
                Vector<int> pozicio = new Vector<int>(rnd.Next(1, Width - 3), rnd.Next(1, Height - 3));
                PlaceCityWithRoads(pozicio);
            }
        }
        public void SetTile(int x, int y, TileType type)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height)
                throw new ArgumentOutOfRangeException("Tile position is out of bounds.");
            Tiles[x, y] = type;
        }
        public void SetTile(Vector<int> pos, TileType type)
            {
                SetTile(pos.x, pos.y, type);
        }
        public TileType this[int x, int y]
        {
            get => GetTile(x, y);
            set => SetTile(x, y, value);
        }
        public TileType GetTile(int x, int y)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height)
                throw new ArgumentOutOfRangeException("Tile position is out of bounds.");
            return Tiles[x, y];
        }
        public TileType GetTile(Vector<int> pos)
        {
            return GetTile(pos.x, pos.y);
        }

        private void PlaceCityWithRoads(Vector<int> pos)
        {
            int x = pos.x;
            int y = pos.y;

            // Város
            this[x, y] = TileType.City;
            this[x + 1, y] = TileType.City;
            this[x, y + 1] = TileType.City;
            this[x + 1, y + 1] = TileType.City;

            // Kanyarok
            this[x - 1, y - 1] = TileType.Road_TL;
            this[x + 2, y - 1] = TileType.Road_TR;
            this[x + 2, y + 2] = TileType.Road_BR;
            this[x - 1, y + 2] = TileType.Road_BL;

            // Egyenesek (- |)
            this[x, y - 1] = TileType.Road_H;
            this[x + 1, y - 1] = TileType.Road_H;
            this[x, y + 2] = TileType.Road_H;
            this[x + 1, y + 2] = TileType.Road_H;
            this[x - 1, y] = TileType.Road_V;
            this[x - 1, y + 1] = TileType.Road_V;
            this[x + 2, y] = TileType.Road_V;
            this[x + 2, y + 1] = TileType.Road_V;
        }
    }
}