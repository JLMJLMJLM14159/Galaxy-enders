using MemoryPack;
using System.Numerics;
using VectorInt;
using Vertex;
using Galaxy_enders.Constants.Map;
using static Raylib_cs.Raylib;
using static Raylib_cs.Color;
using static Raylib_cs.MouseButton;
using static Galaxy_enders.Constants.Map.Location.LocationTypes;
using static Galaxy_enders.Constants.Character.CharacterTypes;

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
                SectionsCoord = new(0, 0),
                LocationsCoord = new(random.Next(0, 2) + 9, random.Next(0, 2) + 9),
                SquaresCoord = new(7, 7)
            };

            CharacterCoord.RoomsCoord = map.Sections[CharacterCoord.SectionsCoord].Locations[CharacterCoord.LocationsCoord]!.SpaceshipLocation;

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
        public Map.Map GoSomewhereNormally(VectorInt2 newSectionsCoord, VectorInt2 newLocationsCoord, Map.Map map)
        {
            int x = newLocationsCoord.X;
            int y = newLocationsCoord.Y;

            if (
                (newLocationsCoord.X == 0 && newLocationsCoord.Y == 0) ||
                (newLocationsCoord.X == 0 && newLocationsCoord.Y == 19) ||
                (newLocationsCoord.X == 19 && newLocationsCoord.Y == 0) ||
                (newLocationsCoord.X == 19 && newLocationsCoord.Y == 19) ||
                Grid<Section>.FirstVectorInt2IsCloserToOriginThanSecondVectorInt2(newSectionsCoord, CharacterCoord.SectionsCoord)
            ) { return map; }

            if (!((Dictionary<VectorInt2, Section>)map.Sections).ContainsKey(newSectionsCoord))
            { map.Sections[newSectionsCoord] = new(false, newSectionsCoord, map); }

            map.Sections[newSectionsCoord].Visited = true;

            CharacterCoord = new() { SectionsCoord = newSectionsCoord, LocationsCoord = newLocationsCoord };

            Location? currentCharacterLocation = map.Sections[CharacterCoord.SectionsCoord].Locations[CharacterCoord.LocationsCoord];

            if (currentCharacterLocation != null)
            {
                if (
                    currentCharacterLocation.WhatsThere == mystery ||
                    currentCharacterLocation.WhatsThere == elite
                )
                {
                    CharacterCoord.RoomsCoord = currentCharacterLocation.SpaceshipLocation;
                    CharacterCoord.SquaresCoord = new(7, 7);
                }
                else
                {
                    CharacterCoord.RoomsCoord = new(4, 4);
                    CharacterCoord.SquaresCoord = new(7, 7);
                }
            }

            foreach (KeyValuePair<VectorInt2, Section> kvp in (Dictionary<VectorInt2, Section>)map.Sections)
            {
                if (int.Max(kvp.Key.X, kvp.Key.Y) < int.Min(CharacterCoord.SectionsCoord.X, CharacterCoord.SectionsCoord.Y))
                {
                    map.Sections.Remove(kvp.Key);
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
        public VectorInt2 SectionsCoord;
        public VectorInt2 LocationsCoord;
        public VectorInt2 RoomsCoord;
        public VectorInt2 SquaresCoord;
    }
}