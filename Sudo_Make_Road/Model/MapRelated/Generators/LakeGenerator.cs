using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudo_Make_Road.Model.MapRelated.Generators
{

// Lake gen with blob like growth
    public record LakeConfig(
        Random rng,
        int NumberOfLakes,
        int MinTiles,
        int MaxTiles,
        int MinDistanceFromLakes,
        double GrowthChance         // 0-1 value
    );


    public class LakeGenerator
    {

        public LakeConfig Config { get; set; }

        public LakeGenerator(LakeConfig cfg)
        {
            Config = cfg;
        }



        public void Generate(Map map)
        {
            int placed = 0;
            int attempts = 0;
            int maxAttempts = 10 * Config.NumberOfLakes;

            int maxX = Math.Max(3, map.Width - 4);
            int maxY = Math.Max(3, map.Height - 4);

            while (placed < Config.NumberOfLakes && attempts < maxAttempts)
            {
                attempts++;

                int x = Config.rng.Next(3, map.Width - 4);
                int y = Config.rng.Next(3, map.Height - 4);

                Vector<int> position = new Vector<int>(x, y);

                if (IsValidLocation(map, position))
                {
                    GrowLake(map, position);
                    placed++;
                }
            }
        }

        private bool GrowLake(Map map, Vector<int> startpos)
        {
            // Queue based lake gen, aiming for blob like structure
            List<Vector<int>> lakeTiles = new List<Vector<int>>();
            Queue<Vector<int>> targets = new Queue<Vector<int>>();
            targets.Enqueue(startpos);
            lakeTiles.Add(startpos);

            map.SetTile(startpos, new Water());
            int tiles = 1; // Counter

            while (targets.Count > 0 && tiles < Config.MaxTiles)
            {
                Vector<int> current = targets.Dequeue();

                foreach (var dir in Vector.Directions)
                {
                    Vector<int> next = current + dir;

                    if (!map.OutOfBounds(next) && map.GetTile(next).StaticObject is Grass) // This doesnt break with greedy eval
                    {
                        if (Config.rng.NextDouble() < Config.GrowthChance)
                        {
                            map.SetTile(next, new Water() );
                            targets.Enqueue(next);
                            lakeTiles.Add(next);
                            tiles++;

                        }
                    }
                }

            }
            if (tiles < 4)
            {
                foreach (var p in lakeTiles)
                {
                    map.SetTile(p, new Grass());
                }
                return false;
            }

            SmoothLakeEdges(map, lakeTiles);
            return true;
        }

        private void SmoothLakeEdges(Map map, List<Vector<int>> lakeTiles)
        {
            List<Vector<int>> toRemove = new List<Vector<int>>();

            foreach (var tile in lakeTiles)
            {
                if (map.GetTile(tile).StaticObject is not Water)
                {
                    throw new Exception("This is beyond impossible..");
                }
                int waterNeighbours = 0;

                foreach (var dir in Vector.Directions)
                {
                    var neighbour = tile + dir;
                    if(!map.OutOfBounds(neighbour) && map.GetTile(neighbour).StaticObject is Water)
                    {
                        waterNeighbours++;
                    }
                }
                if (waterNeighbours <= 1)
                {
                    toRemove.Add(tile);
                }

                }
                foreach (var tile in toRemove)
            {
                map.SetTile(tile, new Grass());
                lakeTiles.Remove(tile);
            }
            }
        private bool IsValidLocation(Map map, Vector<int> position)
        {
            if (map.GetTile(position).StaticObject is not Grass)
            {
                return false;
            }

            // Distance from other lakes check
            int dist = Config.MinDistanceFromLakes;

            int startX = Math.Max(0, position.x - dist);
            int startY = Math.Max(0, position.y - dist);
            int endX = Math.Min(map.Width - 1, position.x + dist);
            int endY = Math.Min(map.Height - 1, position.y + dist);

            for (int ix = startX;  ix < endX; ix++)
            {
                for (int iy =  startY; iy < endY; iy++)
                {
                    if (map.GetTile(ix, iy).StaticObject is Water)
                    {
                        return false;
                    }
                }
            }
            return true;
        }
    }
}
