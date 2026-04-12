using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road.Model.Types.Interfaces
{
    public interface IStoreable
    {
        int GetStock(GoodsType type);
        bool TakeGoods(GoodsType type, int amount);
        void StoreGoods(GoodsType type, int amount);
    }
}
