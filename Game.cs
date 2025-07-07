using Raylib_cs;
using Galaxy_enders.Constants;
using System.Numerics;
using System.Diagnostics;
using MessagePack;
using static Galaxy_enders.Constants.Location.LocationTypes;
using static Raylib_cs.Raylib;
using static Raylib_cs.KeyboardKey;
using static Raylib_cs.Color;
using static Raylib_cs.MouseCursor;                                                                                                                                                                                              

namespace Galaxy_enders
{
    public class Game
    {
        public Character Character = null!;
        public Map Map = null!;
        private string _stage = "main";
        private string? _prevStage = null;
        private string _slot = null!;
        private Vector2 _mousePos = GetMousePosition();
        private Dictionary<string, Dictionary<string, Dictionary<string, Texture2D>>> _textures = [];
        private readonly Stopwatch _stopwatch = new();
        private string _direction = "nowhere";
        private string _prevDirection = "nowhere";
        private float _screenWidth;
        private float _screenHeight;
        private float _divToWidth;
        private float _divToHeight;

        public void Execute(string slot, GameSave gameSave)
        {
            _stopwatch.Start();
            _slot = slot;
            Character = gameSave.Character;
            Map = gameSave.Map;

            SetConfigFlags(ConfigFlags.FullscreenMode);
            SetTraceLogLevel(TraceLogLevel.Warning);
            InitWindow(0, 0, "Galaxy Enders");
            SetTargetFPS(60);
            SetExitKey(Null);

            _screenWidth = GetScreenWidth();
            _screenHeight = GetScreenHeight();
            _divToWidth = _screenWidth / 20;
            _divToHeight = (_screenHeight - 50) / 20;

            LoadTextures();

            while (!WindowShouldClose())
            {
                _mousePos = GetMousePosition();

                BeginDrawing();

                if (_stage == "main") { HandleMainInput(); DrawMainScreen(); }
                else if (_stage == "map") { HandleMapInput(); DrawMapScreen(); }

                EndDrawing();

                if (_stage != _prevStage)
                {
                    if (_stage == "main") { SetMouseCursor(Arrow); }
                    if (_stage == "map") { SetMouseCursor(Crosshair); TrySectionSwitchOnMapOpen(); }

                    SaveGame.Execute(_slot, new(Character, Map));

                    _prevStage = _stage;
                }
            }
        }

        private void LoadTextures()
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

        private void UnloadTextures()
        {
            foreach (Texture2D texture in _textures.Values
            .SelectMany(l => l.Values)
            .SelectMany(l => l.Values))
            { UnloadTexture(texture); }
        }

        private void HandleMainInput()
        {
            if (IsKeyPressed(Escape)) { DrawQuitConfirmationDialouge(); }
            if (IsKeyDown(LeftControl) && IsKeyPressed(S))
            { SaveGame.Execute(_slot, new(Character, Map)); }
            if (IsKeyPressed(M)) { _stage = "map"; }

            bool moving = false;

            if (IsKeyDown(A) || IsKeyDown(Left))
            {
                _prevDirection = "left";
                _direction = "left";
                moving = true;
            }
            if (IsKeyDown(D) || IsKeyDown(Right))
            {
                _prevDirection = "right";
                _direction = "right";
                moving = true;
            }
            if (IsKeyDown(W) || IsKeyDown(Up))
            {
                _prevDirection = "up";
                _direction = "up";
                moving = true;
            }
            if (IsKeyDown(S) || IsKeyDown(Down))
            {
                _prevDirection = "down";
                _direction = "down";
                moving = true;
            }
            if (!moving) { _direction = "nowhere"; }
        }

        private void DrawMainScreen()
        {
            ClearBackground(Black);
            DrawInfoBar();
            DrawLevel();
        }

