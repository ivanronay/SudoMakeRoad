using MessagePack;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road.Model.GameObjects.Buildings
{
    [MessagePackObject(AllowPrivate = true)]
    public partial class Farm : IndustrialBuilding
    {
        public Farm(Vector<int> position) : base(position)
        {
        }
        public Farm() : base() { }
        public override void Produce()
        {
            AddToStorage(GoodsType.Grain, ProductionRate);
            OnStorageChanged();
        }
    }
}
