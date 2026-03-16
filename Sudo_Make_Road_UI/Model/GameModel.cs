namespace Sudo_Make_Road_UI.Model
{
    public enum TileType
    {
        Grass, City, Road_H, Road_V, Road_TL, Road_TR, Road_BR, Road_BL, Bridge_weak_short, Bridge_strong_short, Bridge_strong_long
    }
    public enum OtherType
    {
        Car, Car_btn, Newgame
    }

    public class GameModel
    {
        private System.Timers.Timer _gameTimer;
        private int elapsedTime = 0;
        public TileType[,] Map { get; private set; }
        public int Money { get; private set; }
        public int Width { get; private set; }
        public int Height { get; private set; }
        public bool IsPaused { get; private set; }

        public event EventHandler MapGenerated;

        public void GenerateMap(int size, int money)
        {
            Width = size;
            Height = size;
            Money = money;
            Map = new TileType[Width, Height];

            // Pálya feltöltése fűvel
            for (int y = 0; y < Height; y++)
                for (int x = 0; x < Width; x++)
                    Map[x, y] = TileType.Grass;

            // Néhány város lerakása véletlenszerűen
            Random rnd = new Random();
            int numberOfCities = size / 5;

            for (int i = 0; i < numberOfCities; i++)
            {
                int x = rnd.Next(1, Width - 3);
                int y = rnd.Next(1, Height - 3);
                PlaceCityWithRoads(x, y);
            }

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

        private void PlaceCityWithRoads(int x, int y)
        {
            // Város
            Map[x, y] = TileType.City;
            Map[x + 1, y] = TileType.City;
            Map[x, y + 1] = TileType.City;
            Map[x + 1, y + 1] = TileType.City;

            // Kanyarok
            Map[x - 1, y - 1] = TileType.Road_TL;
            Map[x + 2, y - 1] = TileType.Road_TR;
            Map[x + 2, y + 2] = TileType.Road_BR;
            Map[x - 1, y + 2] = TileType.Road_BL;

            // Egyenesek (- |)
            Map[x, y - 1] = TileType.Road_H;
            Map[x + 1, y - 1] = TileType.Road_H;
            Map[x, y + 2] = TileType.Road_H;
            Map[x + 1, y + 2] = TileType.Road_H;
            Map[x - 1, y] = TileType.Road_V;
            Map[x - 1, y + 1] = TileType.Road_V;
            Map[x + 2, y] = TileType.Road_V;
            Map[x + 2, y + 1] = TileType.Road_V;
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

                //PAUSE AND UNPAUSE 
                //if (IsPaused == false)
                //{
                //    _gameTimer.Stop();
                //}
                //else
                //{
                //    _gameTimer.Start();
                //}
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