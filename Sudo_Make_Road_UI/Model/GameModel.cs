
using System.Security.Policy;
using Sudo_Make_Road_UI.Model;

namespace Sudo_Make_Road_UI.Model
{

#region Model Enums
}
public enum TileType
    {
        Grass, City, Road_H, Road_V, Road_TL, Road_TR, Road_BR, Road_BL
    }

public enum GoodsType { Wood, Paper, IronOre, Iron, Rail, Grain, Bread }

#endregion

#region Abstract Structure classes

public abstract class Structure
{
    public Vector<int> Position { get; private set; }

    public Structure(Vector<int> position) // could be protected?
    {
        Position = position;
    }
}

public abstract class StaticStructure : Structure
{
    public StaticStructure(Vector<int> position) : base(position) { } // could be protected?
}

public abstract class InteractiveStructure : Structure
{
    public InteractiveStructure(Vector<int> position) : base(position) { }

    public abstract void Interact();
}

public abstract class IndustrialBuilding : InteractiveStructure
{
    protected Dictionary<GoodsType, int> _storage = new Dictionary<GoodsType, int>();
    protected int _productionRate;

    protected IndustrialBuilding(Vector<int> position, int productionRate) : base(position)
    {
        _productionRate = productionRate;
    }

    public abstract void Produce();

    public override void Interact()
    {
        throw new NotImplementedException();
    }
}
#endregion

#region Child classes of StaticStructure

public class City : StaticStructure
{
    public int Population { get; private set; }
    public City(Vector<int> position,  int population): base(position)
    {
        Population = population;
    }
}

public class Road : StaticStructure
{
    public bool IsLocked { get; private set; }
    public double SpeedMultiplier { get; private set;}

    public Road(Vector<int> position, bool isLocked, double speedmultiplier): base(position) 
    { 
        IsLocked = isLocked;
        SpeedMultiplier = speedmultiplier;
    }
}
#endregion

#region Child classes of InteractiveStructure

public class Station : InteractiveStructure
{
    private Structure _boundStructure;

    public Station(Vector<int> position, Structure boundStructure): base(position)
    {
        _boundStructure = boundStructure;
    }

    public override void Interact()
    {
        throw new NotImplementedException();
    }

    public void LoadGoods(object Vehicle)
    {

    }
    public void UnloadGoods(object Vehicle)
    {

    }
}

#endregion

#region Child classes of IndustrialBuilding

public class Mine : IndustrialBuilding
{
    public Mine(Vector<int> position) : base(position, 10)
    {
        _storage[GoodsType.IronOre] += _productionRate;
    }

    public override void Produce()
    {
        throw new NotImplementedException();
    }
}


#endregion


public class GameModel
    {
        public TileType[,] Map { get; private set; }

        public List<Structure> Structures { get; private set; } = new List<Structure>();

        public int Width { get; private set; }
        public int Height { get; private set; }

        public event EventHandler MapGenerated;

        public void GenerateMap(int size)
        {
            Width = size;
            Height = size;
            Map = new TileType[Width, Height];
            Structures.Clear();

            // Pálya feltöltése fűvel
            for (int y = 0; y < Height; y++)
                for (int x = 0; x < Width; x++)
                    Map[x, y] = TileType.Grass;

            // Néhány város lerakása véletlenszerűen
            Random rnd = new Random();
            int numberOfCities = size / 5;

            for (int i = 0; i < numberOfCities; i++)
            {
            Vector<int> pozicio = new Vector<int>( rnd.Next(1, Width - 3), rnd.Next(1, Height - 3));
            PlaceCityWithRoads(pozicio);
            }

            MapGenerated?.Invoke(this, EventArgs.Empty);
        }

        private void PlaceCityWithRoads(Vector<int> pos)
        {
            int x = pos.x;
            int y = pos.y;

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
    }