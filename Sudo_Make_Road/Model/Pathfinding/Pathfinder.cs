using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;


namespace Sudo_Make_Road.Model.Pathfinding
{
    public class Pathfinder : IPathfinder
    {
        public async Task<Queue<Vector<int>>> FindPathAsync(Map map, Vector<int> start, Vector<int> end)
        {
            return await Task.Run(() =>
            {
                var openSet = new PriorityQueue<Vector<int>, int>();
                var cameFrom = new Dictionary<Vector<int>, Vector<int>>();
                var gScore = new Dictionary<Vector<int>, int> { [start] = 0 };

                openSet.Enqueue(start, 0);

                while (openSet.Count > 0)
                {
                    var current = openSet.Dequeue();

                    if (current == end)
                        return ReconstructPath(cameFrom, current);

                    foreach (var dir in Vector.Directions)
                    {
                        var neighbor = current + dir;

                        // The direction we want to go is on the map?
                        if (neighbor.x < 0 || neighbor.x >= map.Width || neighbor.y < 0 || neighbor.y >= map.Height) continue;

                        // Validate connections using the Connection thing in Road
                        if (!IsValidMove(map, current, neighbor, dir, end)) continue;

                        int tentativeGScore = gScore[current] + 1; // Cost to move 1 tile

                        if (!gScore.ContainsKey(neighbor) || tentativeGScore < gScore[neighbor])
                        {
                            cameFrom[neighbor] = current;
                            gScore[neighbor] = tentativeGScore;

                            // USING VECTOR NORM METHOD for Heuristic! (pl.: OneNorm = Manhattan Distance)
                            int hScore = (end - neighbor).OneNorm();

                            openSet.Enqueue(neighbor, tentativeGScore + hScore);
                        }
                    }
                }
                return new Queue<Vector<int>>(); // No path found
            });                                                                                                                                                                                    

        }
    }
}
