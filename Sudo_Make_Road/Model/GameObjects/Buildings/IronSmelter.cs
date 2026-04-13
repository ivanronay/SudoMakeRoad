using Sudo_Make_Road.Model.Types;
using System;
using System.Collections.Generic;
using System.Linq;

using System.Text;
using System.Threading.Tasks;

namespace Sudo_Make_Road.Model.GameObjects.Buildings
{
    public class IronSmelter : IndustrialBuilding
    {
        public IronSmelter(Vector<int> position) : base(position,8)
        {
        }
        public IronSmelter() : base() { }

        public override void Produce()
        {
            throw new NotImplementedException();
        }
    }
}
