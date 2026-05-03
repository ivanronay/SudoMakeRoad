using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Buildings
{
    public class FarmTests
    {
        [Fact]
        public void Farm_Produce_AddsGrainToStorage()
        {
            var farm = new Farm();
            farm.Produce();
            Assert.Equal(1, farm.GetStock(GoodsType.Grain));
        }

        [Fact]
        public void Farm_TryProduce_OnlyProducesAtInterval()
        {
            var farm = new Farm();
            farm.TryProduce(farm.ProductionInterval - 1);
            Assert.Equal(0, farm.GetStock(GoodsType.Grain));

            farm.TryProduce(farm.ProductionInterval);
            // Sine-wave multiplier oscillates ±10%: first interval accumulates 0.9–1.1,
            // so timesToProduce is 0 or 1.
            Assert.InRange(farm.GetStock(GoodsType.Grain), 0, 1);
        }

        [Fact]
        public void Farm_TryProduce_DoesNotProduceAtTick0()
        {
            var farm = new Farm();
            farm.TryProduce(0);
            Assert.Equal(0, farm.GetStock(GoodsType.Grain));
        }

        [Fact]
        public void Farm_Storage_CapsAtMaxStorage()
        {
            var farm = new Farm();
            for (int i = 0; i < farm.MaxStorage + 10; i++)
                farm.Produce();
            Assert.Equal(farm.MaxStorage, farm.GetStock(GoodsType.Grain));
        }

        [Fact]
        public void Farm_TakeGoods_Grain_Succeeds()
        {
            var farm = new Farm();
            farm.Produce();
            bool ok = farm.TakeGoods(GoodsType.Grain, 1);
            Assert.True(ok);
            Assert.Equal(0, farm.GetStock(GoodsType.Grain));
        }

        [Fact]
        public void Farm_TakeGoods_InsufficientStock_ReturnsFalse()
        {
            var farm = new Farm();
            bool ok = farm.TakeGoods(GoodsType.Grain, 5);
            Assert.False(ok);
        }

        [Fact]
        public void Farm_ProducesGrain_MultipleIntervals()
        {
            var farm = new Farm();
            for (int tick = 1; tick <= farm.ProductionInterval * 3; tick++)
                farm.TryProduce(tick);
            // Sine-wave multiplier oscillates ±10%, so 3 intervals produce 2–4 units
            Assert.InRange(farm.GetStock(GoodsType.Grain), 2, 4);
        }
    }
}
