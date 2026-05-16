using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Vehicles;
using Sudo_Make_Road.Model.Types;
using Xunit;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Vehicles
{
    public class TrafficRegistryTests
    {
        private class TestVehicle : Vehicle
        {
            public TestVehicle(double speed = 3.0) : base(speed) { }
            public override bool IsStationCompatible(Station s) => true;
            public override Vehicle Clone() => new TestVehicle(Motor.BaseSpeed);
        }

        private TrafficRegistry _registry;
        private Vehicle _vehicleA;
        private Vehicle _vehicleB;
        private Vector<int> _testTile;

        public TrafficRegistryTests()
        {
            _registry = new TrafficRegistry();
            _vehicleA = new TestVehicle(3.0);
            _vehicleB = new TestVehicle(3.0);
            _testTile = new Vector<int>(5, 5);
        }

        [Fact]
        public void TryReserve_EmptyTile_Succeeds()
        {
            _vehicleA.Motor.CurrentGridDirection = Vector.RIGHT; // (1, 0)
            bool result = _registry.TryReserve(_testTile, _vehicleA);

            Assert.True(result, "Vehicle should be able to reserve an empty tile.");
        }

        [Fact]
        public void TryReserve_OncomingTraffic_Succeeds()
        {
            // Vehicle A is going RIGHT
            _vehicleA.Motor.CurrentGridDirection = Vector.RIGHT;
            _registry.TryReserve(_testTile, _vehicleA);

            // Vehicle B wants to go LEFT (exactly opposite)
            _vehicleB.Motor.CurrentGridDirection = Vector.LEFT;
            bool result = _registry.TryReserve(_testTile, _vehicleB);

            Assert.True(result, "Two vehicles going in exact opposite directions should be able to share a tile.");
        }

        [Fact]
        public void TryReserve_SameDirectionTraffic_Fails()
        {
            // Vehicle A is going RIGHT
            _vehicleA.Motor.CurrentGridDirection = Vector.RIGHT;
            _registry.TryReserve(_testTile, _vehicleA);

            // Vehicle B wants to go RIGHT (same direction, rear-end collision risk)
            _vehicleB.Motor.CurrentGridDirection = Vector.RIGHT;
            bool result = _registry.TryReserve(_testTile, _vehicleB);

            Assert.False(result, "Vehicles traveling in the same direction cannot share a tile.");
        }

        [Fact]
        public void TryReserve_PerpendicularTraffic_Fails()
        {
            // Vehicle A is going RIGHT
            _vehicleA.Motor.CurrentGridDirection = Vector.RIGHT;
            _registry.TryReserve(_testTile, _vehicleA);

            // Vehicle B wants to go UP (perpendicular, intersection collision risk)
            _vehicleB.Motor.CurrentGridDirection = Vector.UP;
            bool result = _registry.TryReserve(_testTile, _vehicleB);

            Assert.False(result, "Vehicles traveling perpendicularly cannot share an intersection tile.");
        }

        [Fact]
        public void TryReserve_SameVehicleTwice_Succeeds()
        {
            // A vehicle moving across a tile might call TryReserve multiple times for the same tile
            _vehicleA.Motor.CurrentGridDirection = Vector.RIGHT;
            _registry.TryReserve(_testTile, _vehicleA);
            bool result = _registry.TryReserve(_testTile, _vehicleA);

            Assert.True(result, "A vehicle should not block itself from re-reserving a tile it already holds.");
        }

        [Fact]
        public void Release_FreesTileForOtherTraffic()
        {
            // Vehicle A reserves and then leaves
            _vehicleA.Motor.CurrentGridDirection = Vector.RIGHT;
            _registry.TryReserve(_testTile, _vehicleA);
            _registry.Release(_testTile, _vehicleA);

            // Vehicle B should now be able to go UP (which would have been blocked before)
            _vehicleB.Motor.CurrentGridDirection = Vector.UP;
            bool result = _registry.TryReserve(_testTile, _vehicleB);

            Assert.True(result, "Tile should be free for perpendicular traffic after the previous occupant releases it.");
        }

        [Fact]
        public void TryGetBlockingVehicle_ReturnsCorrectBlocker()
        {
            _vehicleA.Motor.CurrentGridDirection = Vector.RIGHT;
            _registry.TryReserve(_testTile, _vehicleA);

            // B wants to go UP (blocked by A going RIGHT)
            _vehicleB.Motor.CurrentGridDirection = Vector.UP;
            bool isBlocked = _registry.TryGetBlockingVehicle(_testTile, Vector.UP, _vehicleB, out Vehicle? blocker);

            Assert.True(isBlocked);
            Assert.Equal(_vehicleA, blocker);
        }

        [Fact]
        public void TryGetBlockingVehicle_ReturnsFalseForOncoming()
        {
            _vehicleA.Motor.CurrentGridDirection = Vector.RIGHT;
            _registry.TryReserve(_testTile, _vehicleA);

            // B wants to go LEFT (oncoming traffic, allowed)
            _vehicleB.Motor.CurrentGridDirection = Vector.LEFT;
            bool isBlocked = _registry.TryGetBlockingVehicle(_testTile, Vector.LEFT, _vehicleB, out Vehicle? blocker);

            Assert.False(isBlocked, "Oncoming traffic does not block.");
            Assert.Null(blocker);
        }

        [Fact]
        public void Rebuild_PopulatesRegistryFromVehicles()
        {
            _vehicleA.Motor.GridPosition = _testTile;
            _vehicleA.Motor.CurrentGridDirection = Vector.RIGHT;
            _vehicleA.Motor.TargetGridPosition = null;

            _registry.Rebuild(new[] { _vehicleA });

            // If Rebuild worked, Vehicle B going UP should be blocked by A
            _vehicleB.Motor.CurrentGridDirection = Vector.UP;
            bool isBlocked = _registry.TryGetBlockingVehicle(_testTile, Vector.UP, _vehicleB, out Vehicle? blocker);

            Assert.True(isBlocked, "Rebuild should have registered Vehicle A on the tile.");
            Assert.Equal(_vehicleA, blocker);
        }
    }
}
