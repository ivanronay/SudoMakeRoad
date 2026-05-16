using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road_UnitTests.Model.MapRelated
{
    public class BridgePlacerTests
    {
        private static GameModel CreateModelWithPreparedMap()
        {
            var model = new GameModel();
            model.GenerateMap(20, 10_000);
            model.PauseSimulation();

            for (int y = 0; y < 20; y++)
                for (int x = 0; x < 20; x++)
                    model?.Map?.SetTile(x, y, new Grass());

            for (int x = 5; x <= 8; x++)
                model?.Map?.SetTile(x, 10, new Water());

            return model!;
        }

        [Fact]
        public void CalculateTiles_OnWater_PlansBridgeTiles()
        {
            var model = CreateModelWithPreparedMap();
            var placer = new BridgePlacer(model);

            placer.CalculateTiles(new Vector<int>(6, 10));

            Assert.NotEmpty(placer.PlannedBridgeTiles);
            Assert.All(placer.PlannedBridgeTiles, p => Assert.Equal(10, p.y));
        }

        [Fact]
        public void Rotate_ClearsPlannedTiles_AndTogglesOrientation()
        {
            var model = CreateModelWithPreparedMap();
            var placer = new BridgePlacer(model);
            placer.CalculateTiles(new Vector<int>(6, 10));

            placer.Rotate();

            Assert.Empty(placer.PlannedBridgeTiles);
            Assert.Equal(Orientation.VERTICAL, placer.Orientation);
        }

        [Fact]
        public void CalculateTiles_OnInvalidTile_ClearsPlan()
        {
            var model = CreateModelWithPreparedMap();
            var placer = new BridgePlacer(model);
            placer.CalculateTiles(new Vector<int>(6, 10));

            placer.CalculateTiles(new Vector<int>(0, 0));

            Assert.Empty(placer.PlannedBridgeTiles);
        }

        [Fact]
        public void Accept_WithValidPlan_PlacesBridgeAndClearsPlan()
        {
            var model = CreateModelWithPreparedMap();
            model.UnPauseSimulation();
            var placer = new BridgePlacer(model);
            placer.CalculateTiles(new Vector<int>(6, 10));

            var plannedTiles = placer.PlannedBridgeTiles.ToList();
            placer.Accept();
            model.PauseSimulation();

            Assert.Empty(placer.PlannedBridgeTiles);
            Assert.All(plannedTiles, tile => Assert.IsType<Bridge>(model?.Map?.GetTile(tile).StaticObject));
        }
    }
}
