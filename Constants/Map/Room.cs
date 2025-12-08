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
        public Dictionary<(int, int), Square?> Squares { get; set; } = [];
        public Directions Direction { get; set; }
        public enum RoomTypes
        {
            control_room,
            spaceship,
            merchant_room,
            greenhouse,
            battle_room,
            boss_room,
            corridor,
            turn,
            junction,
            intersection,
        }

        public static List<Directions> GetDirectionsFromRoomType(RoomTypes roomType)
        {
            if (roomType == control_room) { return [up, right, down, left]; }
            if (roomType == spaceship) { return [up]; }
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

            for (int i = 0; i <= 14; i++)
            {
                for (int j = 0; j <= 14; j++)
                {
                    { Squares[(i, j)] = null; }
                }
            }

            if (roomType == control_room)
            {
                for (int i = 0; i <= 14; i++)
                {
                    for (int j = 0; j <= 14; j++)
                    {
                        if (i == 7 && i == j)
                        { Squares[(i, j)] = new(Square.SquareTypes.terminal, new("Hack terminal", loot, Signal.Nouns.terminal, false), RoomType); }
                        if (((i == 0 || i == 14) && j <= 8 && j >= 6) || ((j == 0 || j == 14) && i <= 8 && i >= 6))
                        { Squares[(i, j)] = new(doorway, null, RoomType); }
                        if (i == 0 || i == 14 || j == 0 || j == 14)
                        { Squares[(i, j)] = new(wall, null, RoomType); }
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
                        { Squares[(i, j)] = new(Square.SquareTypes.vending_machine, new("View items in vending machine", openmenu, Signal.Nouns.vending_machine, false), RoomType); }
                        if (i <= 4 || i == 14 || j >= 10 || j <= 4)
                        {
                            if (i == 14 && j <= 8 && j >= 6)
                            { Squares[(i, j)] = new(doorway, null, RoomType); }
                            else
                            { Squares[(i, j)] = new(wall, null, RoomType); }
                        }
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
                            { Squares[(i, j)] = new(doorway, null, RoomType); }
                            else
                            { Squares[(i, j)] = new(wall, null, RoomType); }
                        }
                        if (i == 7 && i == j)
                        { Squares[(i, j)] = new(Square.SquareTypes.merchant, new("Talk to merchant", openmenu, Signal.Nouns.merchant, false), RoomType); }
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
                        { Squares[(i, j)] = new(fountain, null, RoomType); }
                        if (((i == 0 || i == 14) && j <= 8 && j >= 6) || ((j == 0 || j == 14) && i <= 8 && i >= 6))
                        { Squares[(i, j)] = new(doorway, null, RoomType); }
                        if (i == 0 || i == 14 || j == 0 || j == 14)
                        { Squares[(i, j)] = new(wall, null, RoomType); }

                    }
                }
            }
            if (roomType == battle_room)
            {
                Random random = new();
                for (int i = 0; i <= 14; i++)
                {
                    for (int j = 0; j <= 14; j++)
                    {
                        if (i == 0 || i == 14 || j == 0 || j == 14)
                        {
                            if (j == 14 && i <= 8 && i >= 6)
                            { Squares[(i, j)] = new(doorway, null, RoomType); }
                            else
                            { Squares[(i, j)] = new(wall, null, RoomType); }
                        }
                    }
                }

                int numberOfEnemies = random.Next(5, 11);
                while (numberOfEnemies > 0)
                { Squares[(random.Next(1, 14), random.Next(1, 14))] = new(enemy, null, RoomType); numberOfEnemies--; }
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
                            { Squares[(i, j)] = new(doorway, null, RoomType); }
                            else
                            { Squares[(i, j)] = new(wall, null, RoomType); }
                        }
                        else if (i == 7 && i == j)
                        { Squares[(i, j)] = new(boss_summoner, new("Summon boss", spawn, boss, false), RoomType); }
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
                        { Squares[(i, j)] = new(wall, null, RoomType); }
                        else if ((j == 0 || j == 14) && i <= 8 && i >= 6)
                        { Squares[(i, j)] = new(doorway, null, RoomType); }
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
                        { Squares[(i, j)] = new(wall, null, RoomType); }
                        if (j <= 4)
                        { Squares[(i, j)] = new(wall, null, RoomType); }
                        if (i >= 10 && j >= 10)
                        { Squares[(i, j)] = new(wall, null, RoomType); }
                        if (i == 0 || i == 14 || j == 0 || j == 14)
                        {
                            if ((j == 14 && i <= 8 && i >= 6) || (i == 14 && j <= 8 && j >= 6))
                            { Squares[(i, j)] = new(doorway, null, RoomType); }
                            else
                            { Squares[(i, j)] = new(wall, null, RoomType); }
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
                        { Squares[(i, j)] = new(wall, null, RoomType); }
                        if (i <= 4 && j <= 4)
                        { Squares[(i, j)] = new(wall, null, RoomType); }
                        if (i >= 10 && j <= 4)
                        { Squares[(i, j)] = new(wall, null, RoomType); }
                        if (i == 0 || i == 14 || j == 0 || j == 14)
                        {
                            if ((j == 14 && i <= 8 && i >= 6) || ((i == 14 || i == 0) && j <= 8 && j >= 6))
                            { Squares[(i, j)] = new(doorway, null, RoomType); }
                            else
                            { Squares[(i, j)] = new(wall, null, RoomType); }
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
                        { Squares[(i, j)] = new(wall, null, RoomType); }
                        if (i >= 10 && j <= 4)
                        { Squares[(i, j)] = new(wall, null, RoomType); }
                        if (i <= 4 && j >= 10)
                        { Squares[(i, j)] = new(wall, null, RoomType); }
                        if (i >= 10 && j >= 10)
                        { Squares[(i, j)] = new(wall, null, RoomType); }
                        if (i == 0 || i == 14 || j == 0 || j == 14)
                        {
                            if (((j == 0 || j == 14) && i <= 8 && i >= 6) || ((i == 0 || i == 14) && j <= 8 && j >= 6))
                            { Squares[(i, j)] = new(doorway, null, RoomType); }
                            else
                            { Squares[(i, j)] = new(wall, null, RoomType); }
                        }
                    }
                }
            }

            Dictionary<(int, int), Square?> bigStepChangingSquares = Squares;
            Dictionary<(int, int), Square?> smallStepChangingSquares = [];
            int xAndYSizeOfSquaresGrid = 14;

            for (int i = 0; i < (int)Direction; i++)
            {
                foreach (KeyValuePair<(int, int), Square?> kvp in Squares)
                {
                    smallStepChangingSquares
                    [(kvp.Key.Item2, xAndYSizeOfSquaresGrid - kvp.Key.Item1)]
                    = bigStepChangingSquares[kvp.Key];
                }

                bigStepChangingSquares = smallStepChangingSquares;
            }

            Squares = bigStepChangingSquares;
        }
    }
}