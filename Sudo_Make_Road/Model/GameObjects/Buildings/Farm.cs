using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road.Model.GameObjects.Buildings
{
    public class Farm : IndustrialBuilding
    {
        public Farm(Vector<int> position) : base(position, 7)
        {
        }
        public Farm() : base() { }

        public override void Produce()
        {
            throw new NotImplementedException();
        }
    }
}
