using System.Text.Json;

namespace Galaxy_enders.Constants
{
    public static class GetGameSaves
    {
        public static Dictionary<string, GameSave> Execute()
        {
            try
            {
                if (File.Exists("game_saves.dat"))
                {
                    var json = File.ReadAllText("game_saves.dat");
                    return JsonSerializer.Deserialize<Dictionary<string, GameSave>>(json) ?? [];
                }
                return [];
            }
            catch
            {
                return [];
            }
        }
    }
}