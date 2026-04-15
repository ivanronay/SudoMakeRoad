using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road.Model.Types.Interfaces
{
    public interface IGoodsDemander
    {
        bool WantsGoods(GoodsType type);
    }
}

