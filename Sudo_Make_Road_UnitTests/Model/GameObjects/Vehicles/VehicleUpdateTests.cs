using System;
using System.Collections.Generic;
using System.Reflection;
using Xunit;
using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.GameObjects.Vehicles;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Vehicles
{
    public class VehicleUpdateTests
    {
        private class TestVehicle : Vehicle
        {
            public bool CargoTransferResult { get; set; } = false;
            public override Vehicle Clone() => new TestVehicle();
            public override bool IsStationCompatible(Station station) => true;
            protected override bool TransferCargo(Station currentStation, Station nextStation, double deltaTime)
            {
                return CargoTransferResult;
            }
        }

        private Map CreateTestMap()
        {
            Random random = new();
            var map = new Map(10, 10, random);

            // Allow the car to drive anywhere on the map during the test
            Connection allWays = Connection.UP | Connection.DOWN | Connection.LEFT | Connection.RIGHT;

            for (int x = 0; x < 10; x++)
            {
                for (int y = 0; y < 10; y++)
                {
                    map.SetTile(new Vector<int>(x, y), new Road(allWays));
                }
            }
            return map;
        }

        private void SetWaitUntilTick(Vehicle vehicle, int tick)
        {
            var field = typeof(Vehicle).GetField("_waitUntilTick", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.NotNull(field);
            field.SetValue(vehicle, tick);
        }

        private void SetPathQueue(VehicleNavigator navigator, Queue<Vector<int>> queue)
        {
            var field = typeof(VehicleNavigator).GetField("_currentPath", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.NotNull(field);
            field.SetValue(navigator, queue);
        }

        private void SetRoute(VehicleNavigator navigator, List<Station> route)
        {
            var field = typeof(VehicleNavigator).GetField("_route", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.NotNull(field);
            field.SetValue(navigator, route);
        }

        private void SetRepairTarget(VehicleNavigator navigator, Garage garage)
        {
            var field = typeof(VehicleNavigator).GetField("_repairTarget", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.NotNull(field);
            field.SetValue(navigator, garage);
        }

        [Fact]
        public void Update_IsCurrentlyRepairing_ReturnsEarly()
        {
            var vehicle = new TestVehicle { IsCurrentlyRepairing = true };
            var map = CreateTestMap();

            vehicle.Update(0.1, map, 0);

            Assert.Equal(AnimState.Loading, vehicle.Animator.State);
        }

        [Fact]
        public void Update_WaitingAtStation_CargoTransferring_UpdatesVisualsAndReturns()
        {
            var vehicle = new TestVehicle { CargoTransferResult = true };
            var map = CreateTestMap();
            var st1 = new Station(new Vector<int>(0, 0));
            var st2 = new Station(new Vector<int>(1, 1));
            SetRoute(vehicle.Navigator, new List<Station> { st1, st2 });
            SetWaitUntilTick(vehicle, 10);
            vehicle.Navigator.UpdateArrivedStationFromPosition(new Vector<int>(0, 0));

            vehicle.Update(0.1, map, 5);

            Assert.Equal(AnimState.Loading, vehicle.Animator.State);
        }

        [Fact]
        public void Update_NeedsPath_CalculatesNextSegment()
        {
            var vehicle = new TestVehicle();
            var map = CreateTestMap();
            SetRoute(vehicle.Navigator, new List<Station> { new Station(new Vector<int>(5, 5)) });
            SetPathQueue(vehicle.Navigator, new Queue<Vector<int>>());

            vehicle.Update(0.1, map, 0);

            Assert.True(vehicle.Navigator.IsCalculatingPath || vehicle.Navigator.HasPath);
        }

        [Fact]
        public void Update_DestinationStationFull_WaitsAndReturns()
        {
            var vehicle = new TestVehicle();
            var map = CreateTestMap();
            var nextPos = new Vector<int>(0, 1);
            var station = new Station(nextPos);
            map.SetTile(nextPos, station);

            SetPathQueue(vehicle.Navigator, new Queue<Vector<int>>(new[] { nextPos }));
            SetRoute(vehicle.Navigator, new List<Station> { station });
            vehicle.Motor.GridPosition = new Vector<int>(0, 0);

            station.TryEnter(new TestVehicle());

            vehicle.Update(0.1, map, 0);

            Assert.Equal(AnimState.Driving, vehicle.Animator.State);
        }

        [Fact]
        public void Update_DrivesOnBridge_SpeedIsModified()
        {
            var vehicle = new TestVehicle();
            var map = CreateTestMap();
            var bridge = new Bridge(BridgeType.WEAK_SHORT);
            map.SetTile(new Vector<int>(0, 0), bridge);

            SetPathQueue(vehicle.Navigator, new Queue<Vector<int>>(new[] { new Vector<int>(0, 1) }));
            vehicle.Motor.GridPosition = new Vector<int>(0, 0);
            vehicle.Motor.WorldPosition = new Vector<double>(0, 0);

            vehicle.Update(0.1, map, 0);

            Assert.True(vehicle.Motor.WorldPosition.y > 0);
        }

        //[Fact]
        //public void Update_HeadingToRepair_ApproachingGarage_OpensGarage()
        //{
        //    var vehicle = new TestVehicle();
        //    var map = CreateTestMap();
        //    var garagePos = new Vector<int>(0, 1);
        //    var garage = new Garage(new GameModel(), garagePos);
        //    map.SetTile(garagePos, garage);

        //    SetRepairTarget(vehicle.Navigator, garage);
        //    SetPathQueue(vehicle.Navigator, new Queue<Vector<int>>(new[] { garagePos }));
        //    vehicle.Motor.GridPosition = new Vector<int>(0, 0);
        //    vehicle.Motor.WorldPosition = new Vector<double>(0, 0.5);

        //    vehicle.Update(0.1, map, 0);

        //    Assert.True(garage.Animator.CurrentFrame >= 0);
        //}

        [Fact]
        public void Update_ArrivesAtTile_StationExitCalled()
        {
            var vehicle = new TestVehicle();
            var map = CreateTestMap();
            var oldStationPos = new Vector<int>(0, 0);
            var oldStation = new Station(oldStationPos);
            map.SetTile(oldStationPos, oldStation);
            oldStation.TryEnter(vehicle);

            SetPathQueue(vehicle.Navigator, new Queue<Vector<int>>(new[] { new Vector<int>(0, 1) }));
            vehicle.Motor.GridPosition = new Vector<int>(0, 0);
            vehicle.Motor.WorldPosition = new Vector<double>(0, 0.99);

            vehicle.Update(1.0, map, 0);

            Assert.True(oldStation.TryEnter(new TestVehicle()));
        }

        [Fact]
        public void Update_ArrivesAtFinalTile_SetsWaitTicks()
        {
            var vehicle = new TestVehicle();
            var map = CreateTestMap();
            var stationPos = new Vector<int>(0, 1);
            var station = new Station(stationPos);
            map.SetTile(stationPos, station);

            SetRoute(vehicle.Navigator, new List<Station> { station, new Station(new Vector<int>(5, 5)) });
            SetPathQueue(vehicle.Navigator, new Queue<Vector<int>>(new[] { stationPos }));
            vehicle.Motor.GridPosition = new Vector<int>(0, 0);
            vehicle.Motor.WorldPosition = new Vector<double>(0, 0.99);

            vehicle.Update(1.0, map, 0);

            var waitField = typeof(Vehicle).GetField("_waitUntilTick", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.NotNull(waitField);

            var waitValue = waitField.GetValue(vehicle);
            Assert.NotNull(waitValue);

            int waitTick = (int)waitValue;

            Assert.Equal(100, waitTick);
        }
    }
}