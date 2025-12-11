using Galaxy_enders.Constants.EnumsAndScripts;
using static Raylib_cs.Raylib;

namespace Galaxy_enders.Constants.FileManagement
{
    public static class FileCheck
    {
        public static void Execute()
        {
            string configDir = $"{AppContext.BaseDirectory}/saves";
            string testingDir = $"{AppContext.BaseDirectory}/testing";
            string[] files = [
                "game_save_1.db",
                "game_save_2.db",
                "game_save_3.db"
            ];

            if (!Directory.Exists(configDir))
            { Directory.CreateDirectory(configDir); }
            if (!Directory.Exists(testingDir))
            { Directory.CreateDirectory(testingDir); }

            try
            {
                foreach (string file in files)
                {
                    string path = $"{configDir}/{file}";
                    if (!File.Exists(path))
                    {
                        File.WriteAllBytes(path, []);
                    }
                }
            }
            catch (Exception ex)
            {
                Menu.DrawErrorMessageScreen($"{DateAndTimeStatus.Execute()} Error checking save files: {ex.Message} StackTrace: {ex.StackTrace}");
                return;
            }
        }
    }
}