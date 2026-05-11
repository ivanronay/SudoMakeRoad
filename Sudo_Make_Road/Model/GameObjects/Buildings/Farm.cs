using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road.Model.GameObjects.Buildings
{
    public class Farm : IndustrialBuilding
    {
        public Farm(Vector<int> position) : base(position)
        {
        }
        public Farm() : base() { }
        public override void Produce()
        {
            if (GetStock(GoodsType.Grain) + ProductionRate <= MaxStorage)
            {
                AddToStorage(GoodsType.Grain, ProductionRate);
                OnStorageChanged();
            }
        }
    }
}
