using Raylib_cs;
using static Raylib_cs.Raylib;
using static Raylib_cs.Color;
using static Galaxy_enders.Constants.ColoUrs;

namespace Galaxy_enders.Constants
{
    public class Minimap
    {
        public Texture2D? MainTexture;
        public Dictionary<(int, int), Texture2D> RoomTextures = [];
        private Location _currentLocation;

        public Minimap(Game game)
        {
            _currentLocation = game.Map.Sections[game.Map.FindSection(game.Character)!.Value].Locations[game.Character.LocationsCoord];

            foreach ((int, int) coord in _currentLocation.Rooms.Keys)
            { RoomTextures[coord] = DrawRoom(coord, game); }

            MainTexture = PutAllRoomTexturesTogether(game);
        }

        public void UpdateMinimap()
        {
            // KEEP TRACK OF CHARACTER MOVEMENTS AND STUFF JUST TO SEE HOW MUCH MOVING NEEDED
        }

        private Texture2D? PutAllRoomTexturesTogether(Game game)
        {
            int xSquish;
            int ySquish;

            if (game.Character.RoomsCoord.Item1 == 6) { xSquish = -1; }
            else if (game.Character.RoomsCoord.Item1 == 1) { xSquish = 1; }
            else if (game.Character.RoomsCoord.Item1 == 7) { xSquish = -2; }
            else if (game.Character.RoomsCoord.Item1 == 0) { xSquish = 2; }
            else { xSquish = 0; }

            if (game.Character.RoomsCoord.Item2 == 6) { ySquish = -1; }
            else if (game.Character.RoomsCoord.Item2 == 1) { ySquish = 1; }
            else if (game.Character.RoomsCoord.Item2 == 7) { ySquish = -2; }
            else if (game.Character.RoomsCoord.Item2 == 0) { ySquish = 2; }
            else { ySquish = 0; }

            (int, int) topLeftRoomCoord = (game.Character.RoomsCoord.Item1 - 2 + xSquish, game.Character.RoomsCoord.Item2 - 2 + ySquish);

            RenderTexture2D target = LoadRenderTexture(75, 75);

            BeginTextureMode(target);

            ClearBackground(Blank);

            for (int i = topLeftRoomCoord.Item1; i <= topLeftRoomCoord.Item1 + 4; i++)
            {
                for (int j = topLeftRoomCoord.Item2; j <= topLeftRoomCoord.Item2 + 4; j++)
                {
                    if (!RoomTextures.ContainsKey((i, j))) { Menu.DrawErrorMessageScreen("Cannot find room texture in PutAllRoomTexturesTogether() in Minimap.cs"); Environment.Exit(1); return null; }
                    DrawTexture(RoomTextures[(i, j)], (i - topLeftRoomCoord.Item1) * 15, (j - topLeftRoomCoord.Item2) * 15, White);
                }
            }

            EndTextureMode();

            return target.Texture;
        }

        private static Texture2D DrawRoom((int, int) targetRoomCoord, Game game)
        {
            RenderTexture2D target = LoadRenderTexture(15, 15);

            BeginTextureMode(target);

            ClearBackground(Blank);

            foreach (KeyValuePair<(int, int), Square> kvp in game.Map.Sections[game.Map.FindSection(game.Character)!.Value].Locations[game.Character.LocationsCoord].Rooms[targetRoomCoord].Squares)
            {
                DrawRectangle(kvp.Key.Item1, kvp.Key.Item2, 1, 1, kvp.Value.MainColor);

                if (game.Character.RoomsCoord == targetRoomCoord)
                {
                    if (game.Character.SquaresCoord == kvp.Key)
                    { DrawRectangle(kvp.Key.Item1, kvp.Key.Item2, 1, 1, PlayerIconColour); }
                    if (
                        game.Character.SquaresCoord == (kvp.Key.Item1, kvp.Key.Item2 + 1) ||
                        game.Character.SquaresCoord == (kvp.Key.Item1 + 1, kvp.Key.Item2) ||
                        game.Character.SquaresCoord == (kvp.Key.Item1, kvp.Key.Item2 - 1) ||
                        game.Character.SquaresCoord == (kvp.Key.Item1 - 1, kvp.Key.Item2)
                    )
                    { DrawRectangle(kvp.Key.Item1, kvp.Key.Item2, 1, 1, PlayerIconSurroundColour); }
                }
            }

            EndTextureMode();

            return target.Texture;
        }
    }
}