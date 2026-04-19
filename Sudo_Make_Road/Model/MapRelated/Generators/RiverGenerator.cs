using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road.Model.MapRelated.Generators
{
    public record RiverConfig(
        Random rng,
        int MinNumberOfRivers,
        int MaxNumberOfRivers,
        int Width
    );
    public class RiverGenerator
    {
        public static void Generate(Map map, RiverConfig config)
        {
            var occupiedTiles = new Dictionary<Vector<int>, int>();

            int numberOfRivers = config.rng.Next(config.MinNumberOfRivers, config.MaxNumberOfRivers + 1);
            for (int i = 0; i < numberOfRivers; i++)
            {
                GenerateRiver(i, map, config, occupiedTiles);
            }
        }
        private static void GenerateRiver(int index, Map map, RiverConfig config, Dictionary<Vector<int>, int> occupiedTiles)
        {
            // The point where the river heads towards
            // The ideal point will move linearly in the direction of deltaIdeal
            Vector<int> idealPoint = new Vector<int>(config.rng.Next(map.Width), config.rng.Next(map.Height));
            Vector<int> deltaIdeal = Vector.DoubleToInt(Vector.FromPolar(2 * Math.PI * config.rng.NextDouble(), 1.99));

            int edge = config.rng.Next(4); // 0: top, 1: right, 2: bottom, 3: left
            Vector<int> pos = edge switch
            {
                0 => new Vector<int>(config.rng.Next(map.Width), 0), // top edge
                1 => new Vector<int>(map.Width - 1, config.rng.Next(map.Height)), // right edge
                2 => new Vector<int>(config.rng.Next(map.Width), map.Height - 1), // bottom edge
                3 => new Vector<int>(0, config.rng.Next(map.Height)), // left edge
                _ => throw new Exception("This should never happen")
            };

            Vector<int> direction = idealPoint - pos;
            deltaIdeal *= (Vector.NormalizeTwo(direction) * Vector.NormalizeTwo(deltaIdeal) < -0.8) ? -1 : 1;

            // worm iterations
            do
            {
                // go towards the ideal point
                direction = idealPoint - pos;
                // find the neighboring title in this direction
                direction = direction / (direction.InfNorm() / 2 + 1);
                // add noise: by adding perpendicular vectors we
                // rotate by +- 45 degrees
                // or not at all
                int randomState = config.rng.Next(-1, 1); // 1: rotateright, 0: no rotation, -1: rotateleft
                direction += randomState == 0 ? direction.Rotate90(randomState == 1 ? true : false) : Vector.ZERO;

                // add thickness
                // could optimize but I don't think its necessary
                FillRect(map, pos, config.Width);

                // if we run into another river we stop
                if (occupiedTiles?.TryGetValue(pos, out int i) == true && i != index ||
                   occupiedTiles?.TryGetValue(pos + Vector.LEFT, out int j) == true && j != index ||
                   occupiedTiles?.TryGetValue(pos + Vector.RIGHT, out int k) == true && k != index)
                    break;
                // move river head
                occupiedTiles?.TryAdd(pos, index);
                pos += direction;
                // by moving the idealPoint we can create more interesting dynamic systems
                idealPoint += 2 * deltaIdeal;
            } while (!map.OutOfBounds(pos));
        }
        private static void FillCapsule(Map map, Vector<int> pos1, Vector<int> pos2, int radius)
        {
            for (int i = pos1.x - radius; i < pos2.x + radius; i++)
            {
                for (int j = pos1.y - radius; j < pos2.y + radius; j++)
                {
                    Vector<int> tilePos = new Vector<int>(i, j);
                    // this is wrong yet
                    if (!map.OutOfBounds(tilePos) && Vector.TwoNormSquared(tilePos - pos2) <= radius * radius)
                    {
                        map.SetTile(tilePos, new Water());
                    }
                }
            }
        }
        private static void FillCircle(Map map, Vector<int> pos, int radius)
        {
            for (int i = pos.x - radius; i <= pos.x + radius; i++)
            {
                for (int j = pos.y - radius; j <= pos.y + radius; j++)
                {
                    Vector<int> tilePos = new Vector<int>(i, j);
                    if (!map.OutOfBounds(tilePos) && Vector.TwoNormSquared(tilePos - pos) <= radius * radius)
                    {
                        map.SetTile(tilePos, new Water());
                    }
                }
            }
        }
        private static void FillRect(Map map, Vector<int> pos, int width)
        {
            int shiftCorrection = width % 2;
            int halfLength = width / 2;
            for (int i = pos.x - halfLength - shiftCorrection; i < pos.x + halfLength; i++)
            {
                for (int j = pos.y - halfLength - shiftCorrection; j < pos.y + halfLength; j++)
                {
                    Vector<int> tilePos = new Vector<int>(i, j);
                    if (!map.OutOfBounds(tilePos))
                    {
                        map.SetTile(tilePos, new Water());
                    }
                }
            }
        }
    }
}
