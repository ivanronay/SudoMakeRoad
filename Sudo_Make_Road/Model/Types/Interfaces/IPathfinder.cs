using Sudo_Make_Road.Model.MapRelated;

namespace Sudo_Make_Road.Model.Types.Interfaces
{
    public interface IPathfinder
    {
        //Async is needed to prevent lagg
        Task<Queue<Vector<int>>> FindPathAsync(Map map, Vector<int> start, Vector<int> end);
    }
}
