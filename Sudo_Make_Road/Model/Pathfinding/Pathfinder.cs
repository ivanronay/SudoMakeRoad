using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.Model.Types.Interfaces;
using System.Reflection;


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
        private bool IsValidMove(Map map, Vector<int> current, Vector<int> neighbor, Vector<int> dir, Vector<int> destination)
        {
            var currentObj = map.GetTile(current).StaticObject;
            var neighborObj = map.GetTile(neighbor).StaticObject;

            Connection outwardConnection = GetConnectionFromDirection(dir);
            Connection inwardConnection = GetConnectionFromDirection(-dir);

            // Can we EXIT the current tile in this direction?
            bool canExit = false;
            if (currentObj is Road currentRoad)          canExit = currentRoad.Connections.HasFlag(outwardConnection);
            else if (currentObj is Bridge currentBridge) canExit = IsBridgeConnected(currentBridge, outwardConnection);
            else if (currentObj is Station || currentObj is Garage) canExit = true;

            if (!canExit) return false;

            // Can we ENTER the neighbor tile from this direction?
            bool canEnter = false;
            if (neighborObj is Road neighborRoad) canEnter = neighborRoad.Connections.HasFlag(inwardConnection);
            else if (neighborObj is Bridge neighborBridge) canEnter = IsBridgeConnected(neighborBridge, inwardConnection);
            else if ((neighborObj is Station || neighborObj is Garage) && neighbor == destination && (currentObj is Road || currentObj is Bridge)) canEnter = true;

            return canEnter;
        }
        private Connection GetConnectionFromDirection(Vector<int> dir)
        {
            if (dir == Vector.UP) return Connection.UP;
            if (dir == Vector.DOWN) return Connection.DOWN;
            if (dir == Vector.LEFT) return Connection.LEFT;
            if (dir == Vector.RIGHT) return Connection.RIGHT;
            return Connection.NONE;
        }

        private Queue<Vector<int>> ReconstructPath(Dictionary<Vector<int>, Vector<int>> cameFrom, Vector<int> current)
        {
            var path = new List<Vector<int>> { current };
            while (cameFrom.ContainsKey(current))
            {
                current = cameFrom[current];
                path.Add(current);
            }
            path.Reverse();
            return new Queue<Vector<int>>(path);
        }
        private bool IsBridgeConnected(Bridge bridge, Connection dir)
        {
            if (bridge.Orientation == Orientation.VERTICAL)
                return dir == Connection.UP || dir == Connection.DOWN;
            else
                return dir == Connection.LEFT || dir == Connection.RIGHT;
        }
    }
}
