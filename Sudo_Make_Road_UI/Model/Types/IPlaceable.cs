using Sudo_Make_Road.Model.MapRelated;

namespace Sudo_Make_Road.Model.Types
{
    /*
        Represents any game element that can be placed on the map
        by the Player
     */
    public interface IPlaceable : ITile
    {
        bool CanPlaceOn(Vector<int> position, Map map);
    }
}
