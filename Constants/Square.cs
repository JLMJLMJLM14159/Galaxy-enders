using Raylib_cs;
using MessagePack;

namespace Galaxy_enders.Constants
{
    [MessagePackObject(keyAsPropertyName: true)]
    public class Square
    {
        public Color FloorColor { get; set; }
        public bool Walkable { get; set; }
        public SquareTypes ThingThere { get; set; }

        public enum SquareTypes
        {

        }

        public Square(SquareTypes thingThere)
        {
            ThingThere = thingThere;

            if (false)
            {
                
            }
        }
    }
}