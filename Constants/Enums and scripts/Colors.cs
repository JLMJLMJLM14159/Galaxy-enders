using Raylib_cs;

namespace Galaxy_enders.Constants.EnumsAndScripts
{

    // JUST AN ENUM
    public static class Colors
    {
        public static readonly Color SpaceshipFloorColor = new(0x43, 0x43, 0x43);
        public static readonly Color SpaceshipWallColor = new(0x8f, 0x8f, 0x8f);
        public static readonly Color SpaceshipDoorwayColor = new(0x00, 0x00, 0x2D);
        public static readonly Color GreenhouseFloorColor = new(0x00, 0x48, 0x00);
        public static readonly Color GreenhouseWallColor = new(0x00, 0xBC, 0xEA);
        public static readonly Color GreenhouseDoorwayColor = new(0x00, 0x00, 0x2D);
        public static readonly Color PlayerIconColor = new(0xFF, 0xFF, 0x5B);
        public static readonly Color PlayerIconSurroundColor = new(0xC8, 0xC8, 0x7E);
        public static readonly Color SpaceColor = new(0x00, 0x00, 0x41);
        public static readonly Color DangerColor = new(0xff, 0x00, 0x00);

        public static bool ColorsEqual(Color a, Color b)
        { return a.R == b.R && a.G == b.G && a.B == b.B && a.A == b.A; }
    }
}