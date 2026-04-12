using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road.Model.GameObjects.Buildings
{
    public class Mine : IndustrialBuilding
    {
        public Mine(Vector<int> position) : base(position, 10)
        {
            _storage[GoodsType.IronOre] += _productionRate;
        }

        public Mine() : base() { }

        public override void Produce()
        {
            throw new NotImplementedException();
        }
    }
}
