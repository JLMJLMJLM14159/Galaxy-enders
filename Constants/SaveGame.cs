using System.Text.Json;

namespace Galaxy_enders.Constants
{
    public static class SaveGame
    {
        public static void Execute(Dictionary<string, GameSave> editedGameSavesDict, bool notify = false)
        {
            try
            {
                var json = JsonSerializer.Serialize(editedGameSavesDict);
                File.WriteAllText("game_saves.dat", json);
                Console.WriteLine("Saved game successfully");
            }
            catch
            {
                Environment.Exit(1);
            }
        }
    }
}