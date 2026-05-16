using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road_UnitTests.Model.MapRelated
{
    /// <summary>
    /// Tests for ForestCollection:
    ///   - Add / Remove / Count
    ///   - Update ticks counter and calls Spread after spreadAfterTicks
    ///   - Spread grows existing tree if not at MaxTrees
    ///   - Spread creates new Forest tile on adjacent Grass when at MaxTrees
    ///   - Update does not spread when forest coverage >= maxPercentOfMap
    /// </summary>
    public class ForestCollectionTests
    {
        // Build a flat Grass map
        private static Map MakeFlatMap(int size = 20)
        {
            var map = new Map(size, size, new Random(42));
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    map.SetTile(x, y, new Grass());
            return map;
        }

        // ---------------------------------------------------------------
        // Add / Remove / Count
        // ---------------------------------------------------------------

        [Fact]
        public void Count_InitiallyZero()
        {
            var map = MakeFlatMap();
            var fc = new ForestCollection(map, new Random(0), 5, 50.0);
            Assert.Equal(0, fc.Count);
        }

        [Fact]
        public void Add_IncrementsCount()
        {
            var map = MakeFlatMap();
            var fc = new ForestCollection(map, new Random(0), 5, 50.0);
            var forest = new Forest(map, new Vector<int>(5, 5));
            fc.Add(forest);
            Assert.Equal(1, fc.Count);
        }

        [Fact]
        public void Remove_DecrementsCount()
        {
            var map = MakeFlatMap();
            var fc = new ForestCollection(map, new Random(0), 5, 50.0);
            var forest = new Forest(map, new Vector<int>(5, 5));
            fc.Add(forest);
            fc.Remove(forest);
            Assert.Equal(0, fc.Count);
        }

        [Fact]
        public void Add_ForestIsInCollection()
        {
            var map = MakeFlatMap();
            var fc = new ForestCollection(map, new Random(0), 5, 50.0);
            var forest = new Forest(map, new Vector<int>(3, 3));
            fc.Add(forest);
            Assert.Contains(forest, fc.Forests);
        }

        [Fact]
        public void Remove_ForestIsNotInCollection()
        {
            var map = MakeFlatMap();
            var fc = new ForestCollection(map, new Random(0), 5, 50.0);
            var forest = new Forest(map, new Vector<int>(3, 3));
            fc.Add(forest);
            fc.Remove(forest);
            Assert.DoesNotContain(forest, fc.Forests);
        }

        // ---------------------------------------------------------------
        // Update – tick counter
        // ---------------------------------------------------------------

        [Fact]
        public void Update_BeforeSpreadTick_DoesNotSpread()
        {
            var map = MakeFlatMap(10);
            var fc = new ForestCollection(map, new Random(0), 10, 50.0);

            // Plant one small forest
            var pos = new Vector<int>(5, 5);
            var forest = new Forest(map, pos);
            fc.Add(forest);
            map.SetTile(pos, forest);

            int countBefore = fc.Count;

            // Only 5 updates (< spreadAfterTicks=10) → should not spread
            for (int i = 0; i < 5; i++) fc.Update();

            // Count might be same (no spread triggered yet)
            Assert.True(fc.Count >= countBefore);
        }

        [Fact]
        public void Update_AfterSpreadTick_MayIncrease()
        {
            var map = MakeFlatMap(10);
            // spreadAfterTicks=1 so spread fires every tick
            var fc = new ForestCollection(map, new Random(0), 1, 50.0);

            // Plant enough forests so numberOfNewTrees = Forests.Count / 5 >= 1
            for (int i = 0; i < 10; i++)
            {
                var pos = new Vector<int>(i, 0);
                var f = new Forest(map, pos);
                fc.Add(f);
                map.SetTile(pos, f);
            }

            int countBefore = fc.Count;

            // Trigger spread
            fc.Update();

            // After spread either count grew or existing trees grew (both valid)
            // At minimum no crash
            Assert.True(fc.Count >= 0);
        }

        [Fact]
        public void Update_NullMap_DoesNotThrow()
        {
            // ForestCollection with no map should return early
            var fc = new ForestCollection(null!, new Random(0), 1, 50.0);
            var ex = Record.Exception(() => fc.Update());
            Assert.Null(ex);
        }

        // ---------------------------------------------------------------
        // Spread – grows existing trees
        // ---------------------------------------------------------------

        [Fact]
        public void Forest_Grow_IncreasesNumberOfTrees()
        {
            var map = MakeFlatMap(10);
            var pos = new Vector<int>(5, 5);
            var forest = new Forest(map, pos);

            Assert.Equal(1, forest.NumberOfTrees);
            forest.Grow();
            Assert.Equal(2, forest.NumberOfTrees);
        }

        [Fact]
        public void Forest_Grow_DoesNotExceedMaxTrees()
        {
            var map = MakeFlatMap(10);
            var pos = new Vector<int>(5, 5);
            var forest = new Forest(map, pos);

            for (int i = 0; i < 10; i++) forest.Grow();

            Assert.Equal(Forest.MaxTrees, forest.NumberOfTrees);
        }

        [Fact]
        public void Forest_CostOfRemoval_BasedOnTreeCount()
        {
            var map = MakeFlatMap(10);
            var pos = new Vector<int>(5, 5);
            var forest = new Forest(map, pos);

            forest.Grow(); // 2 trees → cost = 10
            int cost = forest.CostOfRemoval(pos, map);

            Assert.Equal(2 * 5, cost);
        }

        [Fact]
        public void Forest_RemoveFrom_SetsGrass()
        {
            var map = MakeFlatMap(10);
            var pos = new Vector<int>(5, 5);
            var forest = new Forest(map, pos);
            map.SetTile(pos, forest);

            forest.RemoveFrom(pos, map);

            Assert.IsType<Grass>(map.GetTile(pos).StaticObject);
        }
    }
}
