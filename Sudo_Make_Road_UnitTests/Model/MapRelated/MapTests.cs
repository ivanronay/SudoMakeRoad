using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road_UnitTests.Model.MapRelated
{
    /// <summary>
    /// Helper that creates a minimal Map without calling the full generator
    /// (which touches Forests/Rivers/Cities). We build a plain Grass map by
    /// constructing via reflection to bypass the generator, OR we use a small
    /// Map normally and accept that it has terrain noise – because we can still
    /// set individual tiles after construction.
    ///
    /// Strategy: construct Map normally (small size so generators are cheap),
    /// then overwrite individual tiles as needed with SetTile.
    /// </summary>
    public class MapTests
    {
        private static Map MakeSmallMap(int size = 90)
        {
            var rng = new Random(42);
            return new Map(size, size, rng);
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
        // OutOfBounds
        // ---------------------------------------------------------------

        [Theory]
        [InlineData(0, 0, false)]
        [InlineData(89, 89, false)]
        [InlineData(-1, 0, true)]
        [InlineData(0, -1, true)]
        [InlineData(90, 0, true)]
        [InlineData(0, 90, true)]
        public void OutOfBounds_Vector_ReturnsCorrectly(int x, int y, bool expected)
        {
            var map = MakeSmallMap(90);
            Assert.Equal(expected, map.OutOfBounds(new Vector<int>(x, y)));
        }

        [Theory]
        [InlineData(0, 0, false)]
        [InlineData(89, 89, false)]
        [InlineData(-1, 5, true)]
        [InlineData(5, 90, true)]
        public void OutOfBounds_IntXY_ReturnsCorrectly(int x, int y, bool expected)
        {
            var map = MakeSmallMap(90);
            Assert.Equal(expected, map.OutOfBounds(x, y));
        }

        // ---------------------------------------------------------------
        // SetTile / GetTile
        // ---------------------------------------------------------------

        [Fact]
        public void SetTile_AndGetTile_ByVector_RoundTrips()
        {
            var map = MakeSmallMap(10);
            var pos = new Vector<int>(3, 4);
            var water = new Water();
            map.SetTile(pos, water);
            Assert.Same(water, map.GetTile(pos).StaticObject);
        }

        [Fact]
        public void SetTile_AndGetTile_ByXY_RoundTrips()
        {
            var map = MakeSmallMap(10);
            var water = new Water();
            map.SetTile(3, 4, water);
            Assert.Same(water, map.GetTile(3, 4).StaticObject);
        }

        [Fact]
        public void SetTile_Structure_AddsToStructuresList()
        {
            var map = MakeSmallMap(10);
            int countBefore = map.Structures.Count;
            var grass = new Grass();
            // Place a structure (City is a Structure)
            var city = new Sudo_Make_Road.Model.GameObjects.Buildings.City(new Vector<int>(5, 5), 3);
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
            var map = MakeSmallMap(10);
            var city = new Sudo_Make_Road.Model.GameObjects.Buildings.City(new Vector<int>(5, 5), 3);
            map.SetTile(5, 5, city);
            int countAfterFirst = map.Structures.Count;
            // Place the same structure again at an adjacent tile (using relativeOffset)
            map.SetTile(5, 5, city, new Vector<int>(0, 0));
            Assert.Equal(countAfterFirst, map.Structures.Count);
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
            var map = MakeSmallMap(10);
            var water = new Water();
            map[4, 4] = new Tile(water);
            Assert.Same(water, map.GetTile(4, 4).StaticObject);
        }

        // ---------------------------------------------------------------
        // FlushChanges
        // ---------------------------------------------------------------

        //[Fact]
        //public void FlushChanges_WithDirtyTiles_FiresBulkTilesChangedEvent()
        //{
        //    var map = MakeSmallMap(10);
        //    List<Vector<int>>? received = null;
        //    map.BulkTilesChanged += tiles => received = tiles;

        //    map.SetTile(1, 1, new Water()); // marks tile dirty
        //    map.FlushChanges();

        //    Assert.NotNull(received);
        //    Assert.Contains(new Vector<int>(1, 1), received);
        //}

        //[Fact]
        //public void FlushChanges_WithNoDirtyTiles_DoesNotFireEvent()
        //{
        //    var map = MakeSmallMap(10);
        //    map.FlushChanges(); // Clear any tiles dirtied by generators during construction

        //    bool fired = false;
        //    map.BulkTilesChanged += _ => fired = true;

        //    map.FlushChanges(); // nothing dirty

        //    Assert.False(fired);
        //}

        //[Fact]
        //public void FlushChanges_ClearsDirtySetAfterFiring()
        //{
        //    var map = MakeSmallMap(10);
        //    int callCount = 0;
        //    map.BulkTilesChanged += _ => callCount++;

        //    map.SetTile(1, 1, new Water());
        //    map.FlushChanges();
        //    map.FlushChanges(); // second flush — nothing new dirty

        //    Assert.Equal(1, callCount);
        //}

        // ---------------------------------------------------------------
        // SetTile with Structure sets Position when relativeOffset is (0,0)
        // ---------------------------------------------------------------

        [Fact]
        public void SetTile_Structure_SetsPositionToTileCoordinates()
        {
            var map = MakeSmallMap(10);
            var city = new Sudo_Make_Road.Model.GameObjects.Buildings.City(new Vector<int>(0, 0), 3);
            map.SetTile(5, 6, city);
            Assert.Equal(new Vector<int>(5, 6), city.Position);
        }
    }
}
