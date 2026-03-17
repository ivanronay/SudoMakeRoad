using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.Model.Types;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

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
        private const TileType C = TileType.City;
        private const TileType H = TileType.Road_H;
        private const TileType V = TileType.Road_V;
        private const TileType TL = TileType.Road_TL;
        private const TileType TR = TileType.Road_TR;
        private const TileType BL = TileType.Road_BL;
        private const TileType BR = TileType.Road_BR;

        public static readonly TileType[,] T_Shape = {
                { H,  H, H,  H }, // To be replaced with T shape road like this: { H, T, T, H},
                { C,  V,  V,  C  },
                { C,  V,  V,  C },
                { C,  V,  V,  C  }
            };

        // Kör alakú (vagy lekerekített) város (4x4)
        public static readonly TileType[,] Circle_Shape = {
                { TL, H, H,  TR },
                { V, C,  C,  V },
                { V, C,  C,  V },
                { BL, H, H, BR  }
            };

        // L alakú város (4x4)
        public static readonly TileType[,] L_Shape = {
                { C,  C,  C,  V  },
                { C,  C,  C,  V  },
                { C,  C,  C,  V  },
                { H,  H,  H,  BR  }
            };
        public static readonly List<TileType[,]> Blueprints = new List<TileType[,]>
    {
        L_Shape,
        Circle_Shape,
        T_Shape
    };

    }

    public class CityGenerator
    {
        public CityConfig Config { get; set; }
        private Random rng;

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

            int maxX = map.Width - Config.padding - 4;
            int maxY = map.Height - Config.padding - 4;

            int minXY = Config.padding;


            while (placed < Config.numberOfCities && attempts < maxAttempts)
            {
                attempts++;

                int randomX = Config.rng.Next(minXY, maxX + 1);
                int randomY = Config.rng.Next(minXY, maxY + 1);

                // Check the bool mask
                if (isForbidden[randomX, randomY]) continue;

                var position = new Vector<int>(randomX,randomY);
                // Improvement : Remove the index possible placements so we dont try again
                isForbidden[randomX, randomY] = true;

                if (IsValidCityLocation(map, position, placedCities))
                {
                    PlaceCityWithRoads(map, position);
                    placedCities.Add(position);
                    placed++;

                    // Improvement: Remove all the positions that are impossible because of the city's radius

                    int startX = Math.Max(padding, position.x - minDistance);
                    int endX = Math.Min(map.Width - padding - 1, position.x + minDistance);
                    int startY = Math.Max(padding, position.y - minDistance);
                    int endY = Math.Max(map.Height - padding - 1, position.y + minDistance);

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

        private bool IsValidCityLocation(Map map, Vector<int> pos, List<Vector<int>> placedCities)
        {
            int x = pos.x;
            int y = pos.y;

            for (int dx = -1; dx <= 4; dx++)
            {
                for (int dy = -1; dy <= 4; dy++)
                {

                    int checkX = pos.x + dx;
                    int checkY = pos.y + dy;

                    if (checkX < 0 || checkX >= map.Width || checkY < 0 || checkY >= map.Height)
                        return false;

                    TileType tile = map.GetTile(x + dx, y + dy);

                    if (tile != TileType.Grass)
                    {
                        return false;
                    }
                }
            }

            // Distance from other cities

            foreach (var cityPos in placedCities)
            {
                int dist = Math.Max(Math.Abs(cityPos.x - pos.x), Math.Abs(cityPos.y - pos.y));
                if (dist < Config.minDistance)
                {
                    return false;
                }
            }
            return true;
        }

        private void PlaceCityWithRoads(Map map, Vector<int> pos)
        {
            int x = pos.x;
            int y = pos.y;

            // Blueprint választása
            var blueprints = CityBlueprints.Blueprints;
            TileType[,] selected = blueprints[Config.rng.Next(blueprints.Count)];

            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j <  4; j++)
                {
                    TileType toPlace = selected[i, j];
                    map.SetTile(new Vector<int>(pos.x + j, pos.y + i), toPlace);
                }
            }

        }

    }



}
