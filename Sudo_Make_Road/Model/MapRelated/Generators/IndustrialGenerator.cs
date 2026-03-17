using Sudo_Make_Road.Model.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudo_Make_Road.Model.MapRelated.Generators
{

    public record IndustrialConfig
    (
     Random rng,
     int numberOfBuildings,
     int padding = 4,
     int minDistanceFromCity = 10,
     int minDistanceToSelf = 6

    );

    public static class IndustrialBlueprints
    {
        private const TileType M = TileType.Mine;
        private const TileType I = TileType.IronSmelter;
        private const TileType R = TileType.RailFactory;
        private const TileType B = TileType.Bakery;
        private const TileType F = TileType.Farm;

        public static readonly TileType[,] Mine =
        {
           { M,  M,  M,  M },
           { M,  M,  M,  M },
           { M,  M,  M,  M },
           { M,  M,  M,  M }
        };

        public static readonly TileType[,] IronSmelter =
        {
           { I,  I,  I,  I },
           { I,  I,  I,  I },
           { I,  I,  I,  I },
           { I,  I,  I,  I }
        };

        public static readonly TileType[,] RailFactory =
       {
           { R,  R,  R,  R },
           { R,  R,  R,  R },
           { R,  R,  R,  R },
           { R,  R,  R,  R }
       };

        public static readonly TileType[,] Bakery =
       {
           { B,  B,  B,  B },
           { B,  B,  B,  B },
           { B,  B,  B,  B },
           { B,  B,  B,  B }
       };

        public static readonly TileType[,] Farm =
       {
           { F,  F,  F,  F },
           { F,  F,  F,  F },
           { F,  F,  F,  F },
           { F,  F,  F,  F }
       };

        public static readonly Dictionary<TileType[,], int> Blueprints = new Dictionary<TileType[,], int>
        {
            { Farm, 3 },
            { Bakery, 1 },
            { RailFactory, 1 },
            { IronSmelter, 3 },
            { Mine, 3 }
        };
    }
        public class IndustrialGenerator
    {
        public IndustrialConfig Config { get; set; }

        public IndustrialGenerator(IndustrialConfig cfg)
        {
            Config = cfg;
        }

        public void Generate(Map map, List<Vector<int>> cityPositions)
        {
            int placed = 0;
            int attempts = 0;
            int maxAttempts = 20 * Config.numberOfBuildings;

            List<Vector<int>> industrialPositions = new List<Vector<int>>();

            while (placed < Config.numberOfBuildings && attempts < maxAttempts)
            {
                attempts++;

                int x = Config.rng.Next(4, map.Width - 5);
                int y = Config.rng.Next(4, map.Height - 5);

                var pos = new Vector<int>(x,y);

                if (IsValidLocation(map, pos, cityPositions, industrialPositions))
                {
                    PlaceIndustry(map, pos);
                    industrialPositions.Add(pos);
                    placed++;
                }
            }



        }

            private void PlaceIndustry(Map map, Vector<int> pos)
            {
                var blueprintDict = IndustrialBlueprints.Blueprints;

                int totalWeight = blueprintDict.Values.Sum();

                int diceroll = Config.rng.Next(totalWeight);

                TileType[,] selected = null;

                // Random choosing logic: We substract the weight from the random number
                // until the remainder is smaller than the actual weight

                foreach (var building in blueprintDict)
                {
                    if (diceroll < building.Value) // Weight
                    {
                        selected = building.Key; // Layout
                        break;
                    }
                    diceroll -= building.Value;

                }
                for (int i = 0; i < 4; i++) // Horizontal (Y)
                {
                    for (int j = 0; j < 4; j++) // Vertical (X)
                    {
                        map.SetTile(new Vector<int>(pos.x + j, pos.y + i), selected[i, j]);
                    }
                }
        }

            private bool IsValidLocation(Map map, Vector<int> pos, List<Vector<int>> cities, List<Vector<int>> industries)
        {

            // Grass check

            for (int dx = -1; dx <= 4; dx++)
            {
                for (int dy = -1; dy <= 4; dy++)
                {
                    if (map.GetTile(pos.x + dx, pos.y + dy) != TileType.Grass)
                    {
                        return false;
                    }
                }
            }

            // City distance check
            foreach (var city in cities)
            {
                int dist = Math.Max(Math.Abs(city.x - pos.x), Math.Abs(city.y - pos.y));
                if (dist < Config.minDistanceFromCity)
                {
                    return false;
                }
            }

            // Industry distance check

            foreach (var ind in industries)
            {
                int dist = Math.Max(Math.Abs(ind.x - pos.x), Math.Abs(ind.y - pos.y));
                if (dist < Config.minDistanceToSelf) return false;
            }

            return true;

        }
    }
}
