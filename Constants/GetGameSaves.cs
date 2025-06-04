using System.Text.Json;

namespace Galaxy_enders.Constants
{
    public static class GetGameSaves
    {
        public static Game.Game Execute(string slot)
        {
            try
            {
                var json = File.ReadAllText($"{Environment.CurrentDirectory}/config/game_save_{slot}.json");
                var save = JsonSerializer.Deserialize<Game.Game>(json);
                if (save == null)
                {
                    Console.WriteLine($"{DateAndTimeStatus.Execute()} Save file is null.");
                    Console.ReadKey();
                    Environment.Exit(1);
                }
                return save!;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{DateAndTimeStatus.Execute()} Error loading save file: {ex}");
                Console.ReadKey();
                return new();
            }
        }
    }
}