using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road.Model
{
    public class Economy
    {
        public bool Affords(IPurchasable item)
        {
            return true;
        }
        public void Buy(IPurchasable item)
        {
        }
    }
}