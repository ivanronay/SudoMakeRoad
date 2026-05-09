using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.MapRelated
{
    public sealed class Tile
    {
        public IStaticObject StaticObject { get; }
        public Vector<int> RelativeOffset { get; }
        public Tile(IStaticObject so, Vector<int> ro = default)
        {
            StaticObject = so;
            RelativeOffset = ro;
        }
        public Tile() { } // for serialization
    }
}
