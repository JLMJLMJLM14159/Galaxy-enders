using MessagePack;

namespace Galaxy_enders.Constants
{
    public static class GetGameSaves
    {
        public static GameSave? Execute(string slot)
        {
            try
            {
                string path = $"config/game_save_{slot}.db";

                if (!File.Exists(path))
                    return null;

                byte[] bytes = File.ReadAllBytes(path);
                if (bytes.Length != 0)
                {
                    GameSave? gameSave = MessagePackSerializer.Deserialize<GameSave>(bytes);
                    return gameSave;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{DateAndTimeStatus.Execute()} Error loading save file: {ex}");
                Console.ReadKey();
                return null;
            }
        }
    }
}
