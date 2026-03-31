namespace Sudo_Make_Road.Model.Types.Enums
{
    [Flags]
    public enum Connection
    {
        NONE = 0,
        UP = 1 << 0, // 1
        LEFT = 1 << 1,  // 2
        DOWN = 1 << 2, // 4
        RIGHT = 1 << 3   // 8
    }
}
