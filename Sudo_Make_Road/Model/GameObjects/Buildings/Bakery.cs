using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road.Model.GameObjects.Buildings
{
    public class Bakery : IndustrialBuilding
    {
        public Bakery(Vector<int> position) : base(position, 5)
        {
        }
        public Bakery() : base() { }

        public override void Produce()
        {
            throw new NotImplementedException();
        }
    }
}
