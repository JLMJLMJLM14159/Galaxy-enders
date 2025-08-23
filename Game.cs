using Raylib_cs;
using Galaxy_enders.Constants;
using System.Numerics;
using System.Diagnostics;
using MessagePack;
using static Galaxy_enders.Constants.Location.LocationTypes;
using static Galaxy_enders.Constants.DirectionsClass;
using static Galaxy_enders.Constants.DirectionsClass.Directions;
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
        public string Stage = "main";
        public string? PrevStage = null;
        private int? _slot = null;
        private Vector2 _mousePos = GetMousePosition();
        private Dictionary<string, Dictionary<string, Dictionary<string, Texture2D>>> _textures = [];
        private readonly Stopwatch _stopwatch = new();
        private Directions? _direction = null;
        private Directions? _prevDirection = null;
        private float _screenWidth;
        private float _screenHeight;
        private float _divToWidth;
        private float _divToHeight;
        public Minimap? Minimap;

        public void Execute(int slot, GameSave gameSave)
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

            LoadTextures();

            bool shouldQuit = false;

            while (!WindowShouldClose())
            {
                (_mousePos, _screenWidth, _screenHeight, _divToWidth, _divToHeight) =
                GetDeviceVariables.Execute();

                ClearBackground(Black);

                BeginDrawing();

                if (Stage == "main")
                {
                    shouldQuit = HandleMainInput();
                    if (!shouldQuit) { DrawMainScreen(); }
                }
                else if (Stage == "map")
                {
                    shouldQuit = HandleMapInput();
                    if (!shouldQuit) { DrawMapScreen(); }
                }

                EndDrawing();

                if (Stage != PrevStage)
                {
                    if (Stage == "main") { SetMouseCursor(Arrow); }
                    if (Stage == "map") { SetMouseCursor(Crosshair); TrySectionSwitchOnMapOpen(); }

                    SaveGame.Execute(_slot!.Value, new(Character, Map));

                    PrevStage = Stage;
                }

                if (shouldQuit) { break; }
            }

            SaveGame.Execute(slot, new(Character, Map));
            UnloadTextures();
            CloseWindow();
            Console.WriteLine($"{DateAndTimeStatus.Execute()} Successfully closed game.");
            Environment.Exit(0);
        }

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

        public void UnloadTextures()
        {
            foreach (Texture2D texture in _textures.Values
            .SelectMany(l => l.Values)
            .SelectMany(l => l.Values))
            { UnloadTexture(texture); }
        }

        public bool HandleMainInput()
        {
            if (IsKeyPressed(Escape))
            { return new ConfirmationDialogues().DrawQuitConfirmationDialouge(this); }
            if (IsKeyDown(LeftControl) && IsKeyPressed(S))
            { SaveGame.Execute(_slot!.Value, new(Character, Map)); }
            if (IsKeyPressed(M)) { Stage = "map"; }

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

        public void DrawMainScreen()
        {
            DrawLevel();
            DrawInfoBar();
            DrawMinimap();
        }

        public void DrawLevel()
        {
            if (Map.Sections[Map.FindSection(Character)!.Value].Locations[Character.LocationsCoord].WhatsThere == empty)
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
                Texture2D texture =
                _textures["Characters"][char.ToUpper(Character.CharacterType![0]) + Character.CharacterType![1..]]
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
        }

        public void DrawMinimap()
        {
            Minimap = new(Character, Map);
        }

        public bool HandleMapInput()
        {
            if (IsKeyPressed(Escape))
            { return new ConfirmationDialogues().DrawQuitConfirmationDialouge(this); }
            if (IsKeyPressed(M)) { Stage = "main"; }
            if (IsMouseButtonDown(MouseButton.Left) && _mousePos.Y >= 50)
            {
                int i = (int)(_mousePos.X / _divToWidth);
                int j = (int)((_mousePos.Y - 50) / _divToHeight);

                i = Math.Clamp(i, 0, 19);
                j = Math.Clamp(j, 0, 19);

                if (
                    Character.LocationsCoord == (i - 1, j - 1) ||
                    Character.LocationsCoord == (i, j - 1) ||
                    Character.LocationsCoord == (i + 1, j - 1) ||
                    Character.LocationsCoord == (i + 1, j) ||
                    Character.LocationsCoord == (i + 1, j + 1) ||
                    Character.LocationsCoord == (i, j + 1) ||
                    Character.LocationsCoord == (i - 1, j + 1) ||
                    Character.LocationsCoord == (i - 1, j)
                )
                {
                    Map.Sections[Map.FindSection(Character)!.Value].Locations[Character.LocationsCoord].WhatsThere = empty;
                    Map = Character.GoSomewhere(Map.Sections[Map.FindSection(Character)!.Value].HowFarOut, Map.Sections[Map.FindSection(Character)!.Value].Placement, (i, j), Map);

                    if (Map.Sections[Map.FindSection(Character)!.Value].Locations[Character.LocationsCoord].WhatsThere != empty)
                    { Stage = "main"; }
                }
            }

            return false;
        }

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


            foreach (KeyValuePair<(int, int), Location> kvp in Map.Sections[Map.FindSection(Character)!.Value].Locations)
            {
                (int, int) coord = kvp.Key;
                Location loc = kvp.Value;
                int i = coord.Item1;
                int j = coord.Item2;

                string? textureKey = null;
                if (coord == Character.LocationsCoord)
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

        public void TrySectionSwitchOnMapOpen()
        {
            int x = Character.LocationsCoord.Item1;
            int y = Character.LocationsCoord.Item2;

            if (x == 0 || x == 19 || y == 0 || y == 19)
            {
                Directions direction;

                if (y == 0) direction = up;
                else if (x == 19) direction = right;
                else if (y == 19) direction = down;
                else if (x == 0) direction = left;
                else { Menu.DrawErrorMessageScreen("Cannot find direction in TrySectionSwitchOnMapOpen() in Game.cs"); Environment.Exit(1); return; }

                (int newHowFarOut, int newPlacement, (int, int) newCoord) = Map.FindAdjacentSection(Character.HowFarOut, Character.Placement, direction, Character.LocationsCoord);
                Map = Character.GoSomewhere(newHowFarOut, newPlacement, newCoord, Map);
            }
        }

        public void DrawInfoBar()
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
                $"({Character.LocationsCoord.Item1}, {Character.LocationsCoord.Item2})",
                (int)(_screenWidth - 1 - MeasureText($"({Character.LocationsCoord.Item1}, {Character.LocationsCoord.Item2})", 22)),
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

        public void Execute(int slot)
        {
            Game game = new();
            game.Execute(slot, this);
        }
    }
}