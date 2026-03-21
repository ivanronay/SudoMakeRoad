using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Structures;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model
{
    public class GameModel
    {
<<<<<<< HEAD
        private System.Timers.Timer _gameTimer;
        private int elapsedTime = 0;
        public bool IsPaused { get; private set; }
        public int Money { get; private set; }
        public Map Map { get; private set; }
        public Economy Economy { get; private set; } = new Economy();

        public event EventHandler MapGenerated;
        public void GenerateMap(int size, int money)
=======
        public Map? Map { get; private set; }
        public Economy Economy { get; private set; } = new Economy();

        public event EventHandler? MapGenerated;
        public void GenerateMap(int size)
>>>>>>> Road
        {
            Money = money;
            Map = new Map(size, size);
            _gameTimer = new System.Timers.Timer(500);
            _gameTimer.Elapsed += new System.Timers.ElapsedEventHandler(tmr_Elapsed);
            MapGenerated?.Invoke(this, EventArgs.Empty);
        }
<<<<<<< HEAD
        void tmr_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            Console.WriteLine(_gameTimer);
            elapsedTime++;
        }
        public bool PlaceObject(IPlaceable obj, Vector<int> position)
        {
            if (obj.CanPlaceOn(position, Map))
            {
                Map.SetTile(position, obj);
                return true;
            }
            return false;
        }
=======
>>>>>>> Road
        public void RemoveObject(IRemovable obj, Vector<int> position)
        {
            Map?.SetTile(position, new Grass());
        }
        public bool PlaceObject(IPlaceable obj, Vector<int> position)
        {
<<<<<<< HEAD
=======
            if(Map == null) return false; // Map not generated yet
>>>>>>> Road
            if (Economy.Affords(obj.CostOfPlacement) && obj.CanPlaceOn(position, Map))
            {
                Economy.Pay(obj.CostOfPlacement);
                Map.SetTile(position, obj);
                return true;
            }
            return false;
        }
<<<<<<< HEAD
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
=======
        public void MapEvent()
        {
            MapGenerated?.Invoke(this, EventArgs.Empty);
>>>>>>> Road
        }
    }
}