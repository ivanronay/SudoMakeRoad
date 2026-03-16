using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road.Model.Structures
{
    public class Mine : IndustrialBuilding
    {
        public override string TextureKey => "Mine";
        public Mine(Vector<int> position) : base(position, 10)
        {
            _storage[GoodsType.IronOre] += _productionRate;
        }

        public override void Produce()
        {
            throw new NotImplementedException();
        }
    }
}
