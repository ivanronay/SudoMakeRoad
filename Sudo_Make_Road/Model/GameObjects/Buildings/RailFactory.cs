using Sudo_Make_Road.Model.Types;



namespace Sudo_Make_Road.Model.GameObjects.Buildings
{
    public class RailFactory : IndustrialBuilding
    {
        public RailFactory(Vector<int> position) : base(position, 6)
        {
        }
        public RailFactory() : base() { }

        public override void Produce()
        {
            throw new NotImplementedException();
        }
    }
}
