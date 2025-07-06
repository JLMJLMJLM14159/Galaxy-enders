using MessagePack;

namespace Galaxy_enders.Constants
{
    public static class SaveGame
    {
        public static void Execute(string slot, GameSave gameSave)
        {
            try
            {
                byte[] bytes = MessagePackSerializer.Serialize(gameSave);
                File.WriteAllBytes($"config/game_save_{slot}.db", bytes);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{DateAndTimeStatus.Execute()} Error writing to save file: {ex}");
                Console.ReadKey();
                return;
            }
        }
    }
}
