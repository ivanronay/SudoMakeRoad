using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.GameObjects.Vehicles;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.GameObjects.Buildings
{
    public class Garage : Structure, IPlaceable, IRemovable, IInteractive
    {
        public List<Vehicle> Vehicles { get; private set; }
        public Garage(Vector<int> position = default) : base(position)
        {
            Vehicles = new List<Vehicle>();
        }
        public static bool CanPlaceOn(Vector<int> pos, Map map)
        {
            if (map.GetTile(pos).StaticObject is not Grass) return false;
            foreach (var dir in Vector.Directions)
            {
                if (map.GetTile(pos + dir).StaticObject is Road)
                {
                    return true;
                }
            }
            return false;
        }

        public static int CostOfPlacement(Vector<int> pos, Map map) => 150;

        public bool IsLocked => Vehicles.Count != 0;
        public int CostOfRemoval(Vector<int> pos, Map map) => 20;

        public void PlaceOn(Vector<int> pos, Map map)
        {
            map.SetTile(pos, this);
            foreach (var dir in Vector.Directions)
            {
                if (map.GetTile(pos + dir).StaticObject is Road road)
                {
                    road.Connect(-dir); // Connect the road to the garage
                }
            }
        }

        public void RemoveFrom(Vector<int> pos, Map map)
        {
            map.SetTile(pos, new Grass());
        }
    }
}
