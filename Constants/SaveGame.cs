using System.Text.Json;

namespace Galaxy_enders.Constants
{
    public static class SaveGame
    {
        public static void Execute(Dictionary<string, Game.Game> editedGameSavesDict)
        {
            try
            {
                var json = JsonSerializer.Serialize(editedGameSavesDict);
                File.WriteAllText($"{Environment.CurrentDirectory}/config/game_saves.json", json);
                Console.WriteLine($"{DateAndTimeStatus.Execute()} Saved game slot successfully.");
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