using Raylib_cs;
using System.Numerics;
using TextCopy;
using Galaxy_enders.Constants;
using static Raylib_cs.Raylib;
using static Raylib_cs.Color;
using static Raylib_cs.MouseButton;

namespace Galaxy_enders
{
    public class Menu
    {
        private string? _errorMessage = null!;
        private string _menuPlace = "main";
        private int? _slot = null;
        private Vector2 _mousePos = GetMousePosition();
        private float _screenWidth = GetScreenWidth();
        private float _screenHeight = GetScreenHeight();

        public void Execute()
        {
            SetConfigFlags(ConfigFlags.FullscreenMode);
            SetTraceLogLevel(TraceLogLevel.Warning);
            InitWindow(0, 0, "Galaxy Enders");
            SetTargetFPS(60);
            SetExitKey(KeyboardKey.Null);
            SetMouseCursor(MouseCursor.PointingHand);

            bool shouldQuit = false;

            while (!WindowShouldClose())
            {
                (_mousePos, _screenWidth, _screenHeight, _, _) = GetDeviceVariables.Execute();

                ClearBackground(Black);

                if (_errorMessage != null)
                {
                    DrawErrorMessageScreen(_errorMessage);
                    _errorMessage = null;
                    while (IsMouseButtonDown(Left))
                    {
                        BeginDrawing();
                        ClearBackground(Black);
                        DrawText(
                            "Please release the mouse button...",
                            (int)(_screenWidth / 2 -
                            MeasureText("Please release the mouse button...", 50) / 2),
                            (int)(_screenHeight / 2 - 20),
                            50,
                            White
                        );
                        EndDrawing();
                    }
                }

                if (_menuPlace == "main")
                { shouldQuit = GetMainMenuInput(); }
                else if (_menuPlace == "new slots")
                { GetSlotsMenuInput(); }
                else if (_menuPlace == "load slots")
                { GetSlotsMenuInput(); }
                else if (_menuPlace == "delete slots")
                { GetSlotsMenuInput(); }

                if (!shouldQuit)
                {
                    if (_menuPlace == "main") { DrawMainMenu(); }
                    if (_menuPlace == "new slots") { DrawSlotsMenu(); }
                    if (_menuPlace == "load slots") { DrawSlotsMenu(); }
                    if (_menuPlace == "delete slots") { DrawSlotsMenu(); }
                }

                if (shouldQuit) { CloseWindow(); return; }
            }
        }

        private void DrawMainMenu()
        {
            BeginDrawing();

            DrawRectangle(
                0, 0,
                (int)(_screenWidth / 2),
                (int)(_screenHeight / 2),
                Green
            );
            DrawRectangle(
                (int)(_screenWidth / 2), 0,
                (int)(_screenWidth / 2),
                (int)(_screenHeight / 2),
                Blue
            );
            DrawRectangle(
                0, (int)(_screenHeight / 2),
                (int)(_screenWidth / 2),
                (int)(_screenHeight / 2),
                Yellow
            );
            DrawRectangle(
                (int)(_screenWidth / 2), (int)(_screenHeight / 2),
                (int)(_screenWidth / 2),
                (int)(_screenHeight / 2),
                Red
            );

            DrawText(
                "New game",
                (int)((_screenWidth / 4) - (MeasureText("New game", 50) / 2)),
                (int)((_screenHeight - 25) / 4),
                50,
                Black
            );
            DrawText(
                "Load game",
                (int)((_screenWidth / 4 * 3) - (MeasureText("Load game", 50) / 2)),
                (int)((_screenHeight - 25) / 4),
                50,
                Black
            );
            DrawText(
                "Delete game",
                (int)((_screenWidth / 4) - (MeasureText("Delete game", 50) / 2)),
                (int)((_screenHeight - 25) / 4 * 3),
                50,
                Black
            );
            DrawText(
                "Quit",
                (int)((_screenWidth / 4 * 3) - (MeasureText("Quit", 50) / 2)),
                (int)((_screenHeight - 25) / 4 * 3),
                50,
                Black
            );

            EndDrawing();
        }

        private bool GetMainMenuInput()
        {
            if (
                IsMouseButtonPressed(Left) &&
                _mousePos.X < _screenWidth / 2 &&
                _mousePos.Y < _screenHeight / 2
            ) { _menuPlace = "new slots"; }

            if (
                IsMouseButtonPressed(Left) &&
                _mousePos.X > _screenWidth / 2 &&
                _mousePos.Y < _screenHeight / 2
            ) { _menuPlace = "load slots"; }

            if (
                IsMouseButtonPressed(Left) &&
                _mousePos.X < _screenWidth / 2 &&
                _mousePos.Y > _screenHeight / 2
            ) { _menuPlace = "delete slots"; }

            return
                IsMouseButtonPressed(Left) &&
                _mousePos.X > _screenWidth / 2 &&
                _mousePos.Y > _screenHeight / 2
            ;
        }

