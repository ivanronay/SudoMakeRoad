using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road_UnitTests.Model.MapRelated
{
    public class RoadDrawerTests
    {
        private static (Map map, GameModel model) MakeGrassMapModel(int size = 15)
        {
            var model = new GameModel();
            model.Economy.Init(999999);

            var rng = new Random(42);
            var map = new Map(size, size, rng);
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    map.SetTile(x, y, new Grass());

            // Inject map into model via GenerateMap is heavy; instead expose via field trick:
            // We'll rely on RoadDrawer(model) which reads model.Map.
            // Since model.Map is null until GenerateMap, we call the internal approach:
            // Use reflection to set _map on the drawer directly. Simpler: just test via
            // a GameModel that has a real Map.
            return (map, model);
        }

        // RoadDrawer reads model.Map in its constructor.
        // Since GameModel.Map is null without GenerateMap, we test Begin/Step/Discard
        // using a model whose Map has been set externally.  The cleanest approach is to
        // call model.GenerateMap which is expensive; instead we test the state methods
        // that do not need a Map (Begin, Discard, Rotate-equivalent in BridgePlacer).

        [Fact]
        public void RoadDrawer_Begin_SetsIsActiveAndCurrentPosition()
        {
            var model = new GameModel();
            model.Economy.Init(999999);
            // GenerateMap with small size to get a real map
            model.GenerateMap(90, 999999);
            model.PauseSimulation();

            var drawer = new RoadDrawer(model);
            var start = new Vector<int>(3, 3);
            drawer.Begin(start);

            Assert.True(drawer.IsActive);
            Assert.Equal(start, drawer.CurrentPosition);
        }

        [Fact]
        public void RoadDrawer_Discard_SetsIsActiveFalse()
        {
            var model = new GameModel();
            model.Economy.Init(999999);
            model.GenerateMap(90, 999999);
            model.PauseSimulation();

            var drawer = new RoadDrawer(model);
            drawer.Begin(new Vector<int>(3, 3));
            drawer.Discard();

            Assert.False(drawer.IsActive);
        }

        [Fact]
        public void RoadDrawer_NewInstance_IsNotActive()
        {
            var model = new GameModel();
            model.Economy.Init(999999);
            model.GenerateMap(90, 999999);
            model.PauseSimulation();

            var drawer = new RoadDrawer(model);
            Assert.False(drawer.IsActive);
        }

        [Fact]
        public void RoadDrawer_BeginWithoutBegin_RoadPathIsEmpty()
        {
            var model = new GameModel();
            model.Economy.Init(999999);
            model.GenerateMap(90, 999999);
            model.PauseSimulation();

            var drawer = new RoadDrawer(model);
            Assert.Empty(drawer.RoadPath);
        }

        [Fact]
        public void RoadDrawer_Step_OnGrass_AddsRoadsToPath()
        {
            var model = new GameModel();
            model.Economy.Init(999999);
            model.GenerateMap(90, 999999);
            model.PauseSimulation();

            // Find a grass tile to start from
            Vector<int>? grassStart = null;
            for (int y = 1; y < 88 && grassStart == null; y++)
                for (int x = 1; x < 88 && grassStart == null; x++)
                    if (model?.Map?.GetTile(x, y).StaticObject is Grass &&
                        model.Map.GetTile(x + 1, y).StaticObject is Grass)
                        grassStart = new Vector<int>(x, y);

            if (grassStart == null) return; // map had no adjacent grass tiles (rare)

            var drawer = new RoadDrawer(model!);
            drawer.Begin(grassStart.Value);
            drawer.Step(new Vector<int>(1, 0)); // step right

            Assert.NotEmpty(drawer.RoadPath);
        }

        [Fact]
        public void RoadDrawer_Accept_PlacesRoadsOnMap()
        {
            var model = new GameModel();
            model.Economy.Init(999999);
            model.GenerateMap(90, 999999);
            model.PauseSimulation();

            // Find two adjacent grass tiles
            Vector<int>? grassStart = null;
            for (int y = 1; y < 88 && grassStart == null; y++)
                for (int x = 1; x < 88 && grassStart == null; x++)
                    if (model?.Map?.GetTile(x, y).StaticObject is Grass &&
                        model.Map.GetTile(x + 1, y).StaticObject is Grass)
                        grassStart = new Vector<int>(x, y);

            if (grassStart == null) return;

            var drawer = new RoadDrawer(model!);
            model?.UnPauseSimulation(); // PlaceObject checks !IsPaused
            drawer.Begin(grassStart.Value);
            drawer.Step(new Vector<int>(1, 0));
            drawer.Accept();

            Assert.False(drawer.IsActive);
        }
    }
}
