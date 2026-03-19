using System.Numerics;
using Raylib_cs;
using static Raylib_cs.Color;
using static Raylib_cs.KeyboardKey;
using static Raylib_cs.MouseCursor; 
using static Raylib_cs.Raylib;

namespace Galaxy_enders.Constants.EnumsAndScripts
{
    public static class ConfirmationDialogues
    {

        private static (Vector2, float, float) GetDeviceVariables()
        {
            (Vector2 mousePos, float screenWidth, float screenHeight, float _, float _) =
            EnumsAndScripts.GetDeviceVariables.Execute();

            return (mousePos, screenWidth, screenHeight);
        }

        public static bool DrawQuitConfirmationDialouge(Game game)
        {
            (Vector2 mousePos, float screenWidth, float screenHeight) = GetDeviceVariables();

            game.PrevStage = null;

            bool userConfirmedQuit = false;

            while (IsKeyDown(Escape))
            {
                BeginDrawing();
                ClearBackground(Black);
                DrawText(
                    "Please release Escape...",
                    (int)(screenWidth / 2 -
                    MeasureText("Please release Escape...", 50) / 2),
                    (int)(screenHeight / 2 - 25),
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
                    (int)(screenWidth / 2 -
                    MeasureText("Please release the mouse button...", 50) / 2),
                    (int)(screenHeight / 2 - 20),
                    50,
                    White
                );
                EndDrawing();
            }

            SetMouseCursor(PointingHand);

            while (true)
            {
                (mousePos, screenWidth, screenHeight) = GetDeviceVariables();

                BeginDrawing();
                ClearBackground(Black);

                DrawRectangleV(
                    new(0, 0),
                    new(screenWidth / 2, screenHeight),
                    Red
                );
                DrawRectangleV(
                    new(screenWidth / 2, 0),
                    new(screenWidth / 2, screenHeight),
                    Green
                );

                int fontSize = 50;
                int quitWidth = MeasureText("Quit", fontSize);
                int cancelWidth = MeasureText("Cancel", fontSize);

                DrawText(
                    "Quit",
                    (int)(screenWidth * 3 / 4 - quitWidth / 2),
                    (int)(screenHeight / 2 - fontSize / 2),
                    fontSize,
                    Black
                );

                DrawText(
                    "Cancel",
                    (int)(screenWidth / 4 - cancelWidth / 2),
                    (int)(screenHeight / 2 - fontSize / 2),
                    fontSize,
                    White
                );

                if (IsMouseButtonPressed(MouseButton.Left))
                {
                    if (mousePos.X > screenWidth / 2)
                    { userConfirmedQuit = true; }

                    break;
                }

                if (IsKeyPressed(Escape)) { break; }

                EndDrawing();
            }

            return userConfirmedQuit;
        }

        public static bool DrawConfirmationDialouge(string thing, Game? game)
        {
            (Vector2 mousePos, float screenWidth, float screenHeight) = GetDeviceVariables();

            if (game != null) { game.PrevStage = null; }
            bool userConfirmedThing = false;

            while (IsKeyDown(Escape))
            {
                BeginDrawing();
                ClearBackground(Black);
                DrawText(
                    "Please release Escape...",
                    (int)(screenWidth / 2 -
                    MeasureText("Please release Escape...", 50) / 2),
                    (int)(screenHeight / 2 - 20),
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
                    (int)(screenWidth / 2 -
                    MeasureText("Please release the mouse button...", 50) / 2),
                    (int)(screenHeight / 2 - 20),
                    50,
                    White
                );
                EndDrawing();
            }

            SetMouseCursor(PointingHand);

            while (true)
            {
                (mousePos, screenWidth, screenHeight) = GetDeviceVariables();

                BeginDrawing();
                ClearBackground(Black);

                DrawRectangleV(
                    new Vector2(0, 0),
                    new Vector2(screenWidth / 2, screenHeight),
                    Red
                );
                DrawRectangleV(
                    new Vector2(screenWidth / 2, 0),
                    new Vector2(screenWidth / 2, screenHeight),
                    Green
                );

                int fontSize = 50;
                int thingWidth = MeasureText(thing, fontSize);
                int noWidth = MeasureText("No", fontSize);

                DrawText(
                    thing,
                    (int)(screenWidth * 3 / 4 - thingWidth / 2),
                    (int)(screenHeight / 2 - fontSize / 2),
                    fontSize,
                    Black
                );

                DrawText(
                    "No",
                    (int)(screenWidth / 4 - noWidth / 2),
                    (int)(screenHeight / 2 - fontSize / 2),
                    fontSize,
                    White
                );

                if (IsMouseButtonPressed(MouseButton.Left))
                {
                    if (mousePos.X > screenWidth / 2)
                    { userConfirmedThing = true; }

                    break;
                }

                if (IsKeyPressed(Escape)) { break; }

                EndDrawing();
            }

            return userConfirmedThing;
        }

        public static bool DrawChoiceDialouge(string question, string left, string right, Game? game)
        {
            (Vector2 mousePos, float screenWidth, float screenHeight) = GetDeviceVariables();

            if (game != null) { game.PrevStage = null; }
            bool choseRight = false;

            while (IsKeyDown(Escape))
            {
                BeginDrawing();
                ClearBackground(Black);
                DrawText(
                    "Please release Escape...",
                    (int)(screenWidth / 2 -
                    MeasureText("Please release Escape...", 50) / 2),
                    (int)(screenHeight / 2 - 20),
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
                    (int)(screenWidth / 2 -
                    MeasureText("Please release the mouse button...", 50) / 2),
                    (int)(screenHeight / 2 - 20),
                    50,
                    White
                );
                EndDrawing();
            }

            SetMouseCursor(PointingHand);

            while (true)
            {
                (mousePos, screenWidth, screenHeight) = GetDeviceVariables();

                BeginDrawing();
                ClearBackground(Black);

                DrawRectangleV(
                    new Vector2(0, 0),
                    new Vector2(screenWidth / 2, screenHeight),
                    Red
                );
                DrawRectangleV(
                    new Vector2(screenWidth / 2, 0),
                    new Vector2(screenWidth / 2, screenHeight),
                    Green
                );

                int questionFontSize = 75;
                int fontSize = 50;
                int questionWidth = MeasureText(question, questionFontSize);
                int rightWidth = MeasureText(right, fontSize);
                int leftWidth = MeasureText(left, fontSize);

                DrawText(
                    question,
                    (int)(screenWidth / 2 - questionWidth / 2),
                    (int)(screenHeight / 4 - fontSize / 2),
                    questionFontSize,
                    Black
                );

                DrawText(
                    right,
                    (int)(screenWidth * 3 / 4 - rightWidth / 2),
                    (int)(screenHeight / 2 - fontSize / 2),
                    fontSize,
                    Black
                );

                DrawText(
                    left,
                    (int)(screenWidth / 4 - leftWidth / 2),
                    (int)(screenHeight / 2 - fontSize / 2),
                    fontSize,
                    White
                );

                if (IsMouseButtonPressed(MouseButton.Left))
                {
                    if (mousePos.X > screenWidth / 2)
                    { choseRight = true; }

                    break;
                }

                EndDrawing();
            }

            return choseRight;
        }
    }
}