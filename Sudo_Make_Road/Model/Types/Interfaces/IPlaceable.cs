using Sudo_Make_Road.Model.MapRelated;

namespace Sudo_Make_Road.Model.Types.Interfaces
{
    /*
        Represents any game element that can be placed on the map
        by the Player
     */
    public interface IPlaceable : IStaticObject
    {
        static abstract bool CanPlaceOn(Vector<int> pos, Map map);
        static abstract int CostOfPlacement(Vector<int> pos, Map map);
        abstract void PlaceOn(Vector<int> pos, Map map);
    }
}
