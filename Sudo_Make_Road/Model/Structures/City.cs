using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road.Model.Structures
{
    public class City : StaticStructure
    {
        public int Population { get; private set; }
        public City(Vector<int> position, int population) : base(position)
        {
            Population = population;
        }
        public City() : base() { Population = 0; }
    }
}
