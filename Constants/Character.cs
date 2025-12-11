using MemoryPack;
using System.Numerics;
using Galaxy_enders.Constants.Map;
using static Raylib_cs.Raylib;
using static Raylib_cs.Color;
using static Raylib_cs.MouseButton;
using static Galaxy_enders.Constants.Map.Location.LocationTypes;
using static Galaxy_enders.Constants.Character.CharacterTypes;
using static Galaxy_enders.Constants.Map.Room.RoomTypes;
using static Galaxy_enders.Constants.EnumsAndScripts.DirectionsClass;
using static Galaxy_enders.Constants.EnumsAndScripts.DirectionsClass.Directions;

namespace Galaxy_enders.Constants
{
    [MemoryPackable]
    public partial class Character
    {
        public enum CharacterTypes
        {
            fighter,
            tank,
            rogue,
            shooter
        }

        public CharacterCoord CharacterCoord { get; set; }
        public CharacterTypes CharacterType { get; set; } // IS AN ENUM
        public int Level { get; set; } // WILL INCREASE (NAHHHHH)
        public int Xp { get; set; } // WHEN REACHES MaxXp THEN RESET
        public static readonly List<int> MaxXp = []; // WHEN REACHES INT SELECTED IN LIST WILL MAKE HP RISE
        public int Hp { get; set; } // WILL FLUCTUATE
        public static readonly List<int> MaxHp = []; // WHEN REACHES INT SELECTED IN LIST WILL MAKE LEVEL RISE
        public float AttackMultiplier { get; set; } // WILL RISE WITH STUFF
        public float ArmourMultiplier { get; set; } // WILL RISE WITH STUFF
        public float SpeedMultiplier { get; set; } // WILL RISE WITH STUFF
        public float RangeMultiplier { get; set; } // WILL RISE WITH STUFF
        public int Gold { get; set; } // WILL FLUCTUATE
        public List<string> Potions { get; set; } // MAKE AN ENUM!!!!!!!!!!
        public List<string> Artifacts { get; set; } // THE SAME HERE
        public List<string> Inventory { get; set; } // KEEPING IT A STRING IS ILLEGAL

        /// <summary>
        /// USE FOR NEW CHARACTER
        /// </summary>
        /// <param name="characterType"></param>
        /// <param name="map"></param>
        public Character(CharacterTypes characterType, Map.Map map)
        {
            Random random = new();

            CharacterCoord = new() {
                HowFarOut = 0,
                Placement = 0,
                LocationsCoord = (random.Next(0, 2) + 9, random.Next(0, 2) + 9),
            };

            
            CharacterCoord.RoomsCoord = map.Sections[map.FindSection(CharacterCoord)!.Value].Locations[CharacterCoord.LocationsCoord]!.SpaceshipLocation;

            CharacterType = characterType;
            Level = 0;
            Xp = 0;
            Hp = 100;
            AttackMultiplier = 1.0f;
            ArmourMultiplier = 1.0f;
            SpeedMultiplier = 1.0f;
            RangeMultiplier = 1.0f;
            Gold = 100;
            Potions = [];
            Artifacts = [];
            Inventory = [];
        }

        /// <summary>
        /// DUCT TAPE THE STUFF TOGETHER
        /// </summary>
        /// <param name="characterCoord"></param>
        /// <param name="characterType"></param>
        /// <param name="level"></param>
        /// <param name="xp"></param>
        /// <param name="hp"></param>
        /// <param name="attackMultiplier"></param>
        /// <param name="armourMultiplier"></param>
        /// <param name="speedMultiplier"></param>
        /// <param name="rangeMultiplier"></param>
        /// <param name="gold"></param>
        /// <param name="potions"></param>
        /// <param name="artifacts"></param>
        /// <param name="inventory"></param>
        [MemoryPackConstructor]
        public Character(
            CharacterCoord characterCoord,
            CharacterTypes characterType,
            int level,
            int xp, 
            int hp,
            float attackMultiplier,
            float armourMultiplier,
            float speedMultiplier,
            float rangeMultiplier,
            int gold,
            List<string> potions,
            List<string> artifacts,
            List<string> inventory
        )
        {
            CharacterCoord = characterCoord;
            CharacterType = characterType;
            Level = level;
            Xp = xp;
            Hp = hp;
            AttackMultiplier = attackMultiplier;
            ArmourMultiplier = armourMultiplier;
            SpeedMultiplier = speedMultiplier;
            RangeMultiplier = rangeMultiplier;
            Gold = gold;
            Potions = potions;
            Artifacts = artifacts;
            Inventory = inventory;
        }

