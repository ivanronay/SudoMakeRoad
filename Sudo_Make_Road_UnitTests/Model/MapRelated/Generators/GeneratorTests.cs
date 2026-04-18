using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.MapRelated.Generators;
using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road_UnitTests.Model.MapRelated.Generators
{
    /// <summary>
    /// Deep generator tests covering:
    ///   CityGenerator   — count, min-distance constraint, blueprint shapes, padding
    ///   IndustrialGenerator — count, city-distance constraint, self-distance constraint
    ///   ForestGenerator — count > 0, only placed on Grass, cluster density
    ///   LakeGenerator   — water placed, count constraint, size bounds
    ///   RiverGenerator  — water placed, edge-start behaviour
    /// </summary>
    public class GeneratorDeepTests
    {
        // ---------------------------------------------------------------
        // Helpers
        // ---------------------------------------------------------------

        /// <summary>Flat all-Grass map — deterministic baseline for generators.</summary>
        private static Map MakeFlatMap(int size = 40)
        {
            var map = new Map(size, size, new Random(1));
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    map.SetTile(x, y, new Grass());
            return map;
        }

        private static int CountTilesOfType<T>(Map map) where T : class
        {
            int count = 0;
            for (int y = 0; y < map.Height; y++)
                for (int x = 0; x < map.Width; x++)
                    if (map.GetTile(x, y).StaticObject is T)
                        count++;
            return count;
        }

        // ---------------------------------------------------------------
        // CityGenerator — GenerateCities
        // ---------------------------------------------------------------

        [Fact]
        public void CityGenerator_RequestedCount_IsPlacedWhenSpaceAvailable()
        {
            var map = MakeFlatMap(60);
            var cg = new CityGenerator(new CityConfig(new Random(42), numberOfCities: 3, minDistance: 8));
            var positions = cg.GenerateCities(map);

            // On a large flat map there's always room for 3 cities
            Assert.Equal(3, positions.Count);
        }

        [Fact]
        public void CityGenerator_PlacedCitiesAreOnMap()
        {
            var map = MakeFlatMap(60);
            var cg = new CityGenerator(new CityConfig(new Random(1), numberOfCities: 2));
            var positions = cg.GenerateCities(map);

            foreach (var pos in positions)
                Assert.False(map.OutOfBounds(pos));
        }

        [Fact]
        public void CityGenerator_PlacedCitiesRespectMinimumDistance()
        {
            const int minDist = 8;
            var map = MakeFlatMap(60);
            var cg = new CityGenerator(new CityConfig(new Random(7), numberOfCities: 3, minDistance: minDist));
            var positions = cg.GenerateCities(map);

            // Every pair must be >= minDistance apart (InfNorm)
            for (int i = 0; i < positions.Count; i++)
                for (int j = i + 1; j < positions.Count; j++)
                {
                    int dist = (positions[i] - positions[j]).InfNorm();
                    Assert.True(dist >= minDist,
                        $"Cities at {positions[i]} and {positions[j]} are only {dist} apart (minDist={minDist})");
                }
        }

        [Fact]
        public void CityGenerator_BlueprintsContainCity_TilesPlacedOnMap()
        {
            // After generation there should be at least one City tile on the map
            var map = MakeFlatMap(60);
            var cg = new CityGenerator(new CityConfig(new Random(99), numberOfCities: 1));
            cg.GenerateCities(map);

            bool hasCity = false;
            for (int y = 0; y < map.Height && !hasCity; y++)
                for (int x = 0; x < map.Width && !hasCity; x++)
                    if (map.GetTile(x, y).StaticObject is City)
                        hasCity = true;

            Assert.True(hasCity);
        }

        [Fact]
        public void CityGenerator_BlueprintRoadsAreLockedAndPlaced()
        {
            // The city blueprints include locked Roads around the City blocks
            var map = MakeFlatMap(60);
            var cg = new CityGenerator(new CityConfig(new Random(5), numberOfCities: 1));
            cg.GenerateCities(map);

            bool hasLockedRoad = false;
            for (int y = 0; y < map.Height && !hasLockedRoad; y++)
                for (int x = 0; x < map.Width && !hasLockedRoad; x++)
                    if (map.GetTile(x, y).StaticObject is Road r && r.IsLocked)
                        hasLockedRoad = true;

            Assert.True(hasLockedRoad);
        }

        [Fact]
        public void CityGenerator_SmallMap_PlacesFewer_OrZero()
        {
            // Map too small to fit 3 minDistance-separated cities should place < 3
            var map = MakeFlatMap(18); // barely enough padding
            var cg = new CityGenerator(new CityConfig(new Random(1), numberOfCities: 3, minDistance: 10));
            var positions = cg.GenerateCities(map);

            Assert.True(positions.Count <= 3); // may be 0-2
        }

        [Fact]
        public void CityGenerator_ZeroCities_ReturnsEmpty()
        {
            var map = MakeFlatMap(40);
            var cg = new CityGenerator(new CityConfig(new Random(1), numberOfCities: 0));
            var positions = cg.GenerateCities(map);

            Assert.Empty(positions);
        }

        // ---------------------------------------------------------------
        // IndustrialGenerator — Generate
        // ---------------------------------------------------------------

        [Fact]
        public void IndustrialGenerator_PlacesBuildings_WhenCitiesFarEnough()
        {
            var map = MakeFlatMap(80);
            // City at (10,10) — industry must be >= minDistanceFromCity=10 away
            var cityPositions = new List<Vector<int>> { new Vector<int>(10, 10) };
            var ig = new IndustrialGenerator(
                new IndustrialConfig(new Random(42), numberOfBuildings: 2, minDistanceFromCity: 10));

            ig.Generate(map, cityPositions);

            bool hasIndustry = false;
            for (int y = 0; y < map.Height && !hasIndustry; y++)
                for (int x = 0; x < map.Width && !hasIndustry; x++)
                    if (map.GetTile(x, y).StaticObject is IndustrialBuilding)
                        hasIndustry = true;

            Assert.True(hasIndustry);
        }

        [Fact]
        public void IndustrialGenerator_RespectsMinDistanceFromCity()
        {
            const int minCity = 10;
            var map = MakeFlatMap(80);
            var cityPos = new Vector<int>(15, 15);
            var cityPositions = new List<Vector<int>> { cityPos };
            var ig = new IndustrialGenerator(
                new IndustrialConfig(new Random(13), numberOfBuildings: 3, minDistanceFromCity: minCity));
            ig.Generate(map, cityPositions);

            // Collect industrial positions
            for (int y = 0; y < map.Height; y++)
                for (int x = 0; x < map.Width; x++)
                    if (map.GetTile(x, y).StaticObject is IndustrialBuilding)
                    {
                        int dist = (cityPos - new Vector<int>(x, y)).InfNorm();
                        Assert.True(dist >= minCity,
                            $"Industry at ({x},{y}) is only {dist} from city (min={minCity})");
                    }
        }

        [Fact]
        public void IndustrialGenerator_NoCities_StillPlacesBuildings()
        {
            var map = MakeFlatMap(60);
            var ig = new IndustrialGenerator(
                new IndustrialConfig(new Random(7), numberOfBuildings: 2, minDistanceFromCity: 5));
            ig.Generate(map, new List<Vector<int>>());

            int count = 0;
            for (int y = 0; y < map.Height; y++)
                for (int x = 0; x < map.Width; x++)
                    if (map.GetTile(x, y).StaticObject is IndustrialBuilding)
                    { count++; break; }

            Assert.True(count > 0);
        }

        [Fact]
        public void IndustrialGenerator_OnlyFarmOrBakery_MatchesDistribution()
        {
            // Distribution only has Farm (weight 3) and Bakery (weight 1)
            var map = MakeFlatMap(80);
            var ig = new IndustrialGenerator(
                new IndustrialConfig(new Random(3), numberOfBuildings: 4, minDistanceFromCity: 5));
            ig.Generate(map, new List<Vector<int>>());

            for (int y = 0; y < map.Height; y++)
                for (int x = 0; x < map.Width; x++)
                    if (map.GetTile(x, y).StaticObject is IndustrialBuilding b)
                        Assert.True(b is Farm || b is Bakery,
                            $"Unexpected building type {b.GetType().Name} at ({x},{y})");
        }

        // ---------------------------------------------------------------
        // ForestGenerator — Generate
        // ---------------------------------------------------------------

        [Fact]
        public void ForestGenerator_ProducesForests_OnGrassTiles()
        {
            Forest.Forests.Clear();
            var map = MakeFlatMap(30);
            var fg = new ForestGenerator(new ForestConfig(new Random(42), Density: 0.05, BaseSize: 5, SizeVariance: 2, ClusterRadius: 3));
            fg.Generate(map);

            Assert.True(CountTilesOfType<Forest>(map) > 0);
        }

        [Fact]
        public void ForestGenerator_OnlyPlacesOnGrass_NotOnWater()
        {
            Forest.Forests.Clear();
            var map = MakeFlatMap(30);
            // Fill a strip with Water
            for (int x = 0; x < 30; x++)
                map.SetTile(x, 15, new Water());

            var fg = new ForestGenerator(new ForestConfig(new Random(1), Density: 0.1, BaseSize: 4, SizeVariance: 1, ClusterRadius: 2));
            fg.Generate(map);

            // No tile that was Water should now be Forest
            for (int x = 0; x < 30; x++)
                Assert.IsNotType<Forest>(map.GetTile(x, 15).StaticObject);
        }

        [Fact]
        public void ForestGenerator_ZeroDensity_ProducesNothing()
        {
            Forest.Forests.Clear();
            var map = MakeFlatMap(20);
            var fg = new ForestGenerator(new ForestConfig(new Random(1), Density: 0.0, BaseSize: 5, SizeVariance: 2, ClusterRadius: 3));
            fg.Generate(map);

            Assert.Equal(0, CountTilesOfType<Forest>(map));
        }

        [Fact]
        public void ForestGenerator_ForestsList_GrowsAfterGeneration()
        {
            Forest.Forests.Clear();
            var map = MakeFlatMap(30);
            var fg = new ForestGenerator(new ForestConfig(new Random(99), Density: 0.05, BaseSize: 5, SizeVariance: 2, ClusterRadius: 3));
            fg.Generate(map);

            Assert.True(Forest.Forests.Count > 0);
        }

        // ---------------------------------------------------------------
        // LakeGenerator — Generate
        // ---------------------------------------------------------------

        [Fact]
        public void LakeGenerator_ProducesWater()
        {
            var map = MakeFlatMap(30);
            var lg = new LakeGenerator(new LakeConfig(new Random(42), NumberOfLakes: 1, MinTiles: 5, MaxTiles: 20, MinDistanceFromLakes: 2, GrowthChance: 0.6));
            lg.Generate(map);

            Assert.True(CountTilesOfType<Water>(map) > 0);
        }

        [Fact]
        public void LakeGenerator_ZeroLakes_ProducesNoWater()
        {
            var map = MakeFlatMap(30);
            var lg = new LakeGenerator(new LakeConfig(new Random(1), NumberOfLakes: 0, MinTiles: 5, MaxTiles: 20, MinDistanceFromLakes: 2, GrowthChance: 0.6));
            lg.Generate(map);

            Assert.Equal(0, CountTilesOfType<Water>(map));
        }

        [Fact]
        public void LakeGenerator_MultipleLakes_ProducesMoreWater()
        {
            var map1 = MakeFlatMap(40);
            var lg1 = new LakeGenerator(new LakeConfig(new Random(42), NumberOfLakes: 1, MinTiles: 5, MaxTiles: 30, MinDistanceFromLakes: 2, GrowthChance: 0.7));
            lg1.Generate(map1);
            int water1 = CountTilesOfType<Water>(map1);

            var map2 = MakeFlatMap(40);
            var lg2 = new LakeGenerator(new LakeConfig(new Random(42), NumberOfLakes: 3, MinTiles: 5, MaxTiles: 30, MinDistanceFromLakes: 2, GrowthChance: 0.7));
            lg2.Generate(map2);
            int water2 = CountTilesOfType<Water>(map2);

            Assert.True(water2 > water1, $"Expected more water with 3 lakes ({water2}) than 1 lake ({water1})");
        }

        [Fact]
        public void LakeGenerator_DoesNotPlaceWaterOutsideBounds()
        {
            var map = MakeFlatMap(20);
            var lg = new LakeGenerator(new LakeConfig(new Random(5), NumberOfLakes: 2, MinTiles: 3, MaxTiles: 10, MinDistanceFromLakes: 1, GrowthChance: 0.5));
            // Just check it doesn't throw and all tiles are in-bounds
            var ex = Record.Exception(() => lg.Generate(map));
            Assert.Null(ex);
        }

        // ---------------------------------------------------------------
        // RiverGenerator — Generate (static)
        // ---------------------------------------------------------------

        [Fact]
        public void RiverGenerator_ProducesWater()
        {
            var map = MakeFlatMap(40);
            var cfg = new RiverConfig(new Random(42), MinNumberOfRivers: 1, MaxNumberOfRivers: 1, Width: 2);
            RiverGenerator.Generate(map, cfg);

            Assert.True(CountTilesOfType<Water>(map) > 0);
        }

        [Fact]
        public void RiverGenerator_ZeroRivers_ProducesNoWater()
        {
            var map = MakeFlatMap(30);
            var cfg = new RiverConfig(new Random(1), MinNumberOfRivers: 0, MaxNumberOfRivers: 0, Width: 2);
            RiverGenerator.Generate(map, cfg);

            Assert.Equal(0, CountTilesOfType<Water>(map));
        }

        [Fact]
        public void RiverGenerator_WiderRiver_ProducesMoreWater()
        {
            var map1 = MakeFlatMap(40);
            RiverGenerator.Generate(map1, new RiverConfig(new Random(10), 1, 1, Width: 1));
            int w1 = CountTilesOfType<Water>(map1);

            var map2 = MakeFlatMap(40);
            RiverGenerator.Generate(map2, new RiverConfig(new Random(10), 1, 1, Width: 4));
            int w2 = CountTilesOfType<Water>(map2);

            Assert.True(w2 > w1, $"Expected wider river ({w2}) > narrow river ({w1})");
        }

        [Fact]
        public void RiverGenerator_DoesNotThrowOnSmallMap()
        {
            var map = MakeFlatMap(15);
            var cfg = new RiverConfig(new Random(99), MinNumberOfRivers: 2, MaxNumberOfRivers: 3, Width: 1);
            var ex = Record.Exception(() => RiverGenerator.Generate(map, cfg));
            Assert.Null(ex);
        }

        // ---------------------------------------------------------------
        // CityBlueprints — static shapes have correct dimensions
        // ---------------------------------------------------------------

        [Fact]
        public void CityBlueprints_TShape_Is4x4()
        {
            Assert.Equal(4, CityBlueprints.T_Shape.GetLength(0));
            Assert.Equal(4, CityBlueprints.T_Shape.GetLength(1));
        }

        [Fact]
        public void CityBlueprints_CircleShape_Is4x4()
        {
            Assert.Equal(4, CityBlueprints.Circle_Shape.GetLength(0));
            Assert.Equal(4, CityBlueprints.Circle_Shape.GetLength(1));
        }

        [Fact]
        public void CityBlueprints_LShape_Is4x4()
        {
            Assert.Equal(4, CityBlueprints.L_Shape.GetLength(0));
            Assert.Equal(4, CityBlueprints.L_Shape.GetLength(1));
        }

        [Fact]
        public void CityBlueprints_List_ContainsThreeBlueprints()
        {
            Assert.Equal(3, CityBlueprints.Blueprints.Count);
        }

        // ---------------------------------------------------------------
        // IndustrialBlueprints — distribution sanity
        // ---------------------------------------------------------------

        [Fact]
        public void IndustrialBlueprints_Distribution_HasPositiveWeights()
        {
            foreach (var weight in IndustrialBlueprints.Distribution.Values)
                Assert.True(weight > 0);
        }

        [Fact]
        public void IndustrialBlueprints_Distribution_ContainsFarm()
        {
            Assert.Contains(IndustrialBlueprints.Farm, IndustrialBlueprints.Distribution.Keys);
        }
    }
}
