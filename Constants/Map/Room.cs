using MemoryPack;
using VectorInt;
using Vertex;
using static Galaxy_enders.Constants.EnumsAndScripts.DirectionsClass;
using static Galaxy_enders.Constants.EnumsAndScripts.DirectionsClass.Directions;
using static Galaxy_enders.Constants.Map.Room.RoomTypes;
using static Galaxy_enders.Constants.Map.Square.SquareTypes;
using static Galaxy_enders.Constants.Signal.Nouns;
using static Galaxy_enders.Constants.Signal.Verbs;

namespace Galaxy_enders.Constants.Map
{
    [MemoryPackable]
    public partial class Room
    {
        public RoomTypes RoomType { get; set; }
        public Grid<Square?> Squares { get; set; } = new((new(0, 0), new(15, 15)));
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
        private readonly Dictionary<Directions, (int, int, bool)> _doorwayLocationInRooms = new () { //FIRST INT IS FOR THE X, SECOND FOR THE Y, AND BOOL FOR WHETHER X CAN BE 1 BIGGER/SMALLER
            { up, (7, 0, true) },
            { right, (14, 7, false) },
            { down, (7, 14, true) },
            { left, (0, 7, false) }
        };

        public static List<Directions> GetDirectionsFromRoomType(RoomTypes roomType)
        {
            if (roomType == control_room) { return [up, right, down, left]; }
            if (roomType == spaceship) { return [up]; }
            if (roomType == merchant_room) { return [up]; }
            if (roomType == greenhouse) { return [up, right, down, left]; }
            if (roomType == battle_room) { return [up]; }
            if (roomType == boss_room) { return [up]; }
            if (roomType == corridor) { return [up, down]; }
            if (roomType == turn) { return [up, right]; }
            if (roomType == junction) { return [up, right, left]; }
            if (roomType == intersection) { return [up, right, down, left]; }

            return [];
        }
        
