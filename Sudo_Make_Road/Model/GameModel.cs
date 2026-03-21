using Sudo_Make_Road.Model.MapRelated;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model
{
    public class GameModel
    {
        private System.Timers.Timer _gameTimer;
        private int elapsedTime = 0;
        public bool IsPaused { get; private set; }
        public Map Map { get; private set; }
        public Economy Economy { get; private set; } = new Economy();

        public event EventHandler MapGenerated;
        public event EventHandler GameOver;

        private int _ticksInDebt = 0;
        public int MaxTickInDebts { get; private set; } = 20; // 10 sec
        public void GenerateMap(int size, int money)
        {
            Economy.Init(money);
            Map = new Map(size, size);
            _gameTimer = new System.Timers.Timer(500);
            _gameTimer.Elapsed += new System.Timers.ElapsedEventHandler(tmr_Elapsed);
            MapGenerated?.Invoke(this, EventArgs.Empty);
        }
        void tmr_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if ( Economy.CurrentBalance < 0)
            {
                _ticksInDebt++;
                if (_ticksInDebt >= MaxTickInDebts)
                {
                    PauseSimulation();
                    GameOver?.Invoke(this, EventArgs.Empty);
                }
            }
            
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
        public void RemoveObject(IRemovable obj, Vector<int> position)
        {
            Map.SetTile(position, new Grass());
        }
        public bool BuyAndPlaceObject(IPlaceable obj, Vector<int> position)
        {
            if (obj.CanPlaceOn(position, Map))
            {
                Economy.Spend(obj.CostOfPlacement);
                Map.SetTile(position, obj);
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