using Raylib_cs;
using static Raylib_cs.Raylib;
using static Raylib_cs.Color;
using static Galaxy_enders.Constants.EnumsAndScripts.Colors;

namespace Galaxy_enders.Constants.Map
{
    public class Minimap
    {
        public Location _lastLocationState;
        public Texture2D MainTexture;
        public Dictionary<(int, int), Texture2D> RoomTextures = [];
        private readonly Location _currentLocation;
        private (int, int) _prevRoomsCoord;
        // MAKE IT SO THAT IT CAN CHECK THE LAST LOCATION STATE, SEE IF ANYTHING IS CHANGED, AND THEN CHANGE THOSE SQUARES ON MINIMAP

        public Minimap(Game game)
        {
            _currentLocation = game.Map.Sections[game.Map.FindSection(game.Character)!.Value].Locations[game.Character.LocationsCoord]!;
            _lastLocationState = _currentLocation;
            _prevRoomsCoord = game.Character.RoomsCoord;

            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    RoomTextures[(i, j)] = DrawRoom((i, j), game);
                }
            }

            MainTexture = PutAllRoomTexturesTogether(game);
        }

        public void UpdateMinimap(Game game)
        {
            if (game.Character.RoomsCoord != _prevRoomsCoord)
            { RoomTextures[_prevRoomsCoord] = DrawRoom(_prevRoomsCoord, game); }
            RoomTextures[game.Character.RoomsCoord] = DrawRoom(game.Character.RoomsCoord, game);

            foreach (KeyValuePair<(int, int), Room?> kvp in _lastLocationState.Rooms)
            {
                (int, int) coord = kvp.Key;
                Room? lastRoomState = kvp.Value;

                try
                {
                    if (lastRoomState != _currentLocation.Rooms[coord])
                    {
                        RoomTextures[coord] = DrawRoom(kvp.Key, game);
                    }
                }
                catch { }
            }

            _lastLocationState = _currentLocation;

            MainTexture = PutAllRoomTexturesTogether(game);
        }

        private Texture2D PutAllRoomTexturesTogether(Game game)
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

            RenderTexture2D target = LoadRenderTexture(300, 300);

            BeginTextureMode(target);

            ClearBackground(Blank);

            for (int i = topLeftRoomCoord.Item1; i <= topLeftRoomCoord.Item1 + 4; i++)
            {
                for (int j = topLeftRoomCoord.Item2; j <= topLeftRoomCoord.Item2 + 4; j++)
                {
                    DrawTextureRec(RoomTextures[(i, j)], new(0, 0, RoomTextures[(i, j)].Width, RoomTextures[(i, j)].Height), new((i - topLeftRoomCoord.Item1) * 60, (j - topLeftRoomCoord.Item2) * 60), White);
                }
            }

            EndTextureMode();

            return target.Texture;
        }

        private Texture2D DrawRoom((int, int) targetRoomCoord, Game game)
        {
            RenderTexture2D target = LoadRenderTexture(60, 60);

            BeginTextureMode(target);

            ClearBackground(Blank);

            if (_currentLocation.Rooms[targetRoomCoord] == null)
            { DrawRectangleV(new(0, 0), new(60, 60), SpaceColor); }
            else
            {
                foreach (KeyValuePair<(int, int), Square?> kvp in _currentLocation.Rooms[targetRoomCoord]!.Squares)
                {
                    DrawRectangleV(new(kvp.Key.Item1 * 4, kvp.Key.Item2 * 4), new(4, 4), kvp.Value == null ? SpaceColor : kvp.Value.MainColor );

                    if (game.Character.RoomsCoord == targetRoomCoord)
                    {
                        if (game.Character.SquaresCoord == kvp.Key)
                        { DrawRectangleV(new(kvp.Key.Item1, kvp.Key.Item2), new(1, 1), PlayerIconColor); }
                        if (
                            game.Character.SquaresCoord == (kvp.Key.Item1, kvp.Key.Item2 + 1) ||
                            game.Character.SquaresCoord == (kvp.Key.Item1 + 1, kvp.Key.Item2) ||
                            game.Character.SquaresCoord == (kvp.Key.Item1, kvp.Key.Item2 - 1) ||
                            game.Character.SquaresCoord == (kvp.Key.Item1 - 1, kvp.Key.Item2)
                        )
                        { DrawRectangleV(new(kvp.Key.Item1, kvp.Key.Item2), new(1, 1), PlayerIconSurroundColor); }
                    }
                }
            }

            EndTextureMode();

            return target.Texture;
        }
    }
}