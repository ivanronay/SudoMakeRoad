using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Vehicles;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Vehicles
{
    /// <summary>
    /// Tests for CargoContainer:
    ///   Construction, Load, Unload, FreeSpace, HasType, Origin.
    /// </summary>
    public class CargoContainerTests
    {
        private static Station MakeStation()
        {
            var station = new Station(new Vector<int>(1, 0));
            station.Initialize(new City(new Vector<int>(0, 0), 5), new Economy());
            return station;
        }

        // ---------------------------------------------------------------
        // Construction
        // ---------------------------------------------------------------

        [Fact]
        public void Constructor_SetsCapacity()
        {
            var cargo = new CargoContainer(20);
            Assert.Equal(20, cargo.Capacity);
        }

        [Fact]
        public void Constructor_CountIsZero()
        {
            var cargo = new CargoContainer(20);
            Assert.Equal(0, cargo.Count);
        }

        [Fact]
        public void Constructor_HasType_IsFalse()
        {
            var cargo = new CargoContainer(20);
            Assert.False(cargo.HasType);
        }

        [Fact]
        public void Constructor_Origin_IsNull()
        {
            var cargo = new CargoContainer(20);
            Assert.Null(cargo.Origin);
        }

        // ---------------------------------------------------------------
        // FreeSpace
        // ---------------------------------------------------------------

        [Fact]
        public void FreeSpace_Initially_EqualsCapacity()
        {
            var cargo = new CargoContainer(30);
            Assert.Equal(30, cargo.FreeSpace);
        }

        [Fact]
        public void FreeSpace_ZeroCapacity_IsZero()
        {
            var cargo = new CargoContainer(0);
            Assert.Equal(0, cargo.FreeSpace);
        }

        // ---------------------------------------------------------------
        // Load
        // ---------------------------------------------------------------

        [Fact]
        public void Load_SetsType()
        {
            var cargo = new CargoContainer(20);
            cargo.Load(GoodsType.Grain, 5, MakeStation());
            Assert.Equal(GoodsType.Grain, cargo.Type);
        }

        [Fact]
        public void Load_SetsHasType_True()
        {
            var cargo = new CargoContainer(20);
            cargo.Load(GoodsType.Grain, 5, MakeStation());
            Assert.True(cargo.HasType);
        }

        [Fact]
        public void Load_IncreasesCount()
        {
            var cargo = new CargoContainer(20);
            cargo.Load(GoodsType.Grain, 7, MakeStation());
            Assert.Equal(7, cargo.Count);
        }

        [Fact]
        public void Load_SetsOrigin()
        {
            var cargo = new CargoContainer(20);
            var station = MakeStation();
            cargo.Load(GoodsType.Grain, 5, station);
            Assert.Same(station, cargo.Origin);
        }

        [Fact]
        public void Load_Twice_AccumulatesCount()
        {
            // Load is additive (Count +=)
            var cargo = new CargoContainer(20);
            var station = MakeStation();
            cargo.Load(GoodsType.Grain, 5, station);
            cargo.Load(GoodsType.Grain, 3, station);
            Assert.Equal(8, cargo.Count);
        }

        [Fact]
        public void Load_ReducesFreeSpace()
        {
            var cargo = new CargoContainer(20);
            cargo.Load(GoodsType.Grain, 6, MakeStation());
            Assert.Equal(14, cargo.FreeSpace); // 20 - 6
        }

        [Fact]
        public void Load_FullCapacity_FreeSpaceIsZero()
        {
            var cargo = new CargoContainer(10);
            cargo.Load(GoodsType.IronOre, 10, MakeStation());
            Assert.Equal(0, cargo.FreeSpace);
        }

        // ---------------------------------------------------------------
        // Unload
        // ---------------------------------------------------------------

        [Fact]
        public void Unload_ResetsCountToZero()
        {
            var cargo = new CargoContainer(20);
            cargo.Load(GoodsType.Grain, 10, MakeStation());
            cargo.Unload();
            Assert.Equal(0, cargo.Count);
        }

        [Fact]
        public void Unload_SetsHasType_False()
        {
            var cargo = new CargoContainer(20);
            cargo.Load(GoodsType.Grain, 5, MakeStation());
            cargo.Unload();
            Assert.False(cargo.HasType);
        }

        [Fact]
        public void Unload_SetsOrigin_Null()
        {
            var cargo = new CargoContainer(20);
            cargo.Load(GoodsType.Grain, 5, MakeStation());
            cargo.Unload();
            Assert.Null(cargo.Origin);
        }

        [Fact]
        public void Unload_RestoresFreeSpaceToCapacity()
        {
            var cargo = new CargoContainer(20);
            cargo.Load(GoodsType.Grain, 15, MakeStation());
            cargo.Unload();
            Assert.Equal(20, cargo.FreeSpace);
        }

        [Fact]
        public void Unload_OnEmpty_DoesNotThrow()
        {
            var cargo = new CargoContainer(20);
            var ex = Record.Exception(() => cargo.Unload());
            Assert.Null(ex);
        }

        // ---------------------------------------------------------------
        // FreeSpace clamp (Math.Max ensures it never goes negative)
        // ---------------------------------------------------------------

        [Fact]
        public void FreeSpace_NeverGoesNegative_WhenOverloaded()
        {
            // If somehow Count > Capacity, FreeSpace should be 0, not negative
            var cargo = new CargoContainer(5);
            var station = MakeStation();
            cargo.Load(GoodsType.Grain, 5, station);
            cargo.Load(GoodsType.Grain, 3, station); // Count = 8 > Capacity = 5
            Assert.True(cargo.FreeSpace >= 0);
        }
    }
}
