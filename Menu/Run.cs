using Galaxy_enders.Constants;
using Galaxy_enders.Game;

namespace Galaxy_enders.Menu
{
    public static class Run
    {
        public static void Execute()
        {
            while (true)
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
                        try
                        {
                            string? slotInput = Console.ReadLine();
                            if (slotInput != null)
                            {
                                slot = int.Parse(slotInput);

                                if (slot > 3 || slot < 1)
                                {
                                    Console.WriteLine($"Please choose a number from 1-3, which is the slot you want to {((option == 1) ? "save" : (option == 2) ? "load" : "delete")}.");
                                    continue;
                                }

                                break;
                            }
                            else
                            {
                                Console.WriteLine($"Please choose a number from 1-3, which is the slot you want to {((option == 1) ? "save" : (option == 2) ? "load" : "delete")}.");
                            }
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine($"Please choose a number from 1-3, which is the slot you want to {((option == 1) ? "save" : (option == 2) ? "load" : "delete")}.");
                        }
                    }
                }

                Console.Clear();
                if (option == 1) { StartNewGame(slot); }
                else if (option == 2) { LoadGame(slot); }
                else if (option == 3) { DeleteGame(slot); }
                else { Environment.Exit(0); }
            }
        }

        private static void StartNewGame(int intslot)
        {
            Console.WriteLine($"{DateAndTimeStatus.Execute()} Starting new game on slot {intslot.ToString()}...");
            string slot = intslot.ToString();
            try
            {
                Console.WriteLine($"{DateAndTimeStatus.Execute()} Checking for existing slot...");
                GameSave? gameSave = GetGameSaves.Execute(slot);
                if (gameSave != null)
                {
                    Console.WriteLine($"{DateAndTimeStatus.Execute()} Successfully retrieved slot data. Slot {slot} already has a save. Press any key to continue.");
                    Console.ReadKey();
                    return;
                }
                Console.WriteLine($"{DateAndTimeStatus.Execute()} Successfully retrieved slot data. The slot is available.");

                gameSave = new(new(), new());
                gameSave.Character.CharacterType = AskForCharacterType.Execute();
                Console.WriteLine($"{DateAndTimeStatus.Execute()} Creating slot...");
                SaveGame.Execute(slot, gameSave);
                Console.WriteLine($"{DateAndTimeStatus.Execute()} Game started in slot {slot}!");
                RunGame(slot, gameSave);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{DateAndTimeStatus.Execute()} Error starting new game: {ex.Message} StackTrace: {ex.StackTrace}. Press any key to continue.");
                Console.ReadKey();
                return;
            }
        }

        private static void LoadGame(int intslot)
        {
            
            Console.WriteLine($"{DateAndTimeStatus.Execute()} Loading game from slot {intslot.ToString()}...");
            string slot = intslot.ToString();
            try
            {
                Console.WriteLine($"{DateAndTimeStatus.Execute()} Retrieving slot data...");
                GameSave? game = GetGameSaves.Execute(slot);
                if (game != null)
                {
                    Console.WriteLine($"{DateAndTimeStatus.Execute()} Loaded game from slot {slot}.");
                    RunGame(slot, game);
                }
                else
                {
                    Console.WriteLine($"{DateAndTimeStatus.Execute()} No save found in slot {slot}. Press any key to continue.");
                    Console.ReadKey();
                    return;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{DateAndTimeStatus.Execute()} Error loading game: {ex.Message} StackTrace: {ex.StackTrace}. Press any key to continue.");
                Console.ReadKey();
                return;
            }
        }

        private static void DeleteGame(int intslot)
        {
            Console.WriteLine($"{DateAndTimeStatus.Execute()} Deleting game in slot {intslot.ToString()}...");
            string slot = intslot.ToString();
            try
            {
                GameSave? game = GetGameSaves.Execute(slot);
                if (game != null)
                {
                    while (true)
                    {
                        Console.Write($"Are you sure you want to delete save in slot {slot}? (Y/n): ");
                        string? confirm = Console.ReadLine();
                        if (confirm?.ToLower() == "y")
                        {
                            File.WriteAllText($"{Environment.CurrentDirectory}/config/game_save_{slot}.json", "{}");
                            Console.WriteLine($"{DateAndTimeStatus.Execute()} Save in slot {slot} deleted.");
                            break;
                        }
                        else if (confirm?.ToLower() != "n") { Console.WriteLine("Type y or n."); }
                        else { Console.WriteLine("Type y or n."); }
                    }
                }
                else
                {
                    Console.WriteLine($"No save found in slot {slot}. Press any key to continue.");
                    Console.ReadKey();
                    return;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting save: {ex.Message} StackTrace: {ex.StackTrace}. Press any key to continue.");
                Console.ReadKey();
                return;
            }
        }

        private static void RunGame(string slot, Game.GameSave gameSave)
        {
            gameSave.Execute(slot);
        }
    }
}