using MessagePack;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.GameObjects.Buildings
{
    [MessagePackObject(AllowPrivate = true)]
    public partial class IronSmelter : IndustrialBuilding, IGoodsDemander
    {
        public override int ProductionInterval => 30; // 15 s
        public override int MaxStorage => 30;
        public IronSmelter(Vector<int> position) : base(position)
        {
        }
        public IronSmelter() : base() { }

        public bool WantsGoods(GoodsType type) => type == GoodsType.IronOre;

        public override void Produce()
        {
            if (TakeGoods(GoodsType.IronOre, ProductionRate))
            {
                AddToStorage(GoodsType.Iron, ProductionRate);
                OnStorageChanged();
            }
        }
    }
}
