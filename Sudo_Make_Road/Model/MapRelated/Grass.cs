using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.MapRelated
{
    public sealed class Grass : IStaticObject, IConstructibleArea
    {
        public TileType TileRepr { get; private set; } = TileType.Grass;
    }
}
