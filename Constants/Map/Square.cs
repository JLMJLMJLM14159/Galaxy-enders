using Raylib_cs;
using MemoryPack;

namespace Galaxy_enders.Constants.Map
{
    [MemoryPackable]
    public partial class Square(Square.SquareTypes? thingThere, bool walkable, Color mainColor, Signal? signal)
    {
        public SquareTypes? ThingThere { get; set; } = thingThere;
        public bool Walkable { get; set; } = walkable;
        public Color MainColor { get; set; } = mainColor;
        public Signal? Signal = signal;

        public enum SquareTypes
        {
            terminal,
            doorway,
            wall,
            vending_machine,
            button,
            merchant,
            fountain,
            enemy,
            boss_summoner
        }
    }
}