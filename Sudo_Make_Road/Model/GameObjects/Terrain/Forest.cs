using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.GameObjects.Terrain
{
    public sealed class Forest : IStaticObject, IRemovable
    {
        public bool IsLocked => false;

        public int CostOfRemoval(Vector<int> pos, Map map) => 5;

        public void RemoveFrom(Vector<int> pos, Map map)
        {
            map.SetTile(pos, new Grass());
        }
    }
}
