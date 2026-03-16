using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.Model.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudo_Make_Road_UI.Model.Structures
{
    internal class Grass : StaticStructure
    {
        public override string TextureKey => "Grass";
        public Grass(Vector<int> position) : base(position)
        {
        }
    }
}