        private void DrawSlotsMenu()
        {
            BeginDrawing();

            DrawRectangle(
                0, 0,
                (int)(_screenWidth / 3),
                (int)(_screenHeight / 4 * 3),
                Red
            );
            DrawRectangle(
                (int)(_screenWidth / 3), 0,
                (int)(_screenWidth / 3),
                (int)(_screenHeight / 4 * 3),
                Yellow
            );
            DrawRectangle(
                (int)(_screenWidth / 3 * 2), 0,
                (int)(_screenWidth / 3),
                (int)(_screenHeight / 4 * 3),
                Blue
            );
            DrawRectangle(
                0, (int)(_screenHeight / 4 * 3),
                (int)_screenWidth,
                (int)(_screenHeight / 4),
                Green
            );

            DrawText(
                "Slot 1",
                (int)(_screenWidth / 6 - MeasureText("Slot 1", 50) / 2),
                (int)(_screenHeight / 8 * 3 - 25),
                50,
                Black
            );
            DrawText(
                "Slot 2",
                (int)(_screenWidth / 2 - MeasureText("Slot 2", 50) / 2),
                (int)(_screenHeight / 8 * 3 - 25),
                50,
                Black
            );
            DrawText(
                "Slot 3",
                (int)(_screenWidth / 6 * 5 - MeasureText("Slot 3", 50) / 2),
                (int)(_screenHeight / 8 * 3 - 25),
                50,
                Black
            );
            DrawText(
                "Cancel",
                (int)(_screenWidth / 2 - MeasureText("Cancel", 50) / 2),
                (int)(_screenHeight / 8 * 7 - 25),
                50,
                Black
            );

            EndDrawing();
        }

        private void GetSlotsMenuInput()
        {
            if (IsMouseButtonPressed(Left))
            {
                if (_mousePos.Y > _screenHeight / 4 * 3)
                { _menuPlace = "main"; }
                else
                {
                    if (_mousePos.X < _screenWidth / 3) { _slot = 1; }
                    if (_mousePos.X > _screenWidth / 3 && _mousePos.X < _screenWidth / 3 * 2) { _slot = 2; }
                    if (_mousePos.X > _screenWidth / 3 * 2) { _slot = 3; }

                    if (_menuPlace == "new slots")
                    {
                        Console.WriteLine($"{DateAndTimeStatus.Execute()} Starting new game on slot {_slot}...");
                        try
                        {
                            Console.WriteLine($"{DateAndTimeStatus.Execute()} Checking for existing slot...");
                            GameSave? gameSave = GetGameSaves.Execute(_slot!.Value);
                            if (gameSave != null)
                            {
                                _errorMessage = $"{DateAndTimeStatus.Execute()} Successfully retrieved slot data. Slot {_slot} already has a save.";
                                _menuPlace = "main";
                                return;
                            }
                            Console.WriteLine($"{DateAndTimeStatus.Execute()} Successfully retrieved slot data. The slot is available.");
                            gameSave = new(new(), new());
                            gameSave.Character.CharacterType = AskForCharacterType();
                            Console.WriteLine($"{DateAndTimeStatus.Execute()} Creating slot...");
                            gameSave!.Execute(_slot!.Value);
                        }
                        catch (Exception ex)
                        {
                            _errorMessage = $"{DateAndTimeStatus.Execute()} Error starting new game: {ex.Message} StackTrace: {ex.StackTrace}.";
                            _menuPlace = "main";
                            return;
                        }
                    }
                    if (_menuPlace == "load slots")
                    {
                        Console.WriteLine($"{DateAndTimeStatus.Execute()} Loading game from slot {_slot}...");
                        try
                        {
                            Console.WriteLine($"{DateAndTimeStatus.Execute()} Retrieving slot data...");
                            GameSave? gameSave = GetGameSaves.Execute(_slot!.Value);
                            if (gameSave != null)
                            {
                                Console.WriteLine($"{DateAndTimeStatus.Execute()} Loaded game from slot {_slot}.");
                                gameSave.Execute(_slot!.Value);
                            }
                            else
                            {
                                _errorMessage = $"{DateAndTimeStatus.Execute()} No save found in slot {_slot}.";
                                _menuPlace = "main";
                                return;
                            }
                        }
                        catch (Exception ex)
                        {
                            _errorMessage = $"{DateAndTimeStatus.Execute()} Error loading game: {ex.Message} StackTrace: {ex.StackTrace}.";
                            _menuPlace = "main";
                            return;
                        }
                    }
                    if (_menuPlace == "delete slots")
                    {
                        Console.WriteLine($"{DateAndTimeStatus.Execute()} Deleting game in slot {_slot}...");
                        try
                        {
                            GameSave? gameSave = GetGameSaves.Execute(_slot!.Value);
                            if (gameSave != null)
                            {
                                if (new ConfirmationDialogues().DrawConfirmationDialouge($"Delete save slot {_slot}", null))
                                {
                                    File.WriteAllBytes($"config/game_save_{_slot}.db", []);
                                    Console.WriteLine($"{DateAndTimeStatus.Execute()} Save in slot {_slot} deleted.");
                                    _menuPlace = "main";
                                    return;
                                }
                            }
                            else
                            {
                                _errorMessage = $"No save found in slot {_slot}.";
                                _menuPlace = "main";
                                return;
                            }
                        }
                        catch (Exception ex)
                        {
                            _errorMessage = $"Error deleting save: {ex.Message} StackTrace: {ex.StackTrace}.";
                            _menuPlace = "main";
                            return;
                        }
                    }
                }
            }
        }
        public string AskForCharacterType()
        {
            while (true)
            {
                (_mousePos, _screenWidth, _screenHeight, _, _) = GetDeviceVariables.Execute();

                BeginDrawing();

                DrawRectangle(
                    0, 0,
                    (int)(_screenWidth / 2),
                    (int)(_screenHeight / 2),
                    Green
                );
                DrawRectangle(
                    (int)(_screenWidth / 2), 0,
                    (int)(_screenWidth / 2),
                    (int)(_screenHeight / 2),
                    Blue
                );
                DrawRectangle(
                    0, (int)(_screenHeight / 2),
                    (int)(_screenWidth / 2),
                    (int)(_screenHeight / 2),
                    Yellow
                );
                DrawRectangle(
                    (int)(_screenWidth / 2), (int)(_screenHeight / 2),
                    (int)(_screenWidth / 2),
                    (int)(_screenHeight / 2),
                    Red
                );

                DrawText(
                    "Fighter",
                    (int)((_screenWidth / 4) - (MeasureText("Fighter", 50) / 2)),
                    (int)((_screenHeight - 25) / 4),
                    50,
                    Black
                );
                DrawText(
                    "Tank",
                    (int)((_screenWidth / 4 * 3) - (MeasureText("Tank", 50) / 2)),
                    (int)((_screenHeight - 25) / 4),
                    50,
                    Black
                );
                DrawText(
                    "Rogue",
                    (int)((_screenWidth / 4) - (MeasureText("Rogue", 50) / 2)),
                    (int)((_screenHeight - 25) / 4 * 3),
                    50,
                    Black
                );
                DrawText(
                    "Shooter",
                    (int)((_screenWidth / 4 * 3) - (MeasureText("Shooter", 50) / 2)),
                    (int)((_screenHeight - 25) / 4 * 3),
                    50,
                    Black
                );

                EndDrawing();

                if (
                    IsMouseButtonPressed(Left) &&
                    _mousePos.X < _screenWidth / 2 &&
                    _mousePos.Y < _screenHeight / 2
                ) { return "fighter"; }

                if (
                    IsMouseButtonPressed(Left) &&
                    _mousePos.X > _screenWidth / 2 &&
                    _mousePos.Y < _screenHeight / 2
                ) { return "tank"; }

                if (
                    IsMouseButtonPressed(Left) &&
                    _mousePos.X < _screenWidth / 2 &&
                    _mousePos.Y > _screenHeight / 2
                ) { return "rogue"; }

                if (
                    IsMouseButtonPressed(Left) &&
                    _mousePos.X > _screenWidth / 2 &&
                    _mousePos.Y > _screenHeight / 2
                ) { return "shooter"; }
            }
        }

