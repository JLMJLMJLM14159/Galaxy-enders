using System.Text.Json;

namespace Galaxy_enders.Constants
{
    public static class GetGameSaves
    {
        public static Game.GameSave? Execute(string slot)
        {
            try
            {
                var json = File.ReadAllText($"{Environment.CurrentDirectory}/config/game_save_{slot}.json");
                if (json.Trim() == "{}") { return null; }
                var save = JsonSerializer.Deserialize<Game.GameSave>(json);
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