using MemoryPack;

namespace Galaxy_enders.Constants
{
    public static class SaveGame
    {
        public static void Execute(int slot, GameSave gameSave)
        {
            try
            {
                byte[] bytes = MemoryPackSerializer.Serialize(gameSave);
                File.WriteAllBytes($"config/game_save_{slot}.db", bytes);
            }
            catch (Exception ex)
            {
                Menu.DrawErrorMessageScreen($"{DateAndTimeStatus.Execute()} Error writing to save file: {ex}");
                return;
            }
        }
    }
}
