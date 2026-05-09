using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road.Model.GameObjects.Vehicles
{
    /// <summary>
    /// Tracks which vehicles occupy which tiles and in which direction.
    /// </summary>
    public class TrafficRegistry
    {
        private readonly Dictionary<Vector<int>, Dictionary<Vector<int>, Vehicle>> _registry = new();
    }
}
