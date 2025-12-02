using MemoryPack;
using static Galaxy_enders.Constants.Map.Room;
using static Galaxy_enders.Constants.Map.Room.RoomTypes;
using static Galaxy_enders.Constants.Map.Location.LocationTypes;
using static Galaxy_enders.Constants.EnumsAndScripts.DirectionsClass;
using static Galaxy_enders.Constants.EnumsAndScripts.DirectionsClass.Directions;
using Galaxy_enders.Constants.EnumsAndScripts;

namespace Galaxy_enders.Constants.Map
{
    [MemoryPackable]
    public partial class Location
    {
        public LocationTypes WhatsThere { get; set; }
        public Dictionary<(int, int), Room?> Rooms { get; set; } = [];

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
                Rooms[(4, spaceshipPos)] = new(spaceship, down);
                Rooms[(4, spaceshipPos > 4 ? 7 : 1)] = new(intersection, spaceshipPos == 7 ? up : down);
                Rooms[(4, spaceshipPos > 4 ? 6 : 2)] = new(intersection, spaceshipPos == 7 ? up : down);
                Rooms[(4, spaceshipPos > 4 ? 5 : 3)] = new(intersection, spaceshipPos == 7 ? up : down);

                while (numberOfRoomsLeft > 0)
                {
                    List<(int, int)> potentialRooms = [];

                    foreach (KeyValuePair<(int, int), Room?> testingRoomKvp in Rooms.Where(i => i.Value != null))
                    {
                        (int, int) testingRoomCoord = testingRoomKvp.Key;

                        List<(int, int)> potentialPotentialRooms = [ .. FindAvailableAdjacentRooms(testingRoomCoord).Select(i => GetAdjacentRoomCoordFromDirection(testingRoomCoord, i)) ];
                        
                        foreach ((int, int) potentialPotentialRoom in potentialPotentialRooms)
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
            if (WhatsThere == merchant)
            {
                Rooms[(3, 4)] = new(spaceship, right);
                Rooms[(4, 4)] = new(merchant_room, right);
            }
            if (WhatsThere == civilisation)
            {
                Rooms[(3, 4)] = new(spaceship, up);
                Rooms[(4, 4)] = new(greenhouse, up);
            }
            if (WhatsThere == boss)
            {
                Rooms[(3, 4)] = new(spaceship, right);
                Rooms[(4, 4)] = new(boss_room, right);
            }
        }

        public Directions[] FindAvailableAdjacentRooms((int, int) testingRoomCoord)
        {
            List<Directions> availableDirections = [];
            List<((int, int), Directions)> surroundingCoords =
            [
                ((testingRoomCoord.Item1, testingRoomCoord.Item2 - 1), up),
                ((testingRoomCoord.Item1 + 1, testingRoomCoord.Item2), right),
                ((testingRoomCoord.Item1, testingRoomCoord.Item2 + 1), down),
                ((testingRoomCoord.Item1 - 1, testingRoomCoord.Item2), left)
            ];

            surroundingCoords = [ .. surroundingCoords.Where(c => 
                c.Item1.Item1 >= 0 && c.Item1.Item1 < 9 &&
                c.Item1.Item2 >= 0 && c.Item1.Item2 < 9) 
            ];

            foreach (((int, int), Directions) surroundingCoord in surroundingCoords)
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

        public static (int, int) GetAdjacentRoomCoordFromDirection((int, int) initialRoomCoord, Directions direction)
        {
            return (
                direction == up ? initialRoomCoord.Item1 - 1 : direction == down ? initialRoomCoord.Item1 + 1 : initialRoomCoord.Item1,
                direction == left ? initialRoomCoord.Item2 - 1 : direction == right ? initialRoomCoord.Item2 + 1 : initialRoomCoord.Item2
            );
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
    }
}