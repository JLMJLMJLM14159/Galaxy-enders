using System.Text.Json;

namespace Galaxy_enders.Constants
{
    public static class SaveGame
    {
        public static void Execute(string slot, Game.Game gameSave)
        {
            try
            {
                var json = JsonSerializer.Serialize(gameSave);
                File.WriteAllText($"{Environment.CurrentDirectory}/config/game_save_{slot}.json", json);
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