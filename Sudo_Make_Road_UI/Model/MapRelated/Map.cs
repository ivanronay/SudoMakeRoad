using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road_UI.Model.Structures;

namespace Sudo_Make_Road.Model.MapRelated
{
    public class Map
    {
        public Structure[,] Tiles { get; private set; } //We had 2 Structures (enum and class)
        public int Width { get; private set; }
        public int Height { get; private set; }
        public List<Structures.Structure> Structures { get; private set; } = new List<Structures.Structure>();
        Random rnd = new Random();
        public Map(int width, int height)
        {
            Width = width;
            Height = height;
            Tiles = new Structure[Width, Height];
            Structures = new List<Structures.Structure>();

            // Pálya feltöltése fűvel
            for (int y = 0; y < Height; y++)
                for (int x = 0; x < Width; x++)
                    this[x, y] = new Grass(new Vector<int>(x,y));

            // Néhány város lerakása véletlenszerűen
            
            int numberOfCities = (width + height) / 10;
            for (int i = 0; i < numberOfCities; i++)
            {
                Vector<int> pozicio = new Vector<int>(rnd.Next(1, Width - 3), rnd.Next(1, Height - 3));
                PlaceCityWithRoads(pozicio);
            }
        }
        public void SetTile(int x, int y, Structure obj)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height)
                throw new ArgumentOutOfRangeException("Tile position is out of bounds.");
            Tiles[x, y] = obj;
        }
        public void SetTile(Vector<int> pos, Structure obj)
        {
                SetTile(pos.x, pos.y, obj);
        }
        public Structure this[int x, int y]
        {
            get => GetTile(x, y);
            set => SetTile(x, y, value);
        }
        public Structure GetTile(int x, int y)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height)
                throw new ArgumentOutOfRangeException("Tile position is out of bounds.");
            return Tiles[x, y];
        }
        public Structure GetTile(Vector<int> pos)
        {
            return GetTile(pos.x, pos.y);
        }

        private void PlaceCityWithRoads(Vector<int> pos)
        {
            int x = pos.x;
            int y = pos.y;

            // Város
            City temp = new City(new Vector<int>(x, y), rnd.Next(3, 9));
            this[x, y] = temp;
            this[x + 1, y] = temp;
            this[x, y + 1] = temp;
            this[x + 1, y + 1] = temp;

            // Kanyarok
            //isLocked, speed multiplier
            this[x - 1, y - 1] = new Road_TL(new Vector<int>(x - 1, y - 1),isLocked:true, speedMultiplier:1);
            this[x + 2, y - 1] = new Road_TR(new Vector<int>(x + 2, y - 1),isLocked:true, speedMultiplier:1);
            this[x + 2, y + 2] = new Road_BR(new Vector<int>(x + 2, y + 2),isLocked:true, speedMultiplier:1);
            this[x - 1, y + 2] = new Road_BL(new Vector<int>(x - 1, y + 2),isLocked:true, speedMultiplier:1);

            // Egyenesek (- |)
            this[x, y - 1] = new Road_H(new Vector<int>(x, y - 1),isLocked:true, speedMultiplier:1);
            this[x + 1, y - 1] = new Road_H(new Vector<int>(x + 1, y - 1),isLocked:true, speedMultiplier:1);
            this[x, y + 2] = new Road_H(new Vector<int>(x, y + 2),isLocked:true, speedMultiplier:1);
            this[x + 1, y + 2] = new Road_H(new Vector<int>(x + 1, y + 2),isLocked:true, speedMultiplier:1);
            this[x - 1, y] = new Road_V(new Vector<int>(x - 1, y),isLocked:true, speedMultiplier:1);
            this[x - 1, y + 1] = new Road_V(new Vector<int>(x - 1, y + 1),isLocked:true, speedMultiplier:1);
            this[x + 2, y] = new Road_V(new Vector<int>(x + 2, y),isLocked:true, speedMultiplier:1);
            this[x + 2, y + 1] = new Road_V(new Vector<int>(x + 2, y + 1),isLocked:true, speedMultiplier:1);
        }
    }
}