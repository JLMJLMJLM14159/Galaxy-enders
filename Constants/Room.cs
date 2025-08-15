using MessagePack;
using static Galaxy_enders.Constants.Room.RoomTypes;
using static Galaxy_enders.Constants.Square.SquareTypes;
using static Galaxy_enders.Constants.DirectionsClass;
using static Galaxy_enders.Constants.DirectionsClass.Directions;
using static Galaxy_enders.Constants.Signal.Verbs;
using static Galaxy_enders.Constants.Signal.Nouns;
using static Galaxy_enders.Constants.ColoUrs;

namespace Galaxy_enders.Constants
{
    [MessagePackObject(keyAsPropertyName: true)]
    public class Room
    {
        public RoomTypes RoomType { get; set; }
        public Dictionary<(int, int), Square> Squares { get; set; } = [];
        public Directions Direction { get; set; }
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

        public Room(RoomTypes roomType, Directions direction)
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
                        { Squares[(i, j)] = new(Square.SquareTypes.terminal, false, SpaceshipFloorColour, new("Hack terminal", new(loot, Signal.Nouns.terminal, false))); }
                        if (((i == 0 || i == 14) && j <= 8 && j >= 6) || ((j == 0 || j == 14) && i <= 8 && i >= 6))
                        { Squares[(i, j)] = new(doorway, false, SpaceshipDoorwayColour, null); }
                        if (i == 0 || i == 14 || j == 0 || j == 14)
                        { Squares[(i, j)] = new(wall, false, SpaceshipWallColour, null); }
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
                        { Squares[(i, j)] = new(Square.SquareTypes.vending_machine, false, SpaceshipFloorColour, new("View items in vending machine", new(openmenu, Signal.Nouns.vending_machine, false))); }
                        if (i <= 4 || i == 14 || j >= 10 || j <= 4)
                        {
                            if (i == 14 && j <= 8 && j >= 6)
                            { Squares[(i, j)] = new(doorway, true, SpaceshipDoorwayColour, null); }
                            else
                            { Squares[(i, j)] = new(wall, false, SpaceshipWallColour, null); }
                        }
                    }
                }
            }
            if (roomType == RoomTypes.decompression_chamber)
            {
                for (int i = 0; i <= 14; i++)
                {
                    for (int j = 0; j <= 14; j++)
                    {
                        if (i <= 4 || i >= 10)
                        { Squares[(i, j)] = new(wall, false, SpaceshipWallColour, null); }
                        if (j == 0 || j == 14)
                        {
                            if (i <= 8 && i >= 6)
                            { Squares[(i, j)] = new(doorway, true, SpaceshipDoorwayColour, null); }
                            else
                            { Squares[(i, j)] = new(wall, false, SpaceshipWallColour, null); }
                        }
                        if ((i == 5 && j == 1) || (i == 9 && j == 13))
                        { Squares[(i, j)] = new(button, false, SpaceshipFloorColour, new("Press button", new(changelevel, Signal.Nouns.decompression_chamber, false))); }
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
                            if (i <= 8 && i >= 6 && j == 0)
                            { Squares[(i, j)] = new(doorway, true, SpaceshipDoorwayColour, null); }
                            else
                            { Squares[(i, j)] = new(wall, false, SpaceshipWallColour, null); }
                        }
                        if (i == 7 && i == j)
                        { Squares[(i, j)] = new(Square.SquareTypes.merchant, false, SpaceshipFloorColour, new("Talk to merchant", new(openmenu, Signal.Nouns.merchant, false))); }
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
                        { Squares[(i, j)] = new(fountain, false, GreenhouseFloorColour, null); }
                        if (((i == 0 || i == 14) && j <= 8 && j >= 6) || ((j == 0 || j == 14) && i <= 8 && i >= 6))
                        { Squares[(i, j)] = new(doorway, false, GreenhouseDoorwayColour, null); }
                        if (i == 0 || i == 14 || j == 0 || j == 14)
                        { Squares[(i, j)] = new(wall, false, GreenhouseWallColour, null); }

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
                            { Squares[(i, j)] = new(doorway, true, SpaceshipDoorwayColour, null); }
                            else
                            { Squares[(i, j)] = new(wall, false, SpaceshipWallColour, null); }
                        }
                    }
                }

                int numberOfEnemies = new Random().Next(5, 11);
                while (numberOfEnemies > 0)
                { Squares.Add((new Random().Next(1, 14), new Random().Next(1, 14)), new(enemy, true, SpaceshipFloorColour, null)); numberOfEnemies--; }
            }
            if (roomType == boss_room)
            {
                for (int i = 0; i <= 14; i++)
                {
                    for (int j = 0; j <= 14; j++)
                    {
                        if (i == 0 || i == 14 || j == 0 || j == 14)
                        {
                            if (j == 14 && i <= 8 && i >= 6)
                            { Squares[(i, j)] = new(doorway, true, SpaceshipDoorwayColour, null); }
                            else
                            { Squares[(i, j)] = new(wall, false, SpaceshipWallColour, null); }
                        }
                        else if (i == 7 && i == j)
                        { Squares[(i, j)] = new(boss_summoner, false, SpaceshipFloorColour, new("Summon boss", new(spawn, boss, false))); }
                    }
                }
            }
            if (roomType == corridor)
            {
                for (int i = 0; i <= 14; i++)
                {
                    for (int j = 0; j <= 14; j++)
                    {
                        if ((i <= 4 || i >= 10) && (j <= 5 || j >= 9))
                        { Squares[(i, j)] = new(wall, false, SpaceshipWallColour, null); }
                        else if ((j == 0 || j == 14) && i <= 8 && i >= 6)
                        { Squares[(i, j)] = new(doorway, true, SpaceshipDoorwayColour, null); }
                    }
                }
            }
            if (roomType == turn)
            {
                for (int i = 0; i <= 14; i++)
                {
                    for (int j = 0; j <= 14; j++)
                    {
                        if (i <= 4)
                        { Squares[(i, j)] = new(wall, false, SpaceshipWallColour, null); }
                        if (j >= 10)
                        { Squares[(i, j)] = new(wall, false, SpaceshipWallColour, null); }
                        if (i >= 10 && j <= 4)
                        { Squares[(i, j)] = new(wall, false, SpaceshipWallColour, null); }
                        if (i == 0 || i == 14 || j == 0 || j == 14)
                        {
                            if ((j == 14 && i <= 8 && i >= 6) || (i == 14 && j <= 8 && j >= 6))
                            { Squares[(i, j)] = new(doorway, true, SpaceshipDoorwayColour, null); }
                            else
                            { Squares[(i, j)] = new(wall, false, SpaceshipWallColour, null); }
                        }
                    }
                }
            }
            if (roomType == junction)
            {
                for (int i = 0; i <= 14; i++)
                {
                    for (int j = 0; j <= 14; j++)
                    {
                        if (j >= 10)
                        { Squares[(i, j)] = new(wall, false, SpaceshipWallColour, null); }
                        if (i <= 4 && j <= 4)
                        { Squares[(i, j)] = new(wall, false, SpaceshipWallColour, null); }
                        if (i >= 10 && j <= 4)
                        { Squares[(i, j)] = new(wall, false, SpaceshipWallColour, null); }
                        if (i == 0 || i == 14 || j == 0 || j == 14)
                        {
                            if ((j == 14 && i <= 8 && i >= 6) || ((i == 14 || i == 0) && j <= 8 && j >= 6))
                            { Squares[(i, j)] = new(doorway, true, SpaceshipDoorwayColour, null); }
                            else
                            { Squares[(i, j)] = new(wall, false, SpaceshipWallColour, null); }
                        }
                    }
                }
            }
            if (roomType == intersection)
            {
                for (int i = 0; i <= 14; i++)
                {
                    for (int j = 0; j <= 14; j++)
                    {
                        if (i <= 4 && j <= 4)
                        { Squares[(i, j)] = new(wall, false, SpaceshipWallColour, null); }
                        if (i >= 10 && j <= 4)
                        { Squares[(i, j)] = new(wall, false, SpaceshipWallColour, null); }
                        if (i >= 4 && j >= 10)
                        { Squares[(i, j)] = new(wall, false, SpaceshipWallColour, null); }
                        if (i >= 10 && j >= 10)
                        { Squares[(i, j)] = new(wall, false, SpaceshipWallColour, null); }
                        if (i == 0 || i == 14 || j == 0 || j == 14)
                        {
                            if (((j == 0 || j == 14) && i <= 8 && i >= 6) || ((i == 0 || i == 14) && j <= 8 && j >= 6))
                            { Squares[(i, j)] = new(doorway, true, SpaceshipDoorwayColour, null); }
                            else
                            { Squares[(i, j)] = new(wall, false, SpaceshipWallColour, null); }
                        }
                    }
                }
            }
            if (roomType == empty)
            { return; }

            for (int i = 0; i <= 14; i++)
            {
                for (int j = 0; j <= 14; j++)
                {
                    if (!Squares.ContainsKey((i, j)))
                    {
                        if (RoomType == greenhouse)
                        { Squares.Add((i, j), new(null, true, GreenhouseFloorColour, null)); }
                        else
                        { Squares.Add((i, j), new(null, true, SpaceshipFloorColour, null)); }
                    }
                }
            }

            int rotations;

            if (direction == up)
            { rotations = 0; }
            else if (direction == right)
            { rotations = 1; }
            else if (direction == down)
            { rotations = 2; }
            else if (direction == left)
            { rotations = 3; }
            else { Menu.DrawErrorMessageScreen("Cannot find room direction in Room() in Room.cs"); Environment.Exit(1); return; }

            if (rotations > 0)
            {
                Dictionary<(int, int), Square> newSquares = [];
                int xAndYSizeOfSquaresGrid = 14;

                foreach (KeyValuePair<(int, int), Square> kvp in Squares)
                {
                    for (int i = 0; i < rotations; i++)
                    {
                        newSquares
                        [(kvp.Key.Item2, xAndYSizeOfSquaresGrid - kvp.Key.Item1)]
                        = Squares[kvp.Key];
                    }
                }

                Squares = newSquares;
            }
        }

        public static Directions? OppositeOfDirection(Directions direction)
        { return direction == up ? down : direction == right ? left : direction == down ? up : direction == left ? right : null; }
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