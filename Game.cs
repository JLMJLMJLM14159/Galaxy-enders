using Raylib_cs;
using MemoryPack;
using Galaxy_enders.Constants;
using System.Numerics;
using System.Diagnostics;
using Galaxy_enders.Constants.Map;
using Galaxy_enders.Constants.EnumsAndScripts;
using Galaxy_enders.Constants.FileManagement;
using static Galaxy_enders.Game.Stages;
using static Galaxy_enders.Constants.EnumsAndScripts.Colors;
using static Galaxy_enders.Constants.EnumsAndScripts.DirectionsClass;
using static Galaxy_enders.Constants.EnumsAndScripts.DirectionsClass.Directions;
using static Galaxy_enders.Constants.Character.CharacterTypes;
using static Raylib_cs.Raylib;
using static Raylib_cs.KeyboardKey;
using static Raylib_cs.Color;
using static Raylib_cs.ConfigFlags;
using static Raylib_cs.TraceLogLevel;
using static Raylib_cs.MouseCursor;

namespace Galaxy_enders
{
    public class Game
    {
        public enum Stages { main, map,  }

        public Character Character; // MAIN CHARACTER OBJECT, TO CHANGE CHARACTER, CHANGE THIS
        public Map Map; // MAIN MAP OBJECT, TO CHANGE MAP, CHANGE THIS
        public Stages Stage = main; // WHAT SCREEN YOU'RE ON, FOR EXAMPLE INVENTORY
        public Stages? PrevStage = null; // WHAT SCREEN YOU USED TO BE ON
        private readonly int _slot; // FILE SLOT IN SAVE FILES
        private Vector2 _mousePos = GetMousePosition(); // SELF-EXPLANATORY, UPDATES EACH FRAME
        private Dictionary<string, Dictionary<string, Dictionary<string, Texture2D>>> _textures = []; // ALL LOADED CONSTANT TEXTURES
        private readonly Stopwatch _stopwatch = new(); // RUNS DURING GAME AT ALL TIMES
        private Directions? _direction = null; // DIRECTION CHARACTER'S MOVING
        private Directions? _prevDirection = null; // DIRECTION CHARACTER WAS MOVING
        private readonly float _screenWidth; // SELF-EXPLANATORY, WON'T CHANGE
        private readonly float _screenHeight; // SELF-EXPLANATORY, WON'T CHANGE
        private readonly float _divToWidth; // SELF-EXPLANATORY, WON'T CHANGE
        private readonly float _divToHeight; // SELF-EXPLANATORY, WON'T CHANGE
        public Minimap Minimap; // SELF-EXPLANATORY, UPDATES EACH FRAME

        // MAIN GAME, RUN THIS TO START
        public Game(int slot, GameSave gameSave)
        {
            _stopwatch.Start();
            _slot = slot;
            Character = gameSave.Character;
            Map = gameSave.Map;

            SetConfigFlags(FullscreenMode);
            SetTraceLogLevel(Warning);
            InitWindow(0, 0, "Galaxy Enders");
            SetTargetFPS(60);
            SetExitKey(Null);

            Minimap = new(this);
            LoadTextures();

            Console.WriteLine($"{DateAndTimeStatus.Execute()} Successfully started game.");

            bool shouldQuit = false;

            while (!WindowShouldClose())
            {
                (_mousePos, _screenWidth, _screenHeight, _divToWidth, _divToHeight) =
                GetDeviceVariables.Execute();

                ClearBackground(Black);

                BeginDrawing();

                if (Stage == main)
                {
                    shouldQuit = HandleMainInput();
                    if (!shouldQuit) { DrawMainScreen(); }
                }
                else if (Stage == map)
                {
                    shouldQuit = HandleMapInput();
                    if (!shouldQuit) { DrawMapScreen(); }
                }

                EndDrawing();

                if (Stage != PrevStage)
                {
                    if (Stage == main) { SetMouseCursor(Arrow); }
                    if (Stage == map) { SetMouseCursor(Crosshair); TrySectionSwitchOnMapOpen(); }

                    PrevStage = Stage;
                }

                if (shouldQuit) { break; }
            }

            SaveGame.Execute(slot, new(Character, Map));
            UnloadTextures();
            CloseWindow();
            Console.WriteLine($"{DateAndTimeStatus.Execute()} Successfully closed game.");
            return; //ABSOLUTELY USELESS BUT WHY TF NOT
        }

