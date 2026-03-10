using System.Numerics;

namespace Sudo_Make_Road_UI.Model
{

    public record struct Vector<T>(T X, T Y) where T : INumber<T>
    {
        public static Vector<T> operator +(Vector<T> a, Vector<T> b) => new(a.X + b.X, a.Y + b.Y);
        public static Vector<T> operator -(Vector<T> a, Vector<T> b) => new(a.X - b.X, a.Y - b.Y);
        public static Vector<T> operator *(Vector<T> a, T scalar) => new(a.X * scalar, a.Y * scalar);

        public override string ToString() => $"({X}, {Y})";

        // Segédfüggvény a rotációhoz (opcionális a későbbiekben)
        public Vector<T> Rotate(bool toRight) => toRight ? new Vector<T>(Y, -X) : new Vector<T>(-Y, X);
        public T Dot(Vector<T> other) => (X * other.X) + (Y * other.Y);
    }
}
public enum TileType
    {
        Grass, City, Road_H, Road_V, Road_TL, Road_TR, Road_BR, Road_BL
    }

    public class GameModel
    {
        public TileType[,] Map { get; private set; }
        public int Width { get; private set; }
        public int Height { get; private set; }

        public event EventHandler MapGenerated;

        public void GenerateMap(int size)
        {
            Width = size;
            Height = size;
            Map = new TileType[Width, Height];

            // Pálya feltöltése fűvel
            for (int y = 0; y < Height; y++)
                for (int x = 0; x < Width; x++)
                    Map[x, y] = TileType.Grass;

            // Néhány város lerakása véletlenszerűen
            Random rnd = new Random();
            int numberOfCities = size / 5;

            for (int i = 0; i < numberOfCities; i++)
            {
                int x = rnd.Next(1, Width - 3);
                int y = rnd.Next(1, Height - 3);
                PlaceCityWithRoads(x, y);
            }

            MapGenerated?.Invoke(this, EventArgs.Empty);
        }

        private void PlaceCityWithRoads(int x, int y)
        {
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