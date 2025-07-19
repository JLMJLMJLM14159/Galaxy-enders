using Raylib_cs;
using MessagePack;

namespace Galaxy_enders.Constants
{
    [MessagePackObject(keyAsPropertyName: true)]
    public class Square(Color floorColor, bool walkable, Square.SquareTypes? thingThere, InteractValues? interactValues)
    {
        public Color FloorColor { get; set; } = floorColor;
        public bool Walkable { get; set; } = walkable;
        public SquareTypes? ThingThere { get; set; } = thingThere;
        public InteractValues? InteractValues = interactValues;

        public enum SquareTypes
        {
            terminal,
            doorway,
            wall,
            floor,
            vending_machine,
            button,
            merchant,
            fountain,
            enemy
        }
    }
}