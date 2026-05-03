using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Buildings
{
    /// <summary>
    /// Tests for the industrial building production chain:
    ///   Mine → IronSmelter → RailFactory
    ///   Farm  → Bakery
    /// </summary>
    public class IndustrialBuildingTests
    {
        // ---------------------------------------------------------------
        // Mine
        // ---------------------------------------------------------------

        [Fact]
        public void Mine_Produce_AddsIronOreToStorage()
        {
            var mine = new Mine();
            mine.Produce();
            Assert.Equal(1, mine.GetStock(GoodsType.IronOre));
        }

        [Fact]
        public void Mine_TryProduce_OnlyProducesAtInterval()
        {
            var mine = new Mine();
            mine.TryProduce(mine.ProductionInterval - 1); // not yet
            Assert.Equal(0, mine.GetStock(GoodsType.IronOre));

            mine.TryProduce(mine.ProductionInterval); // exactly at interval
            // Sine-wave multiplier oscillates ±10%: first interval accumulates 0.9–1.1,
            // so timesToProduce is 0 or 1.
            Assert.InRange(mine.GetStock(GoodsType.IronOre), 0, 1);
        }

        [Fact]
        public void Mine_TryProduce_DoesNotProduceAtTick0()
        {
            var mine = new Mine();
            mine.TryProduce(0);
            Assert.Equal(0, mine.GetStock(GoodsType.IronOre));
        }

        [Fact]
        public void Mine_Storage_CapsAtMaxStorage()
        {
            var mine = new Mine();
            for (int i = 0; i < mine.MaxStorage + 10; i++)
            {
                mine.Produce();
            }
            Assert.Equal(mine.MaxStorage, mine.GetStock(GoodsType.IronOre));
        }

        [Fact]
        public void Mine_TakeGoods_ReducesStock()
        {
            var mine = new Mine();
            mine.Produce();
            mine.Produce();
            bool ok = mine.TakeGoods(GoodsType.IronOre, 1);
            Assert.True(ok);
            Assert.Equal(1, mine.GetStock(GoodsType.IronOre));
        }

        [Fact]
        public void Mine_TakeGoods_InsufficientStock_ReturnsFalse()
        {
            var mine = new Mine();
            bool ok = mine.TakeGoods(GoodsType.IronOre, 5);
            Assert.False(ok);
        }

        // ---------------------------------------------------------------
        // IronSmelter
        // ---------------------------------------------------------------

        [Fact]
        public void IronSmelter_WantsGoods_IronOre_ReturnsTrue()
        {
            var smelter = new IronSmelter();
            Assert.True(smelter.WantsGoods(GoodsType.IronOre));
        }

        [Fact]
        public void IronSmelter_WantsGoods_Other_ReturnsFalse()
        {
            var smelter = new IronSmelter();
            Assert.False(smelter.WantsGoods(GoodsType.Iron));
            Assert.False(smelter.WantsGoods(GoodsType.Wood));
        }

        [Fact]
        public void IronSmelter_Produce_WithIronOre_ProducesIron()
        {
            var smelter = new IronSmelter();
            smelter.StoreGoods(GoodsType.IronOre, 1);
            smelter.Produce();
            Assert.Equal(1, smelter.GetStock(GoodsType.Iron));
            Assert.Equal(0, smelter.GetStock(GoodsType.IronOre));
        }

        [Fact]
        public void IronSmelter_Produce_WithoutIronOre_ProducesNothing()
        {
            var smelter = new IronSmelter();
            smelter.Produce();
            Assert.Equal(0, smelter.GetStock(GoodsType.Iron));
        }

        [Fact]
        public void IronSmelter_StoreGoods_WrongType_IsIgnored()
        {
            var smelter = new IronSmelter();
            smelter.StoreGoods(GoodsType.Wood, 5);
            Assert.Equal(0, smelter.GetStock(GoodsType.Wood));
        }

        // ---------------------------------------------------------------
        // RailFactory
        // ---------------------------------------------------------------

        [Fact]
        public void RailFactory_WantsGoods_Iron_ReturnsTrue()
        {
            var factory = new RailFactory();
            Assert.True(factory.WantsGoods(GoodsType.Iron));
        }

        [Fact]
        public void RailFactory_WantsGoods_Other_ReturnsFalse()
        {
            var factory = new RailFactory();
            Assert.False(factory.WantsGoods(GoodsType.IronOre));
        }

        [Fact]
        public void RailFactory_Produce_WithIron_ProducesRail()
        {
            var factory = new RailFactory();
            factory.StoreGoods(GoodsType.Iron, 1);
            factory.Produce();
            Assert.Equal(1, factory.GetStock(GoodsType.Rail));
            Assert.Equal(0, factory.GetStock(GoodsType.Iron));
        }

        [Fact]
        public void RailFactory_Produce_WithoutIron_ProducesNothing()
        {
            var factory = new RailFactory();
            factory.Produce();
            Assert.Equal(0, factory.GetStock(GoodsType.Rail));
        }

        [Fact]
        public void RailFactory_Storage_CapsAtMaxStorage()
        {
            var factory = new RailFactory();
            for (int i = 0; i < factory.MaxStorage + 10; i++)
            {
                factory.StoreGoods(GoodsType.Iron, 1);
                factory.Produce();
            }
            Assert.True(factory.GetStock(GoodsType.Rail) <= factory.MaxStorage);
        }

        // ---------------------------------------------------------------
        // Bakery
        // ---------------------------------------------------------------

        [Fact]
        public void Bakery_WantsGoods_Grain_ReturnsTrue()
        {
            var bakery = new Bakery();
            Assert.True(bakery.WantsGoods(GoodsType.Grain));
        }

        [Fact]
        public void Bakery_WantsGoods_Other_ReturnsFalse()
        {
            var bakery = new Bakery();
            Assert.False(bakery.WantsGoods(GoodsType.Bread));
            Assert.False(bakery.WantsGoods(GoodsType.Wood));
        }

        [Fact]
        public void Bakery_Produce_WithGrain_ProducesBread()
        {
            var bakery = new Bakery();
            bakery.StoreGoods(GoodsType.Grain, 1);
            bakery.Produce();
            Assert.Equal(1, bakery.GetStock(GoodsType.Bread));
            Assert.Equal(0, bakery.GetStock(GoodsType.Grain));
        }

        [Fact]
        public void Bakery_Produce_WithoutGrain_ProducesNothing()
        {
            var bakery = new Bakery();
            bakery.Produce();
            Assert.Equal(0, bakery.GetStock(GoodsType.Bread));
        }

        [Fact]
        public void Bakery_TryProduce_OnlyProducesAtInterval()
        {
            var bakery = new Bakery();
            bakery.StoreGoods(GoodsType.Grain, 10);

            bakery.TryProduce(bakery.ProductionInterval - 1);
            Assert.Equal(0, bakery.GetStock(GoodsType.Bread)); // never produces off-interval

            bakery.TryProduce(bakery.ProductionInterval);
            // Sine-wave multiplier oscillates ±10%: first interval accumulates 0.9–1.1,
            // so timesToProduce is 0 or 1.
            Assert.InRange(bakery.GetStock(GoodsType.Bread), 0, 1);
        }

        // ---------------------------------------------------------------
        // Full metallurgy chain: Mine → IronSmelter → RailFactory
        // ---------------------------------------------------------------

        [Fact]
        public void MetallurgyChain_MineToSmelterToFactory_ProducesRail()
        {
            var mine = new Mine();
            var smelter = new IronSmelter();
            var factory = new RailFactory();

            mine.Produce();
            Assert.Equal(1, mine.GetStock(GoodsType.IronOre));

            mine.TakeGoods(GoodsType.IronOre, 1);
            smelter.StoreGoods(GoodsType.IronOre, 1);
            smelter.Produce();
            Assert.Equal(1, smelter.GetStock(GoodsType.Iron));

            smelter.TakeGoods(GoodsType.Iron, 1);
            factory.StoreGoods(GoodsType.Iron, 1);
            factory.Produce();
            Assert.Equal(1, factory.GetStock(GoodsType.Rail));
        }

        // ---------------------------------------------------------------
        // Full agri-food chain: Grain → Bakery
        // ---------------------------------------------------------------

        [Fact]
        public void AgriFoodChain_GrainToBakery_ProducesBread()
        {
            var bakery = new Bakery();
            bakery.StoreGoods(GoodsType.Grain, 1);
            bakery.Produce();
            Assert.Equal(1, bakery.GetStock(GoodsType.Bread));
        }
    }
}