        public static void DrawErrorMessageScreen(string errorMessage)
        {
            bool copiedToClipboard = false;

            while (true)
            {
                (Vector2 mousePos, float screenWidth, float screenHeight, _, _) = GetDeviceVariables.Execute();

                ClearBackground(Red);

                BeginDrawing();

                DrawRectangle(
                    0, (int)(screenHeight / 3 * 2),
                    (int)(screenWidth / 2),
                    (int)(screenHeight / 3),
                    Yellow
                );
                DrawRectangle(
                    (int)(screenWidth / 2), (int)(screenHeight / 3 * 2),
                    (int)(screenWidth / 2),
                    (int)(screenHeight / 3),
                    Blue
                );

                DrawText(
                    "Error message:\n" +
                    errorMessage,
                    (int)((screenWidth - MeasureText("Error message:\n" + errorMessage, 20)) / 2),
                    (int)(screenHeight / 4 - 20),
                    20,
                    Black
                );
                DrawText(
                    !copiedToClipboard ? "Copy error to clipboard" : "Copied!",
                    (int)(screenWidth / 4 - MeasureText(!copiedToClipboard ? "Copy error to clipboard" : "Copied!", 50) / 2),
                    (int)(screenHeight / 6 * 5 - 25),
                    50,
                    Black
                );
                DrawText(
                    "Return to main menu",
                    (int)(screenWidth / 4 * 3 - MeasureText("Return to main menu", 50) / 2),
                    (int)(screenHeight / 6 * 5 - 25),
                    50,
                    Black
                );

                EndDrawing();

                if (IsMouseButtonPressed(Left) && mousePos.Y > screenHeight / 3 * 2)
                {
                    if (mousePos.X < screenWidth / 2) { ClipboardService.SetText(errorMessage!); copiedToClipboard = true; }
                    if (mousePos.X > screenWidth / 2) { return; }
                }
            }
        }
    }
}