        public void DrawLevel()
        {
            if (Map.Sections[Map.FindSection(Character)!.Value].Locations[Character.Coord].WhatsThere == empty)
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
                Texture2D texture = _textures["Characters"]
                [char.ToUpper(Character.CharacterType![0]) + Character.CharacterType![1..]]
                [(_prevDirection == "left" ? "left" :
                _prevDirection == "right" ? "right" :
                _prevDirection == "up" ? "back" :
                _prevDirection == "down" ? "front" : "front")
                + " " + (
                _direction == "nowhere" ? "still" :
                _stopwatch.Elapsed.Milliseconds % 1000 < 500 ? "1" : "2")];
                float scale = 0.5f;
                float drawWidth = texture.Width * scale;
                float drawHeight = texture.Height * scale;
                float x = (_screenWidth - drawWidth) / 2;
                float y = 50 + ((_screenHeight - drawHeight) / 2);
                DrawTextureEx(texture, new Vector2(x, y), 0, scale, White);
            }
        }

        public void HandleMapInput()
        {
            if (IsKeyPressed(Escape)) { DrawQuitConfirmationDialouge(); }
            if (IsKeyPressed(M)) { _stage = "main"; }
            if (IsMouseButtonDown(MouseButton.Left) && _mousePos.Y >= 50)
            {
                int i = (int)(_mousePos.X / _divToWidth);
                int j = (int)((_mousePos.Y - 50) / _divToHeight);

                i = Math.Clamp(i, 0, 19);
                j = Math.Clamp(j, 0, 19);

                if (
                    Character.Coord == (i - 1, j - 1) ||
                    Character.Coord == (i, j - 1) ||
                    Character.Coord == (i + 1, j - 1) ||
                    Character.Coord == (i + 1, j) ||
                    Character.Coord == (i + 1, j + 1) ||
                    Character.Coord == (i, j + 1) ||
                    Character.Coord == (i - 1, j + 1) ||
                    Character.Coord == (i - 1, j)
                )
                {
                    Map.Sections[Map.FindSection(Character)!.Value].Locations[Character.Coord].WhatsThere = empty;
                    Map = Character.GoSomewhere(Map.Sections[Map.FindSection(Character)!.Value].HowFarOut, Map.Sections[Map.FindSection(Character)!.Value].Placement, (i, j), Map);

                    if (Map.Sections[Map.FindSection(Character)!.Value].Locations[Character.Coord].WhatsThere != empty)
                    { _stage = "main"; }
                }
            }
        }

        private void DrawMapScreen()
        {
            ClearBackground(Black);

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


            foreach (KeyValuePair<(int, int), Location> kvp in Map.Sections[Map.FindSection(Character)!.Value].Locations)
            {
                (int, int) coord = kvp.Key;
                Location loc = kvp.Value;
                int i = coord.Item1;
                int j = coord.Item2;

                string? textureKey = null;
                if (coord == Character.Coord)
                {
                    if (Character.CharacterType == "fighter") { textureKey = "fightership"; }
                    if (Character.CharacterType == "tank") { textureKey = "tankship"; }
                    if (Character.CharacterType == "rogue") { textureKey = "rogueship"; }
                    if (Character.CharacterType == "shooter") { textureKey = "shootership"; }
                }
                else if (loc.WhatsThere != empty)
                { textureKey = loc.GetTextureFromSectionType(); }

                if (textureKey != null)
                {
                    Texture2D texture = _textures["Icons"]["Map"][textureKey];

                    float scale = Math.Min(_divToWidth / texture.Width, _divToHeight / texture.Height) * 0.9f;
                    float drawWidth = texture.Width * scale;
                    float drawHeight = texture.Height * scale;
                    float x = i * _divToWidth + (_divToWidth - drawWidth) / 2;
                    float y = 50 + j * _divToHeight + (_divToHeight - drawHeight) / 2;
                    DrawTextureEx(texture, new Vector2(x, y), 0, scale, White);
                }
            }
        }

