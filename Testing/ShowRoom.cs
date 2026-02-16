using Raylib_cs;
using VectorInt;
using Galaxy_enders.Constants.Map;
using static Galaxy_enders.Constants.Map.Room;
using static Galaxy_enders.Constants.EnumsAndScripts.DirectionsClass;
using static Galaxy_enders.Constants.EnumsAndScripts.DirectionsClass.Directions;
using static Galaxy_enders.Constants.EnumsAndScripts.Colors;
using static Raylib_cs.Raylib;
using static Raylib_cs.TraceLogLevel;

namespace Galaxy_enders.Testing
{
    public static class ShowRoom
    {
        public static void Execute(string[] args)
        {
            Directory.CreateDirectory($"{AppContext.BaseDirectory}/Testing/ShowRoom");

            Location requiredLocation = new(Location.LocationTypes.mystery) { Rooms = new(((0, 0), (9, 9))) { GridDictionary = new() { { (4, 3), null }, { (5, 4), null }, { (4, 5), null }, { (3, 4), null } } } };

            if (args.Length < 3) { return; }
            if (args[2] == "all")
            {
                foreach (RoomTypes cycledRoomType in Enum.GetValues<RoomTypes>())
                { ExportImage(RenderRoomImage(cycledRoomType, up, requiredLocation, (4, 4)), $"{AppContext.BaseDirectory}/Testing/ShowRoom/{cycledRoomType} (up).png"); }
            }
            else if (Enum.TryParse(args[2], true, out RoomTypes roomType))
            {
                if (args.Length == 4)
                {
                    if (Enum.TryParse(args[3], true, out Directions direction))
                    { ExportImage(RenderRoomImage(roomType, direction, requiredLocation, (4, 4)), $"{AppContext.BaseDirectory}/Testing/ShowRoom/{roomType} ({direction}).png"); }
                    else { ExportImage(RenderRoomImage(roomType, up, requiredLocation, (4, 4)), $"{AppContext.BaseDirectory}/Testing/ShowRoom/{roomType} (up).png"); }
                }
                else { ExportImage(RenderRoomImage(roomType, up, requiredLocation, (4, 4)), $"{AppContext.BaseDirectory}/Testing/ShowRoom/{roomType} (up).png"); }
            }
        }

        public static Image RenderRoomImage(RoomTypes roomType, Directions direction, Location location, VectorInt2 roomCoord)
        {
            SetTraceLogLevel(Warning);
            InitWindow(1000, 750, "Galaxy Enders: Debug");

            Room roomToShow = new(roomType, direction, location, roomCoord);
            RenderTexture2D roomRenderTexture = LoadRenderTexture(750, 750);

            BeginTextureMode(roomRenderTexture);
            ClearBackground(SpaceColor);

            foreach (KeyValuePair<VectorInt2, Square?> kvp in (Dictionary<VectorInt2, Square?>)roomToShow.Squares)
            {
                VectorInt2 coord = kvp.Key;
                Square? square = kvp.Value;

                DrawRectangleV(new(coord.X * 50, coord.Y * 50), new(50, 50), square == null ? SpaceColor : square.MainColor);
            }

            EndTextureMode();

            Image roomImg = LoadImageFromTexture(roomRenderTexture.Texture);
            ImageFlipVertical(ref roomImg);

            CloseWindow();

            return roomImg;
        }
    }
}