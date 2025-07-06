using System;
using System.IO;

namespace Galaxy_enders.Constants
{
    public static class FileCheck
    {
        public static void Execute()
        {
            string configDir = $"{Environment.CurrentDirectory}/config";
            string[] files = [
                "game_save_1.db",
                "game_save_2.db",
                "game_save_3.db"
            ];

            if (!Directory.Exists(configDir))
                Directory.CreateDirectory(configDir);

            foreach (string file in files)
            {
                string path = $"{configDir}/{file}";
                if (!File.Exists(path))
                { File.WriteAllText(path, ""); }
            }
        }
    }
}