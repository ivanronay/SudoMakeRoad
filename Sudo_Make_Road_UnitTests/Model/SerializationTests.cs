using MessagePack;
using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road_UnitTests.Model
{
    public class SerializationTests
    {
        private static MessagePackSerializerOptions _options = MessagePackSerializerOptions.Standard.WithResolver(MessagePack.Resolvers.TypelessContractlessStandardResolver.Instance);

        [Fact]
        public void StaticOjectSerialization()
        {
            var map = new Map(10, 10, new Random(123));
            IStaticObject obj = new Forest(map, new(1, 2));
            MessagePackSerializer.Serialize(obj, _options);
            var deserialized_obj = MessagePackSerializer.Deserialize<IStaticObject>(MessagePackSerializer.Serialize(obj, _options), _options);
            Assert.NotNull(deserialized_obj);
            Assert.IsType<Forest>(deserialized_obj);
            Assert.True(((Forest)obj).Position.Equals(((Forest)deserialized_obj).Position));

            obj = new Grass();
            MessagePackSerializer.Serialize(obj, _options);
            deserialized_obj = MessagePackSerializer.Deserialize<IStaticObject>(MessagePackSerializer.Serialize(obj, _options), _options);
            Assert.NotNull(deserialized_obj);
            Assert.IsType<Grass>(deserialized_obj);

            obj = new Water();
            MessagePackSerializer.Serialize(obj, _options);
            deserialized_obj = MessagePackSerializer.Deserialize<IStaticObject>(MessagePackSerializer.Serialize(obj, _options), _options);
            Assert.NotNull(deserialized_obj);
            Assert.IsType<Water>(deserialized_obj);

            obj = new City(new(1, 3), 10);
            MessagePackSerializer.Serialize(obj, _options);
            deserialized_obj = MessagePackSerializer.Deserialize<IStaticObject>(MessagePackSerializer.Serialize(obj, _options), _options);
            Assert.NotNull(deserialized_obj);
            Assert.IsType<City>(deserialized_obj);
            Assert.True(((City)obj).Position.Equals(((City)deserialized_obj).Position));
            Assert.Equal(((City)obj).Population, ((City)deserialized_obj).Population);

            Structure structure = new Bakery(new(10, 10));
            MessagePackSerializer.Serialize(structure, _options);
            var deserialized_structure = MessagePackSerializer.Deserialize<Structure>(MessagePackSerializer.Serialize(structure, _options), _options);
            Assert.NotNull(deserialized_structure);
            Assert.IsType<Bakery>(deserialized_structure);
            Assert.True(structure.Position.Equals(deserialized_structure.Position));
        }

        [Fact]
        public void TileSerialization()
        {
            var tile = new Tile(new Grass(), new(1, 2));
            var serialized = MessagePackSerializer.Serialize(tile, _options);
            var deserialized = MessagePackSerializer.Deserialize<Tile>(serialized, _options);
            Assert.NotNull(deserialized);
            Assert.IsType(tile.GetType(), deserialized);
        }

        [Fact]
        public void ForestCollectionSerialization()
        {
            var map = new Map(10, 10, new Random(123));
            var rng = new Random(123);
            var original = map.Forests;
            original.Add(new Forest(map, new(1, 2)));
            var serialized = MessagePackSerializer.Serialize(original, _options);
            var deserialized = MessagePackSerializer.Deserialize<ForestCollection>(serialized, _options);
            Assert.Equal(original.Forests.Count, deserialized.Forests.Count);
        }

        [Fact]
        public void Map_Serialization_RoundTrip()
        {
            // Arrange
            var rng = new Random(123);
            var originalMap = new Map(10, 10, rng);

            // Act
            byte[] serialized = MessagePackSerializer.Serialize(originalMap, _options);
            var json = MessagePackSerializer.ConvertToJson(serialized, _options);
            var deserializedMap = MessagePackSerializer.Deserialize<Map>(serialized, _options);

            // Assert
            Assert.Equal(originalMap.Width, deserializedMap.Width);
            Assert.Equal(originalMap.Height, deserializedMap.Height);
            Assert.Equal(originalMap.Structures.Count, deserializedMap.Structures.Count);
            Assert.Equal(originalMap.Forests.Count, deserializedMap.Forests.Count);
        }
        [Fact]
        public void GameModelSerialization()
        {
            var model = new GameModel();
            model.GenerateMap(50, 1);
            var station = new Station(new(5, 5));
            model.Stations.Add(station);
            station.PlaceOn(station.Position, model.Map);
            station.Initialize(station.BoundStructure, model.Economy);
            var serialized = MessagePackSerializer.Serialize(model, _options);
            var deserialized = MessagePackSerializer.Deserialize<GameModel>(serialized, _options);
            //deserialized.GameLoaded();
            Assert.NotNull(deserialized);
            Assert.NotNull(deserialized.Map);
            Assert.Equal(model.Map.Width, deserialized.Map.Width);
            Assert.Equal(model.Map.Height, deserialized.Map.Height);
            Assert.Equal(model.Map.Structures.Count, deserialized.Map?.Structures.Count);
            Assert.Equal(model.Map.Forests.Count, deserialized.Map?.Forests.Count);
            Assert.Equal(model.Economy.CurrentBalance, deserialized.Economy.CurrentBalance);
            Assert.Equal(model.Vehicles.Count, deserialized.Vehicles.Count);
            Assert.Equal(model.Stations.Count, deserialized.Stations.Count);
            Assert.Equal(model.Garages.Count, deserialized.Garages.Count);
        }
    }
}
