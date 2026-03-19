using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;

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
            if (Map == null) return false; // Map not generated yet
            if (obj.CanPlaceOn(position, Map))
            {
                Map.SetTile(position, obj);
                return true;
            }
            return false;
        }
        public void RemoveObject(IRemovable obj, Vector<int> position)
        {
            Map?.SetTile(position, new Grass());
        }
        public bool BuyAndPlaceObject(IPlaceable obj, Vector<int> position)
        {
            if(Map == null) return false; // Map not generated yet
            if (Economy.Affords(obj.CostOfPlacement) && obj.CanPlaceOn(position, Map))
            {
                Economy.Pay(obj.CostOfPlacement);
                Map.SetTile(position, obj);
                return true;
            }
            return false;
        }
    }
}