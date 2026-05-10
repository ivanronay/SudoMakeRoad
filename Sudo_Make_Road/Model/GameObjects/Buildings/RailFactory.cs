using MessagePack;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.Model.Types.Interfaces;



namespace Sudo_Make_Road.Model.GameObjects.Buildings
{
    [MessagePackObject(AllowPrivate = true)]
    public partial class RailFactory : IndustrialBuilding, IGoodsDemander
    {
        [IgnoreMember]
        public override int ProductionInterval => 40; // 20 s
        [IgnoreMember]
        public override int MaxStorage => 20;
        public RailFactory(Vector<int> position) : base(position)
        {
        }
        public RailFactory() : base() { }

        public bool WantsGoods(GoodsType type) => type == GoodsType.Iron;

        public override void Produce()
        {
            if (TakeGoods(GoodsType.Iron, ProductionRate))
            {
                AddToStorage(GoodsType.Rail, ProductionRate);
                OnStorageChanged();
            }
        }
    }
}
