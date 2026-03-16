using System.Reflection.Metadata;

namespace Sudo_Make_Road.Model.Types
{
    /*
        Represents any game element that can be purchased,
        such as roads or structures.
        It defines a Cost property that indicates how much the item
        costs to purchase.
     */
    public interface IPurchasable
    {
        int Cost { get; }
    }
}
