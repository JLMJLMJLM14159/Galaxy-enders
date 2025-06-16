using System.Text.Json;

namespace Galaxy_enders.Constants
{
    public static class GetGameSaves
    {
        private static readonly JsonSerializerOptions _jsonOptions = new() { IncludeFields = true };

        public static Game.GameSave? Execute(string slot)
        {
            try
            {
                string json = File.ReadAllText($"{Environment.CurrentDirectory}/config/game_save_{slot}.json");
                if (json.Trim() == "{}") { return null; }
                Game.GameSave? save = JsonSerializer.Deserialize<Game.GameSave>(json, _jsonOptions);
                return save;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{DateAndTimeStatus.Execute()} Error loading save file: {ex}");
                Console.ReadKey();
                return new(new(), new());
            }
        }
    }
}