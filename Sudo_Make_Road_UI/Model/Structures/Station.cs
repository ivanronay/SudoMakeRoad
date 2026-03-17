using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road.Model.Structures
{
    public class Station : InteractiveStructure
    {
        private Structure _boundStructure;

        public Station(Vector<int> position, Structure boundStructure) : base(position)
        {
            _boundStructure = boundStructure;
        }

        public override void Interact()
        {
            throw new NotImplementedException();
        }

        public void LoadGoods(object Vehicle)
        {

        }
        public void UnloadGoods(object Vehicle)
        {

        }
    }
}
