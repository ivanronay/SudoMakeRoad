using Sudo_Make_Road.Model.GameObjects.Infrastructure;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road.Model.MapRelated.Generators
{
    public class BridgeDrawer
    {
        private Map _map;
        public Vector<int> CurrentPosition { get; private set; }
        public List<Bridge> PlannedBridges { get; private set; }
        public bool IsValid { get; private set; } = false;
        public Orientation Orientation { get; private set; } = Orientation.HORIZONTAL;

        public BridgeDrawer() { }

        public void Rotate()
        {
            Orientation = Orientation == Orientation.HORIZONTAL ? Orientation.VERTICAL : Orientation.HORIZONTAL;
            CalculatePlannedBridges();
        }
        public void Update(Vector<int> position)
        {
            if (position == CurrentPosition) return; // Mouse stayed
            var deltaPos = position - CurrentPosition;
            var orientationDirection = Orientation == Orientation.HORIZONTAL ? Vector.RIGHT : Vector.DOWN;
            if (orientationDirection * deltaPos != 0) return; // Mouse moved along orientation => same bridge
            CalculatePlannedBridges();
        }
        private void CalculatePlannedBridges()
        {
            var pos = CurrentPosition;
            if (_map.OutOfBounds(pos) || _map.GetTile(pos).StaticObject is not Water)
            {
                IsValid = false;
                return;
            }

            Vector<int> dir = Orientation == Orientation.HORIZONTAL ? Vector.RIGHT : Vector.DOWN;
            // Find the two shores
            Vector<int> shore1 = pos;
            while (!_map.OutOfBounds(shore1) && _map.GetTile(shore1).StaticObject is Water)
            {
                PlannedBridges.Add(new Bridge(BridgeType.WEAK_SHORT, Orientation, shore1));
                shore1 -= dir;
            }
            Vector<int> shore2 = pos;
            while (!_map.OutOfBounds(shore2) && _map.GetTile(shore2).StaticObject is Water)
            {
                shore2 += dir;
            }

        }
    }
}
