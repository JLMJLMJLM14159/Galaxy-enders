using Raylib_cs;
using MessagePack;

namespace Galaxy_enders.Constants
{
    [MessagePackObject(keyAsPropertyName: true)]
    public class Square(Color mainColor, bool walkable, Square.SquareTypes? thingThere, InteractValues? interactValues)
    {
        public Color MainColor { get; set; } = mainColor;
        public bool Walkable { get; set; } = walkable;
        public SquareTypes? ThingThere { get; set; } = thingThere;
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