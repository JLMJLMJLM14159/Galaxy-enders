using System.Collections;
using System.ComponentModel;
using System.Numerics;
using System.Reflection.Metadata;
using System.Security.Cryptography.X509Certificates;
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

                        foreach (string availableSide in FindAvailableAdjacentRooms(testingSquareCoord))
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

            for (int i = 0; i <= 8; i++)
            {
                for (int j = 0; j <= 8; j++)
                {
                    if (!Rooms.ContainsKey([i, j]))
                    { Rooms[[i, j]] = new(empty, "up"); }
                }
            }
        }

        private string[] FindAvailableAdjacentRooms(int[] testingSquareCoord)
        {
            string[][] dataToEdit =
            [
                [.. Room.FindSectionDirections(Rooms[[testingSquareCoord[0], testingSquareCoord[1] - 1]].RoomType, "up").Where(n => n == "up")],
                [.. Room.FindSectionDirections(Rooms[[testingSquareCoord[0] - 1, testingSquareCoord[1]]].RoomType, "right").Where(n => n == "right")],
                [.. Room.FindSectionDirections(Rooms[[testingSquareCoord[0], testingSquareCoord[1] + 1]].RoomType, "down").Where(n => n == "down")],
                [.. Room.FindSectionDirections(Rooms[[testingSquareCoord[0] + 1, testingSquareCoord[1]]].RoomType, "left").Where(n => n == "left")]
            ];

            List<string> availableDirections = [];

            for (int i = 0; i <= dataToEdit.Length - 1; i++)
            {
                for (int j = 0; j <= dataToEdit[i].Length - 1; j++)
                {
                    availableDirections.Add(Room.OppositeOfDirection(dataToEdit[i][j])!);
                }
            }

            return [.. availableDirections];
        }
    }
}