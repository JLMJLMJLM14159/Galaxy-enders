using Galaxy_enders.Constants.Map;
using static Galaxy_enders.Constants.Map.Room;
using static Galaxy_enders.Constants.EnumsAndScripts.DirectionsClass.Directions;
using static Galaxy_enders.Constants.EnumsAndScripts.Colors;
using static Raylib_cs.Raylib;
using static Raylib_cs.Color;
using Raylib_cs;

namespace Galaxy_enders.Testing
{
    public static class ShowRoom
    {
        public static void Execute(string[] args)
        {
            InitWindow(750, 750, "Galaxy Enders debug");

            if (args.Length < 3) { return; }
            if (!Enum.TryParse(args[2], true, out RoomTypes roomType)) { return; }

            Room roomToShow = new(roomType, up);
            RenderTexture2D roomRenderTexture = LoadRenderTexture(750, 750);

            BeginTextureMode(roomRenderTexture);
            ClearBackground(Black);

            foreach (KeyValuePair<(int, int), Square?> Kvp in roomToShow.Squares)
            {
                (int, int) coord = Kvp.Key;
                Square? square = Kvp.Value;

                DrawRectangleV(new(coord.Item1 * 50, coord.Item2 * 50), new(50, 50), square == null ? SpaceColor : square.MainColor);
            }

            EndTextureMode();

            Image roomImg = LoadImageFromTexture(roomRenderTexture.Texture);

            ExportImage(roomImg, $"{AppContext.BaseDirectory}/testing/{args[2]}.png");
        }
    }
}