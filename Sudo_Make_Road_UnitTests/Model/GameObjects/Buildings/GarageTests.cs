using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.GameObjects.Vehicles;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Buildings
{
    public class GarageTests
    {
        /// Build a map where position (5,5) is Grass surrounded by a Road at (5,6).
        private static (Map map, GameModel model) MakeMapWithRoadNextToGarage()
        {
            var model = new GameModel();
            model.Economy.Init(999999);

            var rng = new Random(42);
            var map = new Map(20, 20, rng);
            // Flatten everything to Grass
            for (int y = 0; y < 20; y++)
                for (int x = 0; x < 20; x++)
                    map.SetTile(x, y, new Grass());

            // Place a road adjacent to (5,5)
            var road = new Road(Connection.UP, new Vector<int>(5, 6));
            map.SetTile(5, 6, road);

            return (map, model);
        }

        // ---------------------------------------------------------------
        // BuyVehicle
        // ---------------------------------------------------------------

        [Fact]
        public void BuyVehicle_AddsVehicleToList()
        {
            var model = new GameModel();
            model.Economy.Init(10000);
            var garage = new Garage(model, new Vector<int>(5, 5));
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);

            garage.BuyVehicle(truck);

            Assert.Contains(truck, garage.Vehicles);
        }

        [Fact]
        public void BuyVehicle_DeductsPrice()
        {
            var model = new GameModel();
            model.Economy.Init(10000);
            var garage = new Garage(model, new Vector<int>(5, 5));
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            int price = truck.ActualPrice();

            garage.BuyVehicle(truck);

            Assert.Equal(10000 - price, model.Economy.CurrentBalance);
        }

        [Fact]
        public void BuyVehicle_SetsVehicleGridPosition()
        {
            var model = new GameModel();
            model.Economy.Init(10000);
            var garagePos = new Vector<int>(5, 5);
            var garage = new Garage(model, garagePos);
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);

            garage.BuyVehicle(truck);

            Assert.Equal(garagePos, truck.GridPosition);
        }

        [Fact]
        public void BuyVehicle_Null_DoesNotThrow()
        {
            var model = new GameModel();
            model.Economy.Init(10000);
            var garage = new Garage(model, new Vector<int>(5, 5));

            // Should do nothing gracefully
            garage.BuyVehicle(null);
            Assert.Empty(garage.Vehicles);
        }

        // ---------------------------------------------------------------
        // SellVehicle
        // ---------------------------------------------------------------

        [Fact]
        public void SellVehicle_RemovesVehicleFromList()
        {
            var model = new GameModel();
            model.Economy.Init(10000);
            var garage = new Garage(model, new Vector<int>(5, 5));
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            garage.BuyVehicle(truck);

            garage.SellVehicle(truck);

            Assert.DoesNotContain(truck, garage.Vehicles);
        }

        [Fact]
        public void SellVehicle_AddsToBalance()
        {
            var model = new GameModel();
            model.Economy.Init(10000);
            var garage = new Garage(model, new Vector<int>(5, 5));
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            int price = truck.ActualPrice();
            garage.BuyVehicle(truck);
            int afterBuy = model.Economy.CurrentBalance;

            garage.SellVehicle(truck);

            Assert.Equal(afterBuy + price, model.Economy.CurrentBalance);
        }

        // ---------------------------------------------------------------
        // IsLocked
        // ---------------------------------------------------------------

        [Fact]
        public void IsLocked_WithVehicles_ReturnsTrue()
        {
            var model = new GameModel();
            model.Economy.Init(10000);
            var garage = new Garage(model, new Vector<int>(5, 5));
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            garage.BuyVehicle(truck);

            Assert.True(garage.IsLocked);
        }

        [Fact]
        public void IsLocked_WithoutVehicles_ReturnsFalse()
        {
            var model = new GameModel();
            model.Economy.Init(10000);
            var garage = new Garage(model, new Vector<int>(5, 5));

            Assert.False(garage.IsLocked);
        }

        // ---------------------------------------------------------------
        // DeepCopy
        // ---------------------------------------------------------------

        [Fact]
        public void DeepCopy_ReturnsNewInstance()
        {
            var model = new GameModel();
            model.Economy.Init(10000);
            var garage = new Garage(model, new Vector<int>(5, 5));

            var copy = garage.DeepCopy();

            Assert.NotSame(garage, copy);
            Assert.IsType<Garage>(copy);
        }

        [Fact]
        public void DeepCopy_VehicleListIsShallowCopy()
        {
            var model = new GameModel();
            model.Economy.Init(10000);
            var garage = new Garage(model, new Vector<int>(5, 5));
            var truck = new MetallurgyTruck(VehicleIndustryType.Agri_Food);
            garage.BuyVehicle(truck);

            var copy = garage.DeepCopy();

            Assert.Single(copy.Vehicles);
            Assert.Same(truck, copy.Vehicles[0]); // shallow: same vehicle object
        }

        // ---------------------------------------------------------------
        // CostOfPlacement / CostOfRemoval
        // ---------------------------------------------------------------

        [Fact]
        public void CostOfPlacement_Returns150()
        {
            var model = new GameModel();
            model.Economy.Init(10000);
            var garage = new Garage(model);
            var map = new Map(90, 90, new Random(42));
            Assert.Equal(150, garage.CostOfPlacement(new Vector<int>(0, 0), map));
        }

        [Fact]
        public void CostOfRemoval_ReturnsTwenty()
        {
            var model = new GameModel();
            model.Economy.Init(10000);
            var garage = new Garage(model);
            var map = new Map(20, 20, new Random(42));
            Assert.Equal(20, garage.CostOfRemoval(new Vector<int>(0, 0), map));
        }
    }
}
