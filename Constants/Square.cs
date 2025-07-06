using Raylib_cs;
using MessagePack;

namespace Galaxy_enders.Constants
{
    [MessagePackObject(keyAsPropertyName: true)]
    public class Square
    {
        public Color FloorColor { get; set; }
        public string ThingThere { get; set; } = string.Empty;
        public bool Walkable { get; set; }

    }
}