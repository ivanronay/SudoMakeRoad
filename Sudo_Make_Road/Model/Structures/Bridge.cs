using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudo_Make_Road_UUI.Model.Structures
{
    internal abstract class Bridge: StaticStructure, IStaticObject
    {
        public double Size { get; }
        public double SpeedMultiplier { get;}
        public Bridge(Vector<int> position, int size, double speedmultiplier = 1) : base(position)
        {
            Size = size;
            SpeedMultiplier = speedmultiplier;
        }

    }
}
