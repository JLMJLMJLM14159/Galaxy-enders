using static Galaxy_enders.Constants.Room;
using static Galaxy_enders.Constants.Room.RoomTypes;

namespace Galaxy_enders.Constants
{
    public class Location
    {
        public string WhatsThere { get; set; }
        public Dictionary<int[], Room> Rooms { get; set; } = [];

        public Location(string whatsThere)
        {
            WhatsThere = whatsThere;

            if (WhatsThere == "mystery" || WhatsThere == "elite")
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

                        if (!Rooms.TryGetValue(potentialPlaces, out Room? value) || value.RoomType == empty)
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
                            int unusedIntersections = 0;

                            for (int i = 0; i <= 8; i++)
                            {
                                for (int j = 0; j <= 8; j++)
                                { unusedIntersections += FindAvailableAdjacentRooms([i, j]).Item1.Length; }
                            }

                            //LOGIC FOR DECIDING WHETHER THERE ARE ENOUGH OPEN INTERSECTIONS
                        }

                        failedRooms.Add(testingRoomCoord);
                    }

                    if (numberOfRoomsLeft == 0)
                    {
                        break;

                        //CLOSE ALL EXITS
                    }
                }
            }
            if (WhatsThere == "merchant")
            {
                Rooms.Add([3, 4], new(spaceship, "right"));
                Rooms.Add([4, 4], new(decompression_chamber, "right"));
                Rooms.Add([5, 4], new(merchant_room, "right"));
            }
            if (WhatsThere == "civilisation")
            {
                Rooms.Add([4, 6], new(spaceship, "up"));
                Rooms.Add([4, 5], new(decompression_chamber, "up"));
                Rooms.Add([4, 4], new(fountain, "up"));
            }
            if (WhatsThere == "boss")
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
                    { Rooms[[i, j]] = new(empty, "up"); }
                }
            }
        }

        public (string[], int[][]) FindAvailableAdjacentRooms(int[] testingRoomCoord)
        {
            List<string> dataToEdit = [];

            try { if (Rooms[[testingRoomCoord[0], testingRoomCoord[1] - 1]].RoomType == empty)
            { dataToEdit.Add("up"); } }
            catch { dataToEdit.Add("up"); }
            try { if (Rooms[[testingRoomCoord[0] - 1, testingRoomCoord[1]]].RoomType == empty)
            { dataToEdit.Add("right"); } }
            catch { dataToEdit.Add("right"); }
            try { if (Rooms[[testingRoomCoord[0], testingRoomCoord[1] + 1]].RoomType == empty)
            { dataToEdit.Add("down"); } }
            catch { dataToEdit.Add("down"); }
            try { if (Rooms[[testingRoomCoord[0] + 1, testingRoomCoord[1]]].RoomType == empty)
            { dataToEdit.Add("left"); } }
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
    }
}