        private void TrySectionSwitchOnMapOpen()
        {
            int x = Character.Coord.Item1;
            int y = Character.Coord.Item2;

            if (x == 0 || x == 19 || y == 0 || y == 19)
            {
                string direction = string.Empty;
                if (x == 0) direction = "left";
                else if (x == 19) direction = "right";
                else if (y == 0) direction = "up";
                else if (y == 19) direction = "down";

                (int newHowFarOut, int newPlacement, (int, int) newCoord) = Map.FindAdjacentSection(Character.HowFarOut, Character.Placement, direction, Character.Coord);
                Map = Character.GoSomewhere(newHowFarOut, newPlacement, newCoord, Map);
            }
        }

        private void DrawQuitConfirmationDialouge()
        {
            _prevStage = null;
            bool userConfirmedQuit = false;

            while (IsKeyDown(Escape))
            {
                BeginDrawing();
                ClearBackground(Black);
                DrawText(
                    "Please release Escape...",
                    (int)(_screenWidth / 2 -
                    MeasureText("Please release Escape...", 50) / 2),
                    (int)(_screenHeight / 2 - 25),
                    50,
                    White
                );
                EndDrawing();
            }

            SetMouseCursor(PointingHand);

            while (true)
            {
                _mousePos = GetMousePosition();

                BeginDrawing();
                ClearBackground(Black);

                DrawRectangleV(
                    new Vector2(0, 0),
                    new Vector2(_screenWidth / 2, _screenHeight),
                    Red
                );
                DrawRectangleV(
                    new Vector2(_screenWidth / 2, 0),
                    new Vector2(_screenWidth / 2, _screenHeight),
                    Green
                );

                int fontSize = 50;
                int quitWidth = MeasureText("Quit", fontSize);
                int cancelWidth = MeasureText("Cancel", fontSize);

                DrawText(
                    "Quit",
                    (int)(_screenWidth * 3 / 4 - quitWidth / 2),
                    (int)(_screenHeight / 2 - fontSize / 2),
                    fontSize,
                    Black
                );

                DrawText(
                    "Cancel",
                    (int)(_screenWidth / 4 - cancelWidth / 2),
                    (int)(_screenHeight / 2 - fontSize / 2),
                    fontSize,
                    White
                );

                if (IsMouseButtonDown(MouseButton.Left))
                {
                    if (_mousePos.X > _screenWidth / 2)
                    { userConfirmedQuit = true; }

                    break;
                }

                if (IsKeyPressed(Escape)) { break; }

                EndDrawing();
            }

            if (userConfirmedQuit)
            {
                SaveGame.Execute(_slot, new(Character, Map));
                UnloadTextures();
                CloseWindow();
                Console.WriteLine($"{DateAndTimeStatus.Execute()} Successfully closed game.");
                Environment.Exit(0);
            }
        }

        private bool DrawConfirmationDialouge(string thing)
        {
            _prevStage = null;
            bool userConfirmedThing = false;

            while (IsKeyDown(Escape))
            {
                BeginDrawing();
                ClearBackground(Black);
                DrawText(
                    "Please release Escape...",
                    (int)(_screenWidth / 2 -
                    MeasureText("Please release Escape...", 50) / 2),
                    (int)(_screenHeight / 2 - 20),
                    50,
                    White
                );
                EndDrawing();
            }

            SetMouseCursor(PointingHand);

            while (true)
            {
                _mousePos = GetMousePosition();

                BeginDrawing();
                ClearBackground(Black);

                DrawRectangleV(
                    new Vector2(0, 0),
                    new Vector2(_screenWidth / 2, _screenHeight),
                    Red
                );
                DrawRectangleV(
                    new Vector2(_screenWidth / 2, 0),
                    new Vector2(_screenWidth / 2, _screenHeight),
                    Green
                );

                int fontSize = 50;
                int thingWidth = MeasureText(thing, fontSize);
                int noWidth = MeasureText("No", fontSize);

                DrawText(
                    thing,
                    (int)(_screenWidth * 3 / 4 - thingWidth / 2),
                    (int)(_screenHeight / 2 - fontSize / 2),
                    fontSize,
                    Black
                );

                DrawText(
                    "No",
                    (int)(_screenWidth / 4 - noWidth / 2),
                    (int)(_screenHeight / 2 - fontSize / 2),
                    fontSize,
                    White
                );

                if (IsMouseButtonDown(MouseButton.Left))
                {
                    if (_mousePos.X > _screenWidth / 2)
                    { userConfirmedThing = true; }

                    break;
                }

                if (IsKeyPressed(Escape)) { break; }

                EndDrawing();
            }

            if (userConfirmedThing) { return true; }
            else { return false; }
        }

