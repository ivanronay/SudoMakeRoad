using Sudo_Make_Road.Model.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudo_Make_Road_UUI.Model.Structures
{
    internal class Bridge_strong_long : Bridge
    {
        public Bridge_strong_long(Vector<int> position) : base(position, 6, 1)
        {
        }
    }
}
