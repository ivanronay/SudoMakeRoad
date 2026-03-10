using Sudo_Make_Road.Model.MapRelated;

namespace Sudo_Make_Road.Model.Types
{
    public interface IRemovable
    {
        bool CanRemoveFrom(Vector<int> position, Map map);
    }
}
