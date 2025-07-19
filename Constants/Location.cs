using MessagePack;
using static Galaxy_enders.Constants.Room;
using static Galaxy_enders.Constants.Room.RoomTypes;
using static Galaxy_enders.Constants.Location.LocationTypes;

namespace Galaxy_enders.Constants
{
    [MessagePackObject(keyAsPropertyName: true)]
    public class Location
    {
        public LocationTypes WhatsThere { get; set; }
        public Dictionary<int[], Room> Rooms { get; set; } = [];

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

                    int numberOfRoomsLeft = 7;
                    Rooms.Add([4, 4], new(control_room, "down"));

                    int spaceshipPos = new Random().Next(0, 8);
                    while (spaceshipPos > 2 && spaceshipPos < 6)
                    { spaceshipPos = new Random().Next(0, 8); }
                    Rooms.Add([4, spaceshipPos], new(spaceship, "down"));
                    Rooms.Add(
                    [4, spaceshipPos > 4 ? spaceshipPos - 1 : spaceshipPos + 1],
                    new(decompression_chamber, "down"));

                    for (int i = 1; i <= 4; i++)
                    {
                        int[] potentialPlaces = [];

                        if (i == 1) { potentialPlaces = [4, 3]; }
                        if (i == 2) { potentialPlaces = [5, 4]; }
                        if (i == 3) { potentialPlaces = [4, 5]; }
                        if (i == 4) { potentialPlaces = [3, 4]; }

                        if (!Rooms.ContainsKey(potentialPlaces))
                        { Rooms.Add(potentialPlaces, new(intersection, "up")); }
                    }

