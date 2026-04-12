using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.Types;
using System.Security.Cryptography;

namespace Sudo_Make_Road.Model.MapRelated.Generators
{
    public record ForestConfig(
        Random Rng,
        double Density, // number of clusters per tile
        double BaseSize, // base number of trees in a cluster
        double SizeVariance, // manipulates number of trees in the cluster
        double ClusterRadius);
    public class ForestGenerator
    {
        public ForestConfig Config { get; set; }
        public ForestGenerator(ForestConfig config)
        {
            Config = config;
        }
        public void Generate(Map map)
        {
            int numOfClusters = (int)(Config.Density * map.Width * map.Height);
            List<Vector<int>> centerLocations = new List<Vector<int>>();

            // Generate cluster centers
            int attempts = 10 * numOfClusters;
            while (centerLocations.Count < numOfClusters && attempts > 0)
            {
                Vector<int> pos = new Vector<int>(Config.Rng.Next(0, map.Width), Config.Rng.Next(0, map.Height));
                if (map.GetTile(pos).StaticObject is Grass  && !centerLocations.Contains(pos))
                    centerLocations.Add(pos);
                attempts--;
            }

            // Generate clusters around the centers
            foreach (var center in centerLocations)
            {
                double varianceCoeff = Config.Rng.NextDouble() - .5d; // -0.5 to 0.5
                int clusterSize = (int)(Config.BaseSize + varianceCoeff * Config.SizeVariance); // generate this number of trees around the center
                for (int i = 0; i < clusterSize; i++)
                {
                    Vector<double> offset = Vector.FromPolar(Config.Rng.NextDouble() * 2 * Math.PI, Config.Rng.NextDouble() * Config.ClusterRadius);
                    Vector<int> treePos = center + Vector.DoubleToInt(offset);
                    if (treePos.x >= 0 && treePos.x < map.Width && treePos.y >= 0 && treePos.y < map.Height)
                    {
                        if (map.GetTile(treePos).StaticObject is Grass)
                            map.SetTile(treePos, new Forest() );
                    }
                }
            }
        }
    }
}
