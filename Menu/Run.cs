using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using Galaxy_enders.Constants;

namespace Galaxy_enders.Menu
{
    public static class GameMenu
    {
        public static void Execute()
        {
            Console.Clear();
            Console.WriteLine("Galaxy Enders");
            Console.WriteLine("============");
            Console.WriteLine("1. New Game");
            Console.WriteLine("2. Load Game");
            Console.WriteLine("3. Delete Save");
            Console.WriteLine("4. Exit");
            Console.Write("Select an option: ");

            int option = 0;
            string input = string.Empty;
            while (true)
            {
                input = Console.ReadLine() ?? string.Empty;
                try
                {
                    option = int.Parse(input);

                    if (option > 4 || option < 1)
                    {
                        Console.WriteLine("Please choose a number from 1-4.");
                        continue;
                    }
                    break;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Please choose a number from 1-4.");
                }
            }

            int slot = 0;
            if (option != 4)
            {
                Console.Write("Select slot (1-3): ");

                while (true)
                {
                    var slotInput = Console.ReadLine();
                    try
                    {
                        #pragma warning disable CS8604
                        slot = int.Parse(slotInput);
                        #pragma warning restore CS8604

                        if (slot > 3 || slot < 1)
                        {
                            Console.WriteLine("Please choose a number from 1-3, which is the slot you want to create/load/delete.");
                        }
                    }
                    catch
                    {
                        Console.WriteLine("Please choose a number from 1-3, which is the slot you want to create/load/delete.");
                    }
                }
            }

            switch (input)
            {
                case "1":
                    StartNewGame(slot);
                    break;
                case "2":
                    LoadGame(slot);
                    break;
                case "3":
                    DeleteSave(slot);
                    break;
                case "4":
                    return;
            }
        }

        private static void StartNewGame(int intslot)
        {
            string slot = intslot.ToString();
            try
            {
                var gameSaves = GetGameSaves();
                if (gameSaves.ContainsKey(slot))
                {
                    Console.WriteLine($"Slot {slot} already has a save.");
                    Console.ReadKey();
                    return;
                }

                var random = new Random();
                gameSaves[slot] = new GameSave
                {
                    Map =
                    [
                        new(slot, 0, 0, true)
                    ],
                    Player = new Character(
                        0, 0,
                        $"{random.Next(0, 2) + 9} {random.Next(0, 2) + 9}",
                        500, 500,
                        100,
                        [], [], []
                    )
                };

                SaveGame.Execute(gameSaves);
                Console.WriteLine($"Game started in slot {slot}!");
                LaunchGame(slot);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error starting new game: {ex.Message}");
                Console.ReadKey();
            }
        }

        private static void LoadGame(int intslot)
        {
            string slot = intslot.ToString();
            try
            {
                var gameSaves = GetGameSaves();
                if (gameSaves.ContainsKey(slot))
                {
                    Console.WriteLine($"Loaded game from slot {slot}.");
                    LaunchGame(slot);
                }
                else
                {
                    Console.WriteLine($"No save found in slot {slot}.");
                    Console.ReadKey();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading game: {ex.Message}");
                Console.ReadKey();
            }
        }

        private static void DeleteSave(int intslot)
        {
            string slot = intslot.ToString();
            try
            {
                var gameSaves = GetGameSaves();
                if (gameSaves.ContainsKey(slot))
                {
                    Console.Write($"Are you sure you want to delete save in slot {slot}? (y/n): ");
                    var confirm = Console.ReadLine();
                    if (confirm?.ToLower() == "y")
                    {
                        gameSaves.Remove(slot);
                        SaveGame.Execute(gameSaves);
                        Console.WriteLine($"Save in slot {slot} deleted.");
                    }
                }
                else
                {
                    Console.WriteLine($"No save found in slot {slot}.");
                }
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting save: {ex.Message}");
                Console.ReadKey();
            }
        }

        private static void LaunchGame(string slot)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(slot);
            File.WriteAllText("current_game_state.json", json);

            // Launch the game executable
            System.Diagnostics.Process.Start("GalaxyEnder.Game");
            Environment.Exit(0);
        }

        private static Dictionary<string, GameSave> GetGameSaves()
        {
            try
            {
                if (File.Exists("game_saves.json"))
                {
                    var json = File.ReadAllText("game_saves.json");
                    var saves = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, GameSave>>(json);
                    return saves ?? [];
                }
                return [];
            }
            catch
            {
                return [];
            }
        }
    }
}