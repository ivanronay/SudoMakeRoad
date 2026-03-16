using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.Model.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudo_Make_Road_UI.Model.Structures
{
    internal class Road_TL : Road
    {
        public override string TextureKey => "Road_TL";
        public Road_TL(Vector<int> position, bool isLocked, double speedMultiplier) : base(position, isLocked, speedMultiplier)
        {
        }
    }
}
