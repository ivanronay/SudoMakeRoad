using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.MapRelated.Generators
{
    public record CityConfig
 (
     Random rng,
     int numberOfCities,
     int padding = 4,
     int minDistance = 8

 );

    // Improvement:Implement different City Structures
    public static class CityBlueprints
    {
        // Segéd-nevek a rövidebb kódért
        private static readonly IStaticObject C = new City();
        // Straight
        private static readonly IStaticObject RUD = new Road(Connection.UP | Connection.DOWN, isLocked: true);
        private static readonly IStaticObject RLR = new Road(Connection.LEFT | Connection.RIGHT, isLocked: true);
        // Corner
        private static readonly IStaticObject RUL = new Road(Connection.UP | Connection.LEFT, isLocked: true);
        private static readonly IStaticObject RLD = new Road(Connection.LEFT | Connection.DOWN, isLocked: true);
        private static readonly IStaticObject RDR = new Road(Connection.DOWN | Connection.RIGHT, isLocked: true);
        private static readonly IStaticObject RRU = new Road(Connection.RIGHT | Connection.UP, isLocked: true);
        // T
        private static readonly IStaticObject RLDR = new Road(Connection.LEFT | Connection.DOWN | Connection.RIGHT, isLocked: true);

        public static readonly IStaticObject[,] T_Shape = {
                { RLR,  RLDR, RLDR,  RLR }, // To be replaced with T shape road like this: { H, T, T, H},
                { C,    RUD,  RUD,   C  },
                { C,    RUD,  RUD,   C },
                { C,    RUD,  RUD,   C  }
            };

        // Kör alakú (vagy lekerekített) város (4x4)
        // Qshape
        public static readonly IStaticObject[,] Circle_Shape = {
                { RDR, RLR, RLDR,   RLR },
                { RUD, C,   RUD,    C },
                { RUD, C,   C,      C },
                { RRU, RLR, RLR,    RLR  }
            };

        // L alakú város (4x4)
        public static readonly IStaticObject[,] L_Shape = {
                { C,  C,  C,  RUD  },
                { C,  C,  C,  RUD  },
                { C,  C,  C,  RUD  },
                { RLR,  RLR,  RLR,  RUL  }
            };
        public static readonly List<IStaticObject[,]> Blueprints =
    [
        L_Shape,
        Circle_Shape,
        T_Shape
    ];

    }

    public class CityGenerator
    {
        public CityConfig Config { get; set; }

        public CityGenerator(CityConfig cfg)
        {
            Config = cfg;
        }

        public List<Vector<int>> GenerateCities(Map map)
        {
            int placed = 0;
            int attempts = 0;
            int maxAttempts = 10 * Config.numberOfCities;
            int padding = Config.padding;
            int minDistance = Config.minDistance;

            // Improvement: Boolean mask for optimization
            bool[,] isForbidden = new bool[map.Width, map.Height];

            List<Vector<int>> placedCities = new List<Vector<int>>();
            int minXY = Config.padding;

            int maxX = Math.Max(map.Width - Config.padding - 4, minXY);
            int maxY = Math.Max(map.Height - Config.padding - 4, minXY);




            while (placed < Config.numberOfCities && attempts < maxAttempts)
            {
                attempts++;

                int randomX = Config.rng.Next(minXY, maxX + 1);
                int randomY = Config.rng.Next(minXY, maxY + 1);

                // Check the bool mask
                if (isForbidden[randomX, randomY]) continue;

                var position = new Vector<int>(randomX, randomY);
                // Improvement : Remove the index possible placements so we dont try again
                isForbidden[randomX, randomY] = true;

                var blueprints = CityBlueprints.Blueprints;
                IStaticObject[,] selected = blueprints[Config.rng.Next(blueprints.Count)];
                int sizeW = selected.GetLength(1);
                int sizeH = selected.GetLength(0);

                if (IsValidCityLocation(map, position, placedCities, sizeW, sizeH))
                {
                    PlaceCityWithRoads(map, position, selected, sizeW, sizeH);
                    placedCities.Add(position);
                    placed++;

                    // Improvement: Remove all the positions that are impossible because of the city's radius

                    int startX = Math.Max(padding, position.x - minDistance);
                    int endX = Math.Min(map.Width - padding - 1, position.x + minDistance);
                    int startY = Math.Max(padding, position.y - minDistance);
                    int endY = Math.Min(map.Height - padding - 1, position.y + minDistance);

                    for (int ix = startX; ix <= endX; ix++)
                    {
                        for (int iy = startY; iy <= endY; iy++)
                        {
                            isForbidden[ix, iy] = true;
                        }
                    }
                }

            }
            return placedCities;


        }

        private bool IsValidCityLocation(Map map, Vector<int> pos, List<Vector<int>> placedCities, int sizeW, int sizeH)
        {
            int x = pos.x;
            int y = pos.y;

            // padding for edges, might use 4 + 1?
            for (int dx = -1; dx <= sizeW; dx++)
            {
                for (int dy = -1; dy <= sizeH; dy++)
                {

                    int checkX = pos.x + dx;
                    int checkY = pos.y + dy;

                    if (checkX < 0 || checkX >= map.Width || checkY < 0 || checkY >= map.Height)
                        return false;

                    Tile tile = map.GetTile(x + dx, y + dy);

                    if (tile.StaticObject is not Grass)
                    {
                        return false;
                    }
                }
            }

            // Distance from other cities

            foreach (var cityPos in placedCities)
            {
                int dist = (cityPos - pos).InfNorm();
                if (dist < Config.minDistance)
                {
                    return false;
                }
            }
            return true;
        }

        private void PlaceCityWithRoads(Map map, Vector<int> pos, IStaticObject[,] selected, int sizeW, int sizeH)
        {
            City cityInstance = new City(Config.rng);

            int minX = int.MaxValue;
            int minY = int.MaxValue;

            // Keressük meg a bal felső sarkot

            for (int i = 0; i < sizeH; i++)
            {
                for (int j = 0; j < sizeW; j++)
                {
                    if (selected[i, j] is City)
                    {
                        if (j < minX) { minX = j; }
                        if (i < minY) { minY = i; }
                    }
                }
            }

            for (int i = 0; i < sizeH; i++)
            {
                for (int j = 0; j < sizeW; j++)
                {
                    if (selected[i, j] is City)
                        map.SetTile(new Vector<int>(pos.x + j, pos.y + i), cityInstance, new Vector<int>(j - minX, i - minY));
                    else if (selected[i, j] is Road r)
                    {
                        map.SetTile(new Vector<int>(pos.x + j, pos.y + i), new Road(r.Connections, isLocked: r.IsLocked, speedMultiplier: r.SpeedMultiplier));
                    }
                    else
                    {
                        map.SetTile(new Vector<int>(pos.x + j, pos.y + i), selected[i, j]);
                    }

                }
            }

        }

    }



}
