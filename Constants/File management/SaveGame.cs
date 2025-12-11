using Galaxy_enders.Constants.EnumsAndScripts;
using MemoryPack;
using static Raylib_cs.Raylib;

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
                Console.WriteLine($"{DateAndTimeStatus.Execute()} Successfully saved game.");
            }
            catch (Exception ex)
            {
                CloseWindow();
                Menu.DrawErrorMessageScreen($"{DateAndTimeStatus.Execute()} Error writing to save file: {ex}");
                return;
            }
        }
    }
}
