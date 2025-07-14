using Galaxy_enders.Constants;

namespace Galaxy_enders
{
    class Program
    {
        static void Main(string[] args)
        {
            FileCheck.Execute();
            new Menu().Execute();
        }
    }
}