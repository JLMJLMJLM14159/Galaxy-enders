using MemoryPack;
using static Galaxy_enders.Constants.Map.Room.RoomTypes;
using static Galaxy_enders.Constants.Map.Square.SquareTypes;
using static Galaxy_enders.Constants.EnumsAndScripts.DirectionsClass;
using static Galaxy_enders.Constants.EnumsAndScripts.DirectionsClass.Directions;
using static Galaxy_enders.Constants.Signal.Verbs;
using static Galaxy_enders.Constants.Signal.Nouns;
using static Galaxy_enders.Constants.EnumsAndScripts.Colors;
using System.IO.Pipelines;

namespace Galaxy_enders.Constants.Map
{
    [MemoryPackable]
    public partial class Room
    {
        public RoomTypes RoomType { get; set; }
        public Dictionary<(int, int), Square> Squares { get; set; } = [];
        public Directions Direction { get; set; }
        public enum RoomTypes
        {
            control_room,
            spaceship,
            decompression_chamber,
            merchant_room,
            greenhouse,
            battle_room,
            boss_room,
            corridor,
            turn,
            junction,
            intersection,
        }

        public static Directions[] GetDirectionsFromRoomType(RoomTypes roomType)
        {
            if (roomType == control_room) { return [up, right, down, left]; }
            if (roomType == spaceship) { return [up]; }
            if (roomType == RoomTypes.decompression_chamber) { return [up, down]; }
            if (roomType == merchant_room) { return [down]; }
            if (roomType == greenhouse) { return [up, right, down, left]; }
            if (roomType == battle_room) { return [down]; }
            if (roomType == boss_room) { return [down]; }
            if (roomType == corridor) { return [up, down]; }
            if (roomType == turn) { return [right, down]; }
            if (roomType == junction) { return [up, right, left]; }
            if (roomType == intersection) { return [up, right, down, left]; }

            return [];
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
                        { Squares[(i, j)] = new(Square.SquareTypes.terminal, false, SpaceshipFloorColor, new("Hack terminal", loot, Signal.Nouns.terminal, false)); }
                        if (((i == 0 || i == 14) && j <= 8 && j >= 6) || ((j == 0 || j == 14) && i <= 8 && i >= 6))
                        { Squares[(i, j)] = new(doorway, false, SpaceshipDoorwayColor, null); }
                        if (i == 0 || i == 14 || j == 0 || j == 14)
                        { Squares[(i, j)] = new(wall, false, SpaceshipWallColor, null); }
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
                        { Squares[(i, j)] = new(Square.SquareTypes.vending_machine, false, SpaceshipFloorColor, new("View items in vending machine", openmenu, Signal.Nouns.vending_machine, false)); }
                        if (i <= 4 || i == 14 || j >= 10 || j <= 4)
                        {
                            if (i == 14 && j <= 8 && j >= 6)
                            { Squares[(i, j)] = new(doorway, true, SpaceshipDoorwayColor, null); }
                            else
                            { Squares[(i, j)] = new(wall, false, SpaceshipWallColor, null); }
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
                        { Squares[(i, j)] = new(wall, false, SpaceshipWallColor, null); }
                        if (j == 0 || j == 14)
                        {
                            if (i <= 8 && i >= 6)
                            { Squares[(i, j)] = new(doorway, true, SpaceshipDoorwayColor, null); }
                            else
                            { Squares[(i, j)] = new(wall, false, SpaceshipWallColor, null); }
                        }
                        if ((i == 5 && j == 1) || (i == 9 && j == 13))
                        { Squares[(i, j)] = new(button, false, SpaceshipFloorColor, new("Press button", changelevel, Signal.Nouns.decompression_chamber, false)); }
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
                            { Squares[(i, j)] = new(doorway, true, SpaceshipDoorwayColor, null); }
                            else
                            { Squares[(i, j)] = new(wall, false, SpaceshipWallColor, null); }
                        }
                        if (i == 7 && i == j)
                        { Squares[(i, j)] = new(Square.SquareTypes.merchant, false, SpaceshipFloorColor, new("Talk to merchant", openmenu, Signal.Nouns.merchant, false)); }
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
                        { Squares[(i, j)] = new(fountain, false, GreenhouseFloorColor, null); }
                        if (((i == 0 || i == 14) && j <= 8 && j >= 6) || ((j == 0 || j == 14) && i <= 8 && i >= 6))
                        { Squares[(i, j)] = new(doorway, false, GreenhouseDoorwayColor, null); }
                        if (i == 0 || i == 14 || j == 0 || j == 14)
                        { Squares[(i, j)] = new(wall, false, GreenhouseWallColor, null); }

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
                            { Squares[(i, j)] = new(doorway, true, SpaceshipDoorwayColor, null); }
                            else
                            { Squares[(i, j)] = new(wall, false, SpaceshipWallColor, null); }
                        }
                    }
                }

                int numberOfEnemies = new Random().Next(5, 11);
                while (numberOfEnemies > 0)
                { Squares[(new Random().Next(1, 14), new Random().Next(1, 14))] = new(enemy, true, SpaceshipFloorColor, null); numberOfEnemies--; }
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
                            { Squares[(i, j)] = new(doorway, true, SpaceshipDoorwayColor, null); }
                            else
                            { Squares[(i, j)] = new(wall, false, SpaceshipWallColor, null); }
                        }
                        else if (i == 7 && i == j)
                        { Squares[(i, j)] = new(boss_summoner, false, SpaceshipFloorColor, new("Summon boss", spawn, boss, false)); }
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
                        { Squares[(i, j)] = new(wall, false, SpaceshipWallColor, null); }
                        else if ((j == 0 || j == 14) && i <= 8 && i >= 6)
                        { Squares[(i, j)] = new(doorway, true, SpaceshipDoorwayColor, null); }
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
                        { Squares[(i, j)] = new(wall, false, SpaceshipWallColor, null); }
                        if (j <= 4)
                        { Squares[(i, j)] = new(wall, false, SpaceshipWallColor, null); }
                        if (i >= 10 && j >= 10)
                        { Squares[(i, j)] = new(wall, false, SpaceshipWallColor, null); }
                        if (i == 0 || i == 14 || j == 0 || j == 14)
                        {
                            if ((j == 14 && i <= 8 && i >= 6) || (i == 14 && j <= 8 && j >= 6))
                            { Squares[(i, j)] = new(doorway, true, SpaceshipDoorwayColor, null); }
                            else
                            { Squares[(i, j)] = new(wall, false, SpaceshipWallColor, null); }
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
                        { Squares[(i, j)] = new(wall, false, SpaceshipWallColor, null); }
                        if (i <= 4 && j <= 4)
                        { Squares[(i, j)] = new(wall, false, SpaceshipWallColor, null); }
                        if (i >= 10 && j <= 4)
                        { Squares[(i, j)] = new(wall, false, SpaceshipWallColor, null); }
                        if (i == 0 || i == 14 || j == 0 || j == 14)
                        {
                            if ((j == 14 && i <= 8 && i >= 6) || ((i == 14 || i == 0) && j <= 8 && j >= 6))
                            { Squares[(i, j)] = new(doorway, true, SpaceshipDoorwayColor, null); }
                            else
                            { Squares[(i, j)] = new(wall, false, SpaceshipWallColor, null); }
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
                        { Squares[(i, j)] = new(wall, false, SpaceshipWallColor, null); }
                        if (i >= 10 && j <= 4)
                        { Squares[(i, j)] = new(wall, false, SpaceshipWallColor, null); }
                        if (i <= 4 && j >= 10)
                        { Squares[(i, j)] = new(wall, false, SpaceshipWallColor, null); }
                        if (i >= 10 && j >= 10)
                        { Squares[(i, j)] = new(wall, false, SpaceshipWallColor, null); }
                        if (i == 0 || i == 14 || j == 0 || j == 14)
                        {
                            if (((j == 0 || j == 14) && i <= 8 && i >= 6) || ((i == 0 || i == 14) && j <= 8 && j >= 6))
                            { Squares[(i, j)] = new(doorway, true, SpaceshipDoorwayColor, null); }
                            else
                            { Squares[(i, j)] = new(wall, false, SpaceshipWallColor, null); }
                        }
                    }
                }
            }

            for (int i = 0; i <= 14; i++)
            {
                for (int j = 0; j <= 14; j++)
                {
                    if (!Squares.ContainsKey((i, j)))
                    {
                        if (RoomType == greenhouse)
                        { Squares.Add((i, j), new(null, true, GreenhouseFloorColor, null)); }
                        else
                        { Squares.Add((i, j), new(null, true, SpaceshipFloorColor, null)); }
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
            else
            { rotations = 3; }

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
    }
}