using MemoryPack;
using Vertex;
using VectorInt;
using static Galaxy_enders.Constants.Map.Room.RoomTypes;
using static Galaxy_enders.Constants.Map.Location.LocationTypes;
using static Galaxy_enders.Constants.EnumsAndScripts.DirectionsClass;
using static Galaxy_enders.Constants.EnumsAndScripts.DirectionsClass.Directions;
using System.Text;
using Galaxy_enders.Constants.EnumsAndScripts;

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
                for (int i = 0; i < 9; i++) { for (int j = 0; j < 9; j++) { Rooms[(i, j)] = null; } }
                Random random = new();
                int numberOfRoomsLeft = 27;

                int spaceship1DPos = random.Next(2) * 8;
                bool isOnX = new List<bool>([true, false])[random.Next(new List<bool>([true, false]).Count)];
                SpaceshipLocation = new(isOnX ? spaceship1DPos : 4, !isOnX ? spaceship1DPos : 4);
                Rooms[(isOnX ? spaceship1DPos : 4, !isOnX ? spaceship1DPos : 4)] = new(spaceship, isOnX ? (spaceship1DPos == 8 ? left : right) : (spaceship1DPos == 8 ? up : down), this, SpaceshipLocation);
                Rooms[(isOnX ? int.Abs(spaceship1DPos - 1) : 4, !isOnX ? int.Abs(spaceship1DPos - 1) : 4)] = new(intersection, up, this, (isOnX ? int.Abs(spaceship1DPos - 1) : 4, !isOnX ? int.Abs(spaceship1DPos - 1) : 4));
                Rooms[(isOnX ? int.Abs(spaceship1DPos - 2) : 4, !isOnX ? int.Abs(spaceship1DPos - 2) : 4)] = new(intersection, up, this, (isOnX ? int.Abs(spaceship1DPos - 2) : 4, !isOnX ? int.Abs(spaceship1DPos - 2) : 4));
                Rooms[(isOnX ? int.Abs(spaceship1DPos - 3) : 4, !isOnX ? int.Abs(spaceship1DPos - 3) : 4)] = new(intersection, up, this, (isOnX ? int.Abs(spaceship1DPos - 3) : 4, !isOnX ? int.Abs(spaceship1DPos - 3) : 4));

                while (numberOfRoomsLeft > 0)
                {
                    List<VectorInt2> potentialRooms = [];

                    foreach (VectorInt2 testingRoomCoord in ((Dictionary<VectorInt2, Room?>)Rooms).Where(i => i.Value != null && FindAdjacentRooms(i.Key).Count < 4).ToDictionary().Keys)
                    {
                        List<Directions> directionsToDeplete = [up, right, down, left];

                        foreach (Directions direction in FindAdjacentRooms(testingRoomCoord)) { directionsToDeplete.Remove(direction); }
                        foreach (Directions direction in directionsToDeplete)
                        {
                            if (GetAdjacentRoomCoordFromDirection(testingRoomCoord, direction) != null && !potentialRooms.Contains(testingRoomCoord))
                            { potentialRooms.Add(GetAdjacentRoomCoordFromDirection(testingRoomCoord, direction)!.Value); }
                        }
                    }

                    if (potentialRooms.Count == 0)
                    {
                        StringBuilder builtError = new($"{DateAndTimeStatus.Execute()} The room generation in a location failed. Rooms already added:");

                        foreach (VectorInt2 roomToAdd in ((Dictionary<VectorInt2, Room?>)Rooms).Where(i => i.Value != null).ToDictionary().Keys)
                        {
                            builtError.Append($"\n{roomToAdd},");
                        }

                        throw new(builtError.ToString());
                    }
                    else
                    {
                        int chosenRoomIndexInList = random.Next(potentialRooms.Count);
                        Rooms[potentialRooms[chosenRoomIndexInList]] = new(intersection, up, this, potentialRooms[chosenRoomIndexInList]);
                        numberOfRoomsLeft--;
                    }
                }

                // CONTINUE ROOMS BUILDING FROM POTENTIAL ROOMS

                for (int i = 0; i < 9; i++)
                {
                    for (int j = 0; j < 9; j++)
                    {
                        (int, int) testingRoomCoord = (i, j);

                        if (Rooms[testingRoomCoord]?.RoomType == intersection)
                        {
                            List<Directions> availableDirections = FindAdjacentRooms(new(i, j));

                            if (availableDirections.Count == 1)
                            { Rooms[testingRoomCoord] = new(battle_room, availableDirections[0], this, (i, j)); }
                            if (availableDirections.Count == 2)
                            {
                                if (availableDirections[1] == OppositeOfDirection(availableDirections[0]))
                                { Rooms[testingRoomCoord] = new(corridor, availableDirections[0], this, (i, j)); }
                                else if (availableDirections[0] == up && availableDirections[1] == left)
                                { Rooms[testingRoomCoord] = new(turn, left, this, (i, j)); } //UP WILL REGISTER BEFORE LEFT, UNLIKE ALL OTHER TURNS
                                else { Rooms[testingRoomCoord] = new(turn, availableDirections[0], this, (i, j)); }
                            }
                            if (availableDirections.Count == 3)
                            {
                                List<Directions> directionsList = [up, right, down, left];
                                foreach (Directions direction in availableDirections)
                                { directionsList.Remove(direction); }
                                Rooms[testingRoomCoord] = new(junction, OppositeOfDirection(directionsList[0]), this, (i, j));
                            }
                            if (availableDirections.Count == 4)
                            { Rooms[testingRoomCoord] = new(intersection, up, this, (i, j)); }
                        }
                    }
                }
                
                Rooms[(4, 4)] = new(control_room, up, this, (4, 4));
            }
            else
            { SpaceshipLocation = (4, 4); }
            if (WhatsThere == merchant)
            {
                Rooms[(4, 4)] = new(spaceship, right, this, (4, 4));
                Rooms[(5, 4)] = new(merchant_room, left, this, (5, 4));
            }
            if (WhatsThere == civilisation)
            {
                Rooms[(4, 4)] = new(spaceship, right, this, (4, 4));
                Rooms[(5, 4)] = new(greenhouse, up, this, (5, 4));
            }
            if (WhatsThere == boss)
            {
                Rooms[(4, 4)] = new(spaceship, right, this, (4, 4));
                Rooms[(5, 4)] = new(boss_room, left, this, (5, 4));
            }
        }

        public List<Directions> FindAdjacentRooms(VectorInt2 testingRoomCoord) //EXCLUDING SIDES OF SPACESHIP ROOM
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
                { availableDirections.Add(surroundingCoord.Item2); }
            }

            return availableDirections;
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