using Sudo_Make_Road.Model.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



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
