namespace Galaxy_enders.Constants
{
    public static class AskForCharacterType
    {
        public static string Execute()
        {
            Console.WriteLine("Choose a character:");
            Console.WriteLine("1. Fighter");
            Console.WriteLine("2. Tank");
            Console.WriteLine("3. Rogue");
            Console.WriteLine("4. Shooter");
            Console.Write("Choose an option from 1-4, which is the character you choose: ");

            while (true)
            {
                string? input = Console.ReadLine();

                if (input == null)
                {
                    Console.Write("Choose an option from 1-4, which is the character you choose.");
                    continue;
                }

                try
                {
                    int option = int.Parse(input);
                    if (option > 4 || option < 1)
                    {
                        Console.Write("Choose an option from 1-4, which is the character you choose: ");
                        continue;
                    }

                    if (option == 1) { return "fighter"; }
                    if (option == 2) { return "tank"; }
                    if (option == 3) { return "rogue"; }
                    if (option == 4) { return "shooter"; }
                }
                catch
                {
                    Console.Write("Choose an option from 1-4, which is the character you choose: ");
                    continue;
                }
            }
        }
    }
}