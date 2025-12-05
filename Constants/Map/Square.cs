using Raylib_cs;
using MemoryPack;
using static Galaxy_enders.Constants.Map.Square.SquareTypes;
using static Galaxy_enders.Constants.Map.Room;
using static Galaxy_enders.Constants.Map.Room.RoomTypes;
using static Galaxy_enders.Constants.EnumsAndScripts.Colors;

namespace Galaxy_enders.Constants.Map
{
    [MemoryPackable]
    public partial class Square
    {
        public SquareTypes? SquareType { get; set; }
        public RoomTypes RoomTypeSquareIsIn { get; set; }
        public bool Walkable { get; set; }
        public Color MainColor { get; set; }
        public Signal? Signal { get; set; }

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

        public Square(SquareTypes? squareType, Signal? signal, RoomTypes roomTypeSquareIsIn)
        {
            SquareType = squareType;
            RoomTypeSquareIsIn = roomTypeSquareIsIn;
            Signal = signal;

            if (squareType == terminal) { MainColor = SpaceshipFloorColor; }
            if (squareType == doorway) { MainColor = SpaceshipDoorwayColor; }
            if (squareType == wall) { MainColor = SpaceshipWallColor; }
            if (squareType == vending_machine) { MainColor = SpaceshipFloorColor; }
            if (squareType == button) { MainColor = SpaceshipFloorColor; }
            if (squareType == merchant) { MainColor = SpaceshipFloorColor; }
            if (squareType == fountain) { MainColor = GreenhouseFloorColor; }
            if (squareType == enemy) { MainColor = SpaceshipFloorColor; }
            if (squareType == boss_summoner) { MainColor = DangerColor; }

            if (ColorsEqual(SpaceshipFloorColor, MainColor) && roomTypeSquareIsIn == greenhouse)
            { MainColor = GreenhouseFloorColor; }
            if (ColorsEqual(SpaceshipDoorwayColor, MainColor) && roomTypeSquareIsIn == greenhouse)
            { MainColor = GreenhouseDoorwayColor; }
            if (ColorsEqual(SpaceshipWallColor, MainColor) && roomTypeSquareIsIn == greenhouse)
            { MainColor = GreenhouseWallColor; }

            if (squareType == null) { Walkable = true; }
            if (squareType == terminal) { Walkable = false; }
            if (squareType == doorway) { Walkable = true; }
            if (squareType == wall) { Walkable = false; }
            if (squareType == vending_machine) { Walkable = false; }
            if (squareType == button) { Walkable = true; }
            if (squareType == merchant) { Walkable = true; }
            if (squareType == fountain) { Walkable = false; }
            if (squareType == enemy) { Walkable = true; }
            if (squareType == boss_summoner) { Walkable = false; }
        }
    }
}