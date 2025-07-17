using Raylib_cs;
using MessagePack;

namespace Galaxy_enders.Constants
{
    [MessagePackObject(keyAsPropertyName: true)]
    public class Square
    {
        public Color FloorColor { get; set; }
        public bool Walkable { get; set; }
        public SquareTypes? ThingThere { get; set; }

        public enum SquareTypes
        {
            terminal,
            doorway,
            wall,
            vending_machine
        }

        public Square(Color floorColor)
        {
            FloorColor = floorColor;
            Walkable = true;
            ThingThere = null;
        }

        public Square(Color floorColor, bool walkable, SquareTypes? thingThere)
        {
            FloorColor = floorColor;
            Walkable = walkable;
            ThingThere = thingThere;
        }
    }
}