using Galaxy_enders.Constants;
using Galaxy_enders.Game;

namespace Galaxy_enders.Menu
{
    public static class Run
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
                    if (slotInput != null)
                    {
                        slot = int.Parse(slotInput);

                        if (slot > 3 || slot < 1)
                        {
                            Console.WriteLine("Please choose a number from 1-3, which is the slot you want to create/load/delete.");
                            continue;
                        }

                        break;
                    }
                    else
                    {
                        Console.WriteLine("Please choose a number from 1-3, which is the slot you want to create/load/delete.");
                    }
                }
            }

            if (option == 1) { StartNewGame(slot); }
            else if (option == 2) { LoadGame(slot); }
            else if (option == 3) { DeleteGame(slot); }
            else { Environment.Exit(0); } 
        }

        private static void StartNewGame(int intslot)
        {
            Console.WriteLine($"{DateAndTimeStatus.Execute()} Starting new game...");
            string slot = intslot.ToString();
            try
            {
                Console.WriteLine($"{DateAndTimeStatus.Execute()} Checking for existing slot...");
                var gameSaves = GetGameSaves.Execute(slot);
                if (gameSaves.ContainsKey(slot))
                {
                    Console.WriteLine($"{DateAndTimeStatus.Execute()} Successfully retrieved slot data. Slot {slot} already has a save.");
                    return;
                }
                Console.WriteLine($"{DateAndTimeStatus.Execute()} Successfully retrieved slot data. The slot is available.");

                var random = new Random();
                gameSaves[slot] = new GameSave
                {
                    Map =
                    [
                        new(0, 0)
                    ],
                    Player = new Character(
                        0, 0,
                        $"{random.Next(0, 2) + 9} {random.Next(0, 2) + 9}",
                        500, 500,
                        100,
                        [], [], []
                    )
                };

                Console.WriteLine($"{DateAndTimeStatus.Execute()} Creating slot...");
                SaveGame.Execute(gameSaves);
                Console.WriteLine($"{DateAndTimeStatus.Execute()} Game started in slot {slot}!");
                LaunchGame(slot);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{DateAndTimeStatus.Execute()} Error starting new game: {ex.Message}");
                Console.ReadKey();
                Environment.Exit(1);
            }
        }

        private static void LoadGame(int intslot)
        {
            string slot = intslot.ToString();
            try
            {
                Console.WriteLine($"{DateAndTimeStatus.Execute()} Retrieving slot data...");
                var gameSaves = GetGameSaves.Execute();
                if (gameSaves.ContainsKey(slot))
                {
                    Console.WriteLine($"{DateAndTimeStatus.Execute()} Loaded game from slot {slot}.");
                    LaunchGame(slot);
                }
                else
                {
                    Console.WriteLine($"{DateAndTimeStatus.Execute()} No save found in slot {slot}.");
                    Console.ReadKey();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{DateAndTimeStatus.Execute()} Error loading game: {ex.Message}");
                Console.ReadKey();
            }
        }

        private static void DeleteGame(int intslot)
        {
            string slot = intslot.ToString();
            try
            {
                var gameSaves = GetGameSaves.Execute();
                if (gameSaves.ContainsKey(slot))
                {
                    Console.Write($"Are you sure you want to delete save in slot {slot}? (Y/n): ");
                    var confirm = Console.ReadLine();
                    if (confirm?.ToLower() == "y")
                    {
                        gameSaves.Remove(slot);
                        SaveGame.Execute(gameSaves);
                        Console.WriteLine($"{DateAndTimeStatus.Execute()} Save in slot {slot} deleted.");
                    }
                    else
                    {
                        if (confirm?.ToLower() != "n")
                        {
                            Console.WriteLine("Type y or n.");
                        }
                        Environment.Exit(0);
                    }
                }
                else
                {
                    Console.WriteLine($"No save found in slot {slot}.");
                    Console.ReadKey();
                    Environment.Exit(0);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting save: {ex.Message}");
                Console.ReadKey();
                Environment.Exit(1);
            }
        }

        private static void LaunchGame(string slot)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(slot);
            File.WriteAllText($"{Environment.CurrentDirectory}/config/current_game_state.json", json);

            Game.Game game = new();
            game.Execute();
            Environment.Exit(0);
        }
    }
}