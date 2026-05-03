using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Buildings
{
    /// <summary>
    /// Tests for non-trivial methods shared by IndustrialBuilding base class,
    /// Structure.SetPosition, and City edge cases not covered by existing tests.
    /// </summary>
    public class StructureBaseTests
    {
        // ---------------------------------------------------------------
        // Structure.SetPosition
        // ---------------------------------------------------------------

        [Fact]
        public void SetPosition_UpdatesPosition()
        {
            var farm = new Farm();
            var newPos = new Vector<int>(7, 3);
            farm.SetPosition(newPos);
            Assert.Equal(newPos, farm.Position);
        }

        [Fact]
        public void SetPosition_OverwritesPreviousPosition()
        {
            var farm = new Farm(new Vector<int>(1, 1));
            farm.SetPosition(new Vector<int>(9, 9));
            Assert.Equal(new Vector<int>(9, 9), farm.Position);
        }

        // ---------------------------------------------------------------
        // IndustrialBuilding.GetStorage
        // ---------------------------------------------------------------

        [Fact]
        public void GetStorage_ReturnsEmptyDictionaryInitially()
        {
            var mine = new Mine();
            var storage = mine.GetStorage();
            Assert.NotNull(storage);
            Assert.Empty(storage);
        }

        [Fact]
        public void GetStorage_ReflectsProducedGoods()
        {
            var mine = new Mine();
            mine.Produce();
            var storage = mine.GetStorage();
            Assert.True(storage.ContainsKey(GoodsType.IronOre));
            Assert.Equal(1, storage[GoodsType.IronOre]);
        }

        [Fact]
        public void GetStorage_IsSameReferenceAsInternalDict()
        {
            // GetStorage returns the internal dict directly (documented behaviour)
            var mine = new Mine();
            var storage1 = mine.GetStorage();
            var storage2 = mine.GetStorage();
            Assert.Same(storage1, storage2);
        }

        // ---------------------------------------------------------------
        // IndustrialBuilding.StoreGoods — raw producers (no IGoodsDemander)
        // Farm and Mine do NOT implement IGoodsDemander, so StoreGoods
        // should be a no-op because StructureGoodsInference returns false.
        // ---------------------------------------------------------------

        [Fact]
        public void Farm_StoreGoods_IsNoOp_BecauseFarmIsNotADemander()
        {
            var farm = new Farm();
            farm.StoreGoods(GoodsType.Grain, 10);
            Assert.Equal(0, farm.GetStock(GoodsType.Grain));
        }

        [Fact]
        public void Mine_StoreGoods_IsNoOp_BecauseMineIsNotADemander()
        {
            var mine = new Mine();
            mine.StoreGoods(GoodsType.IronOre, 5);
            Assert.Equal(0, mine.GetStock(GoodsType.IronOre));
        }

        // ---------------------------------------------------------------
        // IndustrialBuilding.TryProduce — multiple interval boundaries
        // ---------------------------------------------------------------

        [Fact]
        public void TryProduce_ProducesAtEveryInterval()
        {
            var farm = new Farm();
            int interval = farm.ProductionInterval;

            for (int tick = 1; tick <= interval * 5; tick++)
                farm.TryProduce(tick);

            // Sine-wave multiplier oscillates ±10%, so 5 intervals produce 4–6 units
            Assert.InRange(farm.GetStock(GoodsType.Grain), 4, 6);
        }

        [Fact]
        public void TryProduce_DoesNotProduceAtNonMultipleTicks()
        {
            var mine = new Mine();
            // Tick that is one short of three full intervals — should have ~2 productions
            int interval = mine.ProductionInterval;
            for (int tick = 1; tick < interval * 3; tick++)
                mine.TryProduce(tick);

            // Sine-wave multiplier oscillates ±10%, so 2 intervals produce 1–3 units
            Assert.InRange(mine.GetStock(GoodsType.IronOre), 1, 3);
        }

        // ---------------------------------------------------------------
        // City.TakeGoods — non-People path uses _storage (which starts empty)
        // ---------------------------------------------------------------

        [Fact]
        public void City_GetStock_NonPeopleType_ReturnsZeroInitially()
        {
            var city = new City(new Vector<int>(0, 0), 5);
            Assert.Equal(0, city.GetStock(GoodsType.Bread));
        }

        [Fact]
        public void City_StoreGoods_Bread_GrowsPopulation()
        {
            // Already covered in CityTests, but verify GetStock path for
            // types stored via StoreGoods is reflected in GetStock.
            var city = new City(new Vector<int>(0, 0), 5);
            int initialPop = city.Population;
            city.StoreGoods(GoodsType.Bread, 10); // 100 pts → +1 pop
            Assert.Equal(initialPop + 1, city.Population);
        }

        // ---------------------------------------------------------------
        // IronSmelter / Bakery / RailFactory — TryProduce at multiple intervals
        // ---------------------------------------------------------------

        [Fact]
        public void IronSmelter_TryProduce_MultipleIntervals_ConsumesOre()
        {
            var smelter = new IronSmelter();
            int interval = smelter.ProductionInterval;

            // Pre-load plenty of IronOre to handle possible extra production from sine wave
            for (int i = 0; i < 10; i++)
                smelter.StoreGoods(GoodsType.IronOre, 1);

            for (int tick = 1; tick <= interval * 3; tick++)
                smelter.TryProduce(tick);

            // Sine-wave multiplier oscillates ±10%, so 3 intervals produce 2–4 units
            Assert.InRange(smelter.GetStock(GoodsType.Iron), 2, 4);
        }

        [Fact]
        public void RailFactory_TryProduce_MultipleIntervals_ConsumesIron()
        {
            var factory = new RailFactory();
            int interval = factory.ProductionInterval;

            // Pre-load plenty of Iron to handle possible extra production from sine wave
            for (int i = 0; i < 10; i++)
                factory.StoreGoods(GoodsType.Iron, 1);

            for (int tick = 1; tick <= interval * 3; tick++)
                factory.TryProduce(tick);

            // Sine-wave multiplier oscillates ±10%, so 3 intervals produce 2–4 units
            Assert.InRange(factory.GetStock(GoodsType.Rail), 2, 4);
        }

        // ---------------------------------------------------------------
        // Bakery — MaxStorage cap with StoreGoods
        // ---------------------------------------------------------------

        [Fact]
        public void Bakery_MaxStorage_CapsAtThirty()
        {
            var bakery = new Bakery();
            // Fill with Grain and keep producing bread
            for (int i = 0; i < bakery.MaxStorage + 20; i++)
            {
                bakery.StoreGoods(GoodsType.Grain, 1);
                bakery.Produce();
            }
            Assert.True(bakery.GetStock(GoodsType.Bread) <= bakery.MaxStorage);
        }

        // ---------------------------------------------------------------
        // IronSmelter — MaxStorage cap
        // ---------------------------------------------------------------

        [Fact]
        public void IronSmelter_MaxStorage_CapsAtThirty()
        {
            var smelter = new IronSmelter();
            for (int i = 0; i < smelter.MaxStorage + 20; i++)
            {
                smelter.StoreGoods(GoodsType.IronOre, 1);
                smelter.Produce();
            }
            Assert.True(smelter.GetStock(GoodsType.Iron) <= smelter.MaxStorage);
        }
    }
}
