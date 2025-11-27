using MemoryPack;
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

            for (int i = 0; i < 8; i++) { for (int j = 0; j < 8; j++) { Rooms[(i, j)] = null; } }

            if (WhatsThere == mystery || WhatsThere == elite)
            {
                while (true)
                {
                    Rooms.Clear();

                    int numberOfRoomsLeft = 27;
                    Rooms[(4, 4)] = new(control_room, down);

                    int spaceshipPos = new Random().Next(0, 8);
                    while (spaceshipPos > 2 && spaceshipPos < 6)
                    { spaceshipPos = new Random().Next(0, 8); }
                    Rooms[(4, spaceshipPos)] = new(spaceship, down);
                    Rooms[
                        (4, spaceshipPos > 4 ? spaceshipPos - 1 : spaceshipPos + 1)
                    ] = new(decompression_chamber, down);

                    for (int i = 1; i <= 4; i++)
                    {
                        (int, int) potentialPlaces;

                        if (i == 1) { potentialPlaces = (4, 3); }
                        else if (i == 2) { potentialPlaces = (5, 4); }
                        else if (i == 3) { potentialPlaces = (4, 5); }
                        else { potentialPlaces = (3, 4); }

                        if (!Rooms.ContainsKey(potentialPlaces))
                        { Rooms[potentialPlaces] = new(intersection, up); }
                    }

                    List<(int, int)> failedRooms = [];
                    while (numberOfRoomsLeft > 0 && failedRooms.Count < 81)
                    {
                        (int, int) testingRoomCoord = (new Random().Next(0, 8), new Random().Next(0, 8));
                        if (Rooms.ContainsKey(testingRoomCoord) || failedRooms.Contains(testingRoomCoord))
                        { continue; }

                        Directions[] availableDirections = FindAvailableAdjacentRooms(testingRoomCoord);

                        if (availableDirections.Length == 1)
                        {
                            Rooms[testingRoomCoord] = new(battle_room, availableDirections[0]);
                            failedRooms.Clear();
                            numberOfRoomsLeft--;
                            continue;
                        }

                        if (availableDirections.Length >= 2)
                        {
                            Rooms[testingRoomCoord] = new(intersection, up);
                            failedRooms.Clear();
                            numberOfRoomsLeft--;
                            continue;
                        }

                        failedRooms.Add(testingRoomCoord);
                    }

                    if (numberOfRoomsLeft == 0)
                    {
                        for (int i = 0; i <= 8; i++)
                        {
                            for (int j = 0; j <= 8; j++)
                            {
                                (int, int) testingRoomCoord = (i, j);

                                if (Rooms.ContainsKey(testingRoomCoord))
                                {
                                    try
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
                                    catch { }
                                }
                            }
                        }

                        break;
                    }
                }
            }
            if (WhatsThere == merchant)
            {
                Rooms[(3, 4)] = new(spaceship, right);
                Rooms[(4, 4)] = new(decompression_chamber, right);
                Rooms[(5, 4)] = new(merchant_room, right);
            }
            if (WhatsThere == civilisation)
            {
                Rooms[(4, 6)] = new(spaceship, up);
                Rooms[(4, 5)] = new(decompression_chamber, up);
                Rooms[(4, 4)] = new(greenhouse, up);
            }
            if (WhatsThere == boss)
            {
                Rooms[(2, 4)] = new(spaceship, right);
                Rooms[(3, 4)] = new(decompression_chamber, right);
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
                c.Item1.Item1 >= 0 && c.Item1.Item1 < 8 &&
                c.Item1.Item2 >= 0 && c.Item1.Item2 < 8) 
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