        // SELF-EXPLANATORY
        public void LoadTextures()
        {
            _textures = new Dictionary<string, Dictionary<string, Dictionary<string, Texture2D>>>
            {
                ["Characters"] = new Dictionary<string, Dictionary<string, Texture2D>>
                {
                    ["Fighter"] = new Dictionary<string, Texture2D>
                    {
                        ["back 1"] = LoadTexture("./Image Files/Characters/Fighter/back 1.png"),
                        ["back 2"] = LoadTexture("./Image Files/Characters/Fighter/back 2.png"),
                        ["back still"] = LoadTexture("./Image Files/Characters/Fighter/back still.png"),
                        ["front 1"] = LoadTexture("./Image Files/Characters/Fighter/front 1.png"),
                        ["front 2"] = LoadTexture("./Image Files/Characters/Fighter/front 2.png"),
                        ["front still"] = LoadTexture("./Image Files/Characters/Fighter/front still.png"),
                        ["left 1"] = LoadTexture("./Image Files/Characters/Fighter/left 1.png"),
                        ["left 2"] = LoadTexture("./Image Files/Characters/Fighter/left 2.png"),
                        ["left still"] = LoadTexture("./Image Files/Characters/Fighter/left still.png"),
                        ["right 1"] = LoadTexture("./Image Files/Characters/Fighter/right 1.png"),
                        ["right 2"] = LoadTexture("./Image Files/Characters/Fighter/right 2.png"),
                        ["right still"] = LoadTexture("./Image Files/Characters/Fighter/right still.png")
                    },
                    ["Tank"] = new Dictionary<string, Texture2D>
                    {
                        ["back 1"] = LoadTexture("./Image Files/Characters/Tank/back 1.png"),
                        ["back 2"] = LoadTexture("./Image Files/Characters/Tank/back 2.png"),
                        ["back still"] = LoadTexture("./Image Files/Characters/Tank/back still.png"),
                        ["front 1"] = LoadTexture("./Image Files/Characters/Tank/front 1.png"),
                        ["front 2"] = LoadTexture("./Image Files/Characters/Tank/front 2.png"),
                        ["front still"] = LoadTexture("./Image Files/Characters/Tank/front still.png"),
                        ["left 1"] = LoadTexture("./Image Files/Characters/Tank/left 1.png"),
                        ["left 2"] = LoadTexture("./Image Files/Characters/Tank/left 2.png"),
                        ["left still"] = LoadTexture("./Image Files/Characters/Tank/left still.png"),
                        ["right 1"] = LoadTexture("./Image Files/Characters/Tank/right 1.png"),
                        ["right 2"] = LoadTexture("./Image Files/Characters/Tank/right 2.png"),
                        ["right still"] = LoadTexture("./Image Files/Characters/Tank/right still.png")
                    },
                    ["Rogue"] = new Dictionary<string, Texture2D>
                    {
                        ["back 1"] = LoadTexture("./Image Files/Characters/Rogue/back 1.png"),
                        ["back 2"] = LoadTexture("./Image Files/Characters/Rogue/back 2.png"),
                        ["back still"] = LoadTexture("./Image Files/Characters/Rogue/back still.png"),
                        ["front 1"] = LoadTexture("./Image Files/Characters/Rogue/front 1.png"),
                        ["front 2"] = LoadTexture("./Image Files/Characters/Rogue/front 2.png"),
                        ["front still"] = LoadTexture("./Image Files/Characters/Rogue/front still.png"),
                        ["left 1"] = LoadTexture("./Image Files/Characters/Rogue/left 1.png"),
                        ["left 2"] = LoadTexture("./Image Files/Characters/Rogue/left 2.png"),
                        ["left still"] = LoadTexture("./Image Files/Characters/Rogue/left still.png"),
                        ["right 1"] = LoadTexture("./Image Files/Characters/Rogue/right 1.png"),
                        ["right 2"] = LoadTexture("./Image Files/Characters/Rogue/right 2.png"),
                        ["right still"] = LoadTexture("./Image Files/Characters/Rogue/right still.png")

                    },
                    ["Shooter"] = new Dictionary<string, Texture2D>
                    {
                        ["back 1"] = LoadTexture("./Image Files/Characters/Shooter/back 1.png"),
                        ["back 2"] = LoadTexture("./Image Files/Characters/Shooter/back 2.png"),
                        ["back still"] = LoadTexture("./Image Files/Characters/Shooter/back still.png"),
                        ["front 1"] = LoadTexture("./Image Files/Characters/Shooter/front 1.png"),
                        ["front 2"] = LoadTexture("./Image Files/Characters/Shooter/front 2.png"),
                        ["front still"] = LoadTexture("./Image Files/Characters/Shooter/front still.png"),
                        ["left 1"] = LoadTexture("./Image Files/Characters/Shooter/left 1.png"),
                        ["left 2"] = LoadTexture("./Image Files/Characters/Shooter/left 2.png"),
                        ["left still"] = LoadTexture("./Image Files/Characters/Shooter/left still.png"),
                        ["right 1"] = LoadTexture("./Image Files/Characters/Shooter/right 1.png"),
                        ["right 2"] = LoadTexture("./Image Files/Characters/Shooter/right 2.png"),
                        ["right still"] = LoadTexture("./Image Files/Characters/Shooter/right still.png")
                    }
                },
                ["Icons"] = new Dictionary<string, Dictionary<string, Texture2D>>
                {
                    ["Map"] = new Dictionary<string, Texture2D>
                    {
                        ["merchant"] = LoadTexture("./Image Files/Icons/Map/merchant.png"),
                        ["mystery"] = LoadTexture("./Image Files/Icons/Map/mystery.png"),
                        ["boss"] = LoadTexture("./Image Files/Icons/Map/boss.png"),
                        ["elite"] = LoadTexture("./Image Files/Icons/Map/elite.png"),
                        ["civilisation"] = LoadTexture("./Image Files/Icons/Map/civilisation.png"),
                        ["not allowed"] = LoadTexture("./Image Files/Icons/Map/not allowed.png"),
                        ["fightership"] = LoadTexture("./Image Files/Icons/Map/fightership.png"),
                        ["tankship"] = LoadTexture("./Image Files/Icons/Map/tankship.png"),
                        ["rogueship"] = LoadTexture("./Image Files/Icons/Map/rogueship.png"),
                        ["shootership"] = LoadTexture("./Image Files/Icons/Map/shootership.png"),
                    }
                }
            };
        }

