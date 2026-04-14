using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;

using System.Text;
using System.Threading.Tasks;

namespace Sudo_Make_Road.Model.GameObjects.Buildings
{
    public class IronSmelter : IndustrialBuilding
    {
        public override int ProductionInterval => 30; // 15 s
        public override int MaxStorage => 30;
        public IronSmelter(Vector<int> position) : base(position)
        {
        }
        public IronSmelter() : base() { }

        public override void Produce()
        {
            if (TakeGoods(GoodsType.IronOre, ProductionRate))
            {
                AddToStorage(GoodsType.Iron, ProductionRate);
            }
        }
    }
}
