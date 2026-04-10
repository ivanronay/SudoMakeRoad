using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Sudo_Make_Road.Model.Pathfinding
{
    public class Pathfinder : IPathfinder
    {
        public async Task<Queue<Vector<int>>> FindPathAsync(Map map, Vector<int> start, Vector<int> end)
        {
            return await Task.Run(() =>
            {
                // Will store the intersections
                var openSet = new PriorityQueue<Vector<int>, int>();
                // Stores the path we discovered and consiedered the fastest
                var cameFrom = new Dictionary<Vector<int>, Vector<int>>();
                // Stores how much tile we are away from start
                var gScore = new Dictionary<Vector<int>, int> { [start] = 0 };

                openSet.Enqueue(start, 0);

                Vector<int>[] directions = { new(0, -1), new(1, 0), new(0, 1), new(-1, 0) };
            });

        }
    }
}
