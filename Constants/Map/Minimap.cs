using Raylib_cs;
using static Raylib_cs.Raylib;
using static Raylib_cs.Color;
using static Galaxy_enders.Constants.EnumsAndScripts.Colors;

namespace Galaxy_enders.Constants.Map
{
    public class Minimap
    {
        public Texture2D MainTexture;
        public (int, int) LocationCoord;
        public Dictionary<(int, int), Texture2D> RoomTextures = [];
        private Location _lastLocationState;
        private readonly Location _currentLocation;
        private (int, int) _currentRoomsCoord;
        private (int, int) _prevRoomsCoord;
        // MAKE IT SO THAT IT CAN CHECK THE LAST LOCATION STATE, SEE IF ANYTHING IS CHANGED, AND THEN CHANGE THOSE SQUARES ON MINIMAP

        public Minimap(Game game)
        {
            _currentLocation = game.Map.Sections[game.Map.FindSection(game.Character.CharacterCoord)!.Value].Locations[game.Character.CharacterCoord.LocationsCoord]!;
            _lastLocationState = _currentLocation;
            _currentRoomsCoord = game.Character.CharacterCoord.RoomsCoord;
            _prevRoomsCoord = _currentRoomsCoord;

            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    RoomTextures[(i, j)] = DrawRoom((i, j), game.Character);
                }
            }

            MainTexture = PutAllRoomTexturesTogether(game.Character);
        }

        public void UpdateMinimap(Character character)
        {
            if (character.CharacterCoord.RoomsCoord != _prevRoomsCoord)
            { RoomTextures[_prevRoomsCoord] = DrawRoom(_prevRoomsCoord, character); }

            RoomTextures[_currentRoomsCoord] = DrawRoom(_currentRoomsCoord, character);

            foreach (KeyValuePair<(int, int), Room?> kvp in _lastLocationState.Rooms)
            {
                (int, int) coord = kvp.Key;
                Room? lastRoomState = kvp.Value;

                try
                {
                    if (lastRoomState != _currentLocation.Rooms[coord])
                    {
                        RoomTextures[coord] = DrawRoom(kvp.Key, character);
                    }
                }
                catch { }
            }

            _lastLocationState = _currentLocation;

            MainTexture = PutAllRoomTexturesTogether(character);
        }

        private Texture2D PutAllRoomTexturesTogether(Character character)
        {
            CharacterCoord characterCoord = character.CharacterCoord;

            RenderTexture2D target = LoadRenderTexture(300, 300);

            BeginTextureMode(target);
            ClearBackground(Blank);

            for (int i = characterCoord.RoomsCoord.Item1 - 2 ; i <= characterCoord.RoomsCoord.Item1 + 2; i++)
            {
                for (int j = characterCoord.RoomsCoord.Item2 - 2; j <= characterCoord.RoomsCoord.Item2 + 2; j++)
                {
                    try
                    { DrawTextureRec(RoomTextures[(i, j)], new(0, 0, RoomTextures[(i, j)].Width, RoomTextures[(i, j)].Height), new((i - characterCoord.RoomsCoord.Item1) * 60, (j - characterCoord.RoomsCoord.Item2) * 60), White); }
                    catch { }
                }
            }

            EndTextureMode();

            return target.Texture;
        }

        private Texture2D DrawRoom((int, int) targetRoomCoord, Character character)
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
                    DrawRectangleV(new(kvp.Key.Item1 * 4, kvp.Key.Item2 * 4), new(4, 4), kvp.Value == null ? SpaceColor : kvp.Value.MainColor);

                    CharacterCoord characterCoord = character.CharacterCoord;

                    if (characterCoord.RoomsCoord == targetRoomCoord)
                    {
                        if (characterCoord.SquaresCoord == kvp.Key)
                        { DrawRectangleV(new(kvp.Key.Item1, kvp.Key.Item2), new(1, 1), PlayerIconColor); }
                        if (
                            characterCoord.SquaresCoord == (kvp.Key.Item1, kvp.Key.Item2 + 1) ||
                            characterCoord.SquaresCoord == (kvp.Key.Item1 + 1, kvp.Key.Item2) ||
                            characterCoord.SquaresCoord == (kvp.Key.Item1, kvp.Key.Item2 - 1) ||
                            characterCoord.SquaresCoord == (kvp.Key.Item1 - 1, kvp.Key.Item2)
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