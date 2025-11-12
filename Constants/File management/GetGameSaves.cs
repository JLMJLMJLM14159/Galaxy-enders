using MemoryPack;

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
                if (bytes.Length != 0)
                {
                    GameSave? gameSave = MemoryPackSerializer.Deserialize<GameSave>(bytes);
                    return gameSave;
                }
                else
                { return null; }
            }
            catch (Exception ex)
            {
                Menu.DrawErrorMessageScreen($"{EnumsAndScripts.DateAndTimeStatus.Execute()} Error loading save file: {ex}");
                return null;
            }
        }
    }
}
