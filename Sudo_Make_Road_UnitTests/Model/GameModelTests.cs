using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.GameObjects.Vehicles;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road_UnitTests.Model
{
    public class GameModelTests
    {
        // ---------------------------------------------------------------
        // Pause / UnPause
        // ---------------------------------------------------------------

        [Fact]
        public void NewGameModel_IsNotPaused()
        {
            var model = new GameModel();
            Assert.False(model.IsPaused);
        }

        [Fact]
        public void PauseSimulation_SetsPausedTrue()
        {
            var model = new GameModel();
            model.PauseSimulation();
            Assert.True(model.IsPaused);
        }

        [Fact]
        public void UnPauseSimulation_SetsPausedFalse()
        {
            var model = new GameModel();
            model.PauseSimulation();
            model.UnPauseSimulation();
            Assert.False(model.IsPaused);
        }

        [Fact]
        public void StartSimulation_SetsPausedFalse()
        {
            var model = new GameModel();
            model.PauseSimulation();
            model.StartSimulation();
            Assert.False(model.IsPaused);
            model.PauseSimulation(); // clean up timer
        }

        // ---------------------------------------------------------------
        // GameSpeed / Time Control
        // ---------------------------------------------------------------

        [Fact]
        public void SetSpeed_ChangesTimerInterval_And_CurrentSpeed()
        {
            var model = new GameModel();
            
            // Test Normal (slider=1 -> multiplier=1 -> 16ms)
            model.SetSpeed(1.0);
            Assert.Equal(1.0, model.SpeedMultiplier);
            Assert.Equal(16.0, model.Timer.Interval);
            Assert.False(model.IsPaused);

            // Test Fast (slider=2 -> multiplier=2 -> 8ms)
            model.SetSpeed(2.0);
            Assert.Equal(2.0, model.SpeedMultiplier);
            Assert.Equal(8.0, model.Timer.Interval);
            Assert.False(model.IsPaused);

            // Test VeryFast (slider=3 -> multiplier=4 -> 4ms)
            model.SetSpeed(3.0);
            Assert.Equal(4.0, model.SpeedMultiplier);
            Assert.Equal(4.0, model.Timer.Interval);
            Assert.False(model.IsPaused);

            // Test Pause (slider=0 -> Timer stopped)
            model.SetSpeed(0.0);
            Assert.Equal(0.0, model.SpeedMultiplier);
            Assert.True(model.IsPaused);
            Assert.False(model.Timer.Enabled);
        }

        [Fact]
        public void UnPauseSimulation_RestoresPreviousSpeed()
        {
            var model = new GameModel();
            
            // Set speed to Fast
            model.SetSpeed(2.0);
            Assert.Equal(2.0, model.SpeedMultiplier);

            // Pause
            model.PauseSimulation();
            Assert.Equal(0.0, model.SpeedMultiplier);

            // Unpause - should restore to Fast
            model.UnPauseSimulation();
            Assert.Equal(2.0, model.SpeedMultiplier);
            Assert.Equal(8.0, model.Timer.Interval);
        }

        // ---------------------------------------------------------------
        // Economy initialisation
        // ---------------------------------------------------------------

        [Fact]
        public void NewGameModel_Economy_IsNotNull()
        {
            var model = new GameModel();
            Assert.NotNull(model.Economy);
        }

        [Fact]
        public void Economy_Init_SetsBalance()
        {
            var model = new GameModel();
            model.Economy.Init(2500);
            Assert.Equal(2500, model.Economy.CurrentBalance);
        }

        // ---------------------------------------------------------------
        // SpawnVehicle
        // ---------------------------------------------------------------

        [Fact]
        public void SpawnVehicle_WhenNotPaused_AddsToVehicleList()
        {
            var model = new GameModel();
            model.Economy.Init(10000);
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);

            bool result = model.SpawnVehicle(truck);

            Assert.True(result);
            Assert.Contains(truck, model.Vehicles);
        }

        [Fact]
        public void SpawnVehicle_WhenNotPaused_DeductsPrice()
        {
            var model = new GameModel();
            model.Economy.Init(10000);
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            int price = truck.ActualPrice();

            model.SpawnVehicle(truck);

            Assert.Equal(10000 - price, model.Economy.CurrentBalance);
        }

        [Fact]
        public void SpawnVehicle_WhenPaused_ReturnsFalse()
        {
            var model = new GameModel();
            model.Economy.Init(10000);
            model.PauseSimulation();
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);

            bool result = model.SpawnVehicle(truck);

            Assert.False(result);
            Assert.DoesNotContain(truck, model.Vehicles);
        }

        [Fact]
        public void SpawnVehicle_WhenPaused_DoesNotDeductPrice()
        {
            var model = new GameModel();
            model.Economy.Init(10000);
            model.PauseSimulation();
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);

            model.SpawnVehicle(truck);

            Assert.Equal(10000, model.Economy.CurrentBalance);
        }

        [Fact]
        public void SpawnVehicle_MultipleVehicles_AllInList()
        {
            var model = new GameModel();
            model.Economy.Init(100000);
            var t1 = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            var t2 = new MetallurgyTruck(VehicleIndustryType.Metallurgy);

            model.SpawnVehicle(t1);
            model.SpawnVehicle(t2);

            Assert.Equal(2, model.Vehicles.Count);
        }

        // ---------------------------------------------------------------
        // TryRepairVehicle
        // ---------------------------------------------------------------

        [Fact]
        public void TryRepairVehicle_SufficientFunds_RepairsAndDeducts()
        {
            var model = new GameModel();
            model.Economy.Init(5000);
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            truck.DegradateCondition(40.0); // damage=40, cost=200

            bool ok = model.TryRepairVehicle(truck);

            Assert.True(ok);
            Assert.Equal(100.0, truck.Condition);
            Assert.Equal(4800, model.Economy.CurrentBalance);
        }

        [Fact]
        public void TryRepairVehicle_InsufficientFunds_DoesNotRepair()
        {
            var model = new GameModel();
            model.Economy.Init(50);
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            truck.DegradateCondition(40.0); // cost=200, but only 50 in balance

            bool ok = model.TryRepairVehicle(truck);

            Assert.False(ok);
            Assert.Equal(60.0, truck.Condition); // unchanged
        }

        [Fact]
        public void TryRepairVehicle_FullCondition_ReturnsFalse()
        {
            var model = new GameModel();
            model.Economy.Init(5000);
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food); // 100%

            bool ok = model.TryRepairVehicle(truck);

            Assert.False(ok);
            Assert.Equal(5000, model.Economy.CurrentBalance); // nothing spent
        }

        // ---------------------------------------------------------------
        // PlaceObject – null / paused guard paths (no Map needed)
        // ---------------------------------------------------------------

        [Fact]
        public void PlaceObject_WhenPaused_ReturnsFalse()
        {
            var model = new GameModel();
            model.Economy.Init(1000);
            model.PauseSimulation();

            // Road is IPlaceable; we don't need a real map since the guard fires first
            var road = new Road(Connection.NONE);
            bool result = model.PlaceObject(road, new Vector<int>(0, 0));

            Assert.False(result);
        }

        [Fact]
        public void PlaceObject_MapIsNull_ReturnsFalse()
        {
            // Fresh model — Map is null until GenerateMap is called
            var model = new GameModel();
            model.Economy.Init(1000);

            var road = new Road(Connection.NONE);
            bool result = model.PlaceObject(road, new Vector<int>(0, 0));

            Assert.False(result);
        }

        // ---------------------------------------------------------------
        // MaxTickInDebts default
        // ---------------------------------------------------------------

        [Fact]
        public void MaxTickInDebts_DefaultIsTen()
        {
            var model = new GameModel();
            Assert.Equal(10, model.MaxTickInDebts);
        }

        // ---------------------------------------------------------------
        // Vehicles / Stations initial state
        // ---------------------------------------------------------------

        [Fact]
        public void NewGameModel_VehicleList_IsEmpty()
        {
            var model = new GameModel();
            Assert.Empty(model.Vehicles);
        }

        [Fact]
        public void NewGameModel_StationList_IsEmpty()
        {
            var model = new GameModel();
            Assert.Empty(model.Stations);
        }

        // ---------------------------------------------------------------
        // MapGenerated event (GenerateMap)
        // ---------------------------------------------------------------

        [Fact]
        public void GenerateMap_FiresMapGeneratedEvent()
        {
            var model = new GameModel();
            model.Economy.Init(10000);
            bool fired = false;
            model.MapGenerated += (_, _) => fired = true;

            model.GenerateMap(90, 10000);
            model.PauseSimulation();

            Assert.True(fired);
        }

        [Fact]
        public void GenerateMap_CreatesMap()
        {
            var model = new GameModel();
            model.Economy.Init(10000);

            model.GenerateMap(90, 10000);
            model.PauseSimulation();

            Assert.NotNull(model.Map);
        }

        // ---------------------------------------------------------------
        // RemoveObject – guard paths
        // ---------------------------------------------------------------

        [Fact]
        public void RemoveObject_WhenPaused_DoesNothing()
        {
            var model = new GameModel();
            model.Economy.Init(10000);
            model.GenerateMap(90, 10000);
            model.PauseSimulation();

            // Use a Road (IRemovable) placed on the map
            var road = new Road(Connection.NONE, new Vector<int>(3, 3), isLocked: false);
            // Try to remove — should be a no-op because IsPaused
            model.RemoveObject(road, new Vector<int>(3, 3));

            Assert.Equal(10000, model.Economy.CurrentBalance); // nothing spent
        }

        [Fact]
        public void RemoveObject_MapIsNull_DoesNothing()
        {
            // Map is null on a fresh model
            var model = new GameModel();
            model.Economy.Init(10000);

            var road = new Road(Connection.NONE);
            model.RemoveObject(road, new Vector<int>(3, 3));

            Assert.Equal(10000, model.Economy.CurrentBalance);
        }

        [Fact]
        public void RemoveObject_LockedObject_DoesNothing()
        {
            var model = new GameModel();
            model.Economy.Init(10000);
            model.GenerateMap(90, 10000);
            // model starts unpaused after GenerateMap

            // A locked road cannot be removed
            var lockedRoad = new Road(Connection.NONE, new Vector<int>(3, 3), isLocked: true);
            model.RemoveObject(lockedRoad, new Vector<int>(3, 3));

            Assert.Equal(10000, model.Economy.CurrentBalance); // nothing spent
            model.PauseSimulation();
        }

        // ---------------------------------------------------------------
        // PlaceObject on a real Map
        // ---------------------------------------------------------------

        [Fact]
        public void PlaceObject_OnRealMap_WhenPlaceable_ReturnsTrue()
        {
            var model = new GameModel();
            model.Economy.Init(99999);
            model.GenerateMap(90, 99999);
            // model is running; find a Grass tile and place a Road
            var map = model.Map;
            Vector<int>? grassPos = null;
            for (int y = 0; y < 90 && grassPos == null; y++)
                for (int x = 0; x < 90 && grassPos == null; x++)
                    if (map.GetTile(x, y).StaticObject is Sudo_Make_Road.Model.GameObjects.Terrain.Grass)
                        grassPos = new Vector<int>(x, y);

            if (grassPos == null) { model.PauseSimulation(); return; }

            var road = new Road(Connection.NONE);
            bool placed = model.PlaceObject(road, grassPos.Value);

            Assert.True(placed);
            model.PauseSimulation();
        }

        // ---------------------------------------------------------------
        // RemoveObject – happy path: unlocked object is removed and costs money
        // ---------------------------------------------------------------

        [Fact]
        public void RemoveObject_UnlockedRoad_SpendsCostOfRemoval()
        {
            var model = new GameModel();
            model.Economy.Init(99999);
            model.GenerateMap(90, 99999);
            var map = model.Map;

            // Find a Grass tile and place a Road there so we have something removable
            Vector<int>? grassPos = null;
            for (int y = 0; y < 90 && grassPos == null; y++)
                for (int x = 0; x < 90 && grassPos == null; x++)
                    if (map.GetTile(x, y).StaticObject is Sudo_Make_Road.Model.GameObjects.Terrain.Grass)
                        grassPos = new Vector<int>(x, y);

            if (grassPos == null) { model.PauseSimulation(); return; }

            var road = new Road(Connection.NONE, grassPos.Value, isLocked: false);
            model.PlaceObject(road, grassPos.Value);
            int balanceAfterPlace = model.Economy.CurrentBalance;

            model.RemoveObject(road, grassPos.Value);

            // Road.CostOfRemoval is an explicit IRemovable implementation, always returns 5
            const int roadRemovalCost = 5;
            Assert.Equal(balanceAfterPlace - roadRemovalCost, model.Economy.CurrentBalance);
            model.PauseSimulation();
        }

        [Fact]
        public void RemoveObject_UnlockedRoad_ReplacesTileWithGrass()
        {
            var model = new GameModel();
            model.Economy.Init(99999);
            model.GenerateMap(90, 99999);
            var map = model.Map;

            Vector<int>? grassPos = null;
            for (int y = 0; y < 90 && grassPos == null; y++)
                for (int x = 0; x < 90 && grassPos == null; x++)
                    if (map.GetTile(x, y).StaticObject is Sudo_Make_Road.Model.GameObjects.Terrain.Grass)
                        grassPos = new Vector<int>(x, y);

            if (grassPos == null) { model.PauseSimulation(); return; }

            var road = new Road(Connection.NONE, grassPos.Value, isLocked: false);
            model.PlaceObject(road, grassPos.Value);
            model.RemoveObject(road, grassPos.Value);

            Assert.IsType<Sudo_Make_Road.Model.GameObjects.Terrain.Grass>(
                map.GetTile(grassPos.Value).StaticObject);
            model.PauseSimulation();
        }

        // ---------------------------------------------------------------
        // PlaceObject with a Station — Initialize is called automatically
        // ---------------------------------------------------------------

        [Fact]
        public void PlaceObject_Station_InitializesEconomyReference()
        {
            var model = new GameModel();
            model.Economy.Init(99999);
            model.GenerateMap(90, 99999);
            var map = model.Map;

            // Find a City on the map and a Grass tile adjacent to it
            Vector<int>? stationPos = null;
            foreach (var structure in map.Structures)
            {
                if (structure is not Sudo_Make_Road.Model.GameObjects.Buildings.City) continue;
                foreach (var n in Station.GetNeighbourPositions(structure.Position))
                {
                    if (!map.OutOfBounds(n) &&
                        map.GetTile(n).StaticObject is Sudo_Make_Road.Model.GameObjects.Terrain.Grass)
                    {
                        stationPos = n;
                        break;
                    }
                }
                if (stationPos != null) break;
            }

            if (stationPos == null) { model.PauseSimulation(); return; }

            var station = new Station();
            bool placed = model.PlaceObject(station, stationPos.Value);

            Assert.True(placed);
            // After placement GameModel calls station.Initialize(boundStructure, Economy).
            // Verify BoundStructure was wired up (non-null) — proves Initialize ran.
            Assert.NotNull(station.BoundStructure);
            model.PauseSimulation();
        }

        // ---------------------------------------------------------------
        // GameOver event
        // ---------------------------------------------------------------

        [Fact]
        public void GameOver_FiredAfterMaxTicksInDebt()
        {
            // The timer fires every 16 ms; we need MaxTickInDebts (10) ticks below 0.
            // This test manipulates economy to go negative then waits for the event.
            var model = new GameModel();
            model.Economy.Init(0);
            model.GenerateMap(90, 0);

            bool gameOverFired = false;
            model.GameOver += (_, _) => gameOverFired = true;

            // Balance is 0 after GenerateMap (GenerateMap re-inits economy internally,
            // so we push it negative manually right after).
            model.Economy.Spend(1); // balance = -1

            // Wait enough wall-clock time for MaxTickInDebts timer ticks to elapse.
            // Timer interval = 16 ms; 10 ticks = 160 ms. Give it 500 ms headroom.
            var deadline = DateTime.UtcNow.AddMilliseconds(500);
            while (!gameOverFired && DateTime.UtcNow < deadline)
                Thread.Sleep(20);

            Assert.True(gameOverFired);
            // Simulation should auto-pause after game over
            Assert.True(model.IsPaused);
        }

        [Fact]
        public void GameOver_NotFiredWhileSolvent()
        {
            var model = new GameModel();
            model.Economy.Init(9999);
            model.GenerateMap(90, 9999);

            bool gameOverFired = false;
            model.GameOver += (_, _) => gameOverFired = true;

            // Just wait a moment — balance stays positive so no game over
            Thread.Sleep(100);

            Assert.False(gameOverFired);
            model.PauseSimulation();
        }
    }
}
