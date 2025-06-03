using System.Text.Json;

namespace Galaxy_enders.Constants
{
    public static class GetGameSaves
    {
        public static Dictionary<string, Game.Game> Execute()
        {
            try
            {
                var json = File.ReadAllText($"{Environment.CurrentDirectory}/config/game_saves.json");
                return JsonSerializer.Deserialize<Dictionary<string, Game.Game>>(json) ?? [];
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{DateAndTimeStatus.Execute()} Error loading save file: {ex}");
                Console.ReadKey();
                return [];
            }
        }
    }
}