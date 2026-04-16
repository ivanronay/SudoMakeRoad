using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudo_Make_Road.Model.Types.Interfaces
{
    public interface IRoutable
    {
        Vector<int> Position { get; }
        string RouteName { get; }
    }
}
