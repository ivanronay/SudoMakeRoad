using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.Model.Types.Interfaces;

using System.Text;
using System.Threading.Tasks;

namespace Sudo_Make_Road.Model.GameObjects.Buildings
{
    public class IronSmelter : IndustrialBuilding, IGoodsDemander
    {
        public override int ProductionInterval => 600; // 10 s
        public override int MaxStorage => 30;
        public IronSmelter(Vector<int> position) : base(position)
        {
        }
        public IronSmelter() : base() { }

        public bool WantsGoods(GoodsType type) => type == GoodsType.IronOre;

        public override void Produce()
        {
            if (GetStock(GoodsType.Iron) + ProductionRate <= MaxStorage)
            {
                if (TakeGoods(GoodsType.IronOre, ProductionRate))
                {
                    AddToStorage(GoodsType.Iron, ProductionRate);
                    OnStorageChanged();
                }
            }
        }
    }
}
