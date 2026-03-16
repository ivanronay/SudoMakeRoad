using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road.Model
{
    public class GameModel
    {
        private System.Timers.Timer _gameTimer;
        private int elapsedTime = 0;
        public bool IsPaused { get; private set; }
        public int Money { get; private set; }
        public Map Map { get; private set; }
        public Economy Economy { get; private set; } = new Economy();

        public event EventHandler MapGenerated;
        public void GenerateMap(int size, int money)
        {
            Money = money;
            Map = new Map(size,size);
            _gameTimer = new System.Timers.Timer(500);
            _gameTimer.Elapsed += new System.Timers.ElapsedEventHandler(tmr_Elapsed);
            MapGenerated?.Invoke(this, EventArgs.Empty);
        }
        //THIS ONE IS JUST FOR REFERANCE. WE MAY NOT NEED IT
        void tmr_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            Console.WriteLine(_gameTimer);
            elapsedTime++;
        }

        //I dont understad logic here 
        public bool PlaceObject(IPlaceable obj, Vector<int> position)
        {
            if (obj.CanPlaceOn(position, Map))
            {
                if (obj is Structure structure)
                {
                    Map.SetTile(position, structure);
                }
                return true;
            }
            return false;
        }
        public bool RemoveObject(IRemovable obj, Vector<int> position)
        {
            if (obj.CanRemoveFrom(position, Map))
            {
                if (obj is Structure structure)
                {
                    Map.SetTile(position, structure);
                }
                return true;
            }
            return false;
        }
        public bool BuyAndPlaceObject<T>(T obj, Vector<int> position)
        where T : IPurchasable, IPlaceable
        {
            if(Economy.Affords(obj) && obj.CanPlaceOn(position, Map))
            {
                if (obj is Structure structure)
                {
                    Economy.Buy(obj);
                    Map.SetTile(position, structure);
                }
                return true;
            }
            return false;
        }
        public void StartSimulation()
        {
            _gameTimer.Start();
            elapsedTime = 0;
            IsPaused = false;
        }
        public void PauseSimulation()
        {
            if (_gameTimer != null)
            {
                _gameTimer.Stop();
            }
        }
        public void UnPauseSimulation()
        {
            if (_gameTimer != null)
            {
                _gameTimer.Start();
            }
        }
    }
}