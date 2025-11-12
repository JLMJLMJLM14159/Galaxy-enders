using Raylib_cs;
using System.Numerics;
using static Raylib_cs.Raylib;
using static Raylib_cs.KeyboardKey;
using static Raylib_cs.Color;
using static Raylib_cs.MouseCursor; 

namespace Galaxy_enders.Constants.EnumsAndScripts
{
    public class ConfirmationDialogues
    {
        private Vector2 _mousePos = GetMousePosition();
        private float _screenWidth = GetScreenWidth();
        private float _screenHeight = GetScreenHeight();

        private void GetDeviceVariables()
        {
            (Vector2 mousePos, float screenWidth, float screenHeight, float _, float _) =
            Constants.EnumsAndScripts.GetDeviceVariables.Execute();

            _mousePos = mousePos;
            _screenWidth = screenWidth;
            _screenHeight = screenHeight;
        }

        public bool DrawQuitConfirmationDialouge(Game game)
        {
            game.PrevStage = null;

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
            while (IsMouseButtonDown(MouseButton.Left))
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

            SetMouseCursor(PointingHand);

            while (true)
            {
                GetDeviceVariables();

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

                if (IsMouseButtonPressed(MouseButton.Left))
                {
                    if (_mousePos.X > _screenWidth / 2)
                    { userConfirmedQuit = true; }

                    break;
                }

                if (IsKeyPressed(Escape)) { break; }

                EndDrawing();
            }

            return userConfirmedQuit;
        }

        public bool DrawConfirmationDialouge(string thing, Game? game)
        {
            if (game != null) { game.PrevStage = null; }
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
            while (IsMouseButtonDown(MouseButton.Left))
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

            SetMouseCursor(PointingHand);

            while (true)
            {
                GetDeviceVariables();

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

                if (IsMouseButtonPressed(MouseButton.Left))
                {
                    if (_mousePos.X > _screenWidth / 2)
                    { userConfirmedThing = true; }

                    break;
                }

                if (IsKeyPressed(Escape)) { break; }

                EndDrawing();
            }

            return userConfirmedThing;
        }

        public bool DrawChoiceDialouge(string question, string left, string right, Game? game)
        {
            if (game != null) { game.PrevStage = null; }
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
            while (IsMouseButtonDown(MouseButton.Left))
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

            SetMouseCursor(PointingHand);

            while (true)
            {
                GetDeviceVariables();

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

                if (IsMouseButtonPressed(MouseButton.Left))
                {
                    if (_mousePos.X > _screenWidth / 2)
                    { choseRight = true; }

                    break;
                }

                EndDrawing();
            }

            return choseRight;
        }
    }
}