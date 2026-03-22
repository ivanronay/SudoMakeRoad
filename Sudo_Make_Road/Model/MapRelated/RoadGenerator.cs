using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road.Model.MapRelated
{
    /*
    This class helps with the Drawing Roads functionality.

    CONSTRUCTION:
    After the player clicks on a tile with the drawing tool,
    VM can create a RoadGenerator instance with the starting position.

    STEP FUNCTION:
    Then, as the player drags the mouse, VM can call Step()
    with the direction of movement (e.g., UP, DOWN, LEFT, RIGHT).
    The RoadGenerator will keep track of the current position and the path of roads being drawn.

    ACCEPT / DISCARD:
    When the player releases the mouse button, VM can call Accept()
    to finalize the road placement on the map or Discard() to cancel it.
    */
    public class RoadGenerator
    {
        public Vector<int> CurrentPosition { get; private set; }
        public Dictionary<Vector<int>,Road> RoadPath { get; private set; }
        public bool IsActive { get; private set; } = false;

        private Map _map;
        public RoadGenerator(Map map)
        {
            _map = map;
            RoadPath = new Dictionary<Vector<int>, Road>();
        }
        public void Begin(Vector<int> startPosition)
        {
            IsActive = true;
            CurrentPosition = startPosition;
        }
        public void Step(Vector<int> deltaPos)
        {
            while(deltaPos != Vector.ZERO)
            {
                if(!IsActive) return;
                var stepDirection = deltaPos / (deltaPos.InfNorm() / 2 + 1); // Get ext step direction (normalized to 1 or 0 in each axis)
                if(stepDirection.x != 0)
                    StepSingleBlock(new Vector<int>(stepDirection.x, 0));
                if(stepDirection.y != 0)
                    StepSingleBlock(new Vector<int>(0, stepDirection.y));
                deltaPos -= stepDirection; // Reduce the remaining delta by the step taken
            }
        }
        private void StepSingleBlock(Vector<int> stepDirection)
        {
            var FuturePosition = CurrentPosition + stepDirection;
            if (Road.CanPlaceOn(CurrentPosition, _map))
            {
                if (!RoadPath.ContainsKey(CurrentPosition))
                    RoadPath.Add(CurrentPosition, new Road(Connection.NONE, CurrentPosition));
                RoadPath[CurrentPosition].Connections |= GetConnectionFromDirection(stepDirection);
            }
            if (Road.CanPlaceOn(FuturePosition, _map))
            {
                if (!RoadPath.ContainsKey(FuturePosition))
                    RoadPath.Add(FuturePosition, new Road(Connection.NONE, FuturePosition));
                RoadPath[FuturePosition].Connections |= GetConnectionFromDirection(-stepDirection);
            }
            else
            {
                IsActive = false;
            }
            CurrentPosition = FuturePosition;
        }
        public void Accept()
        {
            IsActive = false;
            foreach (var kvp in RoadPath)
            {
                if (_map.GetTile(kvp.Key).StaticObject is Road r)
                    kvp.Value.Connections |= r.Connections;
                _map.SetTile(kvp.Key, kvp.Value);
            }
        }
        public void Discard()
        {
            IsActive = false;
        }
        private Connection GetConnectionFromDirection(Vector<int> dir)
        {
            if (dir == Vector.UP) return Connection.UP;
            else if (dir == Vector.LEFT) return Connection.LEFT;
            else if (dir == Vector.DOWN) return Connection.DOWN;
            else if (dir == Vector.RIGHT) return Connection.RIGHT;
            else throw new ArgumentException("Invalid direction vector for road connection.");
        }
    }
}
