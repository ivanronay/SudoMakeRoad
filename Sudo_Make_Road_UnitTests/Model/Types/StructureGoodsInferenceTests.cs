using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road_UnitTests.Model.Types
{
    public class StructureGoodsInferenceTests
    {
        // ---------------------------------------------------------------
        // TryGetProducedGoodsType
        // ---------------------------------------------------------------

        [Fact]
        public void TryGetProducedGoodsType_Farm_ReturnsGrain()
        {
            bool ok = StructureGoodsInference.TryGetProducedGoodsType(new Farm(), out GoodsType type);
            Assert.True(ok);
            Assert.Equal(GoodsType.Grain, type);
        }

        [Fact]
        public void TryGetProducedGoodsType_Mine_ReturnsIronOre()
        {
            bool ok = StructureGoodsInference.TryGetProducedGoodsType(new Mine(), out GoodsType type);
            Assert.True(ok);
            Assert.Equal(GoodsType.IronOre, type);
        }

        [Fact]
        public void TryGetProducedGoodsType_Bakery_ReturnsBread()
        {
            bool ok = StructureGoodsInference.TryGetProducedGoodsType(new Bakery(), out GoodsType type);
            Assert.True(ok);
            Assert.Equal(GoodsType.Bread, type);
        }

        [Fact]
        public void TryGetProducedGoodsType_IronSmelter_ReturnsIron()
        {
            bool ok = StructureGoodsInference.TryGetProducedGoodsType(new IronSmelter(), out GoodsType type);
            Assert.True(ok);
            Assert.Equal(GoodsType.Iron, type);
        }

        [Fact]
        public void TryGetProducedGoodsType_RailFactory_ReturnsRail()
        {
            bool ok = StructureGoodsInference.TryGetProducedGoodsType(new RailFactory(), out GoodsType type);
            Assert.True(ok);
            Assert.Equal(GoodsType.Rail, type);
        }

        [Fact]
        public void TryGetProducedGoodsType_City_ReturnsFalse()
        {
            // City is not an industrial producer
            bool ok = StructureGoodsInference.TryGetProducedGoodsType(
                new City(new Vector<int>(0, 0), 5), out _);
            Assert.False(ok);
        }

        [Fact]
        public void TryGetProducedGoodsType_Null_ReturnsFalse()
        {
            bool ok = StructureGoodsInference.TryGetProducedGoodsType(null, out _);
            Assert.False(ok);
        }

        // ---------------------------------------------------------------
        // TryGetRequiredInputGoodsType
        // ---------------------------------------------------------------

        [Fact]
        public void TryGetRequiredInputGoodsType_Bakery_ReturnsGrain()
        {
            bool ok = StructureGoodsInference.TryGetRequiredInputGoodsType(new Bakery(), out GoodsType type);
            Assert.True(ok);
            Assert.Equal(GoodsType.Grain, type);
        }

        [Fact]
        public void TryGetRequiredInputGoodsType_IronSmelter_ReturnsIronOre()
        {
            bool ok = StructureGoodsInference.TryGetRequiredInputGoodsType(new IronSmelter(), out GoodsType type);
            Assert.True(ok);
            Assert.Equal(GoodsType.IronOre, type);
        }

        [Fact]
        public void TryGetRequiredInputGoodsType_RailFactory_ReturnsIron()
        {
            bool ok = StructureGoodsInference.TryGetRequiredInputGoodsType(new RailFactory(), out GoodsType type);
            Assert.True(ok);
            Assert.Equal(GoodsType.Iron, type);
        }

        [Fact]
        public void TryGetRequiredInputGoodsType_City_ReturnsPeople()
        {
            bool ok = StructureGoodsInference.TryGetRequiredInputGoodsType(
                new City(new Vector<int>(0, 0), 5), out GoodsType type);
            Assert.True(ok);
            Assert.Equal(GoodsType.People, type);
        }

        [Fact]
        public void TryGetRequiredInputGoodsType_Farm_ReturnsFalse()
        {
            // Farm produces grain from nothing; no required input
            bool ok = StructureGoodsInference.TryGetRequiredInputGoodsType(new Farm(), out _);
            Assert.False(ok);
        }

        [Fact]
        public void TryGetRequiredInputGoodsType_Mine_ReturnsFalse()
        {
            bool ok = StructureGoodsInference.TryGetRequiredInputGoodsType(new Mine(), out _);
            Assert.False(ok);
        }

        [Fact]
        public void TryGetRequiredInputGoodsType_Null_ReturnsFalse()
        {
            bool ok = StructureGoodsInference.TryGetRequiredInputGoodsType(null, out _);
            Assert.False(ok);
        }
    }
}
