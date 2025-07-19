using MessagePack;
using static Galaxy_enders.Constants.Room.RoomTypes;
using static Galaxy_enders.Constants.Square.SquareTypes;
using static Galaxy_enders.Constants.ColoUrs;
using System.Security.Principal;

namespace Galaxy_enders.Constants
{
    [MessagePackObject(keyAsPropertyName: true)]
    public class Room
    {
        public RoomTypes RoomType { get; set; }
        public Dictionary<(int, int), Square> Squares { get; set; } = [];
        public string Direction { get; set; }
        public enum RoomTypes
        {
            [Up, Right, Down, Left]
            control_room,

            [Up]
            spaceship,

            [Up, Down]
            decompression_chamber,

            [Down]
            merchant_room,

            [Up, Right, Down, Left]
            greenhouse,

            [Down]
            battle_room,

            [Down]
            boss_room,

            [Up, Down]
            corridor,

            [Up, Right]
            turn,

            [Up, Right, Left]
            junction,

            [Up, Right, Down, Left]
            intersection,

            empty
        }

        public static string[] FindRoomDirections(RoomTypes roomType, string direction)
        {
            int rotations = 0;

            if (direction == "up")
            { rotations = 0; }
            else if (direction == "right")
            { rotations = 1; }
            else if (direction == "down")
            { rotations = 2; }
            else if (direction == "left")
            { rotations = 3; }

            List<string> sectionDirections = [];

            foreach (Attribute attr in typeof(RoomTypes).GetMember(roomType.ToString())[0].GetCustomAttributes(false).Cast<Attribute>())
            {
                if (attr is UpAttribute)
                {
                    if (rotations == 0) { sectionDirections.Add("up"); }
                    if (rotations == 1) { sectionDirections.Add("right"); }
                    if (rotations == 2) { sectionDirections.Add("down"); }
                    if (rotations == 3) { sectionDirections.Add("left"); }
                }
                if (attr is RightAttribute)
                {
                    if (rotations == 0) { sectionDirections.Add("right"); }
                    if (rotations == 1) { sectionDirections.Add("down"); }
                    if (rotations == 2) { sectionDirections.Add("left"); }
                    if (rotations == 3) { sectionDirections.Add("up"); }
                }
                if (attr is DownAttribute)
                {
                    if (rotations == 0) { sectionDirections.Add("down"); }
                    if (rotations == 1) { sectionDirections.Add("left"); }
                    if (rotations == 2) { sectionDirections.Add("up"); }
                    if (rotations == 3) { sectionDirections.Add("right"); }
                }
                if (attr is LeftAttribute)
                {
                    if (rotations == 0) { sectionDirections.Add("left"); }
                    if (rotations == 1) { sectionDirections.Add("up"); }
                    if (rotations == 2) { sectionDirections.Add("right"); }
                    if (rotations == 3) { sectionDirections.Add("down"); }
                }
            }

            return [.. sectionDirections];
        }

        public static string? OppositeOfDirection(string direction)
        { return direction == "up" ? "down" : direction == "right" ? "left" : direction == "down" ? "up" : direction == "left" ? "right" : null; }

