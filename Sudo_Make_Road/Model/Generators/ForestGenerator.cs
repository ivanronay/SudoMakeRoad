using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road.Model.Generators
{
    public record ForestConfig(
        int seed,
        double Density,
        double BaseSize,
        double SizeVariance,
        double ClusterRadius);
    public class ForestGenerator
    {
        public ForestConfig Config { get; set; }
        private Random _rnd;
        public ForestGenerator(ForestConfig config)
        {
            Config = config;
            _rnd = new Random(config.seed);
        }
        public void Generate(Map map)
        {
            int numOfClusters = (int)(Config.Density * map.Width * map.Height);
            List<Vector<int>> centerLocations = new List<Vector<int>>();

            // Generate cluster centers
            int attempts = 10 * numOfClusters;
            while (centerLocations.Count < numOfClusters && attempts > 0)
            {
                Vector<int> pos = new Vector<int>(_rnd.Next(0, map.Width), _rnd.Next(0, map.Height));
                if (map.GetTile(pos) == TileType.Grass && !centerLocations.Contains(pos))
                    centerLocations.Add(pos);
                attempts--;
            }

            // Generate clusters around the centers
            foreach (var center in centerLocations)
            {
                double varianceCoeff = _rnd.NextDouble() - .5d; // -0.5 to 0.5
                int clusterSize = (int)(Config.BaseSize + varianceCoeff * Config.SizeVariance);
                for (int i = 0; i < clusterSize; i++)
                {
                    Vector<double> offset = Vector<double>.VectorFromPolar(_rnd.NextDouble() * 2 * Math.PI, _rnd.NextDouble() * Config.ClusterRadius);
                    Vector<int> treePos = new Vector<int>(center.x + (int)offset.x, center.y + (int)offset.y);
                    if (treePos.x >= 0 && treePos.x < map.Width && treePos.y >= 0 && treePos.y < map.Height)
                    {
                        if (map.GetTile(treePos) == TileType.Grass)
                            map.SetTile(treePos, TileType.Forest);
                    }
                }
            }
        }
    }
}
