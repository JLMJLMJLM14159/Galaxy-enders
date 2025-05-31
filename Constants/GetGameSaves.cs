using System.Text.Json;

namespace Galaxy_enders.Constants
{
    public static class GetGameSaves
    {
        public static Dictionary<string, GameSave> Execute()
        {
            try
            {
                if (File.Exists($"{Environment.CurrentDirectory}/config/game_saves.json"))
                {
                    var json = File.ReadAllText($"{Environment.CurrentDirectory}/config/game_saves.json");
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