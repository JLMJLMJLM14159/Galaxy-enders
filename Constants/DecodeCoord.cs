using Microsoft.VisualBasic;

namespace Galaxy_enders.Constants
{
    public static class DecodeCoord
    {
        public static (int i, int j) Execute(string coord)
        {
            string[] parts = coord.Split(' ');
            int i = int.Parse(parts[0]);
            int j = int.Parse(parts[1]);
            return (i, j);
        }
    }
}