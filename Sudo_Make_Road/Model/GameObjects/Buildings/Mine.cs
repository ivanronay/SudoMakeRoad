using MessagePack;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road.Model.GameObjects.Buildings
{
    [MessagePackObject(AllowPrivate = true)]
    public partial class Mine : IndustrialBuilding
    {
        public Mine(Vector<int> position) : base(position)
        {
        }

        public Mine() : base() { }

        public override void Produce()
        {
            AddToStorage(GoodsType.IronOre, ProductionRate);
            OnStorageChanged();
        }
    }
}
