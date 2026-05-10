using MessagePack;
using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Enums;
using Sudo_Make_Road.Model.Types.Interfaces;
using System.Timers;

namespace Sudo_Make_Road.Model.GameObjects.Infrastructure
{
    [MessagePackObject(AllowPrivate = true)]
    public partial class TrafficLightJunction : Road, IStaticObject, IPlaceable, IRemovable, IInteractive, IDeepCopy<TrafficLightJunction>
    {
        #region Fields and Properties
        [Key(10)]
        private int _ticks;
        [Key(11)]
        private int _dirIndex;
        [Key(12)]
        private int[] _timeControl;
        [Key(13)]
        public Road? _baseRoad { get; private set; } // The underlying road tile this traffic light is on (for connectivity)
        [IgnoreMember]
        public Vector<int> GreenLight => Vector.Directions[_dirIndex];
        [Key(14)]
        public int CurrentVisualFrame { get; private set; } = 0;

        #endregion

        #region Constructor
        public TrafficLightJunction()
        {
            _ticks = 0;
            _dirIndex = 0;
            _timeControl = new int[4] { 90, 90, 90, 90 };
        }
        //public TrafficLightJunction() { } // for deserialization
        #endregion

        #region Traffic Light Logic
        public int GetTimeControl(Directions dir) => _timeControl[(uint)dir];
        public void SetTimeControl(Directions direction, int ticksPerDir)
        {
            _timeControl[(uint)direction] = ticksPerDir;
        }
        public void Update(object? sender, ElapsedEventArgs e)
        {
            _ticks++;

            int remainingTicks = _timeControl[_dirIndex] - _ticks;

            if (remainingTicks <= 1 || _timeControl[_dirIndex] == 0)
            {
                CurrentVisualFrame = 0; // All Red
            }
            else
            {
                // 0=Red, 1=Left, 2=Bottom, 3=Right, 4=Top
                CurrentVisualFrame = (Directions)_dirIndex switch
                {
                    Directions.LEFT => 1,  // Traffic goes LEFT -> Right light is green
                    Directions.DOWN => 2,  // Traffic goes DOWN -> Top light is green
                    Directions.RIGHT => 3, // Traffic goes RIGHT -> Left light is green
                    Directions.UP => 4,    // Traffic goes UP -> Bottom light is green
                    _ => 0
                };
            }

            // Move to next direction when timer expires
            if (remainingTicks <= 0)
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
            if (map.GetTile(pos).StaticObject is Road road and not TrafficLightJunction)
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
        [IgnoreMember]
        public override bool IsLocked { get; protected set; } = false;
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
            copy._timeControl = (int[])_timeControl.Clone();
            return copy;
        }
        #endregion
    }
}
