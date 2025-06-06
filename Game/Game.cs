using Raylib_cs;
using Galaxy_enders.Constants;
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
        private Dictionary<string, Dictionary<string, Dictionary<string, Texture2D>>> _textures = [];
        private int _screenWidth;
        private int _screenHeight;
        private int _divToWidth;
        private int _divToHeight;

        public void Execute(string slot, GameSave gameSave)
        {
            _slot = slot;
            Character = gameSave.Character;
            Map = gameSave.Map;

            SetConfigFlags(ConfigFlags.FullscreenMode);
            SetTraceLogLevel(TraceLogLevel.Warning);
            InitWindow(0, 0, "Galaxy Enders");
            SetTargetFPS(60);
            
            _screenWidth = GetScreenWidth();
            _screenHeight = GetScreenHeight();
            Console.WriteLine($"screen width {_screenWidth}, screen height {_screenHeight}");
            _divToWidth = _screenWidth / 20;
            _divToHeight = (_screenHeight - 50) / 20;

            LoadTextures();

            while (!WindowShouldClose())
            {
                HandleInput();
                Render();
            }

            UnloadTextures();
            SaveGame.Execute(_slot, new(Character, Map));
            CloseWindow();
        }

        private void LoadTextures()
        {
            _textures = new Dictionary<string, Dictionary<string, Dictionary<string, Texture2D>>>
            {
                ["Icons"] = new Dictionary<string, Dictionary<string, Texture2D>>
                {
                    ["Map"] = new Dictionary<string, Texture2D>
                    {
                        ["merchant"] = LoadTexture("Image Files/Icons/Map/merchant.png"),
                        ["mystery"] = LoadTexture("Image Files/Icons/Map/mystery.png"),
                        ["boss"] = LoadTexture("Image Files/Icons/Map/boss.png"),
                        ["elite"] = LoadTexture("Image Files/Icons/Map/elite.png"),
                        ["civilisation"] = LoadTexture("Image Files/Icons/Map/civilisation.png"),
                        ["not_allowed"] = LoadTexture("Image Files/Icons/Map/not_allowed.png"),
                        ["been_there"] = LoadTexture("Image Files/Icons/Map/been_there.png"),
                        ["astronaut"] = LoadTexture("Image Files/Icons/Map/astronaut.png")
                    }
                }
            };

            foreach (var key in _textures["Icons"]["Map"].Keys)
            {
                var texture = _textures["Icons"]["Map"][key];
                var image = LoadImageFromTexture(texture);
                ImageResize(ref image, _divToWidth, _divToHeight);
                UnloadTexture(texture);
                _textures["Icons"]["Map"][key] = LoadTextureFromImage(image);
                UnloadImage(image);
            }
        }

        private void UnloadTextures()
        {
            foreach (var texture in _textures.Values
            .SelectMany(l => l.Values)
            .SelectMany(l => l.Values))
            { UnloadTexture(texture); }
        }

        private void HandleInput()
        {
            if (IsKeyPressed(Escape))
            {
                // Quit confirmation would go here
                CloseWindow();
            }
            else if (IsKeyDown(LeftControl) && IsKeyPressed(S))
            {
                SaveGame.Execute(_slot!, new(Character, Map));
            }
            else if (IsKeyPressed(M)) { _stage = _stage == "map" ? "main" : "map"; }
        }

        private void Render()
        {
            BeginDrawing();
            ClearBackground(Black);

            if (_stage == "main")
            {
                DrawMainScreen();
            }
            else if (_stage == "map")
            {
                DrawMap();
            }

            EndDrawing();
        }

        private void DrawMainScreen()
        {
            var text = "Press 'M' to open map, 'CTRL + S' to save, or 'ESC' to quit.";
            var fontSize = 50;
            var textWidth = MeasureText(text, fontSize);
            DrawText(text, _screenWidth / 2 - textWidth / 2, _screenHeight / 2 - fontSize / 2, fontSize, White);
        }

        private void DrawMap()
        {
            DrawRectangle(0, 0, _screenWidth, 50, White);

            float locationSquareWidth = _screenWidth / 20f;
            float locationSquareHeight = (_screenHeight - 50) / 20f;

            for (int i = 0; i < 20; i++)
            {
                DrawLineV(
                    new System.Numerics.Vector2(i * locationSquareWidth, 50),
                    new System.Numerics.Vector2(i * locationSquareWidth, _screenHeight),
                    Green
                );
                DrawLineV(
                    new System.Numerics.Vector2(0, 50 + i * locationSquareHeight),
                    new System.Numerics.Vector2(_screenWidth, 50 + i * locationSquareHeight),
                    Green
                );
            }

            DrawLineV(
                new System.Numerics.Vector2(0, _screenHeight - 1),
                new System.Numerics.Vector2(_screenWidth - 1, _screenHeight - 1),
                Green
            );
            DrawLineV(
                new System.Numerics.Vector2(_screenWidth - 1, 50),
                new System.Numerics.Vector2(_screenWidth - 1, _screenHeight - 1),
                Green
            );

            var currentSection = Map!.Sections[Map.FindSection(Character!)];
            var user = Character;

            foreach (var kvp in currentSection.Locations)
            {
                var coord = kvp.Key;
                var loc = kvp.Value;
                var parts = coord.Split(' ');
                var i = int.Parse(parts[0]);
                var j = int.Parse(parts[1]);

                if (loc.WhatsThere != "empty")
                {
                    string textureKey;
                    if (coord == user!.Coord)
                    {
                        textureKey = "astronaut";
                    }
                    else if (!loc.BeenThere)
                    {
                        textureKey = loc.WhatsThere;
                    }
                    else
                    {
                        textureKey = "been_there";
                    }

                    var texture = _textures["Icons"]["Map"][textureKey];
                    var x = i * locationSquareWidth + (locationSquareWidth - texture.Width) / 2;
                    var y = 50 + j * locationSquareHeight + (locationSquareHeight - texture.Height) / 2;
                    DrawTexture(texture, (int)x, (int)y, White);
                }
            }
        }
    }

    public class GameSave
    {
        public Character Character = new();
        public Map Map = new();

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