        // WHAT DO YOU THINK IT DOES
        public Map.Map GoSomewhere(int howFarOut, int placement, (int, int) locationsCoord, Map.Map map)
        {
            if (map.FindSection(new() { HowFarOut = howFarOut, Placement = placement }) == null)
            { map.Sections.Add(new(howFarOut, placement, false)); }

            if (map.Sections[map.FindSection(CharacterCoord = new() { HowFarOut = howFarOut, Placement = placement })!.Value].Locations[locationsCoord] != null)
            {
                if (map.Sections[map.FindSection(new() { HowFarOut = howFarOut, Placement = placement } )!.Value].Locations[locationsCoord]!.WhatsThere == not_allowed)
                { return map; }
            }

            CharacterCoord = new() { HowFarOut = howFarOut, Placement = placement, LocationsCoord = locationsCoord };

            if (map.FindSection(CharacterCoord) == null)
            { map.Sections.Add(new(howFarOut, placement, false)); }

            int i = map.Sections[map.FindSection(CharacterCoord)!.Value].Placement;
            List<Directions> outDirections = [];
            List<Directions> unavailableDirections = [];
            int totalSections = ((howFarOut * 2 + 1) * (howFarOut * 2 + 1)) - ((howFarOut * 2 - 1) * (howFarOut * 2 - 1));

            if (i <= howFarOut)
            { outDirections.Add(up); }
            if (howFarOut * 3 >= i && i >= howFarOut)
            { outDirections.Add(right); }
            if (howFarOut * 5 >= i && i >= howFarOut * 3)
            { outDirections.Add(down); }
            if (howFarOut * 7 >= i && i >= howFarOut * 5)
            { outDirections.Add(left); }
            if (totalSections - 1 >= i && i >= howFarOut * 7)
            { outDirections.Add(up); }

            if (outDirections.Count == 1)
            {
                if (outDirections[0] == up)
                { unavailableDirections.Add(down); }
                if (outDirections[0] == right)
                { unavailableDirections.Add(left); }
                if (outDirections[0] == down)
                { unavailableDirections.Add(up); }
                if (outDirections[0] == left)
                { unavailableDirections.Add(right); }
            }

            if (unavailableDirections.Contains(up))
            {
                foreach (KeyValuePair<(int, int), Location?> kvp in map.Sections[map.FindSection(CharacterCoord)!.Value].Locations)
                {
                    int x = kvp.Key.Item1;
                    int y = kvp.Key.Item2;

                    if (y == 0)
                    { map.Sections[map.FindSection(CharacterCoord)!.Value].Locations[kvp.Key] = new(not_allowed); }
                }
            }
            if (unavailableDirections.Contains(right))
            {
                foreach (KeyValuePair<(int, int), Location?> kvp in map.Sections[map.FindSection(CharacterCoord)!.Value].Locations)
                {
                    int x = kvp.Key.Item1;
                    int y = kvp.Key.Item2;

                    if (x == 19)
                    { map.Sections[map.FindSection(CharacterCoord)!.Value].Locations[kvp.Key] = new(not_allowed); }
                }
            }
            if (unavailableDirections.Contains(down))
            {
                foreach (KeyValuePair<(int, int), Location?> kvp in map.Sections[map.FindSection(CharacterCoord)!.Value].Locations)
                {
                    int x = kvp.Key.Item1;
                    int y = kvp.Key.Item2;

                    if (y == 19)
                    { map.Sections[map.FindSection(CharacterCoord)!.Value].Locations[kvp.Key] = new(not_allowed); }
                }
            }
            if (unavailableDirections.Contains(left))
            {
                foreach (KeyValuePair<(int, int), Location?> kvp in map.Sections[map.FindSection(CharacterCoord)!.Value].Locations)
                {
                    int x = kvp.Key.Item1;
                    int y = kvp.Key.Item2;

                    if (x == 0)
                    { map.Sections[map.FindSection(CharacterCoord)!.Value].Locations[kvp.Key] = new(not_allowed); }
                }
            }

            Location? currentCharacterLocation = map.Sections[map.FindSection(CharacterCoord)!.Value].Locations[CharacterCoord.LocationsCoord];

            if (currentCharacterLocation != null)
            {
                Dictionary<(int, int), Room?> roomsInCharacterLocation = currentCharacterLocation.Rooms;

                if (
                    currentCharacterLocation.WhatsThere == mystery ||
                    currentCharacterLocation.WhatsThere == elite
                )
                {
                    CharacterCoord = new() {
                        HowFarOut = CharacterCoord.HowFarOut,
                        Placement = CharacterCoord.Placement,
                        LocationsCoord = CharacterCoord.LocationsCoord,
                        RoomsCoord = currentCharacterLocation.SpaceshipLocation,
                        SquaresCoord = (7, 7)
                    };
                }
                {
                    
                }
            }


            return map;
        }

