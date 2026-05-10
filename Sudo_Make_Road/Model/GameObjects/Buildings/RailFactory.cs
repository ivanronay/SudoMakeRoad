using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.Model.Types.Interfaces;



namespace Sudo_Make_Road.Model.GameObjects.Buildings
{
    public class RailFactory : IndustrialBuilding, IGoodsDemander
    {
        public override int ProductionInterval => 1200; // 20 s
        public override int MaxStorage => 20;
        public RailFactory(Vector<int> position) : base(position)
        {
        }
        public RailFactory() : base() { }

        public bool WantsGoods(GoodsType type) => type == GoodsType.Iron;

        public override void Produce()
        {
            if (GetStock(GoodsType.Rail) + ProductionRate <= MaxStorage)
            {
                if (TakeGoods(GoodsType.Iron, ProductionRate))
                {
                    AddToStorage(GoodsType.Rail, ProductionRate);
                    OnStorageChanged();
                }
            }
        }
    }
}
