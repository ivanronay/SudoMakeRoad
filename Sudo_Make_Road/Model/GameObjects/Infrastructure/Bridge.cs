using Sudo_Make_Road.Model.GameObjects.Buildings;
using Sudo_Make_Road.Model.GameObjects.Terrain;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.GameObjects.Infrastructure
{
    public enum Orientation { HORIZONTAL, VERTICAL }
    public enum BridgeType { WEAK_SHORT, STRONG_SHORT, STRONG_LONG }
    public class Bridge : Structure, IPlaceable, IRemovable
    {
        public int Size { get; }
        public double speedMultiplier { get; }
        public BridgeType BridgeType { get; set; }
        public Orientation Orientation { get; set; }

        public Bridge(BridgeType bridgeType, Orientation orientation = Orientation.HORIZONTAL, Vector<int> position = default, int size = 1, double speedMultiplier = 1) : base(position)
        {
            BridgeType = bridgeType;
            Orientation = orientation;
            Size = size;
            this.speedMultiplier = speedMultiplier;
        }
        public bool CanPlaceOn(Vector<int> pos, Map map)
        {
            return map.GetTile(pos).StaticObject is Water;
        }
        public int CostOfPlacement(Vector<int> pos, Map map)
        {
            return 20;
        }
        public void Rotate()
        {
            Orientation = Orientation == Orientation.HORIZONTAL ? Orientation.VERTICAL : Orientation.HORIZONTAL;
        }


        public void PlaceOn(Vector<int> pos, Map map)
        {
            map.SetTile(pos, this);
        }
        #region IRemoveable
        //Copied from Road
        public bool IsLocked { get; private set; }
        int IRemovable.CostOfRemoval(Vector<int> pos, Map map) => 5;
        public void RemoveFrom(Vector<int> pos, Map map) => map.SetTile(pos, new Water());
        #endregion
    }
}
