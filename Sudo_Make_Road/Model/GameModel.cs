using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road.Model
{
    public class GameModel
    {
        public Map? Map { get; private set; }
        public Economy Economy { get; private set; } = new Economy();
        public event EventHandler? MapGenerated;
        public void GenerateMap(int size)
        {
            Map = new Map(size,size);
            MapGenerated?.Invoke(this, EventArgs.Empty);
        }
        public bool PlaceObject(IPlaceable obj, Vector<int> position)
        {
            if(obj.CanPlaceOn(position, Map))
            {
                Map.SetTile(position, obj.TileRepr);
                return true;
            }
            return false;
        }
        public bool RemoveObject(IRemovable obj, Vector<int> position)
        {
            if(obj.CanRemoveFrom(position, Map))
            {
                Map.SetTile(position, obj.TileRepr);
                return true;
            }
            return false;
        }
        public bool BuyAndPlaceObject<T>(T obj, Vector<int> position)
        where T : IPurchasable, IPlaceable
        {
            if(Economy.Affords(obj) && obj.CanPlaceOn(position, Map))
            {
                Economy.Buy(obj);
                Map.SetTile(position, obj.TileRepr);
                return true;
            }
            return false;
        }
    }
}