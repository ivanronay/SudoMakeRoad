using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road.Model
{
    public class GameModel
    {
        public TileType[,] Map { get; private set; }

        public List<Structure> Structures { get; private set; } = new List<Structure>();

        public int Width { get; private set; }
        public int Height { get; private set; }

        public event EventHandler MapGenerated;

        public void GenerateMap(int size)
        {
            Width = size;
            Height = size;
            Map = new TileType[Width, Height];
            Structures.Clear();

            // Pálya feltöltése fűvel
            for (int y = 0; y < Height; y++)
                for (int x = 0; x < Width; x++)
                    Map[x, y] = TileType.Grass;

            // Néhány város lerakása véletlenszerűen
            Random rnd = new Random();
            int numberOfCities = size / 5;

            for (int i = 0; i < numberOfCities; i++)
            {
                Vector<int> pozicio = new Vector<int>(rnd.Next(1, Width - 3), rnd.Next(1, Height - 3));
                PlaceCityWithRoads(pozicio);
            }

            MapGenerated?.Invoke(this, EventArgs.Empty);
        }

        private void PlaceCityWithRoads(Vector<int> pos)
        {
            int x = pos.x;
            int y = pos.y;

            // Város
            Map[x, y] = TileType.City;
            Map[x + 1, y] = TileType.City;
            Map[x, y + 1] = TileType.City;
            Map[x + 1, y + 1] = TileType.City;

            // Kanyarok
            Map[x - 1, y - 1] = TileType.Road_TL;
            Map[x + 2, y - 1] = TileType.Road_TR;
            Map[x + 2, y + 2] = TileType.Road_BR;
            Map[x - 1, y + 2] = TileType.Road_BL;

            // Egyenesek (- |)
            Map[x, y - 1] = TileType.Road_H;
            Map[x + 1, y - 1] = TileType.Road_H;
            Map[x, y + 2] = TileType.Road_H;
            Map[x + 1, y + 2] = TileType.Road_H;
            Map[x - 1, y] = TileType.Road_V;
            Map[x - 1, y + 1] = TileType.Road_V;
            Map[x + 2, y] = TileType.Road_V;
            Map[x + 2, y + 1] = TileType.Road_V;
        }
    }
}