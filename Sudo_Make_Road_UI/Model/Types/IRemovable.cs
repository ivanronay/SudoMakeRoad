using Sudo_Make_Road.Model.MapRelated;

namespace Sudo_Make_Road.Model.Types
{
    /*
        Represents any game element that can be removed from the map
        by the Player
     */
    public interface IRemovable : ITile
    {
        bool CanRemoveFrom(Vector<int> position, Map map);
    }
}
