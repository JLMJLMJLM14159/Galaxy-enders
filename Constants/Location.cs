using System.Collections;
using System.ComponentModel;
using System.Numerics;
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

                    List<int[]> failedRooms = [];
                    while (numberOfRoomsLeft > 0 || failedRooms.Count < 81)
                    {
                        int[] testingSquareCoord = [new Random().Next(0, 8), new Random().Next(0, 8)];
                        if (Rooms.ContainsKey(testingSquareCoord) ||
                        failedRooms.Contains(testingSquareCoord)) { continue; }

                        foreach (string availableSide in new string[][] {
                        Room.FindSectionDirections(Rooms[[testingSquareCoord[0] + 1, testingSquareCoord[1]]].RoomType, "left"),
                        [testingSquareCoord[0] - 1, testingSquareCoord[1]],
                        [testingSquareCoord[0], testingSquareCoord[1] + 1],
                        [testingSquareCoord[0], testingSquareCoord[1] - 1]})
                        {

                        }

                        // SORT OUT STUCK LOOPS AND HOW TO EXPAND IF NO SPACE AND STUFF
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
        }
    }
}