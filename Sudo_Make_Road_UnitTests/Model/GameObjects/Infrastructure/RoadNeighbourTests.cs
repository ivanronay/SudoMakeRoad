using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Infrastructure
{
    /// <summary>
    /// Tests for the neighbour-connection propagation logic in Road.PlaceOn and Road.RemoveFrom,
    /// plus CostOfPlacement on Forest which is not covered in RoadTests.cs.
    /// </summary>
    public class RoadNeighbourTests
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
        // PlaceOn – neighbours get connected back
        // ---------------------------------------------------------------

        [Fact]
        public void PlaceOn_NeighbourRoadWithMatchingConnection_GetsConnectedBack()
        {
            var map = MakeFlatMap();
            // Place a road at (5,5) pointing RIGHT (toward (6,5))
            var left = new Road(Connection.RIGHT, new Vector<int>(5, 5));
            map.SetTile(5, 5, left);

            // Now place a new road at (6,5) pointing LEFT — this should cause
            // PlaceOn to tell the left road to Connect toward its right neighbour's direction
            var right = new Road(Connection.LEFT, new Vector<int>(6, 5));
            right.PlaceOn(new Vector<int>(6, 5), map);

            // The road at (5,5) should now have been told to connect LEFT (i.e. the new road connected -dir = LEFT back to it)
            // Actually the PlaceOn connects -dir onto the neighbour, so left becomes connected RIGHT
            Assert.True(left.Connections.HasFlag(Connection.RIGHT));
        }

        [Fact]
        public void PlaceOn_NeighbourRoadWithoutMatchingConnection_GetsDisconnected()
        {
            var map = MakeFlatMap();
            // Neighbour at (5,5) has all connections
            var neighbour = new Road(Connection.UP | Connection.DOWN | Connection.LEFT | Connection.RIGHT,
                                     new Vector<int>(5, 5));
            map.SetTile(5, 5, neighbour);

            // New road at (6,5) does NOT connect LEFT → PlaceOn should Disconnect LEFT on neighbour (via -dir = LEFT)
            var newRoad = new Road(Connection.UP, new Vector<int>(6, 5));
            newRoad.PlaceOn(new Vector<int>(6, 5), map);

            // The neighbour's RIGHT flag should be cleared because newRoad has no LEFT
            Assert.False(neighbour.Connections.HasFlag(Connection.RIGHT));
        }

        [Fact]
        public void PlaceOn_NoNeighbourRoads_DoesNotThrow()
        {
            var map = MakeFlatMap();
            var road = new Road(Connection.UP | Connection.DOWN);

            // No road neighbours at all – should complete without exception
            var exception = Record.Exception(() => road.PlaceOn(new Vector<int>(10, 10), map));
            Assert.Null(exception);
        }

        // ---------------------------------------------------------------
        // RemoveFrom – neighbours get disconnected
        // ---------------------------------------------------------------

        [Fact]
        public void RemoveFrom_DisconnectsAdjacentRoadThatPointedHere()
        {
            var map = MakeFlatMap();

            // Road A at (5,5) connects RIGHT (toward (6,5))
            var roadA = new Road(Connection.RIGHT, new Vector<int>(5, 5));
            map.SetTile(5, 5, roadA);

            // Road B at (6,5) connects LEFT (toward (5,5))
            var roadB = new Road(Connection.LEFT, new Vector<int>(6, 5));
            map.SetTile(6, 5, roadB);

            // Remove Road A
            roadA.RemoveFrom(new Vector<int>(5, 5), map);

            // Road B should have its LEFT connection removed
            Assert.False(roadB.Connections.HasFlag(Connection.LEFT));
        }

        [Fact]
        public void RemoveFrom_OnlyDisconnectsMatchingDirection()
        {
            var map = MakeFlatMap();

            // Road at (5,5) connects RIGHT|UP
            var roadA = new Road(Connection.RIGHT | Connection.UP, new Vector<int>(5, 5));
            map.SetTile(5, 5, roadA);

            // Road at (6,5) connects LEFT|UP (not the direction we're removing)
            var roadRight = new Road(Connection.LEFT | Connection.UP, new Vector<int>(6, 5));
            map.SetTile(6, 5, roadRight);

            // Road at (5,4) connects DOWN (above (5,5))
            var roadAbove = new Road(Connection.DOWN, new Vector<int>(5, 4));
            map.SetTile(5, 4, roadAbove);

            roadA.RemoveFrom(new Vector<int>(5, 5), map);

            // roadRight should have LEFT cleared (since roadA connected RIGHT toward it)
            Assert.False(roadRight.Connections.HasFlag(Connection.LEFT));
            // roadAbove should have DOWN cleared
            Assert.False(roadAbove.Connections.HasFlag(Connection.DOWN));
            // roadRight's UP should be unaffected
            Assert.True(roadRight.Connections.HasFlag(Connection.UP));
        }

        // ---------------------------------------------------------------
        // CostOfPlacement on Forest (Forest is IRemovable → base + removal cost)
        // ---------------------------------------------------------------

        [Fact]
        public void CostOfPlacement_OnForest_IsBaseAndForestRemovalCost()
        {
            var map = MakeFlatMap();
            var forest = new Forest(map, new Vector<int>(5, 5));
            map.SetTile(5, 5, forest);

            var road = new Road(Connection.NONE);
            int cost = road.CostOfPlacement(new Vector<int>(5, 5), map);

            // Forest.CostOfRemoval = 5, baseCost = 10 → total = 15
            Assert.Equal(15, cost);
        }

        // ---------------------------------------------------------------
        // CanPlaceOn – Forest tile returns true
        // ---------------------------------------------------------------

        [Fact]
        public void CanPlaceOn_ForestTile_ReturnsTrue()
        {
            var map = MakeFlatMap();
            var forest = new Forest(map, new Vector<int>(5, 5));
            map.SetTile(5, 5, forest);

            var road = new Road(Connection.NONE);
            Assert.True(road.CanPlaceOn(new Vector<int>(5, 5), map));
        }
    }
}
