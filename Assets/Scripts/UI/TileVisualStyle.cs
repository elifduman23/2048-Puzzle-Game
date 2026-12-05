using UnityEngine;

namespace Puzzle2048.UI
{
    /// <summary>
    /// Maps 2048 tile values to legible background colors, text colors, and font sizes.
    /// </summary>
    public static class TileVisualStyle
    {
        private static readonly Color DarkTextColor = HexColor(0x77, 0x6E, 0x65);
        private static readonly Color LightTextColor = HexColor(0xF9, 0xF6, 0xF2);

        public static Color GetBackgroundColor(int value)
        {
            switch (value)
            {
                case 0: return HexColor(0xCD, 0xC1, 0xB4);
                case 2: return HexColor(0xEE, 0xE4, 0xDA);
                case 4: return HexColor(0xED, 0xE0, 0xC8);
                case 8: return HexColor(0xF2, 0xB1, 0x79);
                case 16: return HexColor(0xF5, 0x95, 0x63);
                case 32: return HexColor(0xF6, 0x7C, 0x5F);
                case 64: return HexColor(0xF6, 0x5E, 0x3B);
                case 128: return HexColor(0xED, 0xCF, 0x72);
                case 256: return HexColor(0xED, 0xCC, 0x61);
                case 512: return HexColor(0xED, 0xC8, 0x50);
                case 1024: return HexColor(0xED, 0xC5, 0x3F);
                case 2048: return HexColor(0xED, 0xC2, 0x2E);
                default: return HexColor(0x3C, 0x3A, 0x32);
            }
        }

        public static Color GetTextColor(int value)
        {
            return value <= 4 ? DarkTextColor : LightTextColor;
        }

        public static int GetFontSize(int value)
        {
            if (value < 100) return 68;
            if (value < 1000) return 54;
            if (value < 10000) return 44;
            return 34;
        }

        private static Color HexColor(byte r, byte g, byte b)
        {
            return new Color32(r, g, b, 255);
        }
    }
}
