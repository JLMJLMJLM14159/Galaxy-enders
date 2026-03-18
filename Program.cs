using Galaxy_enders.Testing;

namespace Galaxy_enders
{
    public static class Program
    {
        public static readonly Dictionary<string, Action<string[]>> DebugPrograms = new()
        {
            { "show_room", ShowRoom.Execute },
            { "show_location", ShowLocation.Execute },
            { "show_location_from_current_section", ShowLocationFromCurrentLocation.Execute }
        };

        public static void Main(string[] args)
        {
            Constants.FileManagement.FileCheck.Execute();

            if (args.Length > 1)
            {
                if (args[0] == "-d" || args[0] == "--debug")
                {
                    if (DebugPrograms.TryGetValue(args[1], out Action<string[]>? action))
                    {
                        action(args);
                        return;
                    }
                }
            }
            
            _ = new Menu();
        }
    }
}