        // CONTAINS OWN LOOP
        public static CharacterTypes AskForCharacterType()
        {
            while (true)
            {
                (Vector2 mousePos, float screenWidth, float screenHeight, _, _) = EnumsAndScripts.GetDeviceVariables.Execute();

                BeginDrawing();

                DrawRectangle(
                    0, 0,
                    (int)(screenWidth / 2),
                    (int)(screenHeight / 2),
                    Green
                );
                DrawRectangle(
                    (int)(screenWidth / 2), 0,
                    (int)(screenWidth / 2),
                    (int)(screenHeight / 2),
                    Blue
                );
                DrawRectangle(
                    0, (int)(screenHeight / 2),
                    (int)(screenWidth / 2),
                    (int)(screenHeight / 2),
                    Yellow
                );
                DrawRectangle(
                    (int)(screenWidth / 2), (int)(screenHeight / 2),
                    (int)(screenWidth / 2),
                    (int)(screenHeight / 2),
                    Red
                );

                DrawText(
                    "Fighter",
                    (int)((screenWidth / 4) - (MeasureText("Fighter", 50) / 2)),
                    (int)((screenHeight - 25) / 4),
                    50,
                    Black
                );
                DrawText(
                    "Tank",
                    (int)((screenWidth / 4 * 3) - (MeasureText("Tank", 50) / 2)),
                    (int)((screenHeight - 25) / 4),
                    50,
                    Black
                );
                DrawText(
                    "Rogue",
                    (int)((screenWidth / 4) - (MeasureText("Rogue", 50) / 2)),
                    (int)((screenHeight - 25) / 4 * 3),
                    50,
                    Black
                );
                DrawText(
                    "Shooter",
                    (int)((screenWidth / 4 * 3) - (MeasureText("Shooter", 50) / 2)),
                    (int)((screenHeight - 25) / 4 * 3),
                    50,
                    Black
                );

                EndDrawing();

                if (
                    IsMouseButtonPressed(Left) &&
                    mousePos.X < screenWidth / 2 &&
                    mousePos.Y < screenHeight / 2
                ) { return fighter; }

                if (
                    IsMouseButtonPressed(Left) &&
                    mousePos.X > screenWidth / 2 &&
                    mousePos.Y < screenHeight / 2
                ) { return tank; }

                if (
                    IsMouseButtonPressed(Left) &&
                    mousePos.X < screenWidth / 2 &&
                    mousePos.Y > screenHeight / 2
                ) { return rogue; }

                if (
                    IsMouseButtonPressed(Left) &&
                    mousePos.X > screenWidth / 2 &&
                    mousePos.Y > screenHeight / 2
                ) { return shooter; }
            }
        }
    }

    [MemoryPackable]
    public partial class CharacterCoord
    {
        public int HowFarOut;
        public int Placement;
        public (int, int) LocationsCoord;
        public (int, int) RoomsCoord;
        public (float, float) SquaresCoord;
    }
}