                    List<int[]> failedRooms = [];
                    while (numberOfRoomsLeft > 0 && failedRooms.Count < 81)
                    {
                        int[] testingRoomCoord = [new Random().Next(0, 8), new Random().Next(0, 8)];
                        if (Rooms.ContainsKey(testingRoomCoord) || failedRooms.Contains(testingRoomCoord))
                        { continue; }

                        (string[] availableDirections, int[][] surroundingRooms) = FindAvailableAdjacentRooms(testingRoomCoord);

                        if (availableDirections.Length == 1)
                        {
                            Rooms.Add(testingRoomCoord, new(battle_room, availableDirections[0]));
                            failedRooms.Clear();
                            numberOfRoomsLeft--;
                            continue;
                        }

                        if (availableDirections.Length >= 2 && availableDirections.Length <= 4)
                        {
                            Rooms.Add(testingRoomCoord, new(intersection, "up"));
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
                                int[] testingRoomCoord = [i, j];

                                if (Rooms.ContainsKey([i, j]))
                                {
                                    if (Rooms[[i, j]].RoomType == intersection)
                                    {
                                        List<string> dataToEdit = [];

                                        try
                                        {
                                            if (FindRoomDirections(Rooms[[testingRoomCoord[0], testingRoomCoord[1] - 1]].RoomType, "up").Contains("up"))
                                            { dataToEdit.Add("up"); }
                                        }
                                        catch { }
                                        try
                                        {
                                            if (FindRoomDirections(Rooms[[testingRoomCoord[0] - 1, testingRoomCoord[1]]].RoomType, "right").Contains("right"))
                                            { dataToEdit.Add("right"); }
                                        }
                                        catch { }
                                        try
                                        {
                                            if (FindRoomDirections(Rooms[[testingRoomCoord[0], testingRoomCoord[1] + 1]].RoomType, "down").Contains("down"))
                                            { dataToEdit.Add("down"); }
                                        }
                                        catch { }
                                        try
                                        {
                                            if (FindRoomDirections(Rooms[[testingRoomCoord[0] + 1, testingRoomCoord[1]]].RoomType, "left").Contains("left"))
                                            { dataToEdit.Add("left"); }
                                        }
                                        catch { }

                                        List<string> availableDirections = [];

                                        for (int a = 0; i <= dataToEdit.Count - 1; i++)
                                        { availableDirections.Add(OppositeOfDirection(dataToEdit[a])!); }

                                        if (availableDirections.Count == 1)
                                        { Rooms.Add(testingRoomCoord, new(battle_room, availableDirections[0])); }
                                        if (availableDirections.Count == 2)
                                        {
                                            if (availableDirections[1] == OppositeOfDirection(availableDirections[0]))
                                            { Rooms.Add(testingRoomCoord, new(corridor, availableDirections[0])); }
                                            else if (availableDirections[0] != "left")
                                            { Rooms.Add(testingRoomCoord, new(turn, availableDirections[0])); }
                                            else { Rooms.Add(testingRoomCoord, new(turn, "left")); }
                                        }
                                        if (availableDirections.Count == 3)
                                        {
                                            List<string> directionsList = ["up", "right", "down", "left"];
                                            foreach (string direction in availableDirections)
                                            { directionsList.Remove(direction); }

                                            Rooms.Add(testingRoomCoord, new(junction, OppositeOfDirection(directionsList[0])!));
                                        }
                                        if (availableDirections.Count == 4)
                                        { Rooms.Add(testingRoomCoord, new(intersection, "up")); }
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
                Rooms.Add([3, 4], new(spaceship, "right"));
                Rooms.Add([4, 4], new(decompression_chamber, "right"));
                Rooms.Add([5, 4], new(merchant_room, "right"));
            }
            if (WhatsThere == civilisation)
            {
                Rooms.Add([4, 6], new(spaceship, "up"));
                Rooms.Add([4, 5], new(decompression_chamber, "up"));
                Rooms.Add([4, 4], new(greenhouse, "up"));
            }
            if (WhatsThere == boss)
            {
                Rooms.Add([2, 4], new(spaceship, "right"));
                Rooms.Add([3, 4], new(decompression_chamber, "right"));
                Rooms.Add([4, 4], new(boss_room, "right"));
            }

            for (int i = 0; i <= 8; i++)
            {
                for (int j = 0; j <= 8; j++)
                {
                    if (!Rooms.ContainsKey([i, j]))
                    { Rooms[[i, j]] = new(RoomTypes.empty, "up"); }
                }
            }
        }

        public (string[], int[][]) FindAvailableAdjacentRooms(int[] testingRoomCoord)
        {
            List<string> dataToEdit = [];

            try
            {
                if (Rooms[[testingRoomCoord[0], testingRoomCoord[1] - 1]].RoomType == RoomTypes.empty)
                { dataToEdit.Add("up"); }
            }
            catch { dataToEdit.Add("up"); }
            try
            {
                if (Rooms[[testingRoomCoord[0] - 1, testingRoomCoord[1]]].RoomType == RoomTypes.empty)
                { dataToEdit.Add("right"); }
            }
            catch { dataToEdit.Add("right"); }
            try
            {
                if (Rooms[[testingRoomCoord[0], testingRoomCoord[1] + 1]].RoomType == RoomTypes.empty)
                { dataToEdit.Add("down"); }
            }
            catch { dataToEdit.Add("down"); }
            try
            {
                if (Rooms[[testingRoomCoord[0] + 1, testingRoomCoord[1]]].RoomType == RoomTypes.empty)
                { dataToEdit.Add("left"); }
            }
            catch { dataToEdit.Add("left"); }

            List<string> availableDirections = [];
            List<List<int>> surroundingCoords = [];

            for (int i = 0; i <= dataToEdit.Count - 1; i++)
            { availableDirections.Add(OppositeOfDirection(dataToEdit[i])!); }

            foreach (string direction in availableDirections)
            {
                if (direction == "up")
                { surroundingCoords.Add([testingRoomCoord[0], testingRoomCoord[1] - 1]); }
                if (direction == "right")
                { surroundingCoords.Add([testingRoomCoord[0] + 1, testingRoomCoord[1]]); }
                if (direction == "down")
                { surroundingCoords.Add([testingRoomCoord[0], testingRoomCoord[1] + 1]); }
                if (direction == "left")
                { surroundingCoords.Add([testingRoomCoord[0] - 1, testingRoomCoord[1]]); }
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