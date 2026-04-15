using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.GameObjects.Infrastructure
{
    public class TrafficLightJunction : Road, IStaticObject, IPlaceable, IRemovable, IInteractive, IDeepCopy<TrafficLightJunction>
    {
        #region Fields and Properties
        private int _ticks;
        private int _dirIndex;
        private Road? _baseRoad; // The underlying road tile this traffic light is on (for connectivity)
        public Vector<int> GreenLight => Vector.Directions[_dirIndex];
        public int[] TimeControl { get; private set; }

        #endregion

        #region Constructor
        public TrafficLightJunction()
        {
            _ticks = 0;
            _dirIndex = 0;
            TimeControl = new int[4] { 60, 60, 60, 60 };
        }
        #endregion

        #region Traffic Light Logic
        public void SetTimeControl(int dirIndex, int ticksPerDir)
        {
            TimeControl[dirIndex] = ticksPerDir;
        }
        public void Update()
        {
            _ticks++;
            if (TimeControl[_dirIndex] <= _ticks)
            {
                _dirIndex = (_dirIndex + 1) % 4;
                _ticks = 0;
            }
        }
        #endregion

        #region IPlaceable
        public new bool CanPlaceOn(Vector<int> pos, Map map)
        {
            // check for road with at least 3 connections (intersection)
            if (map.GetTile(pos).StaticObject is Road road)
                return System.Numerics.BitOperations.PopCount((uint)road.Connections) >= 3;
            return false;
        }
        public new int CostOfPlacement(Vector<int> pos, Map map) => 50;
        public new void PlaceOn(Vector<int> pos, Map map)
        {
            _baseRoad = (Road)map.GetTile(pos).StaticObject;
            Connections = _baseRoad.Connections;
            SpeedMultiplier = _baseRoad.SpeedMultiplier;
            map.SetTile(pos, this);
        }
        #endregion

        #region IRemovable
        public new bool IsLocked { get; private set; } = false;
        public new int CostOfRemoval(Vector<int> pos, Map map) => 20;
        public new void RemoveFrom(Vector<int> pos, Map map)
        {
            _baseRoad?.PlaceOn(pos, map);
        }
        #endregion

        #region DeepCopy
        public TrafficLightJunction DeepCopy()
        {
            TrafficLightJunction copy = new TrafficLightJunction();
            copy._ticks = this._ticks;
            copy._dirIndex = this._dirIndex;
            copy.TimeControl = (int[])TimeControl.Clone();
            return copy;
        }
        #endregion
    }
}
