using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.Model.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudo_Make_Road.Model.Structures
{
    internal class Road_TL : Road
    {
        public Road_TL(Vector<int> position, bool isLocked, double speedMultiplier = 1) : base(position, isLocked, speedMultiplier)
        {
        }
        public Road_TL() : base() { }
    }
}
