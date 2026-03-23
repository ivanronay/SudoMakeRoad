using Sudo_Make_Road.Model.MapRelated;

namespace Sudo_Make_Road.Model.Types.Interfaces
{
    /*
        Represents any game element that can be removed from the map
        by the Player
     */
    public interface IRemovable : IStaticObject
    {
        bool IsLocked { get; }
        int CostOfRemoval { get; }
    }
}