        private bool DrawChoiceDialouge(string question, string left, string right)
        {
            _prevStage = null;
            bool choseRight = false;

            while (IsKeyDown(Escape))
            {
                BeginDrawing();
                ClearBackground(Black);
                DrawText(
                    "Please release Escape...",
                    (int)(_screenWidth / 2 -
                    MeasureText("Please release Escape...", 50) / 2),
                    (int)(_screenHeight / 2 - 20),
                    50,
                    White
                );
                EndDrawing();
            }

            SetMouseCursor(PointingHand);

            while (true)
            {
                _mousePos = GetMousePosition();

                BeginDrawing();
                ClearBackground(Black);

                DrawRectangleV(
                    new Vector2(0, 0),
                    new Vector2(_screenWidth / 2, _screenHeight),
                    Red
                );
                DrawRectangleV(
                    new Vector2(_screenWidth / 2, 0),
                    new Vector2(_screenWidth / 2, _screenHeight),
                    Green
                );

                int questionFontSize = 75;
                int fontSize = 50;
                int questionWidth = MeasureText(question, questionFontSize);
                int rightWidth = MeasureText(right, fontSize);
                int leftWidth = MeasureText(left, fontSize);

                DrawText(
                    question,
                    (int)(_screenWidth / 2 - questionWidth / 2),
                    (int)(_screenHeight / 4 - fontSize / 2),
                    questionFontSize,
                    Black
                );

                DrawText(
                    right,
                    (int)(_screenWidth * 3 / 4 - rightWidth / 2),
                    (int)(_screenHeight / 2 - fontSize / 2),
                    fontSize,
                    Black
                );

                DrawText(
                    left,
                    (int)(_screenWidth / 4 - leftWidth / 2),
                    (int)(_screenHeight / 2 - fontSize / 2),
                    fontSize,
                    White
                );

                if (IsMouseButtonDown(MouseButton.Left))
                {
                    if (_mousePos.X > _screenWidth / 2)
                    { choseRight = true; }

                    break;
                }

                if (IsKeyPressed(Escape)) { break; }

                EndDrawing();
            }

            if (choseRight) { return true; }
            else { return false; }
        }

        private void DrawInfoBar()
        {
            DrawRectangle(0, 0, (int)_screenWidth, 50, Green);
            DrawText(
                $"({Character.HowFarOut}, {Character.Placement})",
                (int)(_screenWidth - 1 - MeasureText($"({Character.HowFarOut}, {Character.Placement})", 22)),
                1,
                22,
                Black
            );
            DrawText(
                $"({Character.Coord.Item1}, {Character.Coord.Item2})",
                (int)(_screenWidth - 1 - MeasureText($"({Character.Coord.Item1}, {Character.Coord.Item2})", 22)),
                27,
                22,
                Black
            );
        }
    }


    [MessagePackObject(keyAsPropertyName: true)]
    public class GameSave
    {
        public Character Character { get; set; } = null!;
        public Map Map { get; set; } = null!;

        public GameSave() { }

        public GameSave(Character character, Map map)
        {
            Character = character;
            Map = map;
        }

        public void Execute(string slot)
        {
            Game game = new();
            game.Execute(slot, this);
        }
    }
}