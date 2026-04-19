using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road_UnitTests.Model.MapRelated
{
    /// <summary>
    /// Tests for Map: construction, OutOfBounds, SetTile/GetTile, indexer,
    /// Structures list management, and the TileChanged event.
    ///
    /// Strategy: construct Map normally with a small size so the terrain
    /// generators are cheap, then overwrite individual tiles as needed.
    ///
    /// Note: Map does NOT have BulkTilesChanged or FlushChanges().
    ///       It has a TileChanged event fired on every individual SetTile call.
    /// </summary>
    public class MapTests
    {
        private static Map MakeSmallMap(int size = 10)
        {
            return new Map(size, size, new Random(42));
        }

        // ---------------------------------------------------------------
        // Construction
        // ---------------------------------------------------------------

        [Fact]
        public void Map_Constructor_SetsWidthAndHeight()
        {
            var map = MakeSmallMap(10);
            Assert.Equal(10, map.Width);
            Assert.Equal(10, map.Height);
        }

        [Fact]
        public void Map_Constructor_TilesArrayHasCorrectDimensions()
        {
            var map = MakeSmallMap(10);
            Assert.Equal(10, map.Tiles.GetLength(0));
            Assert.Equal(10, map.Tiles.GetLength(1));
        }

        [Fact]
        public void Map_Constructor_StructuresListIsNotNull()
        {
            var map = MakeSmallMap(10);
            Assert.NotNull(map.Structures);
        }

        // ---------------------------------------------------------------
        // OutOfBounds (Vector overload)
        // ---------------------------------------------------------------

        [Theory]
        [InlineData(0,  0,  false)]
        [InlineData(9,  9,  false)]
        [InlineData(-1, 0,  true)]
        [InlineData(0,  -1, true)]
        [InlineData(10, 0,  true)]
        [InlineData(0,  10, true)]
        public void OutOfBounds_Vector_ReturnsCorrectly(int x, int y, bool expected)
        {
            var map = MakeSmallMap(10);
            Assert.Equal(expected, map.OutOfBounds(new Vector<int>(x, y)));
        }

        // ---------------------------------------------------------------
        // OutOfBounds (int x, int y overload)
        // ---------------------------------------------------------------

        [Theory]
        [InlineData(0,  0,  false)]
        [InlineData(9,  9,  false)]
        [InlineData(-1, 5,  true)]
        [InlineData(5,  10, true)]
        public void OutOfBounds_IntXY_ReturnsCorrectly(int x, int y, bool expected)
        {
            var map = MakeSmallMap(10);
            Assert.Equal(expected, map.OutOfBounds(x, y));
        }

        // ---------------------------------------------------------------
        // SetTile / GetTile
        // ---------------------------------------------------------------

        [Fact]
        public void SetTile_AndGetTile_ByVector_RoundTrips()
        {
            var map = MakeSmallMap(10);
            var pos   = new Vector<int>(3, 4);
            var water = new Water();
            map.SetTile(pos, water);
            Assert.Same(water, map.GetTile(pos).StaticObject);
        }

        [Fact]
        public void SetTile_AndGetTile_ByXY_RoundTrips()
        {
            var map   = MakeSmallMap(10);
            var water = new Water();
            map.SetTile(3, 4, water);
            Assert.Same(water, map.GetTile(3, 4).StaticObject);
        }

        [Fact]
        public void SetTile_Structure_AddsToStructuresList()
        {
            var map = MakeSmallMap(10);
            int countBefore = map.Structures.Count;

            var city = new City(new Vector<int>(5, 5), 3);
            map.SetTile(5, 5, city);

            Assert.Contains(city, map.Structures);
            Assert.Equal(countBefore + 1, map.Structures.Count);
        }

        [Fact]
        public void SetTile_OutOfBounds_ThrowsArgumentOutOfRangeException()
        {
            var map = MakeSmallMap(10);
            Assert.Throws<ArgumentOutOfRangeException>(() => map.SetTile(99, 99, new Grass()));
        }

        [Fact]
        public void GetTile_OutOfBounds_ThrowsArgumentOutOfRangeException()
        {
            var map = MakeSmallMap(10);
            Assert.Throws<ArgumentOutOfRangeException>(() => map.GetTile(99, 99));
        }

        [Fact]
        public void SetTile_SameStructureTwice_OnlyAddedOnce()
        {
            var map  = MakeSmallMap(10);
            var city = new City(new Vector<int>(5, 5), 3);
            map.SetTile(5, 5, city);
            int countAfterFirst = map.Structures.Count;

            // Place same structure again (relativeOffset default keeps it from re-adding)
            map.SetTile(5, 5, city, new Vector<int>(0, 0));
            Assert.Equal(countAfterFirst, map.Structures.Count);
        }

        // ---------------------------------------------------------------
        // SetTile sets Position when relativeOffset is (0, 0)
        // ---------------------------------------------------------------

        [Fact]
        public void SetTile_Structure_SetsPositionToTileCoordinates()
        {
            var map  = MakeSmallMap(10);
            var city = new City(new Vector<int>(0, 0), 3);
            map.SetTile(5, 6, city);
            Assert.Equal(new Vector<int>(5, 6), city.Position);
        }

        // ---------------------------------------------------------------
        // Indexer
        // ---------------------------------------------------------------

        [Fact]
        public void Indexer_Get_ReturnsSameTileAsGetTile()
        {
            var map = MakeSmallMap(10);
            Assert.Same(map.GetTile(2, 3), map[2, 3]);
        }

        [Fact]
        public void Indexer_Set_UpdatesTile()
        {
            var map   = MakeSmallMap(10);
            var water = new Water();
            // The Tile setter calls SetTile(int, int, Tile) which uses Tile.StaticObject
            map[4, 4] = new Tile(water);
            Assert.Same(water, map.GetTile(4, 4).StaticObject);
        }

        // ---------------------------------------------------------------
        // TileChanged event (fires on every SetTile call)
        // ---------------------------------------------------------------


        [Fact]
        public void SetTile_FiresTileChangedEvent()
        {
            var map = MakeSmallMap(10);
            Vector<int>? receivedPos = null;
            map.TileChanged += (pos, oldObj, newObj) => receivedPos = pos;

            map.SetTile(1, 1, new Water());

            Assert.NotNull(receivedPos);
            Assert.Equal(new Vector<int>(1, 1), receivedPos.Value);
        }

        
        [Fact]
        public void SetTile_CalledTwice_TileChangedFiredBothTimes()
        {
            var map = MakeSmallMap(10);
            int callCount = 0;
            map.TileChanged += (_, __, ___) => callCount++;

            map.SetTile(1, 1, new Water());
            map.SetTile(1, 1, new Grass());

            Assert.Equal(2, callCount);

        }
    }
}
