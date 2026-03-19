using System.Numerics;
using static Raylib_cs.Raylib;

namespace Galaxy_enders.Constants.EnumsAndScripts
{
    public static class GetDeviceVariables
    {
        public static (Vector2, float, float, float, float) Execute()
        {
            Vector2 mousePos = GetMousePosition();
            float screenWidth = GetScreenWidth();
            float screenHeight = GetScreenHeight();

            return (
                mousePos,
                screenWidth,
                screenHeight,
                screenWidth / 20,
                (screenHeight - 50) / 20
            );
        }
    }
}