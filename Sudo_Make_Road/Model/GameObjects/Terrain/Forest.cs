using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.GameObjects.Terrain
{
    public sealed class Forest: IStaticObject, IRemovable
    {
        public bool IsLocked => false;
        public int CostOfRemoval { get; private set; } = 3;
    }
}