        public Room(RoomTypes roomType, Directions direction, Location location, VectorInt2 roomCoord)
        {
            RoomType = roomType;
            Direction = direction;

            for (int i = 0; i <= 14; i++) { for (int j = 0; j <= 14; j++) { { Squares[(i, j)] = null; } } }

            if (roomType == control_room)
            {
                for (int i = 0; i <= 14; i++)
                {
                    for (int j = 0; j <= 14; j++)
                    {
                        if (i == 7 && i == j)
                        { Squares[(i, j)] = new(Square.SquareTypes.terminal, new("Hack terminal", loot, Signal.Nouns.terminal, false), RoomType); }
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
                        if (i == 5 && j == 9)
                        { Squares[(i, j)] = new(Square.SquareTypes.vending_machine, new("View items in vending machine", openmenu, Signal.Nouns.vending_machine, false), RoomType); }
                        if (i <= 4 || i >= 10 || j >= 10 || j == 0)
                        {
                            if (i <= 8 && i >= 6 && j == 0)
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
                        if (i == 0 || i == 14 || j == 0 || j == 14)
                        { Squares[(i, j)] = new(wall, null, RoomType); }
                        if (((i == 0 || i == 14) && j <= 8 && j >= 6) || ((j == 0 || j == 14) && i <= 8 && i >= 6))
                        { Squares[(i, j)] = new(doorway, null, RoomType); }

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
                            if (j == 0 && i <= 8 && i >= 6)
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
                            if (j == 0 && i <= 8 && i >= 6)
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
                        if (i <= 4 || i >= 10 || ((j == 14 || j == 0) && (i == 5 || i == 9)))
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
                        if (j >= 10)
                        { Squares[(i, j)] = new(wall, null, RoomType); }
                        if (i >= 10 && j <= 4)
                        { Squares[(i, j)] = new(wall, null, RoomType); }
                        if (i == 0 || i == 14 || j == 0 || j == 14)
                        {
                            if ((j == 0 && i <= 8 && i >= 6) || (i == 14 && j <= 8 && j >= 6))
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
                            if ((j == 0 && i <= 8 && i >= 6) || ((i == 14 || i == 0) && j <= 8 && j >= 6))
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

            Grid<Square?> bigStepChangingSquares = Squares;

            int size = 15;

            for (int step = 0; step < (int)Direction; step++)
            {
                Grid<Square?> smallStep = new((new(0, 0), new(15, 15)));

                foreach (KeyValuePair<VectorInt2, Square?> kvp in (Dictionary<VectorInt2, Square?>)bigStepChangingSquares)
                {
                    int x = kvp.Key.X;
                    int y = kvp.Key.Y;

                    (int, int) newKey = (size - 1 - y, x);

                    smallStep[newKey] = kvp.Value;
                }

                bigStepChangingSquares = smallStep;
            }

            Squares = bigStepChangingSquares;

            if (new List<RoomTypes>([spaceship, control_room]).Contains(RoomType))
            {
                List<Directions> adjacentRoomDirections = location.FindAdjacentRooms(roomCoord, true);
                foreach (Directions adjacentRoomDirection in adjacentRoomDirections)
                {
                    VectorInt2 middleOfDoorway = new(_doorwayLocationInRooms[adjacentRoomDirection].Item1, _doorwayLocationInRooms[adjacentRoomDirection].Item2);

                    Squares[(_doorwayLocationInRooms[adjacentRoomDirection].Item3 ? _doorwayLocationInRooms[adjacentRoomDirection].Item1 - 1 : _doorwayLocationInRooms[adjacentRoomDirection].Item1, !_doorwayLocationInRooms[adjacentRoomDirection].Item3 ? _doorwayLocationInRooms[adjacentRoomDirection].Item2 - 1 : _doorwayLocationInRooms[adjacentRoomDirection].Item2)] = new(doorway, null, RoomType);
                    Squares[middleOfDoorway] = new(doorway, null, RoomType);
                    Squares[(_doorwayLocationInRooms[adjacentRoomDirection].Item3 ? _doorwayLocationInRooms[adjacentRoomDirection].Item1 + 1 : _doorwayLocationInRooms[adjacentRoomDirection].Item1, !_doorwayLocationInRooms[adjacentRoomDirection].Item3 ? _doorwayLocationInRooms[adjacentRoomDirection].Item2 + 1 : _doorwayLocationInRooms[adjacentRoomDirection].Item2)] = new(doorway, null, RoomType);

                    Squares[_doorwayLocationInRooms[adjacentRoomDirection].Item3 ? (int.Abs(_doorwayLocationInRooms[adjacentRoomDirection].Item3 ? _doorwayLocationInRooms[adjacentRoomDirection].Item2 : _doorwayLocationInRooms[adjacentRoomDirection].Item1 - 1), 7) : (7, int.Abs(_doorwayLocationInRooms[adjacentRoomDirection].Item3 ? _doorwayLocationInRooms[adjacentRoomDirection].Item2 : _doorwayLocationInRooms[adjacentRoomDirection].Item1 - 1))] = null;
                    Squares[_doorwayLocationInRooms[adjacentRoomDirection].Item3 ? (int.Abs(_doorwayLocationInRooms[adjacentRoomDirection].Item3 ? _doorwayLocationInRooms[adjacentRoomDirection].Item2 : _doorwayLocationInRooms[adjacentRoomDirection].Item1 - 2), 7) : (7, int.Abs(_doorwayLocationInRooms[adjacentRoomDirection].Item3 ? _doorwayLocationInRooms[adjacentRoomDirection].Item2 : _doorwayLocationInRooms[adjacentRoomDirection].Item1 - 2))] = null;
                    Squares[_doorwayLocationInRooms[adjacentRoomDirection].Item3 ? (int.Abs(_doorwayLocationInRooms[adjacentRoomDirection].Item3 ? _doorwayLocationInRooms[adjacentRoomDirection].Item2 : _doorwayLocationInRooms[adjacentRoomDirection].Item1 - 3), 7) : (7, int.Abs(_doorwayLocationInRooms[adjacentRoomDirection].Item3 ? _doorwayLocationInRooms[adjacentRoomDirection].Item2 : _doorwayLocationInRooms[adjacentRoomDirection].Item1 - 3))] = null;
                    Squares[_doorwayLocationInRooms[adjacentRoomDirection].Item3 ? (int.Abs(_doorwayLocationInRooms[adjacentRoomDirection].Item3 ? _doorwayLocationInRooms[adjacentRoomDirection].Item2 : _doorwayLocationInRooms[adjacentRoomDirection].Item1 - 4), 7) : (7, int.Abs(_doorwayLocationInRooms[adjacentRoomDirection].Item3 ? _doorwayLocationInRooms[adjacentRoomDirection].Item2 : _doorwayLocationInRooms[adjacentRoomDirection].Item1 - 4))] = null;

                }
            }
        }

        public void RefreshRoomDoorways(Location location, VectorInt2 roomCoord)
        {
            if (new List<RoomTypes>([spaceship, control_room]).Contains(RoomType))
            {
                List<Directions> adjacentRoomDirections = location.FindAdjacentRooms(roomCoord, true);
                foreach (Directions adjacentRoomDirection in adjacentRoomDirections)
                {
                    VectorInt2 middleOfDoorway = new(_doorwayLocationInRooms[adjacentRoomDirection].Item1, _doorwayLocationInRooms[adjacentRoomDirection].Item2);

                    Squares[(_doorwayLocationInRooms[adjacentRoomDirection].Item3 ? _doorwayLocationInRooms[adjacentRoomDirection].Item1 - 1 : _doorwayLocationInRooms[adjacentRoomDirection].Item1, !_doorwayLocationInRooms[adjacentRoomDirection].Item3 ? _doorwayLocationInRooms[adjacentRoomDirection].Item2 - 1 : _doorwayLocationInRooms[adjacentRoomDirection].Item2)] = new(doorway, null, RoomType);
                    Squares[middleOfDoorway] = new(doorway, null, RoomType);
                    Squares[(_doorwayLocationInRooms[adjacentRoomDirection].Item3 ? _doorwayLocationInRooms[adjacentRoomDirection].Item1 + 1 : _doorwayLocationInRooms[adjacentRoomDirection].Item1, !_doorwayLocationInRooms[adjacentRoomDirection].Item3 ? _doorwayLocationInRooms[adjacentRoomDirection].Item2 + 1 : _doorwayLocationInRooms[adjacentRoomDirection].Item2)] = new(doorway, null, RoomType);

                    Squares[_doorwayLocationInRooms[adjacentRoomDirection].Item3 ? (int.Abs(_doorwayLocationInRooms[adjacentRoomDirection].Item3 ? _doorwayLocationInRooms[adjacentRoomDirection].Item2 : _doorwayLocationInRooms[adjacentRoomDirection].Item1 - 1), 7) : (7, int.Abs(_doorwayLocationInRooms[adjacentRoomDirection].Item3 ? _doorwayLocationInRooms[adjacentRoomDirection].Item2 : _doorwayLocationInRooms[adjacentRoomDirection].Item1 - 1))] = null;
                    Squares[_doorwayLocationInRooms[adjacentRoomDirection].Item3 ? (int.Abs(_doorwayLocationInRooms[adjacentRoomDirection].Item3 ? _doorwayLocationInRooms[adjacentRoomDirection].Item2 : _doorwayLocationInRooms[adjacentRoomDirection].Item1 - 2), 7) : (7, int.Abs(_doorwayLocationInRooms[adjacentRoomDirection].Item3 ? _doorwayLocationInRooms[adjacentRoomDirection].Item2 : _doorwayLocationInRooms[adjacentRoomDirection].Item1 - 2))] = null;
                    Squares[_doorwayLocationInRooms[adjacentRoomDirection].Item3 ? (int.Abs(_doorwayLocationInRooms[adjacentRoomDirection].Item3 ? _doorwayLocationInRooms[adjacentRoomDirection].Item2 : _doorwayLocationInRooms[adjacentRoomDirection].Item1 - 3), 7) : (7, int.Abs(_doorwayLocationInRooms[adjacentRoomDirection].Item3 ? _doorwayLocationInRooms[adjacentRoomDirection].Item2 : _doorwayLocationInRooms[adjacentRoomDirection].Item1 - 3))] = null;
                    Squares[_doorwayLocationInRooms[adjacentRoomDirection].Item3 ? (int.Abs(_doorwayLocationInRooms[adjacentRoomDirection].Item3 ? _doorwayLocationInRooms[adjacentRoomDirection].Item2 : _doorwayLocationInRooms[adjacentRoomDirection].Item1 - 4), 7) : (7, int.Abs(_doorwayLocationInRooms[adjacentRoomDirection].Item3 ? _doorwayLocationInRooms[adjacentRoomDirection].Item2 : _doorwayLocationInRooms[adjacentRoomDirection].Item1 - 4))] = null;

                }
            }
        }

        [MemoryPackConstructor]
        public Room(RoomTypes roomType, Grid<Square?> squares, Directions direction)
        {
            RoomType = roomType;
            Squares = squares;
            Direction = direction;
        }
    }
}