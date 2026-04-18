using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Buildings
{
    /// <summary>
    /// Tests for Garage placement / removal logic that require an actual Map.
    /// </summary>
    public class GaragePlacementTests
    {
        // All-grass map with a road placed at (5,6) — directly south of (5,5).
        private static Map MakeMapWithRoad()
        {
            var map = new Map(20, 20, new Random(42));
            for (int y = 0; y < 20; y++)
                for (int x = 0; x < 20; x++)
                    map.SetTile(x, y, new Grass());

            map.SetTile(5, 6, new Road(Connection.UP, new Vector<int>(5, 6)));
            return map;
        }

        private static GameModel MakeModel()
        {
            var model = new GameModel();
            model.Economy.Init(999999);
            return model;
        }

        // ---------------------------------------------------------------
        // CanPlaceOn
        // ---------------------------------------------------------------

        [Fact]
        public void CanPlaceOn_GrassAdjacentToRoad_ReturnsTrue()
        {
            var (model, map) = (MakeModel(), MakeMapWithRoad());
            var garage = new Garage(model);

            // (5,5) is Grass, road is at (5,6)
            bool result = garage.CanPlaceOn(new Vector<int>(5, 5), map);

            Assert.True(result);
        }

        [Fact]
        public void CanPlaceOn_GrassWithNoAdjacentRoad_ReturnsFalse()
        {
            var (model, map) = (MakeModel(), MakeMapWithRoad());
            var garage = new Garage(model);

            // (1,1) is Grass with no road neighbours
            bool result = garage.CanPlaceOn(new Vector<int>(1, 1), map);

            Assert.False(result);
        }

        [Fact]
        public void CanPlaceOn_NonGrassTile_ReturnsFalse()
        {
            var (model, map) = (MakeModel(), MakeMapWithRoad());
            var garage = new Garage(model);

            // (5,6) is a Road, not Grass
            bool result = garage.CanPlaceOn(new Vector<int>(5, 6), map);

            Assert.False(result);
        }

        // ---------------------------------------------------------------
        // PlaceOn
        // ---------------------------------------------------------------

        [Fact]
        public void PlaceOn_SetsTileOnMap()
        {
            var (model, map) = (MakeModel(), MakeMapWithRoad());
            var garage = new Garage(model);

            garage.PlaceOn(new Vector<int>(5, 5), map);

            Assert.IsType<Garage>(map.GetTile(5, 5).StaticObject);
        }

        [Fact]
        public void PlaceOn_ConnectsAdjacentRoadToGarage()
        {
            var (model, map) = (MakeModel(), MakeMapWithRoad());
            var garage = new Garage(model);

            garage.PlaceOn(new Vector<int>(5, 5), map);

            // The road at (5,6) should now connect UP toward (5,5)
            var road = map.GetTile(5, 6).StaticObject as Road;
            Assert.NotNull(road);
            Assert.True(road.Connections.HasFlag(Connection.UP));
        }

        // ---------------------------------------------------------------
        // RemoveFrom
        // ---------------------------------------------------------------

        [Fact]
        public void RemoveFrom_ReplacesTileWithGrass()
        {
            var (model, map) = (MakeModel(), MakeMapWithRoad());
            var garage = new Garage(model);
            garage.PlaceOn(new Vector<int>(5, 5), map);

            garage.RemoveFrom(new Vector<int>(5, 5), map);

            Assert.IsType<Grass>(map.GetTile(5, 5).StaticObject);
        }
    }
}
