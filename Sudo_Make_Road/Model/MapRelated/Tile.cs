using MessagePack;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.MapRelated
{
    [MessagePackObject(AllowPrivate = true)]
    public sealed class Tile
    {
        [Key(0)]
        public IStaticObject StaticObject { get; private set; }
        [Key(1)]
        public Vector<int> RelativeOffset { get; private set; }
        public Tile(IStaticObject so, Vector<int> ro = default)
        {
            StaticObject = so;
            RelativeOffset = ro;
        }
        public Tile() { } // for serialization
    }
}
