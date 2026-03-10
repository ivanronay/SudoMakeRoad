namespace Sudo_Make_Road.Model.Types
{
    /*
        This interface represents an object that can appear on the map.
        That is it has a Tile representation.
     */
    public interface ITile
    {
        TileType TileRepr { get; }
    }
}
