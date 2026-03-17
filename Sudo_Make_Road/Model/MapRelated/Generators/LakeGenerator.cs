using Sudo_Make_Road.Model.Types;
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
        // Static directions
        private static readonly Vector<int>[] Directions = {
        new (0, 1), new (0, -1), new (1, 0), new (-1, 0)
        };
        private void GrowLake(Map map, Vector<int> startpos)
        {
            // Queue based lake gen, aiming for blob like structure
            Queue<Vector<int>> targets = new Queue<Vector<int>>();
            targets.Enqueue(startpos);

            map.SetTile(startpos, TileType.Water);
            int tiles = 1; // Counter

            while (targets.Count > 0 && tiles < Config.MaxTiles)
            {
                Vector<int> current = targets.Dequeue();

                foreach (var dir in Directions)
                {
                    Vector<int> next = new Vector<int>(current.x + dir.x, current.y + dir.y);

                    if (next.x > 0 && next.x < map.Width && next.y > 0 && next.y < map.Height
                        && map.GetTile(next) == TileType.Grass) // This doesnt break with greedy eval
                    {
                        if (Config.rng.NextDouble() < Config.GrowthChance)
                        {
                            map.SetTile(next, TileType.Water);
                            targets.Enqueue(next);
                            tiles++;

                        }
                    }
                }

            }
        }

        private bool IsValidLocation(Map map, Vector<int> position)
        {
            if (map.GetTile(position) != TileType.Grass)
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
                    if (map.GetTile(ix,iy) == TileType.Water)
                    {
                        return false;
                    }
                }
            }
            return true;
        }
    }
}
