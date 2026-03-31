using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;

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

    public static class IndustrialBlueprints    {
        private static readonly IStaticObject M = new Mine();
        private static readonly IStaticObject I = new IronSmelter();
        private static readonly IStaticObject R = new RailFactory();
        private static readonly IStaticObject B = new Bakery();
        private static readonly IStaticObject F = new Farm();

        public static readonly IStaticObject[,] Mine =
        {
           { M,  M,  M,  M },
           { M,  M,  M,  M },
           { M,  M,  M,  M },
           { M,  M,  M,  M }
        };

        public static readonly IStaticObject[,] IronSmelter =
        {
           { I,  I,  I,  I },
           { I,  I,  I,  I },
           { I,  I,  I,  I },
           { I,  I,  I,  I }
        };

        public static readonly IStaticObject[,] RailFactory =
       {
           { R,  R,  R,  R },
           { R,  R,  R,  R },
           { R,  R,  R,  R },
           { R,  R,  R,  R }
       };

        public static readonly IStaticObject[,] Bakery =
       {
           { B,  B,  B,  B },
           { B,  B,  B,  B },
           { B,  B,  B,  B },
           { B,  B,  B,  B }
       };

        public static readonly IStaticObject[,] Farm =
       {
           { F,  F,  F,  F },
           { F,  F,  F,  F },
           { F,  F,  F,  F },
           { F,  F,  F,  F }
       };

        public static readonly Dictionary<IStaticObject[,], int> Distribution = new Dictionary<IStaticObject[,], int>
        {
            { Farm, 3 },
            { Bakery, 1 },
            //{ RailFactory, 1 },
            //{ IronSmelter, 3 },
            //{ Mine, 3 }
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

                int x = Config.rng.Next(Config.padding, map.Width - Config.padding - 1);
                int y = Config.rng.Next(Config.padding, map.Height - Config.padding - 1);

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
                var distributionDict = IndustrialBlueprints.Distribution;

                int totalWeight = distributionDict.Values.Sum();

                int diceroll = Config.rng.Next(totalWeight);

                IStaticObject[,] selected = null;

                // Random choosing logic: We substract the weight from the random number
                // until the remainder is smaller than the actual weight

                foreach (var building in distributionDict)
                {
                    if (diceroll < building.Value) // Weight
                    {
                        selected = building.Key; // Layout
                        break;
                    }
                    diceroll -= building.Value;

                }

                if (selected is null) return;

                IndustrialBuilding buildingInstance = selected[0,0] switch
                {
                    Farm        => new Farm(),
                    Bakery      => new Bakery(),
                    Mine        => new Mine(),
                    IronSmelter => new IronSmelter(),
                    RailFactory => new RailFactory(),
                    _ => throw new InvalidOperationException("Non-existant buildingtype pls implement me!!")
                };


                for (int i = 0; i < selected?.GetLength(1); i++) // Horizontal (Y)
                {
                    for (int j = 0; j < selected?.GetLength(0); j++) // Vertical (X)
                    {
                        map.SetTile(new Vector<int>(pos.x + j, pos.y + i), selected[j, i]);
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
                    if (map.GetTile(pos.x + dx, pos.y + dy).StaticObject is not Grass)
                    {
                        return false;
                    }
                }
            }

            // City distance check
            foreach (var city in cities)
            {
                int dist = (city - pos).InfNorm();
                if (dist < Config.minDistanceFromCity)
                {
                    return false;
                }
            }

            // Industry distance check

            foreach (var ind in industries)
            {
                int dist = (ind - pos).InfNorm();
                if (dist < Config.minDistanceToSelf) return false;
            }

            return true;

        }
    }
}
