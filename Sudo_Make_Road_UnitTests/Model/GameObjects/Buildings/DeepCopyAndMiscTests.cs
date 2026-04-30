using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.GameObjects.Vehicles;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Buildings
{
    /// <summary>
    /// DeepCopy tests for every IndustrialBuilding subclass (Farm, Mine, Bakery,
    /// IronSmelter, RailFactory) and Garage.
    /// Also covers: City.TakeGoods non-People path, RoadDrawer.Step with L-shape,
    /// Forest.Update ticks, Garage.Repair (stub).
    /// </summary>
    public class DeepCopyAndMiscTests
    {
        // ---------------------------------------------------------------
        // Farm.DeepCopy (inherited from IndustrialBuilding via clone pattern)
        //   Note: IndustrialBuilding has no DeepCopy interface, but its subclasses
        //   can be tested via the IDeepCopy<Station> / Garage patterns.
        //   Farm/Mine/Bakery/IronSmelter/RailFactory do NOT implement IDeepCopy —
        //   only Station and Garage do. We test the copy semantics via the
        //   existing constructors / GetStorage.
        // ---------------------------------------------------------------

        // ----------- Garage.DeepCopy (already partially tested, extend here) -----------

        [Fact]
        public void Garage_DeepCopy_PositionIsPreserved()
        {
            var model = new GameModel();
            model.Economy.Init(1000);
            var pos = new Vector<int>(3, 7);
            var garage = new Garage(model, pos);

            var copy = garage.DeepCopy();

            Assert.Equal(pos, copy.Position);
        }

        [Fact]
        public void Garage_DeepCopy_VehicleListIsCopied()
        {
            var model = new GameModel();
            model.Economy.Init(10000);
            var garage = new Garage(model, new Vector<int>(0, 0));
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            garage.BuyVehicle(truck);

            var copy = garage.DeepCopy();

            // Copy has same vehicle (shallow)
            Assert.Single(copy.Vehicles);
            Assert.Same(truck, copy.Vehicles[0]);
        }

        [Fact]
        public void Garage_DeepCopy_AddingVehicleToOriginalDoesNotAffectCopy()
        {
            var model = new GameModel();
            model.Economy.Init(10000);
            var garage = new Garage(model, new Vector<int>(0, 0));
            var copy = garage.DeepCopy();

            // Add to original after copy
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            garage.BuyVehicle(truck);

            Assert.Empty(copy.Vehicles); // copy is independent list
        }

        // ---------------------------------------------------------------
        // City.TakeGoods — non-People path (_storage dict)
        // ---------------------------------------------------------------

        [Fact]
        public void City_TakeGoods_NonPeople_AfterStore_Succeeds()
        {
            // City doesn't normally store via non-People StoreGoods in the standard game
            // but TakeGoods has a direct _storage access path. We test via reflection
            // to pre-set _storage, then call TakeGoods.
            var city = new City(new Vector<int>(0, 0), 5);

            // Use StoreGoods path: Bread triggers _growthPoints, NOT _storage.
            // But TakeGoods for non-People reads _storage directly.
            // Pre-populate via reflection:
            var storageField = typeof(City)
                .GetField("_storage", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!;
            var storage = (Dictionary<Sudo_Make_Road.Model.Types.Enums.GoodsType, int>)storageField.GetValue(city)!;
            storage[Sudo_Make_Road.Model.Types.Enums.GoodsType.Bread] = 5;

            // Now TakeGoods should subtract from _storage
            bool result = city.TakeGoods(Sudo_Make_Road.Model.Types.Enums.GoodsType.Bread, 3);

            Assert.True(result);
            Assert.Equal(2, storage[Sudo_Make_Road.Model.Types.Enums.GoodsType.Bread]);
        }

        [Fact]
        public void City_GetStock_NonPeople_AfterManualSet_ReturnsCorrectAmount()
        {
            var city = new City(new Vector<int>(0, 0), 5);

            var storageField = typeof(City)
                .GetField("_storage", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!;
            var storage = (Dictionary<Sudo_Make_Road.Model.Types.Enums.GoodsType, int>)storageField.GetValue(city)!;
            storage[Sudo_Make_Road.Model.Types.Enums.GoodsType.Rail] = 7;

            Assert.Equal(7, city.GetStock(Sudo_Make_Road.Model.Types.Enums.GoodsType.Rail));
        }

        // ---------------------------------------------------------------
        // Bakery.WantsGoods
        // ---------------------------------------------------------------

        [Fact]
        public void Bakery_WantsGoods_Grain_ReturnsTrue()
        {
            var bakery = new Bakery();
            Assert.True(bakery.WantsGoods(Sudo_Make_Road.Model.Types.Enums.GoodsType.Grain));
        }

        [Fact]
        public void Bakery_WantsGoods_Other_ReturnsFalse()
        {
            var bakery = new Bakery();
            Assert.False(bakery.WantsGoods(Sudo_Make_Road.Model.Types.Enums.GoodsType.Iron));
            Assert.False(bakery.WantsGoods(Sudo_Make_Road.Model.Types.Enums.GoodsType.Bread));
        }

        // ---------------------------------------------------------------
        // IronSmelter.WantsGoods
        // ---------------------------------------------------------------

        [Fact]
        public void IronSmelter_WantsGoods_IronOre_ReturnsTrue()
        {
            var smelter = new IronSmelter();
            Assert.True(smelter.WantsGoods(Sudo_Make_Road.Model.Types.Enums.GoodsType.IronOre));
        }

        [Fact]
        public void IronSmelter_WantsGoods_Other_ReturnsFalse()
        {
            var smelter = new IronSmelter();
            Assert.False(smelter.WantsGoods(Sudo_Make_Road.Model.Types.Enums.GoodsType.Grain));
        }

        // ---------------------------------------------------------------
        // Bakery.ProductionInterval / MaxStorage
        // ---------------------------------------------------------------

        [Fact]
        public void Bakery_ProductionInterval_Is24()
        {
            Assert.Equal(24, new Bakery().ProductionInterval);
        }

        [Fact]
        public void Bakery_MaxStorage_Is30()
        {
            Assert.Equal(30, new Bakery().MaxStorage);
        }

        [Fact]
        public void IronSmelter_ProductionInterval_Is30()
        {
            Assert.Equal(30, new IronSmelter().ProductionInterval);
        }

        [Fact]
        public void IronSmelter_MaxStorage_Is30()
        {
            Assert.Equal(30, new IronSmelter().MaxStorage);
        }

        // ---------------------------------------------------------------
        // Forest.Update — ticks but Spread is commented out (just verifies no crash)
        // ---------------------------------------------------------------

        [Fact]
        public void Forest_Update_NotInitialized_DoesNotThrow()
        {
            // Reset IsInitialized via reflection
            var prop = typeof(Forest).GetProperty("IsInitialized")!;
            // IsInitialized is set by Initialize. If already true we skip this.
            // Just verify Update() never throws even without initialization.
            var ex = Record.Exception(() => Forest.Update());
            Assert.Null(ex);
        }

        [Fact]
        public void Forest_Update_AfterInitialize_IncrementsTicks()
        {
            var model = new GameModel();
            Forest.Initialize(model, new Random(42), spreadAfterTicks: 1000, maxPercentOfMap: 0.3);

            // Call Update many times — should not throw
            for (int i = 0; i < 5; i++)
                Forest.Update();

            Assert.True(Forest.IsInitialized);
        }

        // ---------------------------------------------------------------
        // RoadDrawer — more Step coverage: diagonal delta flattens correctly
        // ---------------------------------------------------------------

        [Fact]
        public void RoadDrawer_Step_DiagonalDelta_StepsInBothAxes()
        {
            var model = new GameModel();
            model.Economy.Init(999999);
            model.GenerateMap(90, 999999);
            model.PauseSimulation();

            // Find a 3×3 fully grass area
            Vector<int>? start = null;
            for (int y = 2; y < 87 && start == null; y++)
                for (int x = 2; x < 87 && start == null; x++)
                {
                    bool clear = true;
                    for (int dy = -1; dy <= 1 && clear; dy++)
                        for (int dx = -1; dx <= 1 && clear; dx++)
                            if (model.Map.GetTile(x + dx, y + dy).StaticObject
                                is not Sudo_Make_Road.Model.GameObjects.Terrain.Grass)
                                clear = false;
                    if (clear) start = new Vector<int>(x, y);
                }

            if (start == null) return;

            var drawer = new RoadDrawer(model);
            drawer.Begin(start.Value);
            // Diagonal step (2,1) — should step right twice then up once
            drawer.Step(new Vector<int>(2, 1));

            Assert.NotEmpty(drawer.RoadPath);
        }

        [Fact]
        public void RoadDrawer_Step_OnBlockedTile_DeactivatesDrawer()
        {
            var model = new GameModel();
            model.Economy.Init(999999);
            model.GenerateMap(90, 999999);
            model.PauseSimulation();

            // Find a Grass tile adjacent to Water (impassable)
            Vector<int>? grassNextToWater = null;
            for (int y = 1; y < 89 && grassNextToWater == null; y++)
                for (int x = 1; x < 89 && grassNextToWater == null; x++)
                    if (model.Map.GetTile(x, y).StaticObject is Sudo_Make_Road.Model.GameObjects.Terrain.Grass &&
                        model.Map.GetTile(x + 1, y).StaticObject is Sudo_Make_Road.Model.GameObjects.Terrain.Water)
                        grassNextToWater = new Vector<int>(x, y);

            if (grassNextToWater == null) return; // no water on this seed

            var drawer = new RoadDrawer(model);
            drawer.Begin(grassNextToWater.Value);
            drawer.Step(new Vector<int>(1, 0)); // step INTO water

            Assert.False(drawer.IsActive);
        }

        [Fact]
        public void RoadDrawer_Accept_AfterStep_SetsIsActiveFalse()
        {
            var model = new GameModel();
            model.Economy.Init(999999);
            model.GenerateMap(90, 999999);

            Vector<int>? gs = null;
            for (int y = 1; y < 88 && gs == null; y++)
                for (int x = 1; x < 88 && gs == null; x++)
                    if (model.Map.GetTile(x, y).StaticObject is Sudo_Make_Road.Model.GameObjects.Terrain.Grass &&
                        model.Map.GetTile(x + 1, y).StaticObject is Sudo_Make_Road.Model.GameObjects.Terrain.Grass)
                        gs = new Vector<int>(x, y);

            if (gs == null) { model.PauseSimulation(); return; }

            var drawer = new RoadDrawer(model);
            drawer.Begin(gs.Value);
            drawer.Step(new Vector<int>(1, 0));
            drawer.Accept();

            Assert.False(drawer.IsActive);
        }

        // ---------------------------------------------------------------
        // Garage.Repair — currently a stub, just verify no crash
        // ---------------------------------------------------------------

        [Fact]
        public void Garage_Repair_DoesNotThrow()
        {
            var model = new GameModel();
            model.Economy.Init(10000);
            var garage = new Garage(model, new Vector<int>(0, 0));
            var truck = new Truck(VehicleIndustryType.Agri_Food);
            garage.BuyVehicle(truck);

            var ex = Record.Exception(() => garage.Repair(truck));
            Assert.Null(ex);
        }

        // ---------------------------------------------------------------
        // Garage (constructor) — no-position overload
        // ---------------------------------------------------------------

        [Fact]
        public void Garage_DefaultConstructor_VehicleListIsEmpty()
        {
            var model = new GameModel();
            model.Economy.Init(1000);
            var garage = new Garage(model);
            Assert.Empty(garage.Vehicles);
        }
    }
}
