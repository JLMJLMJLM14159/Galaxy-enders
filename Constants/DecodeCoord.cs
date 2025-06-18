using Microsoft.VisualBasic;

namespace Galaxy_enders.Constants
{
    public static class DecodeCoord
    {
        public static (int, int) Execute(string coord)
        {
            string[] parts = coord.Split(' ');
            int x = int.Parse(parts[0]);
            int y = int.Parse(parts[1]);
            return (x, y);
        }
    }
}