using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Pathfinding;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Sudo_Make_Road_UnitTests.Model.Pathfinding
{
    public class PathfinderTests
    {
        // Minimum safe size for Map constructor: LakeGenerator calls rng.Next(3, width-4),
        // so we need width > 7 (i.e. at least 8). Use 20 to be safe for all generators.
        private Map MakeSmallMap(int size = 20)
        {
            return new Map(size, size, new Random(1));
        }

        [Fact]
        public async Task FindPathAsync_NoValidRoads_ReturnsEmptyQueue()
        {
            var map = MakeSmallMap(10);
            var pathfinder = new Pathfinder();
            var start = new Vector<int>(1, 1);
            var end = new Vector<int>(8, 8);

            var path = await pathfinder.FindPathAsync(map, start, end);

            Assert.Empty(path);
        }

        [Fact]
        public async Task FindPathAsync_StraightRoad_FindsPath()
        {
            var map = MakeSmallMap(10);
            var pathfinder = new Pathfinder();

            // Connect a line of roads from (1,1) to (4,1)
            map.SetTile(1, 1, new Road(Connection.RIGHT));
            map.SetTile(2, 1, new Road(Connection.LEFT | Connection.RIGHT));
            map.SetTile(3, 1, new Road(Connection.LEFT | Connection.RIGHT));
            // destination station
            map.SetTile(4, 1, new Station(new Vector<int>(4, 1)));

            var path = await pathfinder.FindPathAsync(map, new Vector<int>(1, 1), new Vector<int>(4, 1));

            Assert.NotEmpty(path);
            Assert.Equal(4, path.Count); // Should be (1,1), (2,1), (3,1), (4,1)
            Assert.Equal(new Vector<int>(1, 1), path.Dequeue());
            Assert.Equal(new Vector<int>(2, 1), path.Dequeue());
            Assert.Equal(new Vector<int>(3, 1), path.Dequeue());
            Assert.Equal(new Vector<int>(4, 1), path.Dequeue());
        }

        [Fact]
        public async Task FindPathAsync_InvalidConnection_Blocked()
        {
            var map = MakeSmallMap(10);
            var pathfinder = new Pathfinder();

            // Road connects right
            map.SetTile(1, 1, new Road(Connection.RIGHT));
            // Neighbor DOES NOT connect left
            map.SetTile(2, 1, new Road(Connection.UP | Connection.DOWN));
            map.SetTile(3, 1, new Station(new Vector<int>(3, 1)));

            var path = await pathfinder.FindPathAsync(map, new Vector<int>(1, 1), new Vector<int>(3, 1));

            // Shouldn't find path since (2,1) rejects the entry
            Assert.Empty(path);
        }

        [Fact]
        public async Task FindPathAsync_AvoidsOutOfBounds()
        {
            // Use default safe map size (20). Size=5 crashes the LakeGenerator.
            var map = MakeSmallMap();
            var pathfinder = new Pathfinder();

            // Setup a road at the edge – searching from (0,0) to an out-of-bounds target
            map.SetTile(0, 0, new Road(Connection.RIGHT));

            // Target (-1,0) is out of bounds → pathfinder must return empty without crashing
            var path = await pathfinder.FindPathAsync(map, new Vector<int>(0, 0), new Vector<int>(-1, 0));

            Assert.Empty(path);
        }
    }
}
