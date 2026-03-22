using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.Structures
{
    public class Station : InteractiveStructure
    {
        private IStoreable _boundStructure;
        private Economy _economy;

        public Station(Vector<int> position, IStoreable boundStructure, Economy economy) : base(position)
        {
            _boundStructure = boundStructure;
            _economy = economy;
        }

        public override void Interact()
        {
            throw new NotImplementedException();
        }


        // Vehicle implementációval
        // Vehicle.Cargo += stationA.LoadGoods(type, amount) || PICKUP
        // Vehicle.Cargo -= stationB.UnloadGoods(type, amount) || UNLOAD + MONEY
        public bool LoadGoods(GoodsType type, int amount)
        {
            return _boundStructure.TakeGoods(type, amount);
        }
        public void UnloadGoods(GoodsType type, int amount)
        {
            _boundStructure.StoreGoods(type, amount);
            _economy.EarnForGoods(type, amount);

        }
    }
}
