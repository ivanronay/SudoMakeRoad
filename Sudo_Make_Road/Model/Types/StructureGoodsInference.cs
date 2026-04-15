using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.Types.Enums;


// Rule table for the goods inference.
// It is used to determine the goods type that a structure produces or requires.
// Makes it easier to extend and use in the vehicle logic.
namespace Sudo_Make_Road.Model.Types
{
    public static class StructureGoodsInference
    {
        public static bool TryGetProducedGoodsType(object? structure, out GoodsType producedType)
        {
            switch (structure)
            {
                case Farm:
                    producedType = GoodsType.Grain;
                    return true;
                case Mine:
                    producedType = GoodsType.IronOre;
                    return true;
                case Bakery:
                    producedType = GoodsType.Bread;
                    return true;
                case IronSmelter:
                    producedType = GoodsType.Iron;
                    return true;
                case RailFactory:
                    producedType = GoodsType.Rail;
                    return true;
                default:
                    producedType = default;
                    return false;
            }
        }

        public static bool TryGetRequiredInputGoodsType(object? structure, out GoodsType requiredType)
        {
            switch (structure)
            {
                case Bakery:
                    requiredType = GoodsType.Grain;
                    return true;
                case IronSmelter:
                    requiredType = GoodsType.IronOre;
                    return true;
                case RailFactory:
                    requiredType = GoodsType.Iron;
                    return true;
                case City:
                    requiredType = GoodsType.People;
                    return true;
                default:
                    requiredType = default;
                    return false;
            }
        }
    }
}

