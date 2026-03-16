using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.Model.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudo_Make_Road_UI.Model.Structures
{
    internal class Road_BL : Road
    {
        public override string TextureKey => "Road_BL";
        public Road_BL(Vector<int> position, bool isLocked, double speedMultiplier) : base(position, isLocked, speedMultiplier)
        {
        }
    }
}
