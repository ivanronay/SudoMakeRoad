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
     int minDistanceToSelf = 10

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

                int x = Config.rng.Next(Config.padding, map.Width - Config.padding - 1);
                int y = Config.rng.Next(Config.padding, map.Height - Config.padding - 1);

                var pos = new Vector<int>(x,y);

                IStaticObject[,] selected = SelectBlueprint();
                int sizeW = selected.GetLength(1);
                int sizeH = selected.GetLength(0);


                if (IsValidLocation(map, pos, cityPositions, industrialPositions, sizeW, sizeH))
                {
                    PlaceIndustry(map, pos, selected, sizeW, sizeH);
                    industrialPositions.Add(pos);
                    placed++;
                }
            }



        }

    private IStaticObject[,] SelectBlueprint()
        {
            var distributionDict = IndustrialBlueprints.Distribution;

            int totalWeight = distributionDict.Values.Sum();

            int diceroll = Config.rng.Next(totalWeight);

            IStaticObject[,] selected = null;

            // Random choosing logic: We substract the weight from the random number
            // until the remainder is smaller than the actual weight

            foreach (var (blueprint,weight) in distributionDict)
            {
                if (diceroll < weight) // Weight
                {
                    return blueprint;
                }
                diceroll -= weight;

            }
            throw new InvalidOperationException("The foolproof algorithm has failed.... But how???"); // Fallback
        }

            private void PlaceIndustry(Map map, Vector<int> pos, IStaticObject[,] selected, int sizeW, int sizeH)
            {
            IndustrialBuilding buildingInstance = null;
            // Keressük meg a bal felső sarkot

            int minX = int.MaxValue;
            int minY = int.MaxValue;
            for (int i = 0; i < sizeH; i++)
            {
                for (int j = 0; j < sizeW; j++)
                {
                    if (selected[i,j] is IndustrialBuilding ind)
                    {
                        buildingInstance = ind switch
                        {
                            Farm => new Farm(),
                            Bakery => new Bakery(),
                            Mine => new Mine(),
                            IronSmelter => new IronSmelter(),
                            RailFactory => new RailFactory(),
                            _ => throw new InvalidOperationException("Non-existant buildingtype pls implement me!!")
                        };

                        if (j < minX) { minX = j; }
                        if (i < minY) { minY = i; }
                    }

                }
            }

            if (buildingInstance == null) { return; }


            for (int i = 0; i < sizeH; i++) // Horizontal (Y)
                {
                    for (int j = 0; j < sizeW; j++) // Vertical (X)
                    {
                    if (selected[i,j] is IndustrialBuilding)
                    {
                        map.SetTile(new Vector<int>(pos.x + j, pos.y + i), buildingInstance, new Vector<int>(j - minX, i - minY));
                    }
                    else
                    {
                        map.SetTile(new Vector<int>(pos.x + j, pos.y + i), selected[i, j]);
                    }
                        
                    }
                }
        }

            private bool IsValidLocation(Map map, Vector<int> pos, List<Vector<int>> cities, List<Vector<int>> industries, int sizeW, int sizeH)
        {

            // Grass check

            for (int dx = -1; dx <= sizeW; dx++)
            {
                for (int dy = -1; dy <= sizeH; dy++)
                {
                    int checkX = pos.x + dx;
                    int checkY = pos.y + dy;
                    if (map.OutOfBounds(checkX, checkY)) return false;
                    if (map.GetTile(checkX, checkY).StaticObject is not Grass)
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

            var NewCenter = new Vector<int>(pos.x + sizeW / 2, pos.y + sizeH / 2);
            foreach (var ind in industries)
            {
                var existingCenter = new Vector<int>(ind.x + sizeW / 2, ind.y + sizeH / 2);
                int dist = (existingCenter - NewCenter).InfNorm();
                if (dist < Config.minDistanceToSelf) return false;
            }
            return true;

        }
    }
}