        // ALSO SELF-EXPLANATORY
        public void UnloadTextures()
        {
            foreach (Texture2D texture in _textures.Values
            .SelectMany(l => l.Values)
            .SelectMany(l => l.Values))
            { UnloadTexture(texture); }
        }

        // SELF-EXPLANATORY, RUNS EVERY FRAME
        public bool HandleMainInput()
        {
            if (IsKeyPressed(Escape))
            { return ConfirmationDialogues.DrawQuitConfirmationDialouge(this); }
            if (IsKeyDown(LeftControl) && IsKeyPressed(S))
            { SaveGame.Execute(_slot, new(Character, Map)); }
            if (IsKeyPressed(M) && true /* REPLACE WITH OPEN MAP CONDITION */) { Stage = map; }

            bool moving = false;

            if (IsKeyDown(A) || IsKeyDown(Left))
            {
                _prevDirection = left;
                _direction = left;
                moving = true;
            }
            if (IsKeyDown(D) || IsKeyDown(Right))
            {
                _prevDirection = right;
                _direction = right;
                moving = true;
            }
            if (IsKeyDown(W) || IsKeyDown(Up))
            {
                _prevDirection = up;
                _direction = up;
                moving = true;
            }
            if (IsKeyDown(S) || IsKeyDown(Down))
            {
                _prevDirection = down;
                _direction = down;
                moving = true;
            }
            if (!moving) { _direction = null; }

            return false;
        }

