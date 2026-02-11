using Raylib_cs;
using VectorInt;
using Galaxy_enders.Constants.Map;
using static Galaxy_enders.Constants.Map.Location;
using static Galaxy_enders.Constants.EnumsAndScripts.DirectionsClass;
using static Galaxy_enders.Constants.EnumsAndScripts.DirectionsClass.Directions;
using static Galaxy_enders.Constants.EnumsAndScripts.Colors;
using static Raylib_cs.Raylib;
using static Raylib_cs.TraceLogLevel;

namespace Galaxy_enders.Testing
{
    public static class ShowLocation
    {
        public static void Execute(string[] args)
        {
            if (args.Length < 3) { return; }
            if (args[2] == "all")
            {
                foreach (LocationTypes cycledLocationType in Enum.GetValues<LocationTypes>())
                { ExportImage(RenderLocationImage(cycledLocationType), $"{AppContext.BaseDirectory}/Testing/ShowLocation/{cycledLocationType}.png"); }
            }
            else if (Enum.TryParse(args[2], true, out LocationTypes locationType))
            { ExportImage(RenderLocationImage(locationType), $"{AppContext.BaseDirectory}/Testing/ShowLocation/{locationType}.png"); }
        }

        public static Image RenderLocationImage(LocationTypes locationType)
        {
            SetTraceLogLevel(Warning);
            InitWindow(1000, 750, "Galaxy Enders: Debug");

            Location locationToShow = new(locationType);
            RenderTexture2D locationRenderTexture = LoadRenderTexture(135, 135);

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

            Image locationImg = LoadImageFromTexture(locationRenderTexture.Texture);
            ImageFlipVertical(ref locationImg);

            CloseWindow();

            return locationImg;
        }
    }
}