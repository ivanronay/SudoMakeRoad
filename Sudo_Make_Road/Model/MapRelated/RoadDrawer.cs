using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;

namespace Sudo_Make_Road.Model.MapRelated
{
    /*
    This class helps with the Drawing Roads functionality.

    CONSTRUCTION:
    After the player clicks on a tile with the drawing tool,
    VM can create a RoadDrawer instance with the starting position.

    STEP FUNCTION:
    Then, as the player drags the mouse, VM can call Step()
    with the direction of movement (e.g., UP, DOWN, LEFT, RIGHT).
    The RoadDrawer will keep track of the current position and the path of roads being drawn.

    ACCEPT / DISCARD:
    When the player releases the mouse button, VM can call Accept()
    to finalize the road placement on the map or Discard() to cancel it.
    */
    public class RoadDrawer
    {
        public Vector<int> CurrentPosition { get; private set; }
        public Dictionary<Vector<int>, Road> RoadPath { get; private set; }
        public bool IsActive { get; private set; } = false; // Safe gurad for invalid placement

        private Map _map;
        private GameModel _model;
        public RoadDrawer(GameModel model)
        {
            _model = model;
            _map = model.Map;
            RoadPath = new Dictionary<Vector<int>, Road>();
        }
        public void Begin(Vector<int> startPosition)
        {
            IsActive = true;
            CurrentPosition = startPosition;
        }
        public void Step(Vector<int> deltaPos)
        {
            // reduce deltaPos
            while (deltaPos != Vector.ZERO)
            {
                if (!IsActive) return;
                var stepDirection = deltaPos / (deltaPos.InfNorm() / 2 + 1); // Get ext step direction (normalized to 1 or 0 in each axis)

                // Step in the dir of each component
                if (stepDirection.x != 0)
                    StepSingleBlock(new Vector<int>(stepDirection.x, 0));
                if (stepDirection.y != 0)
                    StepSingleBlock(new Vector<int>(0, stepDirection.y));

                deltaPos -= stepDirection; // Reduce the remaining delta by the step taken
            }
        }
        private void StepSingleBlock(Vector<int> stepDirection)
        {
            var CandidatePosition = CurrentPosition + stepDirection;
            //                                              Remove this
            if (Road.CanPlaceOn(CurrentPosition, _map) || _map.GetTile(CurrentPosition).StaticObject is Road)
            {
                AppendRoadState(CurrentPosition, stepDirection);
            }
            //                                              Remove this
            if (Road.CanPlaceOn(CandidatePosition, _map) || _map.GetTile(CandidatePosition).StaticObject is Road)
            {
                AppendRoadState(CandidatePosition, -stepDirection);
            }
            else
            {
                // Player drew into invalid tile
                IsActive = false;
            }
            CurrentPosition = CandidatePosition;
        }
        private void AppendRoadState(Vector<int> pos, Vector<int> dir)
        {
            if (!RoadPath.ContainsKey(pos))
                RoadPath.Add(pos, new Road(Connection.NONE, pos));
            RoadPath[pos].Connections |= GetConnectionFromDirection(dir);
        }
        public void Accept()
        {
            IsActive = false;
            foreach (var kvp in RoadPath)
            {
                if (_map.GetTile(kvp.Key).StaticObject is Road r)
                    kvp.Value.Connections |= r.Connections;
                _model.PlaceObject<Road>(kvp.Value, kvp.Key);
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
