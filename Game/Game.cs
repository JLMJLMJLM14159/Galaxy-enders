using Raylib_cs;
using Galaxy_enders.Constants;
using System.Numerics;
using static Raylib_cs.Raylib;
using static Raylib_cs.KeyboardKey;
using static Raylib_cs.Color;

namespace Galaxy_enders.Game
{
    public class Game
    {
        public Character Character = null!;
        public Map Map = null!;
        private string _stage = "main";
        private string _slot = null!;
        private Vector2 _mousePos = GetMousePosition();
        private Dictionary<string, Dictionary<string, Dictionary<string, Texture2D>>> _textures = [];
        private float _screenWidth;
        private float _screenHeight;
        private float _divToWidth;
        private float _divToHeight;

        public void Execute(string slot, GameSave gameSave)
        {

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
                ClearBackground(Black);

                if (_stage == "main") { DrawMainScreen(); HandleMainInput(); }
                else if (_stage == "map") { DrawMap(); HandleMapInput(); }

                EndDrawing();
            }
        }

        private void LoadTextures()
        {
            _textures = new Dictionary<string, Dictionary<string, Dictionary<string, Texture2D>>>
            {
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
                        ["been there"] = LoadTexture("./Image Files/Icons/Map/been there.png"),
                        ["spaceship"] = LoadTexture("./Image Files/Icons/Map/spaceship.png")
                    }
                }
            };
        }

        private void UnloadTextures()
        {
            foreach (var texture in _textures.Values
            .SelectMany(l => l.Values)
            .SelectMany(l => l.Values))
            { UnloadTexture(texture); }
        }

        private void HandleMainInput()
        {
            if (IsKeyPressed(Escape)) { DrawQuitConfirmationDialouge(); }
            else if (IsKeyDown(LeftControl) && IsKeyPressed(S))
            {
                SaveGame.Execute(_slot, new(Character, Map));
            }
            else if (IsKeyPressed(M)) { _stage = "map"; }
        }

        public void HandleMapInput()
        {
            if (IsKeyPressed(Escape)) { DrawQuitConfirmationDialouge(); }
            if (IsMouseButtonDown(MouseButton.Left))
            {
                if (_mousePos.Y < 50) { return; }
            }
            else if (IsKeyPressed(M)) { _stage = "main"; }
        }

        private void DrawMainScreen()
        {
            var text = "Press 'M' to open map, 'CTRL + S' to save, or 'ESC' to quit.";
            var fontSize = 50;
            var textWidth = MeasureText(text, fontSize);
            DrawText(text, (int)_screenWidth / 2 - textWidth / 2, (int)_screenHeight / 2 - fontSize / 2, fontSize, White);
        }

        private void DrawMap()
        {
            DrawRectangle(0, 0, (int)_screenWidth, 50, White);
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

            var currentSection = Map.Sections[Map.FindSection(Character)];
            var character = Character;

            foreach (KeyValuePair<string, Location> kvp in currentSection.Locations)
            {
                string coord = kvp.Key;
                Location loc = kvp.Value;
                string[] parts = coord.Split(' ');
                int i = int.Parse(parts[0]);
                int j = int.Parse(parts[1]);

                string? textureKey = null;
                if (coord == character.Coord)
                {
                    textureKey = "spaceship";
                }
                else if (loc.WhatsThere != "empty")
                {
                    if (!loc.BeenThere)
                    {
                        textureKey = loc.WhatsThere;
                    }
                    else
                    {
                        textureKey = "been there";
                    }
                }

                if (textureKey != null)
                {
                    var texture = _textures["Icons"]["Map"][textureKey];

                    float scale = Math.Min(_divToWidth / texture.Width, _divToHeight / texture.Height) * (float)0.9;
                    float drawWidth = texture.Width * scale;
                    float drawHeight = texture.Height * scale;
                    float x = i * _divToWidth + (_divToWidth - drawWidth) / 2;
                    float y = 50 + j * _divToHeight + (_divToHeight - drawHeight) / 2;
                    DrawTextureEx(texture, new Vector2(x, y), 0, scale, White);
                }
            }
        }

        private void DrawQuitConfirmationDialouge()
        {
            bool userConfirmedQuit = false;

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

                DrawText("Quit", (int)_screenWidth / 4 * 3 - MeasureText("Quit", 50) / 2, (int)_screenHeight / 2 -  MeasureText("Quit", 50) / 2,  MeasureText("Quit", 50), Black);
                DrawText("Cancel", (int)_screenWidth / 4 - MeasureText("Cancel", 50) / 2, (int)_screenHeight / 2 -  MeasureText("Cancel", 50) / 2,  MeasureText("Cancel", 50), White);
                if (IsMouseButtonDown(MouseButton.Left))
                {
                    if (_mousePos.X > _screenWidth / 2)
                    { userConfirmedQuit = true; }

                    break;
                }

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
    }

    public class GameSave
    {
        public Character Character = null!;
        public Map Map = null!;

        public GameSave() {}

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