using MessagePack;
using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.GameObjects.Terrain;

namespace Sudo_Make_Road.Model.Types.Interfaces
{
    /*
        Represents static/immovable game elements that appear on the map,
        such as Grass, Water, Forest, City, etc.
     */
    [Union(0, typeof(Grass))]
    [Union(1, typeof(Water))]
    [Union(2, typeof(Forest))]
    [Union(3, typeof(Road))]
    [Union(4, typeof(Bridge))]
    [Union(5, typeof(TrafficLightJunction))]
    [Union(6, typeof(City))]
    [Union(7, typeof(Garage))]
    [Union(8, typeof(Station))]
    [Union(9, typeof(Bakery))]
    [Union(10, typeof(Farm))]
    [Union(11, typeof(IronSmelter))]
    [Union(12, typeof(Mine))]
    [Union(13, typeof(RailFactory))]
    public interface IStaticObject
    {
        //public Vector<int> Position { get; } // Top Left Corner
    }
}
