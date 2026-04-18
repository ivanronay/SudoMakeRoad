using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Buildings
{
    /// <summary>
    /// Tests for Station.CanPlaceOn and Station.PlaceOn that require a real Map
    /// with a City or IndustrialBuilding neighbour.
    /// </summary>
    public class StationPlacementTests
    {
        // Build a flat-grass 20x20 map.
        private static Map MakeFlatMap()
        {
            var map = new Map(20, 20, new Random(42));
            for (int y = 0; y < 20; y++)
                for (int x = 0; x < 20; x++)
                    map.SetTile(x, y, new Grass());
            return map;
        }

        // ---------------------------------------------------------------
        // CanPlaceOn
        // ---------------------------------------------------------------

        [Fact]
        public void CanPlaceOn_GrassAdjacentToCity_ReturnsTrue()
        {
            var map = MakeFlatMap();
            // Place a City at (5,5); candidate tile is (5,4) — directly above it
            var city = new City(new Vector<int>(5, 5), 5);
            map.SetTile(5, 5, city);

            var station = new Station();
            bool result = station.CanPlaceOn(new Vector<int>(5, 4), map);

            Assert.True(result);
        }

        [Fact]
        public void CanPlaceOn_GrassAdjacentToIndustrialBuilding_ReturnsTrue()
        {
            var map = MakeFlatMap();
            var farm = new Farm(new Vector<int>(5, 5));
            map.SetTile(5, 5, farm);

            var station = new Station();
            bool result = station.CanPlaceOn(new Vector<int>(5, 4), map);

            Assert.True(result);
        }

        [Fact]
        public void CanPlaceOn_GrassNotAdjacentToStructure_ReturnsFalse()
        {
            var map = MakeFlatMap();
            // No city or industry near (1,1)
            var station = new Station();
            bool result = station.CanPlaceOn(new Vector<int>(1, 1), map);

            Assert.False(result);
        }

        [Fact]
        public void CanPlaceOn_NonGrassTile_ReturnsFalse()
        {
            var map = MakeFlatMap();
            var city = new City(new Vector<int>(5, 5), 5);
            map.SetTile(5, 5, city);
            // Candidate position is the city tile itself — not Grass
            var station = new Station();
            bool result = station.CanPlaceOn(new Vector<int>(5, 5), map);

            Assert.False(result);
        }

        [Fact]
        public void CanPlaceOn_OutOfBounds_ReturnsFalse()
        {
            var map = MakeFlatMap();
            var station = new Station();
            bool result = station.CanPlaceOn(new Vector<int>(-1, -1), map);

            Assert.False(result);
        }

        // ---------------------------------------------------------------
        // PlaceOn
        // ---------------------------------------------------------------

        [Fact]
        public void PlaceOn_SetsTileOnMap()
        {
            var map = MakeFlatMap();
            var city = new City(new Vector<int>(5, 5), 5);
            map.SetTile(5, 5, city);

            var station = new Station();
            station.PlaceOn(new Vector<int>(5, 4), map);

            Assert.IsType<Station>(map.GetTile(5, 4).StaticObject);
        }

        [Fact]
        public void PlaceOn_BindsAdjacentStructure()
        {
            var map = MakeFlatMap();
            var city = new City(new Vector<int>(5, 5), 5);
            map.SetTile(5, 5, city);

            var station = new Station();
            station.PlaceOn(new Vector<int>(5, 4), map);

            // BoundStructure should be the city
            Assert.Same(city, station.BoundStructure);
        }

        [Fact]
        public void PlaceOn_SetsPositionOnStation()
        {
            var map = MakeFlatMap();
            var city = new City(new Vector<int>(5, 5), 5);
            map.SetTile(5, 5, city);

            var station = new Station();
            var expectedPos = new Vector<int>(5, 4);
            station.PlaceOn(expectedPos, map);

            Assert.Equal(expectedPos, station.Position);
        }
    }
}
