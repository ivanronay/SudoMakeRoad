using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;
using System.Windows.Media;

namespace Sudo_Make_Road.Model.MapRelated.Generators
{
    /*
    This class helps with the Drawing Roads functionality.

    CONSTRUCTION:
    After the player clicks on a tile with the drawing tool,
    VM can create a RoadDrawer instance with the starting position.

    STEP FUNCTION:
    Then, as the player drags the mouse, VM can call Step()
    with the direction of movement (e.g., UP,DOWN, LEFT, RIGHT).
    The RoadDrawer will keep track of the current position and the path of roads being drawn.

    ACCEPT / DISCARD:
    When the player releases the mouse button, VM can call Accept()
    to finalize the road placement on the map or Discard() to cancel it.
    */
    public class PathDrawer
    {
        public Vector<int> CurrentPosition { get; private set; }
        public Dictionary<Vector<int>, Road> RoadPath { get; private set; }

        public Dictionary<Vector<int>, Bridge> PlannedBridges { get; private set; }

        public HashSet<Vector<int>> PlannedBridgeTiles { get; private set; }
        public bool IsActive { get; private set; } = false; // Safe guard for invalid placement

        private Map _map;
        private GameModel _model;
        public PathDrawer(GameModel model)
        {
            _model = model;
            _map = model.Map;
            RoadPath = new Dictionary<Vector<int>, Road>();
            PlannedBridges = new Dictionary<Vector<int>, Bridge>();
            PlannedBridgeTiles = new HashSet<Vector<int>>();
        }
        private Bridge GetBestBridgeFor(Vector<int> pos, Vector<int> stepDirection)
        {
            Orientation ori =  (stepDirection.x != 0) ? Orientation.HORIZONTAL : Orientation.VERTICAL;

            BridgeType[] priorities = { BridgeType.WEAK_SHORT, BridgeType.STRONG_SHORT, BridgeType.STRONG_LONG };

            foreach (var type in priorities)
            {
                var bridge = new Bridge(type, ori);
                if (bridge.CanPlaceOn(pos, _map))
                {
                    return bridge;
                }
            }
            return null;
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

            // First case: Dragging on Water

            if (PlannedBridgeTiles.Contains(CandidatePosition))
            {
                CurrentPosition = CandidatePosition;
                return;
            }
            
            // Second Case: End of water -> next tile
            if (PlannedBridgeTiles.Contains(CurrentPosition) && !PlannedBridgeTiles.Contains(CandidatePosition))
            {
                if (!TryPlaceRoad(CandidatePosition, -stepDirection))
                {
                    IsActive = false;
                }
                CurrentPosition = CandidatePosition;
                return;
            }

            // Third Case: Start of Water

            if (_map.GetTile(CandidatePosition).StaticObject is Water)
            {
                var bridge = GetBestBridgeFor(CandidatePosition, stepDirection);
                if (bridge != null)
                {
                    PlannedBridges.Add(CandidatePosition, bridge);
                    foreach (var tile in bridge.GetCoveredTiles(CandidatePosition, _map))
                    {
                        PlannedBridgeTiles.Add(tile);
                    }

                    TryPlaceRoad(CurrentPosition, stepDirection);

                    CurrentPosition = CandidatePosition;
                    return;
                }
                else
                {
                    IsActive = false;
                    CurrentPosition = CandidatePosition;
                    return;
                }

            }


            TryPlaceRoad(CurrentPosition, stepDirection);
            if (!TryPlaceRoad(CandidatePosition, -stepDirection))
                IsActive = false;

            CurrentPosition = CandidatePosition;
        }
        private bool TryPlaceRoad(Vector<int> position, Vector<int> stepDirection)
        {
            if (RoadPath.TryGetValue(position, out var existingRoad))
            {
                existingRoad.Connect(stepDirection);
                return true;
            }
            else
            {
                var road = new Road(Connection.NONE, position);
                if (road.CanPlaceOn(position, _map))
                {
                    road.Connect(stepDirection);
                    RoadPath[position] = road;
                    return true;
                }
            }
            return false;
        }
        public void Accept()
        {
            IsActive = false;
            foreach (var kvp in RoadPath)
            {
                if (_map.GetTile(kvp.Key).StaticObject is Road r)
                    kvp.Value.Connections |= r.Connections;
                _model.PlaceObject<Road>(kvp.Value, kvp.Key);
                //_map.SetTile(kvp.Key, kvp.Value);
            }
            foreach (var kvp in PlannedBridges)
            {
                _model.PlaceObject<Bridge>(kvp.Value, kvp.Key);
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
