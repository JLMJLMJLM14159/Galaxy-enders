using MessagePack;
using static Galaxy_enders.Constants.Room;
using static Galaxy_enders.Constants.Room.RoomTypes;
using static Galaxy_enders.Constants.Location.LocationTypes;
using static Galaxy_enders.Constants.DirectionsClass;
using static Galaxy_enders.Constants.DirectionsClass.Directions;

namespace Galaxy_enders.Constants
{
    [MessagePackObject(keyAsPropertyName: true)]
    public class Location
    {
        public LocationTypes WhatsThere { get; set; }
        public Dictionary<(int, int), Room> Rooms { get; set; } = [];

        public enum LocationTypes
        {
            empty,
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

            if (WhatsThere == mystery || WhatsThere == elite)
            {
                while (true)
                {
                    Rooms.Clear();

                    int numberOfRoomsLeft = 27;
                    Rooms.Add((4, 4), new(control_room, down));

                    int spaceshipPos = new Random().Next(0, 8);
                    while (spaceshipPos > 2 && spaceshipPos < 6)
                    { spaceshipPos = new Random().Next(0, 8); }
                    Rooms.Add((4, spaceshipPos), new(spaceship, down));
                    Rooms.Add(
                    (4, spaceshipPos > 4 ? spaceshipPos - 1 : spaceshipPos + 1),
                    new(decompression_chamber, down));

                    for (int i = 1; i <= 4; i++)
                    {
                        (int, int) potentialPlaces;

                        if (i == 1) { potentialPlaces = (4, 3); }
                        else if (i == 2) { potentialPlaces = (5, 4); }
                        else if (i == 3) { potentialPlaces = (4, 5); }
                        else if (i == 4) { potentialPlaces = (3, 4); }
                        else { Menu.DrawErrorMessageScreen("Could not find i in Location() in Location.cs"); Environment.Exit(1); return; }

                        if (!Rooms.ContainsKey(potentialPlaces))
                        { Rooms.Add(potentialPlaces, new(intersection, up)); }
                    }

                    List<(int, int)> failedRooms = [];
                    while (numberOfRoomsLeft > 0 && failedRooms.Count < 81)
                    {
                        (int, int) testingRoomCoord = (new Random().Next(0, 8), new Random().Next(0, 8));
                        if (Rooms.ContainsKey(testingRoomCoord) || failedRooms.Contains(testingRoomCoord))
                        { continue; }

                        (Directions[] availableDirections, int[][] surroundingRooms) = FindAvailableAdjacentRooms(testingRoomCoord);

                        if (availableDirections.Length == 1)
                        {
                            Rooms.Add(testingRoomCoord, new(battle_room, availableDirections[0]));
                            failedRooms.Clear();
                            numberOfRoomsLeft--;
                            continue;
                        }

                        if (availableDirections.Length >= 2 && availableDirections.Length <= 4)
                        {
                            Rooms.Add(testingRoomCoord, new(intersection, up));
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

                                if (Rooms.ContainsKey((i, j)))
                                {
                                    if (Rooms[(i, j)].RoomType == intersection)
                                    {
                                        (Directions[] availableDirections, _) = FindAvailableAdjacentRooms((i, j));

                                        if (availableDirections.Length == 1)
                                        { Rooms.Add(testingRoomCoord, new(battle_room, availableDirections[0])); }
                                        if (availableDirections.Length == 2)
                                        {
                                            if (availableDirections[1] == OppositeOfDirection(availableDirections[0]))
                                            { Rooms.Add(testingRoomCoord, new(corridor, availableDirections[0])); }
                                            else if (availableDirections[0] != left)
                                            { Rooms.Add(testingRoomCoord, new(turn, availableDirections[0])); }
                                            else { Rooms.Add(testingRoomCoord, new(turn, left)); }
                                        }
                                        if (availableDirections.Length == 3)
                                        {
                                            List<Directions> directionsList = [up, right, down, left];
                                            foreach (Directions direction in availableDirections)
                                            { directionsList.Remove(direction); }

                                            Rooms.Add(testingRoomCoord, new(junction, OppositeOfDirection(directionsList[0])!.Value));
                                        }
                                        if (availableDirections.Length == 4)
                                        { Rooms.Add(testingRoomCoord, new(intersection, up)); }
                                    }
                                }
                            }
                        }

                        break;
                    }
                }
            }
            if (WhatsThere == merchant)
            {
                Rooms.Add((3, 4), new(spaceship, right));
                Rooms.Add((4, 4), new(decompression_chamber, right));
                Rooms.Add((5, 4), new(merchant_room, right));
            }
            if (WhatsThere == civilisation)
            {
                Rooms.Add((4, 6), new(spaceship, up));
                Rooms.Add((4, 5), new(decompression_chamber, up));
                Rooms.Add((4, 4), new(greenhouse, up));
            }
            if (WhatsThere == boss)
            {
                Rooms.Add((2, 4), new(spaceship, right));
                Rooms.Add((3, 4), new(decompression_chamber, right));
                Rooms.Add((4, 4), new(boss_room, right));
            }

            for (int i = 0; i <= 8; i++)
            {
                for (int j = 0; j <= 8; j++)
                {
                    if (!Rooms.ContainsKey((i, j)))
                    { Rooms[(i, j)] = new(RoomTypes.empty, up); }
                }
            }
        }

        public (Directions[], int[][]) FindAvailableAdjacentRooms((int, int) testingRoomCoord)
        {
            List<Directions> dataToEdit = [];

            try
            {
                if (Rooms[(testingRoomCoord.Item1, testingRoomCoord.Item2 - 1)].RoomType == RoomTypes.empty)
                { dataToEdit.Add(up); }
            }
            catch { dataToEdit.Add(up); }
            try
            {
                if (Rooms[(testingRoomCoord.Item1 - 1, testingRoomCoord.Item2)].RoomType == RoomTypes.empty)
                { dataToEdit.Add(right); }
            }
            catch { dataToEdit.Add(right); }
            try
            {
                if (Rooms[(testingRoomCoord.Item1, testingRoomCoord.Item2 + 1)].RoomType == RoomTypes.empty)
                { dataToEdit.Add(down); }
            }
            catch { dataToEdit.Add(down); }
            try
            {
                if (Rooms[(testingRoomCoord.Item1 + 1, testingRoomCoord.Item2)].RoomType == RoomTypes.empty)
                { dataToEdit.Add(left); }
            }
            catch { dataToEdit.Add(left); }

            List<Directions> availableDirections = [];
            List<List<int>> surroundingCoords = [];

            for (int i = 0; i <= dataToEdit.Count - 1; i++)
            { availableDirections.Add(OppositeOfDirection(dataToEdit[i])!.Value); }

            foreach (Directions direction in availableDirections)
            {
                if (direction == up)
                { surroundingCoords.Add([testingRoomCoord.Item1, testingRoomCoord.Item2 - 1]); }
                if (direction == right)
                { surroundingCoords.Add([testingRoomCoord.Item1 + 1, testingRoomCoord.Item2]); }
                if (direction == down)
                { surroundingCoords.Add([testingRoomCoord.Item1, testingRoomCoord.Item2 + 1]); }
                if (direction == left)
                { surroundingCoords.Add([testingRoomCoord.Item1 - 1, testingRoomCoord.Item2]); }
            }

            return ([.. availableDirections], [.. surroundingCoords.Select(c => c.ToArray())]);
        }

        public string? GetTextureFromSectionType()
        {
            LocationTypes locationType = WhatsThere;

            if (locationType == LocationTypes.empty) { return "empty"; }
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