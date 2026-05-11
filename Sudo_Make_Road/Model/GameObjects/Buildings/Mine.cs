using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road.Model.GameObjects.Buildings
{
    public class Mine : IndustrialBuilding
    {
        public Mine(Vector<int> position) : base(position)
        {
        }

        public Mine() : base() { }

        public override void Produce()
        {
            if (GetStock(GoodsType.IronOre) + ProductionRate <= MaxStorage)
            {
                AddToStorage(GoodsType.IronOre, ProductionRate);
                OnStorageChanged();
            }
        }
    }
}
