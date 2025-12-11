using Galaxy_enders.Constants.EnumsAndScripts;
using MemoryPack;
using Microsoft.VisualBasic;
using static Raylib_cs.Raylib;

namespace Galaxy_enders.Constants.FileManagement
{
    public static class GetGameSaves
    {
        public static GameSave? Execute(int slot)
        {
            try
            {
                string path = $"{AppContext.BaseDirectory}/saves/game_save_{slot}.db";
                byte[] bytes = File.ReadAllBytes(path);
                Console.Write($"{DateAndTimeStatus.Execute()} Successfully read game save from slot {slot}! ");
                if (bytes.Length != 0)
                {
                    GameSave? gameSave = MemoryPackSerializer.Deserialize<GameSave>(bytes);
                    Console.WriteLine("Game save has been found.");
                    return gameSave;
                }
                else
                {
                    Console.WriteLine("No game save has been found in this slot.");
                    return null;
                }
            }
            catch (Exception ex)
            {
                CloseWindow();
                Menu.DrawErrorMessageScreen($"{DateAndTimeStatus.Execute()} Error loading save file: {ex}");
                return null;
            }
        }
    }
}
