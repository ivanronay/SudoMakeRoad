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
        int NumberOfLakes = 3,
        int MinTotalTiles = 20,
        int MaxTotalTiles = 60, 
        double GrowthChance = 0.45 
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

        private void GrowLake(Map map, Vector<int> position)
        {
            throw new NotImplementedException();
        }

        private bool IsValidLocation(Map map, Vector<int> position)
        {
            throw new NotImplementedException();
        }
    }
}
