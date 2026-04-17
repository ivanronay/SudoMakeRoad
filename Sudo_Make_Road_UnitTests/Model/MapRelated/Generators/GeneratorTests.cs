using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.MapRelated.Generators;
using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road_UnitTests.Model.MapRelated.Generators
{
    public class GeneratorTests
    {
        private Map MakeSmallMap(int size = 20)
        {
            return new Map(size, size, new Random(42));
        }

        [Fact]
        public void LakeGenerator_Generate_AddsLakesToMap()
        {
            var map = MakeSmallMap(20);
            var lg = new LakeGenerator(new LakeConfig(new Random(42), 1, 5, 20, 2, 0.5));
            lg.Generate(map);

            bool hasWater = false;
            for (int x = 0; x < map.Width; x++)
            {
                for (int y = 0; y < map.Height; y++)
                {
                    if (map.GetTile(x, y).StaticObject is Water)
                    {
                        hasWater = true;
                        break;
                    }
                }
            }
            Assert.True(hasWater);
        }

        [Fact]
        public void CityGenerator_Generate_AddsCitiesToMap()
        {
            var map = MakeSmallMap(30);
            var cg = new CityGenerator(new CityConfig(new Random(42), 2));
            var positions = cg.GenerateCities(map);

            Assert.NotEmpty(positions);
            bool hasCity = false;
            foreach (var pos in positions)
            {
                if (map.GetTile(pos).StaticObject is City)
                {
                    hasCity = true;
                    break;
                }
            }
            Assert.True(hasCity);
        }

        [Fact]
        public void IndustrialGenerator_Generate_AddsIndustryToMap()
        {
            var map = MakeSmallMap(30);
            var cg = new CityGenerator(new CityConfig(new Random(42), 1));
            var cities = cg.GenerateCities(map);

            var ig = new IndustrialGenerator(new IndustrialConfig(new Random(42), 2));
            ig.Generate(map, cities);

            bool hasIndustry = false;
            for (int x = 0; x < map.Width; x++)
            {
                for (int y = 0; y < map.Height; y++)
                {
                    if (map.GetTile(x, y).StaticObject is IndustrialBuilding)
                    {
                        hasIndustry = true;
                        break;
                    }
                }
            }
            Assert.True(hasIndustry);
        }

        [Fact]
        public void ForestGenerator_Generate_AddsForestsToMap()
        {
            var map = MakeSmallMap(20);
            var fg = new ForestGenerator(new ForestConfig(new Random(42), 0.1, 5, 2, 3));
            fg.Generate(map);

            bool hasForest = false;
            for (int x = 0; x < map.Width; x++)
            {
                for (int y = 0; y < map.Height; y++)
                {
                    if (map.GetTile(x, y).StaticObject is Forest)
                    {
                        hasForest = true;
                        break;
                    }
                }
            }
            Assert.True(hasForest);
        }
    }
}
