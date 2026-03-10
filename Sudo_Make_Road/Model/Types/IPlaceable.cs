using Sudo_Make_Road.Model.MapRelated;

namespace Sudo_Make_Road.Model.Types
{
    public interface IPlaceable
    {
        bool CanPlaceOn(Vector<int> position, Map map);
    }
}
