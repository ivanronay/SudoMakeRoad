using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.MapRelated
{
    public sealed class Forest: IStaticObject, IRemovable
    {
        public int CostOfRemoval { get; private set; } = 3;
        public TileType TileRepr { get; private set; } = TileType.Forest;
    }
}
