using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road.Model.GameObjects.Buildings
{
    public class Bakery : IndustrialBuilding
    {
        public override int ProductionInterval => 24; // 12 s
        public override int MaxStorage => 30;
        public Bakery(Vector<int> position) : base(position)
        {
        }
        public Bakery() : base() { }

        public override void Produce()
        {
            if (TakeGoods(GoodsType.Grain, ProductionRate))
            {
                AddToStorage(GoodsType.Bread, ProductionRate);
            }
        }
    }
}