        public Room(RoomTypes roomType, string direction)
        {
            RoomType = roomType;
            Direction = direction;

            if (roomType == control_room)
            {
                for (int i = 0; i <= 14; i++)
                {
                    for (int j = 0; j <= 14; j++)
                    {
                        if (i == 7 && i == j)
                        { Squares[(i, j)] = new(SpaceshipFloorColour, false, terminal, new("Hack terminal", "loot terminal")); }
                        else if (((i == 0 || i == 14) && j <= 8 && j >= 6) || ((j == 0 || j == 14) && i <= 8 && i >= 6))
                        { Squares[(i, j)] = new(SpaceshipDoorwayColour, false, doorway, null); }
                        else if (i == 0 || i == 14 || j == 0 || j == 14)
                        { Squares[(i, j)] = new(SpaceshipWallColour, false, wall, null); }
                        else
                        { Squares[(i, j)] = new(SpaceshipFloorColour, true, floor, null); }
                    }
                }
            }
            if (roomType == spaceship)
            {
                for (int i = 0; i <= 14; i++)
                {
                    for (int j = 0; j <= 14; j++)
                    {
                        if (i == 5 && j == 5)
                        { Squares[(i, j)] = new(SpaceshipFloorColour, false, vending_machine, new("View items in vending machine", "menu vendingmachine")); }
                        else if (i <= 4 || i == 14 || j >= 10 || j <= 4)
                        {
                            if (i == 14 && j <= 8 && j >= 6)
                            { Squares[(i, j)] = new(SpaceshipDoorwayColour, true, doorway, null); }
                            else
                            { Squares[(i, j)] = new(SpaceshipWallColour, false, wall, null); }
                        }
                        else
                        { Squares[(i, j)] = new(SpaceshipFloorColour, true, floor, null); }
                    }
                }
            }
            if (roomType == decompression_chamber)
            {
                for (int i = 0; i <= 14; i++)
                {
                    for (int j = 0; j <= 14; j++)
                    {
                        if (i <= 4 || i >= 10)
                        { Squares[(i, j)] = new(SpaceshipWallColour, false, wall, null); }
                        else if (j == 0 || j == 14)
                        {
                            if (i <= 8 && i >= 6)
                            { Squares[(i, j)] = new(SpaceshipDoorwayColour, true, doorway, null); }
                            else
                            { Squares[(i, j)] = new(SpaceshipWallColour, false, wall, null); }
                        }
                        else if ((i == 5 && j == 1) || (i == 9 && j == 13))
                        { Squares[(i, j)] = new(SpaceshipFloorColour, false, button, new("Press button", "change decompressionchamber")); }
                        else
                        { Squares[(i, j)] = new(SpaceshipFloorColour, true, floor, null); }
                    }
                }
            }
            if (roomType == merchant_room)
            {
                for (int i = 0; i <= 14; i++)
                {
                    for (int j = 0; j <= 14; j++)
                    {
                        if (i == 0 || i == 14 || j == 0 || j == 14)
                        {
                            if (i == 0 && j <= 8 && j >= 6)
                            { Squares[(i, j)] = new(SpaceshipDoorwayColour, true, doorway, null); }
                            else
                            { Squares[(i, j)] = new(SpaceshipWallColour, false, wall, null); }
                        }
                        else if (i == 7 && i == j)
                        { Squares[(i, j)] = new(SpaceshipFloorColour, false, merchant, new("Talk to merchant", "menu merchant")); }
                        else
                        { Squares[(i, j)] = new(SpaceshipFloorColour, true, floor, null); }
                    }
                }
            }
            if (roomType == greenhouse)
            {
                for (int i = 0; i <= 14; i++)
                {
                    for (int j = 0; j <= 14; j++)
                    {
                        if (i == 7 && i == j)
                        { Squares[(i, j)] = new(GreenhouseFloorColour, false, fountain, null); }
                        else if (((i == 0 || i == 14) && j <= 8 && j >= 6) || ((j == 0 || j == 14) && i <= 8 && i >= 6))
                        { Squares[(i, j)] = new(GreenhouseDoorwayColour, false, doorway, null); }
                        else if (i == 0 || i == 14 || j == 0 || j == 14)
                        { Squares[(i, j)] = new(GreenhouseWallColour, false, wall, null); }
                        else
                        { Squares[(i, j)] = new(GreenhouseFloorColour, true, floor, null); }
                        
                    }
                }
            }
            if (roomType == battle_room)
            {
                for (int i = 0; i <= 14; i++)
                {
                    for (int j = 0; j <= 14; j++)
                    {
                        if (i == 0 || i == 14 || j == 0 || j == 14)
                        {
                            if (j == 14 && i <= 8 && i >= 6)
                            { Squares[(i, j)] = new(SpaceshipDoorwayColour, true, doorway, null); }
                            else
                            { Squares[(i, j)] = new(SpaceshipWallColour, false, wall, null); }
                        }
                    }
                }

                int numberOfEnemies = new Random().Next(5, 11);
                while (numberOfEnemies > 0)
                {
                    int i = new Random().Next(1, 14);
                    int j = new Random().Next(1, 14);

                    if (!Squares.ContainsKey((i, j)))
                    { Squares.Add((i, j), new(SpaceshipFloorColour, true, enemy, null)); numberOfEnemies--; }
                }

                for (int i = 1; i <= 13; i++)
                {
                    for (int j = 1; j <= 13; j++)
                    {
                        if (!Squares.ContainsKey((i, j)))
                        { Squares.Add((i, j), new(SpaceshipFloorColour, false, floor, null)); }
                    }
                }
            }
            if (roomType == boss_room)
            {

            }
            if (roomType == corridor)
            {

            }
            if (roomType == turn)
            {

            }
            if (roomType == junction)
            {

            }
            if (roomType == intersection)
            {

            }
            if (roomType == empty)
            { return; }
        }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public class UpAttribute : Attribute
    { }

    [AttributeUsage(AttributeTargets.Field)]
    public class RightAttribute : Attribute
    { }

    [AttributeUsage(AttributeTargets.Field)]
    public class DownAttribute : Attribute
    { }

    [AttributeUsage(AttributeTargets.Field)]
    public class LeftAttribute : Attribute
    { }
}