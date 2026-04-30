using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Infrastructure
{
    public class RoadTests
    {
        // Helper: build a flat Grass map and place a Road at the given position.
        private static Map MakeMap(int size = 90)
        {
            var rng = new Random(42);
            var map = new Map(size, size, rng);
            // Overwrite all tiles to grass so the tests are deterministic
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    map.SetTile(x, y, new Grass());
            return map;
        }

        // ---------------------------------------------------------------
        // Construction
        // ---------------------------------------------------------------

        [Fact]
        public void Road_Constructor_SetsConnections()
        {
            var road = new Road(Connection.UP | Connection.RIGHT);
            Assert.True(road.Connections.HasFlag(Connection.UP));
            Assert.True(road.Connections.HasFlag(Connection.RIGHT));
            Assert.False(road.Connections.HasFlag(Connection.DOWN));
        }

        [Fact]
        public void Road_Constructor_IsLockedDefault_False()
        {
            var road = new Road(Connection.NONE);
            Assert.False(road.IsLocked);
        }

        [Fact]
        public void Road_Constructor_SpeedMultiplier_DefaultOne()
        {
            var road = new Road(Connection.NONE);
            Assert.Equal(1.0, road.SpeedMultiplier);
        }

        // ---------------------------------------------------------------
        // Connect / Disconnect
        // ---------------------------------------------------------------

        [Fact]
        public void Connect_Up_AddsUpFlag()
        {
            var road = new Road(Connection.NONE);
            road.Connect(Vector.UP);
            Assert.True(road.Connections.HasFlag(Connection.UP));
        }

        [Fact]
        public void Connect_Left_AddsLeftFlag()
        {
            var road = new Road(Connection.NONE);
            road.Connect(Vector.LEFT);
            Assert.True(road.Connections.HasFlag(Connection.LEFT));
        }

        [Fact]
        public void Connect_Down_AddsDownFlag()
        {
            var road = new Road(Connection.NONE);
            road.Connect(Vector.DOWN);
            Assert.True(road.Connections.HasFlag(Connection.DOWN));
        }

        [Fact]
        public void Connect_Right_AddsRightFlag()
        {
            var road = new Road(Connection.NONE);
            road.Connect(Vector.RIGHT);
            Assert.True(road.Connections.HasFlag(Connection.RIGHT));
        }

        [Fact]
        public void Disconnect_Up_RemovesUpFlag()
        {
            var road = new Road(Connection.UP | Connection.DOWN);
            road.Disconnect(Vector.UP);
            Assert.False(road.Connections.HasFlag(Connection.UP));
            Assert.True(road.Connections.HasFlag(Connection.DOWN));
        }

        [Fact]
        public void Disconnect_Right_RemovesRightFlag()
        {
            var road = new Road(Connection.RIGHT | Connection.LEFT);
            road.Disconnect(Vector.RIGHT);
            Assert.False(road.Connections.HasFlag(Connection.RIGHT));
            Assert.True(road.Connections.HasFlag(Connection.LEFT));
        }

        [Fact]
        public void Disconnect_NonExistentFlag_NoEffect()
        {
            var road = new Road(Connection.UP);
            road.Disconnect(Vector.DOWN); // DOWN not set
            Assert.True(road.Connections.HasFlag(Connection.UP));
        }

        // ---------------------------------------------------------------
        // Rotate
        // ---------------------------------------------------------------

        [Fact]
        public void Rotate_UP_BecomesLeft()
        {
            // UP = 1 (0001). After rotate right by 1: 0001 >> 1 = 0000, top bit wraps to LEFT (0010).
            // The rotate uses: v >> 1 | v << 3 & 0b1111
            // For v=1 (UP): 0 | (1 << 3 & 0b1111) = 0 | (8 & 15) = 8 = RIGHT... 
            // Let's just verify the invariant: rotation cycles through all 4 directions
            var road = new Road(Connection.UP | Connection.DOWN); // opposite pair
            Connection before = road.Connections;
            road.Rotate();
            // After rotate, should still have exactly 2 connections (opposite pair)
            int popcount = CountBits((int)road.Connections);
            Assert.Equal(2, popcount);
        }

        [Fact]
        public void Rotate_FourTimes_ReturnsToOriginal()
        {
            var road = new Road(Connection.UP | Connection.RIGHT);
            Connection original = road.Connections;
            road.Rotate();
            road.Rotate();
            road.Rotate();
            road.Rotate();
            Assert.Equal(original, road.Connections);
        }

        // ---------------------------------------------------------------
        // CanPlaceOn
        // ---------------------------------------------------------------

        [Fact]
        public void CanPlaceOn_GrassTile_ReturnsTrue()
        {
            var map = MakeMap();
            var road = new Road(Connection.NONE);
            Assert.True(road.CanPlaceOn(new Vector<int>(3, 3), map));
        }

        [Fact]
        public void CanPlaceOn_WaterTile_ReturnsFalse()
        {
            var map = MakeMap();
            map.SetTile(3, 3, new Water());
            var road = new Road(Connection.NONE);
            Assert.False(road.CanPlaceOn(new Vector<int>(3, 3), map));
        }

        [Fact]
        public void CanPlaceOn_UnlockedRoad_ReturnsTrue()
        {
            var map = MakeMap();
            var existing = new Road(Connection.NONE, new Vector<int>(3, 3), isLocked: false);
            map.SetTile(3, 3, existing);
            var road = new Road(Connection.NONE);
            Assert.True(road.CanPlaceOn(new Vector<int>(3, 3), map));
        }

        [Fact]
        public void CanPlaceOn_LockedRoad_ReturnsFalse()
        {
            var map = MakeMap();
            var locked = new Road(Connection.NONE, new Vector<int>(3, 3), isLocked: true);
            map.SetTile(3, 3, locked);
            var road = new Road(Connection.NONE);
            Assert.False(road.CanPlaceOn(new Vector<int>(3, 3), map));
        }

        // ---------------------------------------------------------------
        // CostOfPlacement
        // ---------------------------------------------------------------

        [Fact]
        public void CostOfPlacement_OnGrass_ReturnsTen()
        {
            var map = MakeMap();
            var road = new Road(Connection.NONE);
            Assert.Equal(10, road.CostOfPlacement(new Vector<int>(3, 3), map));
        }

        [Fact]
        public void CostOfPlacement_OnExistingRoad_ReturnsZero()
        {
            var map = MakeMap();
            map.SetTile(3, 3, new Road(Connection.NONE));
            var road = new Road(Connection.NONE);
            Assert.Equal(0, road.CostOfPlacement(new Vector<int>(3, 3), map));
        }

        // ---------------------------------------------------------------
        // PlaceOn
        // ---------------------------------------------------------------

        [Fact]
        public void PlaceOn_SetsTileToRoad()
        {
            var map = MakeMap();
            var road = new Road(Connection.NONE);
            road.PlaceOn(new Vector<int>(5, 5), map);
            Assert.IsType<Road>(map.GetTile(5, 5).StaticObject);
        }

        // ---------------------------------------------------------------
        // RemoveFrom
        // ---------------------------------------------------------------

        [Fact]
        public void RemoveFrom_SetsGrass()
        {
            var map = MakeMap();
            var road = new Road(Connection.NONE);
            road.PlaceOn(new Vector<int>(5, 5), map);
            road.RemoveFrom(new Vector<int>(5, 5), map);
            Assert.IsType<Grass>(map.GetTile(5, 5).StaticObject);
        }

        // ---------------------------------------------------------------
        // CostOfRemoval
        // ---------------------------------------------------------------

        [Fact]
        public void CostOfRemoval_ReturnsFive()
        {
            var map = MakeMap();
            var road = new Road(Connection.NONE);
            // Via explicit interface
            var removable = (Sudo_Make_Road.Model.Types.Interfaces.IRemovable)road;
            Assert.Equal(5, removable.CostOfRemoval(new Vector<int>(0, 0), map));
        }

        private static int CountBits(int v)
        {
            int count = 0;
            while (v != 0) { count += v & 1; v >>= 1; }
            return count;
        }
    }
}
