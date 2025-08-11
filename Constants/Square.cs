using Raylib_cs;
using MessagePack;

namespace Galaxy_enders.Constants
{
    [MessagePackObject(keyAsPropertyName: true)]
    public class Square(Square.SquareTypes? thingThere, bool walkable, Color mainColor, InteractValues? interactValues)
    {
        public SquareTypes? ThingThere { get; set; } = thingThere;
        public bool Walkable { get; set; } = walkable;
        public Color MainColor { get; set; } = mainColor;
        public InteractValues? InteractValues = interactValues;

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