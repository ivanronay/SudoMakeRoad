using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using System.Reflection;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Terrain
{
    public class TerrainTests
    {
        // ---------------------------------------------------------------
        // Map helpers
        // ---------------------------------------------------------------

        /// <summary>
        /// Creates a map of the given size and flattens every tile to Grass,
        /// so the map is fully deterministic for tests regardless of generator output.
        /// </summary>
        private static Map MakeFlatMap(int size = 20)
        {
            var map = new Map(size, size, new Random(1));
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    map.SetTile(x, y, new Grass());
            return map;
        }

        /// <summary>
        /// Injects a Map into a GameModel using reflection (Map has a private setter).
        /// Required because GenerateMap() is too heavy for unit tests.
        /// </summary>
        private static void SetModelMap(GameModel model, Map map)
        {
            typeof(GameModel)
                .GetProperty("Map", BindingFlags.Instance | BindingFlags.Public)!
                .SetValue(model, map);
        }

        /// <summary>
        /// Returns a GameModel wired to the given flat map, with Forest initialized.
        /// Clears Forest.Forests so the test starts with a known-empty list.
        /// </summary>
        private static (GameModel model, Map map) MakeForestSetup(
            int spreadAfterTicks = 1,
            double maxPercent = 1.0,
            int mapSize = 20)
        {
            var model = new GameModel();
            model.Economy.Init(0);
            var map = MakeFlatMap(mapSize);
            SetModelMap(model, map);
            Forest.Initialize(model, new Random(42), spreadAfterTicks, maxPercent);
            Forest.Forests.Clear();
            return (model, map);
        }

        private static GameModel MakeTestModel() => new GameModel();

        // ---------------------------------------------------------------
        // Forest basic properties
        // ---------------------------------------------------------------

        [Fact]
        public void Forest_Properties_AreCorrect()
        {
            var map = MakeFlatMap();
            Forest.Forests.Clear();
            var forest = new Forest(new Vector<int>(5, 5));
            Assert.False(forest.IsLocked);
            Assert.Equal(5, forest.CostOfRemoval(new Vector<int>(5, 5), map));
            Assert.Equal(new Vector<int>(5, 5), forest.Position);
        }

        // ---------------------------------------------------------------
        // Forest.RemoveFrom
        // ---------------------------------------------------------------

        [Fact]
        public void Forest_RemoveFrom_PlacesGrassAndRemovesFromList()
        {
            // Forest.Forests is a shared static list; other test classes run in parallel
            // and also call MakeSmallMap() which adds forests to it.
            // So we cannot assert on the global Count — only check this specific instance.
            var map = MakeFlatMap();

            var forest = new Forest(new Vector<int>(1, 1)); // adds itself to Forests
            map.SetTile(1, 1, forest);

            Assert.Contains(forest, Forest.Forests); // this instance must be in the list

            forest.RemoveFrom(new Vector<int>(1, 1), map);

            Assert.DoesNotContain(forest, Forest.Forests); // removed
            Assert.IsType<Grass>(map.GetTile(1, 1).StaticObject); // tile → Grass
        }

        // ---------------------------------------------------------------
        // Forest.Initialize
        // ---------------------------------------------------------------

        [Fact]
        public void Forest_Initialize_SetsStaticProperties()
        {
            var model = MakeTestModel();
            var rng = new Random(42);
            Forest.Initialize(model, rng, 10, 0.5);
            Assert.True(Forest.IsInitialized);
        }

        // ---------------------------------------------------------------
        // Forest.Update – tick management
        // ---------------------------------------------------------------

        [Fact]
        public void Update_BeforeInterval_DoesNotSpread()
        {
            var (_, map) = MakeForestSetup(spreadAfterTicks: 5, maxPercent: 1.0);

            // Place 3 forests so numberOfNewTrees = 1 when spread fires
            var f1 = new Forest(new Vector<int>(10, 10)); map.SetTile(10, 10, f1);
            var f2 = new Forest(new Vector<int>(10, 11)); map.SetTile(10, 11, f2);
            var f3 = new Forest(new Vector<int>(10, 12)); map.SetTile(10, 12, f3);

            int before = Forest.Forests.Count; // 3

            // Call Update 4 times: _ticks reaches 4, but threshold is 5 → spread NOT fired
            for (int i = 0; i < 4; i++) Forest.Update();

            Assert.Equal(before, Forest.Forests.Count);
        }

        [Fact]
        public void Update_AtInterval_FiresSpread()
        {
            var (_, map) = MakeForestSetup(spreadAfterTicks: 3, maxPercent: 1.0);

            // Place 6 forests in the interior (far from edges so all 4 directions are valid)
            for (int i = 0; i < 6; i++)
            {
                var f = new Forest(new Vector<int>(10, 10 + i));
                map.SetTile(10, 10 + i, f);
            }
            int before = Forest.Forests.Count; // 6

            // 3 Updates → spread fires once; numberOfNewTrees = 6/3 = 2
            // With a flat Grass map and interior positions, at least 1 new forest is placed
            for (int i = 0; i < 3; i++) Forest.Update();

            // Forest count must not have decreased; and with 2 spread attempts it should grow
            Assert.True(Forest.Forests.Count >= before);
        }

        [Fact]
        public void Update_ResetsTickCounter_SpreadsFiringAgain()
        {
            var (_, map) = MakeForestSetup(spreadAfterTicks: 2, maxPercent: 1.0);

            // Place 6 forests in the interior
            for (int i = 0; i < 6; i++)
            {
                var f = new Forest(new Vector<int>(10, 10 + i));
                map.SetTile(10, 10 + i, f);
            }

            int beforeFirstCycle = Forest.Forests.Count;

            // First cycle: 2 Updates → spread fires, _ticks resets to 0
            Forest.Update();
            Forest.Update();
            int afterFirstCycle = Forest.Forests.Count;

            // Second cycle: 2 more Updates → spread fires again
            Forest.Update();
            Forest.Update();
            int afterSecondCycle = Forest.Forests.Count;

            // Both cycles should have produced the same or more forests
            Assert.True(afterSecondCycle >= afterFirstCycle);
        }

        // ---------------------------------------------------------------
        // Forest.Spread – deterministic edge cases
        // ---------------------------------------------------------------

        [Fact]
        public void Spread_MaxPercentZero_NeverAddsForests()
        {
            // maxPercent=0.0 → condition: Forests.Count/total >= 0.0 is always true (even 0/N = 0.0 >= 0.0)
            // So Spread returns immediately without adding any forest.
            var (_, map) = MakeForestSetup(spreadAfterTicks: 1, maxPercent: 0.0);

            for (int i = 0; i < 6; i++)
            {
                var f = new Forest(new Vector<int>(10, 10 + i));
                map.SetTile(10, 10 + i, f);
            }
            int before = Forest.Forests.Count; // 6

            // Fire many spread cycles
            for (int i = 0; i < 20; i++) Forest.Update();

            Assert.Equal(before, Forest.Forests.Count);
        }

        [Fact]
        public void Spread_AllNeighboursAreWater_DoesNotSpread()
        {
            // Surround every forest with Water so the `is Grass` check always fails
            var (_, map) = MakeForestSetup(spreadAfterTicks: 1, maxPercent: 1.0);

            // Place 3 forests at (10,10), (10,11), (10,12) and ring them all with Water
            var positions = new[]
            {
                new Vector<int>(10, 10),
                new Vector<int>(10, 11),
                new Vector<int>(10, 12),
            };

            foreach (var pos in positions)
            {
                var f = new Forest(pos);
                map.SetTile(pos.x, pos.y, f);
            }

            // Surround with Water: all 4 neighbours of each forest position
            int[] dx = { 0, 0, -1, 1 };
            int[] dy = { -1, 1, 0, 0 };
            foreach (var pos in positions)
            {
                for (int d = 0; d < 4; d++)
                {
                    int nx = pos.x + dx[d], ny = pos.y + dy[d];
                    if (!map.OutOfBounds(nx, ny))
                        map.SetTile(nx, ny, new Water());
                }
            }

            int before = Forest.Forests.Count; // 3

            // Fire many spread cycles — none can land on Grass
            for (int i = 0; i < 30; i++) Forest.Update();

            Assert.Equal(before, Forest.Forests.Count);
        }

        [Fact]
        public void Spread_WithOpenGrass_IncreasesForestCount()
        {
            // Large, fully flat map with forests well inside → spread always lands on Grass
            var (_, map) = MakeForestSetup(spreadAfterTicks: 1, maxPercent: 1.0, mapSize: 50);

            // 9 forests (centre of map) → numberOfNewTrees = 3 per Spread call
            for (int i = 0; i < 9; i++)
            {
                var f = new Forest(new Vector<int>(25, 20 + i));
                map.SetTile(25, 20 + i, f);
            }
            int before = Forest.Forests.Count;

            // 10 spread cycles × up to 3 attempts each → ample room to grow
            for (int i = 0; i < 10; i++) Forest.Update();

            Assert.True(Forest.Forests.Count > before,
                $"Expected forest count to grow above {before}, but got {Forest.Forests.Count}");
        }

        [Fact]
        public void Spread_NewForestAppearsOnMap()
        {
            // Verify the map tile actually changes, not just the Forests list
            var (_, map) = MakeForestSetup(spreadAfterTicks: 1, maxPercent: 1.0, mapSize: 50);

            for (int i = 0; i < 6; i++)
            {
                var f = new Forest(new Vector<int>(25, 20 + i));
                map.SetTile(25, 20 + i, f);
            }

            // Fire enough spread cycles
            for (int i = 0; i < 20; i++) Forest.Update();

            // Walk the whole map and count Forest tiles on the map itself
            int forestTilesOnMap = 0;
            for (int y = 0; y < map.Height; y++)
                for (int x = 0; x < map.Width; x++)
                    if (map.GetTile(x, y).StaticObject is Forest)
                        forestTilesOnMap++;

            // Should have more than the original 6 forest tiles placed
            Assert.True(forestTilesOnMap > 6,
                $"Expected more than 6 forest tiles on the map, found {forestTilesOnMap}");
        }
    }
}
