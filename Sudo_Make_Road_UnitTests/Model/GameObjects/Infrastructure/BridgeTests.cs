using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Infrastructure
{
    public class BridgeTests
    {
        private static Map MakeMapWithWaterStrip(int size = 90, int waterStartX = 5, int waterEndX = 8)
        {
            var rng = new Random(42);
            var map = new Map(size, size, rng);
            // Overwrite everything to Grass first
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    map.SetTile(x, y, new Grass());
            // Carve a 3-tile horizontal water strip in row 10
            for (int x = waterStartX; x <= waterEndX; x++)
                map.SetTile(x, 10, new Water());
            return map;
        }

        // ---------------------------------------------------------------
        // Construction
        // ---------------------------------------------------------------

        [Fact]
        public void Bridge_WeakShort_HasCorrectProperties()
        {
            var bridge = new Bridge(BridgeType.WEAK_SHORT);
            Assert.Equal(4, bridge.Size);
            Assert.Equal(0.5, bridge.speedMultiplier);
            Assert.Equal(20, bridge.BaseCost);
        }

        [Fact]
        public void Bridge_StrongShort_HasCorrectProperties()
        {
            var bridge = new Bridge(BridgeType.STRONG_SHORT);
            Assert.Equal(4, bridge.Size);
            Assert.Equal(0.7, bridge.speedMultiplier);
            Assert.Equal(30, bridge.BaseCost);
        }

        [Fact]
        public void Bridge_StrongLong_HasCorrectProperties()
        {
            var bridge = new Bridge(BridgeType.STRONG_LONG);
            Assert.Equal(6, bridge.Size);
            Assert.Equal(1.0, bridge.speedMultiplier);
            Assert.Equal(50, bridge.BaseCost);
        }

        // ---------------------------------------------------------------
        // Rotate
        // ---------------------------------------------------------------

        [Fact]
        public void Rotate_TogglesOrientation()
        {
            var bridge = new Bridge(BridgeType.WEAK_SHORT, Orientation.HORIZONTAL);
            bridge.Rotate();
            Assert.Equal(Orientation.VERTICAL, bridge.Orientation);
        }

        [Fact]
        public void Rotate_TwiceMakesOriginal()
        {
            var bridge = new Bridge(BridgeType.WEAK_SHORT, Orientation.HORIZONTAL);
            bridge.Rotate();
            bridge.Rotate();
            Assert.Equal(Orientation.HORIZONTAL, bridge.Orientation);
        }

        // ---------------------------------------------------------------
        // CanPlaceOn
        // ---------------------------------------------------------------

        [Fact]
        public void CanPlaceOn_OnWaterThatFits_ReturnsTrue()
        {
            // 4-tile water strip (x=5..8), WeakShort size=4 — should fit
            var map = MakeMapWithWaterStrip(20, waterStartX: 5, waterEndX: 8);
            var bridge = new Bridge(BridgeType.WEAK_SHORT, Orientation.HORIZONTAL);
            Assert.True(bridge.CanPlaceOn(new Vector<int>(6, 10), map));
        }

        [Fact]
        public void CanPlaceOn_OnGrassTile_ReturnsFalse()
        {
            var map = MakeMapWithWaterStrip();
            var bridge = new Bridge(BridgeType.WEAK_SHORT, Orientation.HORIZONTAL);
            Assert.False(bridge.CanPlaceOn(new Vector<int>(3, 10), map)); // Grass tile
        }

        // ---------------------------------------------------------------
        // GetCoveredTiles
        // ---------------------------------------------------------------

        [Fact]
        public void GetCoveredTiles_OnGrass_ReturnsEmpty()
        {
            var map = MakeMapWithWaterStrip();
            var bridge = new Bridge(BridgeType.WEAK_SHORT, Orientation.HORIZONTAL);
            var tiles = bridge.GetCoveredTiles(new Vector<int>(3, 10), map); // Grass
            Assert.Empty(tiles);
        }

        [Fact]
        public void GetCoveredTiles_OnWater_ReturnsWaterTiles()
        {
            var map = MakeMapWithWaterStrip(20, waterStartX: 5, waterEndX: 7);
            var bridge = new Bridge(BridgeType.WEAK_SHORT, Orientation.HORIZONTAL);
            var tiles = bridge.GetCoveredTiles(new Vector<int>(6, 10), map);
            Assert.NotEmpty(tiles);
            Assert.All(tiles, t => Assert.True(t.y == 10));
        }

        // ---------------------------------------------------------------
        // CostOfPlacement
        // ---------------------------------------------------------------

        [Fact]
        public void CostOfPlacement_OnGrass_ReturnsZero()
        {
            var map = MakeMapWithWaterStrip();
            var bridge = new Bridge(BridgeType.WEAK_SHORT, Orientation.HORIZONTAL);
            // Water width on a Grass tile is 0 → cost = 0 * BaseCost
            Assert.Equal(0, bridge.CostOfPlacement(new Vector<int>(3, 10), map));
        }

        // ---------------------------------------------------------------
        // IsLocked default
        // ---------------------------------------------------------------

        [Fact]
        public void Bridge_IsLocked_DefaultFalse()
        {
            var bridge = new Bridge(BridgeType.WEAK_SHORT);
            Assert.False(bridge.IsLocked);
        }

        // ---------------------------------------------------------------
        // CostOfRemoval
        // ---------------------------------------------------------------

        [Fact]
        public void CostOfRemoval_ReturnsFive()
        {
            var map = MakeMapWithWaterStrip();
            var bridge = new Bridge(BridgeType.WEAK_SHORT);
            Assert.Equal(5, bridge.CostOfRemoval(new Vector<int>(0, 0), map));
        }

        // ---------------------------------------------------------------
        // RemoveFrom
        // ---------------------------------------------------------------

        [Fact]
        public void RemoveFrom_ReplacesWithWater()
        {
            var map = MakeMapWithWaterStrip(20, waterStartX: 5, waterEndX: 8);
            var bridge = new Bridge(BridgeType.WEAK_SHORT, Orientation.HORIZONTAL);
            var pos = new Vector<int>(6, 10);
            // First place the bridge
            bridge.PlaceOn(pos, map);
            // Then remove it
            bridge.RemoveFrom(pos, map);
            Assert.IsType<Water>(map.GetTile(pos).StaticObject);
        }
    }
}
