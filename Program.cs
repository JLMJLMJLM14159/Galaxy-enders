using Galaxy_enders.Menu;

namespace Galaxy_enders
{
    class Program
    {
        static void Main(string[] args)
        {
            if (!Directory.Exists($"{Environment.CurrentDirectory}/config"))
            { Directory.CreateDirectory($"{Environment.CurrentDirectory}/config"); }
            if (!File.Exists($"{Environment.CurrentDirectory}/config/game_save_1.json"))
            { File.WriteAllText($"{Environment.CurrentDirectory}/config/game_save_1.json", "{}"); }
            if (!File.Exists($"{Environment.CurrentDirectory}/config/game_save_2.json"))
            { File.WriteAllText($"{Environment.CurrentDirectory}/config/game_save_2.json", "{}"); }
            if (!File.Exists($"{Environment.CurrentDirectory}/config/game_save_3.json"))
            { File.WriteAllText($"{Environment.CurrentDirectory}/config/game_save_3.json", "{}"); }
            if (!File.Exists($"{Environment.CurrentDirectory}/config/current_game_state.json"))
            { File.WriteAllText($"{Environment.CurrentDirectory}/config/current_game_state.json", "{}"); }

            Run.Execute();
        }
    }
}