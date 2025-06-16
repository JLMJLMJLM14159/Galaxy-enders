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
                "game_save_1.json",
                "game_save_2.json",
                "game_save_3.json"
            ];

            if (!Directory.Exists(configDir))
                Directory.CreateDirectory(configDir);

            foreach (string file in files)
            {
                string path = $"{configDir}/{file}";
                if (!File.Exists(path) ||
                string.IsNullOrWhiteSpace(File.ReadAllText(path)) ||
                File.ReadAllText(path).Trim() == "null")
                { File.WriteAllText(path, "{}"); }
            }
        }
    }
}