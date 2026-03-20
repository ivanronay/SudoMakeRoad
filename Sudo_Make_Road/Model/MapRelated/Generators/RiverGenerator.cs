using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road.Model.MapRelated.Generators
{
    public record RiverConfig(
        Random rng,
        int MinNumberOfRivers,
        int MaxNumberOfRivers,
        double Width,
        double Speed,
        double directionMaxDeltaTheta // Waviness
    );
    public class RiverGenerator
    {
        public static void Generate(Map map, RiverConfig config)
        {
            int numberOfRivers = config.rng.Next(config.MinNumberOfRivers, config.MaxNumberOfRivers + 1);
            for (int i = 0; i < numberOfRivers; i++)
            {
                GenerateRiver(map, config);
            }
        }
        private static void GenerateRiver(Map map, RiverConfig config)
        {
            int edge = config.rng.Next(4); // 0: top, 1: right, 2: bottom, 3: left
            int x = config.rng.Next(map.Width);
            int y = config.rng.Next(map.Height);

            // we need a random direction to start the river flowing in
            // thetaMin + padding is the minimum angle of that vector
            // thetaMax = thetaMin + PI - padding
            double thetaMin = 0;
            // padding is to avoid rivers flowing too parallel to the edge
            // and hugging it, which looks weird
            double padding = Math.PI/3;
            switch (edge)
            {
                case 0:
                    // top edge
                    y = 0;
                    thetaMin = 0;
                    break;
                case 1:
                    // right edge
                    x = map.Width - 1;
                    thetaMin = Math.PI / 2;
                    break;
                case 2:
                    // bottom edge
                    y = map.Height - 1;
                    thetaMin = Math.PI;
                    break;
                case 3:
                    // left edge
                    x = 0;
                    thetaMin = 3*Math.PI / 2;
                    break;
            }
            Vector<int> pos = new Vector<int>(x, y);
            Vector<double> direction = Vector.FromPolar(thetaMin + padding + config.rng.NextDouble() * (Math.PI - 2 * padding), config.Speed);
            int radius = (int)(config.Width / 2);

            // iterations
            while (!map.OutOfBounds(pos))
            {
                Vector<int> newPos = pos + Vector.DoubleToInt(direction);
                FillCircle(map, pos, radius);
                pos = newPos;
                direction = Vector.Rotate(direction, (config.rng.NextDouble() - 0.5)*config.directionMaxDeltaTheta);
            }
        }
        private static void FillCapsule(Map map, Vector<int> pos1, Vector<int> pos2, int radius)
        {
            for(int i = pos1.x - radius; i < pos2.x + radius; i++)
            {
                for(int j = pos1.y - radius; j < pos2.y + radius; j++)
                {
                    Vector<int> tilePos = new Vector<int>(i, j);
                    // this is wrong yet
                    if(!map.OutOfBounds(tilePos) && Vector.TwoNormSquared(tilePos - pos2) <= radius * radius)
                    {
                        map.SetTile(tilePos, TileType.Water);
                    }
                }
            }
        }
        private static void FillCircle(Map map, Vector<int> pos, int radius)
        {
            for (int i = pos.x - radius; i < pos.x + radius; i++)
            {
                for (int j = pos.y - radius; j < pos.y + radius; j++)
                {
                    Vector<int> tilePos = new Vector<int>(i, j);
                    if (!map.OutOfBounds(tilePos) && Vector.TwoNormSquared(tilePos - pos) <= radius * radius)
                    {
                        map.SetTile(tilePos, TileType.Water);
                    }
                }
            }
        }
    }
}
