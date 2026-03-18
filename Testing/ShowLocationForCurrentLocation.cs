using Raylib_cs;
using VectorInt;
using Galaxy_enders.Constants.Map;
using static Galaxy_enders.Constants.Map.Location;
using static Galaxy_enders.Constants.EnumsAndScripts.Colors;
using static Raylib_cs.Raylib;
using static Raylib_cs.TraceLogLevel;
using Galaxy_enders.Constants.FileManagement;

namespace Galaxy_enders.Testing
{
    public static class ShowLocationFromCurrentLocation
    {
        public static void Execute(string[] args)
        {
            Directory.CreateDirectory($"{AppContext.BaseDirectory}/Testing/ShowLocationFromCurrentSection");

            if (args.Length < 3) { return; }

            if (!int.TryParse(args[2], out int slot)) { return; }

            ExportImage(RenderLocationImage(slot), $"{AppContext.BaseDirectory}/Testing/ShowLocationFromCurrentSection/output.png");
        }

        public static Image RenderLocationImage(int slot)
        {
            SetTraceLogLevel(Warning);
            InitWindow(1000, 750, "Galaxy Enders: Debug");

            GameSave gameSave = GetGameSaves.Execute(slot)!;

            Location locationToShow = gameSave.Map.Sections[gameSave.Character.CharacterCoord.SectionsCoord].Locations[gameSave.Character.CharacterCoord.LocationsCoord]!;
            RenderTexture2D locationRenderTexture = LoadRenderTexture(135, 135);

            foreach (VectorInt2 vint2 in ((Dictionary<VectorInt2, Room?>)locationToShow.Rooms).Where(r => r.Value != null).ToDictionary().Keys) Console.WriteLine($"({vint2.X}, {vint2.Y})");

            BeginTextureMode(locationRenderTexture);
            ClearBackground(SpaceColor);

            foreach (KeyValuePair<VectorInt2, Room?> roomKvp in (Dictionary<VectorInt2, Room?>)locationToShow.Rooms)
            {
                VectorInt2 roomCoord = roomKvp.Key;

                if (roomKvp.Value != null)
                {
                    foreach (KeyValuePair<VectorInt2, Square?> squareKvp in (Dictionary<VectorInt2, Square?>)roomKvp.Value.Squares)
                    {
                        VectorInt2 squareCoord = squareKvp.Key;
                        Square? square = squareKvp.Value;

                        DrawRectangleV(new(squareCoord.X + (roomCoord.X * 15), squareCoord.Y + (roomCoord.Y * 15)), new(1, 1), square == null ? SpaceColor : square.MainColor);
                    }
                }
                else { DrawRectangleV(new(roomCoord.X * 15, roomCoord.Y * 15), new(15, 15), SpaceColor); }
            }

            EndTextureMode();

            Image locationImg = LoadImageFromTexture(locationRenderTexture.Texture);
            ImageFlipVertical(ref locationImg);

            CloseWindow();

            return locationImg;
        }
    }
}