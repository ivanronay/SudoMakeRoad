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
    public abstract class Bridge: StaticStructure, IStaticObject
    {
        public int Size { get; }
        public double speedMultiplier { get;}
        public Bridge(Vector<int> position, int size, double speedMultiplier = 1) : base(position)
        {
            Size = size;
            this.speedMultiplier = speedMultiplier;
        }

    }
}
