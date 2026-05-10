using MessagePack;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.GameObjects.Terrain
{
    [MessagePackObject(AllowPrivate = true)]
    public sealed partial class Forest : IStaticObject, IRemovable
    {

        #region Fields and Properties
        [Key(0)]
        public Vector<int> Position { get; private set; }
        [Key(1)]
        public int NumberOfTrees { get; private set; }
        [IgnoreMember]
        public const int MaxTrees = 4;
        #endregion

        #region Constructor
        public Forest(Map map, Vector<int> position)
        {
            Position = position;
            NumberOfTrees = 1;
            map.Forests.Add(this);
        }
        public Forest() { } // for serialization
        #endregion

        #region TreeLogic
        public void Grow()
        {
            if (NumberOfTrees < MaxTrees)
                NumberOfTrees++;
        }
        #endregion

        #region IRemovable
        [Key(2)]
        public bool IsLocked => false;
        public int CostOfRemoval(Vector<int> pos, Map map) => 5 * NumberOfTrees;
        public void RemoveFrom(Vector<int> pos, Map map)
        {
            map.SetTile(pos, new Grass());
            map.Forests.Remove(this);
        }
        #endregion
    }
}
