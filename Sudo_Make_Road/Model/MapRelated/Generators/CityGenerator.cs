using Sudo_Make_Road.Model.MapRelated;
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
     int seed,
     int numberOfCities,
     int padding = 2,
     int minDistance = 8

 );
    public class CityGenerator
    {
        public CityConfig Config {  get; set; }
        private Random _rnd;

        public CityGenerator(CityConfig cfg)
        {
            Config = cfg;
            _rnd = new Random(cfg.seed);
        }
 
        public void GenerateCities(Map map)
        {   
            int placed = 0;
            int attempts = 0;
            int maxAttempts = 10 * Config.numberOfCities;
            int padding = Config.padding;
            int minDistance = Config.minDistance;

            List<Vector<int>> placedCities = new List<Vector<int>>();

            List<Vector<int>> possibleLocations = new List<Vector<int>>();
            for (int x = padding; x < map.Width - padding - 1; x++)
            {
                for (int y = padding; y < map.Height - padding - 1; y++)
                {
                    possibleLocations.Add(new Vector<int>(x, y));
                }
            }


            while (placed < Config.numberOfCities && attempts < maxAttempts && possibleLocations.Count > 0)
            {
                attempts++;

                int randomIdx = _rnd.Next(possibleLocations.Count);

                Vector<int> position = possibleLocations[randomIdx];

                // Improvement : Remove the index possible placements so we dont try again
                possibleLocations.RemoveAt(randomIdx);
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
                        for (int iy = startY ; iy <= endY; iy++)
                        {
                            possibleLocations.Remove(new Vector<int>(ix, iy));
                        }
                    }
                }
            }


        }

        private bool IsValidCityLocation(Map map, Vector<int> pos, List<Vector<int>> placedCities)
        {
            int x = pos.x;
            int y = pos.y;

            for (int dx = -1; dx <= 2; dx++)
            {
                for (int dy = -1; dy <= 2; dy++)
                {
                    TileType tile = map.GetTile(x + dx, y + dy);

                    if (tile != TileType.Grass)
                    {
                        return false;
                    }
                }
            }

            // Distance from other cities
            int minDistance = 8;

            foreach (var cityPos in placedCities)
            {
                int dist = Math.Max(Math.Abs(cityPos.x - pos.x), Math.Abs(cityPos.y - pos.y));
                if (dist < minDistance)
                {
                    return false;
                }
            }
            return true;
        }


        // Improvement: TO-DO: Implement different City Structures
        private void PlaceCityWithRoads(Map map, Vector<int> pos)
        {
            int x = pos.x;
            int y = pos.y;

            // Város
            map.SetTile(x + 1, y, TileType.City);
            map.SetTile(x, y + 1, TileType.City);
            map.SetTile(x + 1, y + 1, TileType.City);
            map.SetTile(x, y, TileType.City);

            // Kanyarok
            map.SetTile(x - 1, y - 1, TileType.Road_TL);
            map.SetTile(x + 2, y - 1, TileType.Road_TR);
            map.SetTile(x + 2, y + 2, TileType.Road_BR);
            map.SetTile(x - 1, y + 2, TileType.Road_BL);

            // Egyenesek (- |)
            map.SetTile(x, y - 1, TileType.Road_H);
            map.SetTile(x + 1, y - 1, TileType.Road_H);
            map.SetTile(x, y + 2, TileType.Road_H);
            map.SetTile(x + 1, y + 2, TileType.Road_H);
            map.SetTile(x - 1, y, TileType.Road_V);
            map.SetTile(x - 1, y + 1, TileType.Road_V);
            map.SetTile(x + 2, y, TileType.Road_V);
            map.SetTile(x + 2, y + 1, TileType.Road_V);
        }
    }
}
