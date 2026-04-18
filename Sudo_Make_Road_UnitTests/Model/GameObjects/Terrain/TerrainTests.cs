using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using System.Reflection;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Terrain
{
    public class TerrainTests
    {
        private Map MakeSmallMap(int size = 10)
        {
            return new Map(size, size, new Random(42));
        }

        private GameModel MakeTestModel()
        {
            return new GameModel();
        }



        [Fact]
        public void Forest_Properties_AreCorrect()
        {
            var forest = new Forest(new Vector<int>(5, 5));
            Assert.False(forest.IsLocked);
            Assert.Equal(5, forest.CostOfRemoval(new Vector<int>(5, 5), MakeSmallMap()));
            Assert.Equal(new Vector<int>(5, 5), forest.Position);
        }

        [Fact]
        public void Forest_RemoveFrom_PlacesGrassAndRemovesFromList()
        {
            Forest.Forests.Clear();
            var forest = new Forest(new Vector<int>(1, 1));
            var map = MakeSmallMap();
            map.SetTile(1, 1, forest);

            Assert.Single(Forest.Forests);

            forest.RemoveFrom(new Vector<int>(1, 1), map);

            Assert.Empty(Forest.Forests);
            Assert.IsType<Grass>(map.GetTile(1, 1).StaticObject);
        }

        [Fact]
        public void Forest_Initialize_SetsStaticProperties()
        {
            var model = MakeTestModel();
            var rng = new Random(42);
            Forest.Initialize(model, rng, 10, 0.5);

            Assert.True(Forest.IsInitialized);
        }
    }
}
