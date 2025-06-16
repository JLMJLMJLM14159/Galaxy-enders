using System.Text.Json;

namespace Galaxy_enders.Constants
{
    public static class SaveGame
    {
        private static readonly JsonSerializerOptions _jsonOptions = new() { IncludeFields = true };

        public static void Execute(string slot, Game.GameSave gameSave)
        {
            try
            {
                string json = JsonSerializer.Serialize(gameSave, _jsonOptions);
                File.WriteAllText($"{Environment.CurrentDirectory}/config/game_save_{slot}.json", json);
                Console.WriteLine($"{DateAndTimeStatus.Execute()} Successfully saved game.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{DateAndTimeStatus.Execute()} Error saving game: {ex}");
                Console.ReadKey();
                Environment.Exit(1);
            }
        }
    }
}