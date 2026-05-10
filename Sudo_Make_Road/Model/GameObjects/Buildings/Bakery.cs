using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.GameObjects.Buildings
{
    public class Bakery : IndustrialBuilding, IGoodsDemander
    {
        public override int ProductionInterval => 720; // 12 s
        public override int MaxStorage => 30;
        public Bakery(Vector<int> position) : base(position)
        {
        }
        public Bakery() : base() { }

        public bool WantsGoods(GoodsType type) => type == GoodsType.Grain;

        public override void Produce()
        {
            if (GetStock(GoodsType.Bread) + ProductionRate <= MaxStorage)
            {
                if (TakeGoods(GoodsType.Grain, ProductionRate))
                {
                    AddToStorage(GoodsType.Bread, ProductionRate);
                    OnStorageChanged();
                }
            }
        }
    }
}
