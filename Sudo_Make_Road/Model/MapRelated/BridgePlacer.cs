using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road.Model.MapRelated
{
    public class BridgePlacer
    {
        public List<Vector<int>> PlannedBridgeTiles { get; private set; }
        public BridgeType PlannedBridgeType { get; private set; } = BridgeType.WEAK_SHORT;
        public Orientation Orientation { get; private set; }

        private GameModel _model;
        private Map? _map;

        public BridgePlacer(GameModel model)
        {
            _model = model;
            _map = model.Map;
            PlannedBridgeTiles = new List<Vector<int>>();
        }
        private Bridge? GetBestBridgeFor(Vector<int> pos)
        {
            if (_map == null) return null;
            BridgeType[] priorities = { BridgeType.WEAK_SHORT, BridgeType.STRONG_SHORT, BridgeType.STRONG_LONG };

            foreach (var type in priorities)
            {
                var bridge = new Bridge(type, Orientation);
                if (bridge.CanPlaceOn(pos, _map))
                {
                    PlannedBridgeType = type;
                    return bridge;
                }
            }
            return null;
        }
        public void Rotate()
        {
            Orientation = Orientation == Orientation.HORIZONTAL ? Orientation.VERTICAL : Orientation.HORIZONTAL;
            PlannedBridgeTiles.Clear();
        }
        public void Init()
        {
            _map = _model.Map;
            PlannedBridgeTiles = new List<Vector<int>>();
        }
        public void CalculateTiles(Vector<int> candidatePosition)
        {
            if (_map == null || _map.OutOfBounds(candidatePosition)) goto invalid;
            if (_map.GetTile(candidatePosition).StaticObject is not Water) goto invalid;
            if (PlannedBridgeTiles.Contains(candidatePosition)) return; // Don't recalculate

            var bridge = GetBestBridgeFor(candidatePosition);
            if (bridge != null)
            {
                PlannedBridgeTiles = bridge.GetCoveredTiles(candidatePosition, _map);
                return;
            }

        invalid:
            PlannedBridgeTiles.Clear();
            return;
        }
        public void Accept()
        {
            if (PlannedBridgeTiles.Count > 0)
            {
                var bridge = GetBestBridgeFor(PlannedBridgeTiles[0]);
                if (bridge == null) return; // This should never happen
                _model.PlaceObject<Bridge>(bridge, PlannedBridgeTiles[0]);
                Discard();
            }
        }
        public void Discard()
        {
            PlannedBridgeTiles.Clear();
        }
    }
}
