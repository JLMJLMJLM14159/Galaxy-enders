using MemoryPack;
using Vertex;
using VectorInt;
using static Galaxy_enders.Constants.Map.Room;
using static Galaxy_enders.Constants.Map.Room.RoomTypes;
using static Galaxy_enders.Constants.Map.Location.LocationTypes;
using static Galaxy_enders.Constants.EnumsAndScripts.DirectionsClass;
using static Galaxy_enders.Constants.EnumsAndScripts.DirectionsClass.Directions;

namespace Galaxy_enders.Constants.Map
{
    [MemoryPackable]
    public partial class Location
    {
        public LocationTypes WhatsThere { get; set; }
        public Grid<Room?> Rooms { get; set; } = new((new(0, 0), new(9, 9)));
        public VectorInt2 SpaceshipLocation { get; set; }
        public enum LocationTypes
        {
            mystery,
            elite,
            merchant,
            civilisation,
            boss,
            not_allowed
        }

        public Location(LocationTypes whatsThere)
        {
            WhatsThere = whatsThere;

            for (int i = 0; i < 9; i++) { for (int j = 0; j < 9; j++) { Rooms[(i, j)] = null; } }

            if (WhatsThere == mystery || WhatsThere == elite)
            {
                failedRoomGenFallback:

                for (int i = 0; i < 9; i++) { for (int j = 0; j < 9; j++) { Rooms[(i, j)] = null; } }
                Random random = new();
                int numberOfRoomsLeft = 27;
                Rooms[(4, 4)] = new(control_room, down);

                int spaceshipPos = random.Next(2) * 8;
                SpaceshipLocation = new(4, spaceshipPos);
                Rooms[(4, spaceshipPos)] = new(spaceship, down);
                Rooms[(4, spaceshipPos > 4 ? 7 : 1)] = new(intersection, spaceshipPos == 7 ? up : down);
                Rooms[(4, spaceshipPos > 4 ? 6 : 2)] = new(intersection, spaceshipPos == 7 ? up : down);
                Rooms[(4, spaceshipPos > 4 ? 5 : 3)] = new(intersection, spaceshipPos == 7 ? up : down);

                while (numberOfRoomsLeft > 0)
                {
                    List<VectorInt2> potentialRooms = [];

                    foreach (KeyValuePair<VectorInt2, Room?> testingRoomKvp in ((Dictionary<VectorInt2, Room?>)Rooms).Where(i => i.Value != null))
                    {
                        VectorInt2 testingRoomCoord = testingRoomKvp.Key;

                        List<VectorInt2> potentialPotentialRooms = [];

                        foreach (Directions direction in FindAvailableAdjacentRooms(testingRoomCoord))
                        {
                            if (GetAdjacentRoomCoordFromDirection(testingRoomCoord, direction) != null)
                            { potentialPotentialRooms.Add(GetAdjacentRoomCoordFromDirection(testingRoomCoord, direction)!.Value); }
                        }
                        
                        foreach (VectorInt2 potentialPotentialRoom in potentialPotentialRooms)
                        {
                            if (!potentialRooms.Contains(potentialPotentialRoom))
                            { potentialRooms.Add(potentialPotentialRoom); }
                        }
                    }

                    if (potentialRooms.Count == 0) { goto failedRoomGenFallback; }
                    else
                    {
                        Rooms[potentialRooms[random.Next(potentialRooms.Count)]] = new(intersection, up);
                        numberOfRoomsLeft--;
                    }
                }

                // CONTINUE ROOMS BUILDING FROM POTENTIAL ROOMS

                if (numberOfRoomsLeft == 0)
                {
                    for (int i = 0; i < 9; i++)
                    {
                        for (int j = 0; j < 9; j++)
                        {
                            (int, int) testingRoomCoord = (i, j);

                            if (Rooms[testingRoomCoord] != null)
                            {
                                if (Rooms[testingRoomCoord]!.RoomType != spaceship)
                                {
                                    if (Rooms[testingRoomCoord]!.RoomType == intersection)
                                    {
                                        Directions[] availableDirections = FindAvailableAdjacentRooms((i, j));

                                        if (availableDirections.Length == 1)
                                        { Rooms[testingRoomCoord] = new(battle_room, availableDirections[0]); }
                                        if (availableDirections.Length == 2)
                                        {
                                            if (availableDirections[1] == OppositeOfDirection(availableDirections[0]))
                                            { Rooms[testingRoomCoord] = new(corridor, availableDirections[0]); }
                                            else if (availableDirections[0] != left)
                                            { Rooms[testingRoomCoord] = new(turn, availableDirections[0]); }
                                            else { Rooms[testingRoomCoord] = new(turn, left); }
                                        }
                                        if (availableDirections.Length == 3)
                                        {
                                            List<Directions> directionsList = [up, right, down, left];
                                            foreach (Directions direction in availableDirections)
                                            { directionsList.Remove(direction); }
                                            Rooms[testingRoomCoord] = new(junction, OppositeOfDirection(directionsList[0]));
                                        }
                                        if (availableDirections.Length == 4)
                                        { Rooms[testingRoomCoord] = new(intersection, up); }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            else
            { SpaceshipLocation = (4, 4); }
            if (WhatsThere == merchant)
            {
                Rooms[(4, 4)] = new(spaceship, right);
                Rooms[(5, 4)] = new(merchant_room, left);
            }
            if (WhatsThere == civilisation)
            {
                Rooms[(4, 4)] = new(spaceship, right);
                Rooms[(5, 4)] = new(greenhouse, up);
            }
            if (WhatsThere == boss)
            {
                Rooms[(4, 4)] = new(spaceship, right);
                Rooms[(5, 4)] = new(boss_room, left);
            }
        }

        public Directions[] FindAvailableAdjacentRooms(VectorInt2 testingRoomCoord)
        {
            List<Directions> availableDirections = [];
            List<(VectorInt2, Directions)> surroundingCoords =
            [
                (testingRoomCoord + VectorInt2.Up, up),
                (testingRoomCoord + VectorInt2.Right, right),
                (testingRoomCoord + VectorInt2.Down, down),
                (testingRoomCoord + VectorInt2.Left, left)
            ];

            surroundingCoords = [ .. surroundingCoords.Where(c => 
                c.Item1.X >= 0 && c.Item1.X < 9 &&
                c.Item1.Y >= 0 && c.Item1.Y < 9) 
            ];

            foreach ((VectorInt2, Directions) surroundingCoord in surroundingCoords)
            {
                if (Rooms[surroundingCoord.Item1] != null)
                {
                    List<Directions> directionsToRotate = GetDirectionsFromRoomType(Rooms[surroundingCoord.Item1]!.RoomType);
                    List<Directions> rotatedDirections = [];

                    foreach (Directions directionToRotate in directionsToRotate)
                    { rotatedDirections.Add((Directions)(((int)directionToRotate + (int)Rooms[surroundingCoord.Item1]!.Direction) % 4)); }

                    if (rotatedDirections.Contains(OppositeOfDirection(surroundingCoord.Item2)))
                    { availableDirections.Add(surroundingCoord.Item2); }
                }
            }

            return [ .. availableDirections ];
        }

        public VectorInt2? GetAdjacentRoomCoordFromDirection(VectorInt2 initialRoomCoord, Directions direction)
        {
            VectorInt2 hopeToReturn = initialRoomCoord + (direction == up ? VectorInt2.Up : direction == right ? VectorInt2.Right : direction == down ? VectorInt2.Down : VectorInt2.Left);
            if (Rooms.InBounds(hopeToReturn))
            { return hopeToReturn; }
            else { return null; }
        }

        public string? GetTextureFromLocationType()
        {
            LocationTypes locationType = WhatsThere;

            if (locationType == mystery) { return "mystery"; }
            if (locationType == elite) { return "elite"; }
            if (locationType == merchant) { return "merchant"; }
            if (locationType == civilisation) { return "civilisation"; }
            if (locationType == boss) { return "boss"; }
            if (locationType == not_allowed) { return "not allowed"; }

            else { return null; }
        }
    }
}