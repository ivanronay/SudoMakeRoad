using Sudo_Make_Road.Model.MapRelated;

namespace Sudo_Make_Road.Model
{
    public class GameModel
    {
        public Map Map { get; private set; }

        public event EventHandler MapGenerated;
        public void GenerateMap(int size)
        {
            Map = new Map(size,size);
            MapGenerated?.Invoke(this, EventArgs.Empty);
        }
    }
}