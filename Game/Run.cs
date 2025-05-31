using Raylib_cs;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using Galaxy_enders.Constants;
using static Raylib_cs.Raylib;
using static Raylib_cs.Color;
using static Raylib_cs.KeyboardKey;

namespace Galaxy_enders.Game
{
    public class Run
    {
        private Dictionary<string, GameSave>? _gameSaves;
        private string _stage = "main";
        private string? _slot;
        private Dictionary<string, Texture2D>? _textures;
        private int _screenWidth;
        private int _screenHeight;
        private int _divToHeight;

        public void Execute()
        {
            LoadGameState();

            _screenWidth = GetScreenWidth();
            _screenHeight = GetScreenHeight();
            _divToHeight = (_screenHeight - 50) / 20;
            
            InitWindow(_screenWidth, _screenHeight, "Galaxy Enders");
            SetTargetFPS(60);

            _gameSaves = GetGameSaves.Execute();

            LoadTextures();
            
            while (!WindowShouldClose())
            {
                HandleInput();
                Render();
            }

            UnloadTextures();
            CloseWindow();
        }

        private void LoadGameState()
        {
            try
            {
                if (File.Exists($"{Environment.CurrentDirectory}/config/current_game_state.json"))
                {
                    var json = File.ReadAllText($"{Environment.CurrentDirectory}/config/current_game_state.json");
                    _slot = System.Text.Json.JsonSerializer.Deserialize<string>(json);
                }
                else
                {
                    Environment.Exit(1);
                }
            }
            catch
            {
                Environment.Exit(1);
            }
        }

        private void LoadTextures()
        {
            _textures = new Dictionary<string, Texture2D>
            {
                ["merchant"] = LoadTexture("ImageFiles/Icons/Map/merchant.png"),
                ["mystery"] = LoadTexture("ImageFiles/Icons/Map/mystery.png"),
                ["boss"] = LoadTexture("ImageFiles/Icons/Map/boss.png"),
                ["elite"] = LoadTexture("ImageFiles/Icons/Map/elite.png"),
                ["civilisation"] = LoadTexture("ImageFiles/Icons/Map/civilisation.png"),
                ["not_allowed"] = LoadTexture("ImageFiles/Icons/Map/not_allowed.png"),
                ["been_there"] = LoadTexture("ImageFiles/Icons/Map/been_there.png"),
                ["astronaut"] = LoadTexture("ImageFiles/Icons/Map/astronaut.png")
            };

            foreach (var key in _textures.Keys)
            {
                var texture = _textures[key];
                var newWidth = (int)((float)_divToHeight / texture.Height * texture.Width);
                var image = LoadImageFromTexture(texture);
                ImageResize(ref image, newWidth, _divToHeight);
                UnloadTexture(texture);
                _textures[key] = LoadTextureFromImage(image);
                UnloadImage(image);
            }
        }

        private void UnloadTextures()
        {
            if (_textures != null)
            {
                foreach (var texture in _textures.Values)
                {
                    UnloadTexture(texture);
                }
            }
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
                if (_gameSaves != null)
                {
                    SaveGame.Execute(_gameSaves, true);
                }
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
            var fontSize = 20;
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

            if (_gameSaves != null && _slot != null && _gameSaves.ContainsKey(_slot))
            {
                var gameSave = _gameSaves[_slot];
                if (gameSave != null && gameSave.Map != null && gameSave.Player != null && _textures != null)
                {
                    var currentSection = gameSave.Map[0];
                    var player = gameSave.Player;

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
                            if (coord == player.Coord)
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

                            var texture = _textures[textureKey];
                            var x = i * locationSquareWidth + (locationSquareWidth - texture.Width) / 2;
                            var y = 50 + j * locationSquareHeight + (locationSquareHeight - texture.Height) / 2;
                            DrawTexture(texture, (int)x, (int)y, White);
                        }
                    }
                }
            }
        }
    }
}