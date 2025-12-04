using Galaxy_enders.Testing;

namespace Galaxy_enders
{
    public static class Program
    {
        public static readonly Dictionary<string, Action<string[]>> DebugActions = new()
        {
            { "show_room", ShowRoom.Execute }
        };

        public static void Main(string[] args)
        {
            if (args.Length > 0)
            {
                if (args[0] == "--debug")
                {
                    if (DebugActions.TryGetValue(args[1], out Action<string[]>? action)) { action(args); }

                    return;
                }
            }

            Constants.FileManagement.FileCheck.Execute();
            _ = new Menu();
        }
    }
}