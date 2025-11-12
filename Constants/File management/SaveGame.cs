using MemoryPack;

namespace Galaxy_enders.Constants.FileManagement
{
    public static class SaveGame
    {
        public static void Execute(int slot, GameSave gameSave)
        {
            try
            {
                string path = $"{AppContext.BaseDirectory}/saves/game_save_{slot}.db";
                byte[] bytes = MemoryPackSerializer.Serialize(gameSave);
                File.WriteAllBytes(path, bytes);
            }
            catch (Exception ex)
            {
                Menu.DrawErrorMessageScreen($"{EnumsAndScripts.DateAndTimeStatus.Execute()} Error writing to save file: {ex}");
                return;
            }
        }
    }
}
