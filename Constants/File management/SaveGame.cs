using MemoryPack;

namespace Galaxy_enders.Constants
{
    public static class SaveGame
    {
        public static void Execute(int slot, GameSave gameSave)
        {
            try
            {
                string path = $"{AppContext.BaseDirectory}/config/game_save_{slot}.db";
                byte[] bytes = MemoryPackSerializer.Serialize(gameSave);
                File.WriteAllBytes(path, bytes);
            }
            catch (Exception ex)
            {
                new Menu().DrawErrorMessageScreen($"{DateAndTimeStatus.Execute()} Error writing to save file: {ex}");
                return;
            }
        }
    }
}