        // RUNS FUNCTIONS TO DRAW ON
        public void DrawMainScreen()
        {
            if (Map.Sections[Map.FindSection(Character.CharacterCoord)!.Value].Locations[Character.CharacterCoord.LocationsCoord] == null)
            {
                string text = "Empty location, please go somewhere else.\n"
                + "Press 'M' to open the map and choose somewhere else to go.";
                int fontSize = 50;
                DrawText(
                    text,
                    (int)((_screenWidth - MeasureText(text, fontSize)) / 2),
                    (int)(50 + (_screenHeight - 50 - fontSize) / 2),
                    fontSize,
                    White
                );
            }
            else
            {
                DrawCharacter();
                DrawInfoBar();
                DrawMinimap();
            }
        }

        // DRAWING THE CHARACTER AND THE STAGE THEY'RE ON
        public void DrawCharacter()
        {
            Texture2D texture =
            _textures["Characters"][char.ToUpper(Character.CharacterType.ToString()![0]) + Character.CharacterType.ToString()![1..]]
            [(_prevDirection == left ? "left" :
            _prevDirection == right ? "right" :
            _prevDirection == up ? "back" :
            _prevDirection == down ? "front" : "front")
            + " " + (
            _direction == null ? "still" :
            _stopwatch.Elapsed.Milliseconds % 1000 < 500 ? "1" : "2")];
            float scale = 0.5f;
            float drawWidth = texture.Width * scale;
            float drawHeight = texture.Height * scale;
            float x = (_screenWidth - drawWidth) / 2;
            float y = 50 + ((_screenHeight - drawHeight) / 2);
            DrawTextureEx(texture, new Vector2(x, y), 0, scale, White);
        }

        // SELF-EXPLANATORY, RUNS EVERY FRAME
        public void DrawMinimap()
        {
            if (Stage != PrevStage || Minimap.LocationCoord != Character.CharacterCoord.LocationsCoord)
            { Minimap = new(this); }
            else
            { Minimap.UpdateMinimap(Character); }

            DrawRectangleV(
                new(
                    _screenWidth -
                    //5 - // TO KEEP IT JUST OFFSET FROM THE EDGE OF THE SCREEN
                    1 - // A 1 PIXEL FRAME
                    300, // WIDTH OF ACTUAL MINIMAP

                    50 + // SIZE OF INFO BAR
                    //5 + // OFFSET
                    -1 // FRAME AGAIN
                ),
                new(
                    300 + // ACTUAL MINIMAP WIDTH
                    2 // FRAME WIDTH (X2)

                // USING THE VECTOR2 SQUARE THINGYS WITH JUST 1 PARAM AND MAKES IT 2 OF THE SAME, BECAUSE THE MINIMAP + FRAME IS A SQUARE
                ),
                SpaceColor
            );

            DrawTextureV(
                Minimap.MainTexture,
                new(
                    _screenWidth -
                    300, // WIDTH OF ACTUAL MINIMAP
                    49 // SIZE OF INFO BAR
                    + 1 // FRAME WIDTH
                ),
                White
            );
        }

