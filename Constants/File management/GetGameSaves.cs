using MemoryPack;

namespace Galaxy_enders.Constants
{
    public static class GetGameSaves
    {
        public static GameSave? Execute(int slot)
        {
            try
            {
                string path = $"{AppContext.BaseDirectory}/config/game_save_{slot}.db";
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
                new Menu().DrawErrorMessageScreen($"{DateAndTimeStatus.Execute()} Error loading save file: {ex}");
                return null;
            }
        }
    }
}
