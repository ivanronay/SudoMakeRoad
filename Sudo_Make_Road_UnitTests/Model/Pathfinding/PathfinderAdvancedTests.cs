using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Pathfinding;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road_UnitTests.Model.Pathfinding
{
    /// <summary>
    /// Additional Pathfinder tests for L-shaped roads, Station-as-start,
    /// and paths that cannot be found due to broken connection chains.
    /// </summary>
    public class PathfinderAdvancedTests
    {
        private static Map MakeFlatMap(int size = 20)
        {
            var map = new Map(size, size, new Random(42));
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    map.SetTile(x, y, new Grass());
            return map;
        }

        // ---------------------------------------------------------------
        // L-shaped road network
        // ---------------------------------------------------------------

        [Fact]
        public async Task FindPathAsync_LShapedRoad_FindsPath()
        {
            // Road network:
            //  (1,1) RIGHT → (2,1) LEFT+DOWN → turn south
            //  (2,2) UP+RIGHT → (3,2) LEFT → Station at (3,2)
            var map = MakeFlatMap();
            map.SetTile(1, 1, new Road(Connection.RIGHT));
            map.SetTile(2, 1, new Road(Connection.LEFT | Connection.DOWN));
            map.SetTile(2, 2, new Road(Connection.UP | Connection.RIGHT));
            map.SetTile(3, 2, new Station());  // destination

            var pathfinder = new Pathfinder();
            var path = await pathfinder.FindPathAsync(map, new Vector<int>(1, 1), new Vector<int>(3, 2));

            Assert.NotEmpty(path);
            // Path must start at (1,1) and end at (3,2)
            Assert.Equal(new Vector<int>(1, 1), path.Peek());
        }

        // ---------------------------------------------------------------
        // Start tile is a Station (canExit = true from Station)
        // ---------------------------------------------------------------

        [Fact]
        public async Task FindPathAsync_StartIsStation_CanExitToAdjacentRoad()
        {
            var map = MakeFlatMap();
            // Station at (1,1) with a fully connected road to the right
            map.SetTile(1, 1, new Station());
            map.SetTile(2, 1, new Road(Connection.LEFT | Connection.RIGHT));
            map.SetTile(3, 1, new Station()); // destination

            var pathfinder = new Pathfinder();
            var path = await pathfinder.FindPathAsync(map, new Vector<int>(1, 1), new Vector<int>(3, 1));

            Assert.NotEmpty(path);
        }

        // ---------------------------------------------------------------
        // Road has connection pointing correct direction but neighbour does not accept
        // ---------------------------------------------------------------

        [Fact]
        public async Task FindPathAsync_OneWayBlock_ReturnsEmpty()
        {
            var map = MakeFlatMap();
            // (1,1) connects RIGHT but (2,1) does not connect LEFT → no path
            map.SetTile(1, 1, new Road(Connection.RIGHT));
            map.SetTile(2, 1, new Road(Connection.RIGHT)); // no LEFT
            map.SetTile(3, 1, new Station());

            var pathfinder = new Pathfinder();
            var path = await pathfinder.FindPathAsync(map, new Vector<int>(1, 1), new Vector<int>(3, 1));

            Assert.Empty(path);
        }

        // ---------------------------------------------------------------
        // Start equals end (trivially empty / single node — A* returns immediately)
        // ---------------------------------------------------------------

        [Fact]
        public async Task FindPathAsync_StartEqualsEnd_ReturnsPathOfOneNode()
        {
            var map = MakeFlatMap();
            var start = new Vector<int>(5, 5);
            map.SetTile(5, 5, new Station());

            var pathfinder = new Pathfinder();
            var path = await pathfinder.FindPathAsync(map, start, start);

            // The A* immediately dequeues start == end and reconstructs a 1-node path
            Assert.Single(path);
            Assert.Equal(start, path.Peek());
        }

        // ---------------------------------------------------------------
        // Out-of-bounds destination never found
        // ---------------------------------------------------------------

        [Fact]
        public async Task FindPathAsync_DestinationOutOfBounds_ReturnsEmpty()
        {
            var map = MakeFlatMap(10);
            map.SetTile(1, 1, new Road(Connection.RIGHT));

            var pathfinder = new Pathfinder();
            var path = await pathfinder.FindPathAsync(map, new Vector<int>(1, 1), new Vector<int>(99, 99));

            Assert.Empty(path);
        }

        // ---------------------------------------------------------------
        // Longer chain — verify path length
        // ---------------------------------------------------------------

        [Fact]
        public async Task FindPathAsync_FiveTileChain_PathHasFiveNodes()
        {
            var map = MakeFlatMap();
            // A straight horizontal road of 5 tiles: (1,1)→(2,1)→(3,1)→(4,1), Station at (5,1)
            map.SetTile(1, 1, new Road(Connection.RIGHT));
            map.SetTile(2, 1, new Road(Connection.LEFT | Connection.RIGHT));
            map.SetTile(3, 1, new Road(Connection.LEFT | Connection.RIGHT));
            map.SetTile(4, 1, new Road(Connection.LEFT | Connection.RIGHT));
            map.SetTile(5, 1, new Station());

            var pathfinder = new Pathfinder();
            var path = await pathfinder.FindPathAsync(map, new Vector<int>(1, 1), new Vector<int>(5, 1));

            Assert.Equal(5, path.Count);
        }
    }
}
