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

        private void HandleInput()
        {
            if (IsKeyPressed(Escape))
            {
                Console.WriteLine($"{DateAndTimeStatus.Execute()} Closing game...");
                // Quit confirmation would go here
                CloseWindow();
                Console.WriteLine($"{DateAndTimeStatus.Execute()} Successfully closed game.");
            }
            else if (IsKeyDown(LeftControl) && IsKeyPressed(S))
            {
                SaveGame.Execute(_slot, new(Character, Map));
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
            for (int i = 0; i < 20; i++)
            {
                DrawLineV(
                    new System.Numerics.Vector2(i * _divToWidth, 50),
                    new System.Numerics.Vector2(i * _divToWidth, _screenHeight),
                    Green
                );
                DrawLineV(
                    new System.Numerics.Vector2(0, 50 + i * _divToHeight),
                    new System.Numerics.Vector2(_screenWidth, 50 + i * _divToHeight),
                    Green
                );
            }

            DrawLineV(
                new System.Numerics.Vector2(1, 50),
                new System.Numerics.Vector2(1, _screenHeight),
                Green
            );
            DrawLineV(
                new System.Numerics.Vector2(1, _screenHeight),
                new System.Numerics.Vector2(_screenWidth, _screenHeight),
                Green
            );
            DrawLineV(
                new System.Numerics.Vector2(_screenWidth, 50),
                new System.Numerics.Vector2(_screenWidth, _screenHeight),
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

                    float scale = Math.Min((float)_divToWidth / texture.Width, (float)_divToHeight / texture.Height) * (float)0.9;
                    int drawWidth = (int)(texture.Width * scale);
                    int drawHeight = (int)(texture.Height * scale);
                    int x = i * _divToWidth + (_divToWidth - drawWidth) / 2;
                    int y = 50 + j * _divToHeight + (_divToHeight - drawHeight) / 2;
                    DrawTextureEx(texture, new System.Numerics.Vector2(x, y), 0, scale, White);
                }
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