        // SELF-EXPLANATORY, RUNS EVERY FRAME
        public bool HandleMapInput()
        {
            if (IsKeyPressed(Escape))
            { return ConfirmationDialogues.DrawQuitConfirmationDialouge(this); }
            if (IsKeyPressed(M)) { Stage = main; }
            if (IsMouseButtonDown(MouseButton.Left) && _mousePos.Y >= 50)
            {
                int i = (int)(_mousePos.X / _divToWidth);
                int j = (int)((_mousePos.Y - 50) / _divToHeight);

                i = Math.Clamp(i, 0, 19);
                j = Math.Clamp(j, 0, 19);

                if (
                    Character.CharacterCoord.LocationsCoord == (i - 1, j - 1) ||
                    Character.CharacterCoord.LocationsCoord == (i, j - 1) ||
                    Character.CharacterCoord.LocationsCoord == (i + 1, j - 1) ||
                    Character.CharacterCoord.LocationsCoord == (i + 1, j) ||
                    Character.CharacterCoord.LocationsCoord == (i + 1, j + 1) ||
                    Character.CharacterCoord.LocationsCoord == (i, j + 1) ||
                    Character.CharacterCoord.LocationsCoord == (i - 1, j + 1) ||
                    Character.CharacterCoord.LocationsCoord == (i - 1, j)
                )
                {
                    if (Map.Sections[Map.FindSection(Character.CharacterCoord)!.Value].Locations[(i, j)] != null)
                    {
                        if (Map.Sections[Map.FindSection(Character.CharacterCoord)!.Value].Locations[(i, j)]!.WhatsThere == Location.LocationTypes.not_allowed)
                        {
                            return false;
                        }
                    }

                    Map.Sections[Map.FindSection(Character.CharacterCoord)!.Value].Locations[Character.CharacterCoord.LocationsCoord] = null;
                    Map = Character.GoSomewhere(Map.Sections[Map.FindSection(Character.CharacterCoord)!.Value].HowFarOut, Map.Sections[Map.FindSection(Character.CharacterCoord)!.Value].Placement, (i, j), Map);

                    if (Map.Sections[Map.FindSection(Character.CharacterCoord)!.Value].Locations[Character.CharacterCoord.LocationsCoord] != null)
                    { Stage = main; }
                }
            }

            return false;
        }

        // SELF-EXPLANATORY, RUNS EVERY FRAME
        public void DrawMapScreen()
        {
            DrawInfoBar();

            for (int i = 0; i < 20; i++)
            {
                float x = i * _divToWidth;
                DrawLineV(
                    new Vector2(x, 50f),
                    new Vector2(x, _screenHeight),
                    Green
                );
                float y = 50f + i * _divToHeight;
                DrawLineV(
                    new Vector2(0f, y),
                    new Vector2(_screenWidth, y),
                    Green
                );
            }

            DrawLineV(
                new Vector2(1, 50),
                new Vector2(1, _screenHeight),
                Green
            );
            DrawLineV(
                new Vector2(1, _screenHeight),
                new Vector2(_screenWidth, _screenHeight),
                Green
            );
            DrawLineV(
                new Vector2(_screenWidth, 50),
                new Vector2(_screenWidth, _screenHeight),
                Green
            );


            foreach (KeyValuePair<(int, int), Location?> kvp in Map.Sections[Map.FindSection(Character.CharacterCoord)!.Value].Locations)
            {
                (int, int) coord = kvp.Key;
                Location? loc = kvp.Value;
                int i = coord.Item1;
                int j = coord.Item2;

                string? textureKey = null;
                if (coord == Character.CharacterCoord.LocationsCoord)
                {
                    if (Character.CharacterType == fighter) { textureKey = "fightership"; }
                    if (Character.CharacterType == tank) { textureKey = "tankship"; }
                    if (Character.CharacterType == rogue) { textureKey = "rogueship"; }
                    if (Character.CharacterType == shooter) { textureKey = "shootership"; }
                }
                else if (loc != null)
                { textureKey = loc.GetTextureFromLocationType(); }

                if (textureKey != null)
                {
                    Texture2D texture = _textures["Icons"]["Map"][textureKey];

                    float scale = Math.Min(_divToWidth / texture.Width, _divToHeight / texture.Height) * 0.9f;
                    float drawWidth = texture.Width * scale;
                    float drawHeight = texture.Height * scale;
                    float x = i * _divToWidth + (_divToWidth - drawWidth) / 2;
                    float y = 50 + j * _divToHeight + (_divToHeight - drawHeight) / 2;
                    DrawTextureEx(texture, new(x, y), 0, scale, White);
                }
            }
        }

