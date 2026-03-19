<<<<<<< HEAD:Sudo_Make_Road/Model/MapRelated/Map.cs
﻿using Sudo_Make_Road.Model.MapRelated.Generators;
using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;
=======
﻿using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;
using Sudo_Make_Road_UI.Model.Structures;
>>>>>>> New_Game:Sudo_Make_Road_UI/Model/MapRelated/Map.cs

namespace Sudo_Make_Road.Model.MapRelated
{
    public sealed class Map
    {
        public Tile[,] Tiles { get; private set; }
        public int Width { get; private set; }
        public int Height { get; private set; }
        public List<Structure> Structures { get; private set; } = new List<Structure>();
<<<<<<< HEAD:Sudo_Make_Road/Model/MapRelated/Map.cs
=======
        Random rnd = new Random();
>>>>>>> New_Game:Sudo_Make_Road_UI/Model/MapRelated/Map.cs
        public Map(int width, int height)
        {
            Width = width;
            Height = height;
            Tiles = new Tile[Width, Height];
            Structures = new List<Structure>();

            // # 1 Fill with grass 
            for (int y = 0; y < Height; y++)
                for (int x = 0; x < Width; x++)
                    this[x, y] = new Tile(new Grass());

            // # 2 Lakes: TODO
            // Random seed points for water and grow them into clumps (cellular approach)


            // # 3 Rivers: Start at a lake / random map edge and "randomly" walk towards other water source?


            // # 4 Forests: Scatter forests across the map (can be in clusters)


            // # 5 Cities: Place them on open grass terrain spaced apart


            // # 6 Resource Structures: Scattered across the map

            // Néhány város lerakása véletlenszerűen
            int numberOfCities = 10;
<<<<<<< HEAD:Sudo_Make_Road/Model/MapRelated/Map.cs
            CityGenerator cityGen = new CityGenerator();
            cityGen.GenerateCities(this, numberOfCities);
=======
            for (int i = 0; i < numberOfCities; i++)
            {
                Vector<int> pozicio = new Vector<int>(rnd.Next(1, Width - 3), rnd.Next(1, Height - 3));
                PlaceCityWithRoads(pozicio);
            }
            //CityGenerator cityGen = new CityGenerator();
            //cityGen.GenerateCities(this, numberOfCities);
>>>>>>> New_Game:Sudo_Make_Road_UI/Model/MapRelated/Map.cs
        }
        public void SetTile(int x, int y, IStaticObject type, Vector<int> relativeOffset = default)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height)
                throw new ArgumentOutOfRangeException("Tile position is out of bounds.");
            Tiles[x, y] = new Tile(type, relativeOffset);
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
            if (x < 0 || x >= Width || y < 0 || y >= Height)
                throw new ArgumentOutOfRangeException("Tile position is out of bounds.");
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

<<<<<<< HEAD:Sudo_Make_Road/Model/MapRelated/Map.cs
        
=======
        private void PlaceCityWithRoads(Vector<int> pos)
        {
            int x = pos.x;
            int y = pos.y;

            // Város
            Tile temp_city = new Tile(new City(new Vector<int>(x, y), rnd.Next(3, 9)));
            this[x, y] = temp_city;
            this[x + 1, y] = temp_city;
            this[x, y + 1] = temp_city;
            this[x + 1, y + 1] = temp_city;

            // Kanyarok
            //isLocked, speed multiplier
            this[x - 1, y - 1] = new Tile(new Road_TL(new Vector<int>(x - 1, y - 1), isLocked: true));
            this[x + 2, y - 1] = new Tile(new Road_TR(new Vector<int>(x + 2, y - 1), isLocked: true, speedMultiplier: 1));
            this[x + 2, y + 2] = new Tile(new Road_BR(new Vector<int>(x + 2, y + 2), isLocked: true, speedMultiplier: 1));
            this[x - 1, y + 2] = new Tile(new Road_BL(new Vector<int>(x - 1, y + 2), isLocked: true, speedMultiplier: 1));

            // Egyenesek (- |)
            this[x, y - 1] = new Tile(new Road_H(new Vector<int>(x, y - 1), isLocked: true, speedMultiplier: 1));
            this[x + 1, y - 1] = new Tile(new Road_H(new Vector<int>(x + 1, y - 1), isLocked: true, speedMultiplier: 1));
            this[x, y + 2] = new Tile(new Road_H(new Vector<int>(x, y + 2), isLocked: true, speedMultiplier: 1));
            this[x + 1, y + 2] = new Tile(new Road_H(new Vector<int>(x + 1, y + 2), isLocked: true, speedMultiplier: 1));
            this[x - 1, y] = new Tile(new Road_V(new Vector<int>(x - 1, y), isLocked: true, speedMultiplier: 1));
            this[x - 1, y + 1] = new Tile(new Road_V(new Vector<int>(x - 1, y + 1), isLocked: true, speedMultiplier: 1));
            this[x + 2, y] = new Tile(new Road_V(new Vector<int>(x + 2, y), isLocked: true, speedMultiplier: 1));
            this[x + 2, y + 1] = new Tile(new Road_V(new Vector<int>(x + 2, y + 1), isLocked: true, speedMultiplier: 1));
        }

>>>>>>> New_Game:Sudo_Make_Road_UI/Model/MapRelated/Map.cs
    }
}