        // WHEN OPENING MAP, TRYING TO SEE WHETHER TO GO TO A NEW SECTION
        public void TrySectionSwitchOnMapOpen()
        {
            CharacterCoord characterCoord = Character.CharacterCoord;

            int x = characterCoord.LocationsCoord.Item1;
            int y = characterCoord.LocationsCoord.Item2;

            if (x == 0 || x == 19 || y == 0 || y == 19)
            {
                Directions direction;

                if (y == 0) direction = up;
                else if (x == 19) direction = right;
                else if (y == 19) direction = down;
                else if (x == 0) direction = left;
                else { return; }

                (int newHowFarOut, int newPlacement, (int, int) newLocationsCoord) = Map.FindAdjacentSection(characterCoord.HowFarOut, characterCoord.Placement, direction, characterCoord.LocationsCoord);
                Map = Character.GoSomewhere(newHowFarOut, newPlacement, newLocationsCoord, Map);
            }
        }

        // FILLED WITH INFO, RUNS EVERY FRAME
        public void DrawInfoBar()
        {
            CharacterCoord characterCoord = Character.CharacterCoord;

            DrawRectangle(0, 0, (int)_screenWidth, 49, Green);
            DrawText(
                $"({characterCoord.HowFarOut}, {characterCoord.Placement})",
                (int)(_screenWidth - 6 - MeasureText($"({characterCoord.HowFarOut}, {characterCoord.Placement})", 22) - MeasureText($"({characterCoord.LocationsCoord.Item1}, {characterCoord.LocationsCoord.Item2})", 22)),
                1,
                22,
                Black
            );
            DrawText(
                $"({characterCoord.LocationsCoord.Item1}, {characterCoord.LocationsCoord.Item2})",
                (int)(_screenWidth - 1 - MeasureText($"({characterCoord.LocationsCoord.Item1}, {characterCoord.LocationsCoord.Item2})", 22)),
                1,
                22,
                Black
            );
            DrawText(
                $"({characterCoord.RoomsCoord.Item1}, {characterCoord.RoomsCoord.Item2})",
                (int)(_screenWidth - 6 - MeasureText($"({characterCoord.RoomsCoord.Item1}, {characterCoord.RoomsCoord.Item2})", 22) - MeasureText($"({characterCoord.SquaresCoord.Item1}, {characterCoord.SquaresCoord.Item2})", 22)),
                26,
                22,
                Black
            );
            DrawText(
                $"({characterCoord.SquaresCoord.Item1}, {characterCoord.SquaresCoord.Item2})",
                (int)(_screenWidth - 1 - MeasureText($"({characterCoord.SquaresCoord.Item1}, {characterCoord.SquaresCoord.Item2})", 22)),
                26,
                22,
                Black
            );
        }
    }
    
    // CONTAINS CHARACTER AND MAP, SAVES THIS TO GAME FILES
    [MemoryPackable]
    public partial class GameSave
    {
        public Character Character { get; set; }
        public Map Map { get; set; }

        /// <summary>
        /// USE TO DUCT TAPE A CHARACTER AND MAP TOGETHER
        /// </summary>
        /// <param name="character"></param>
        /// <param name="map"></param>
        [MemoryPackConstructor]
        public GameSave(Character character, Map map)
        { Character = character; Map = map; }

        /// <summary>
        /// USE FOR NEW GAMESAVE WITH NO DATA ALREADY
        /// </summary>
        public GameSave()
        {
            Map = new();
            Character = new(Character.AskForCharacterType(), Map);
        }

        public void Execute(int slot)
        { Game _ = new(slot, this); }
    }
}