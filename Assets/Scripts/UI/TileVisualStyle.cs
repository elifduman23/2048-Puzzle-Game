using UnityEngine;

namespace Puzzle2048.UI
{
    /// <summary>
    /// Maps 2048 tile values to high-contrast colors harmonious with the Premium Dark Theme.
    /// </summary>
    public static class TileVisualStyle
    {
        private static readonly Color DarkTextColor = HexColor(0x23, 0x27, 0x33);
        private static readonly Color LightTextColor = HexColor(0xF9, 0xFA, 0xFB);
        private static readonly Color PrestigeGoldTextColor = HexColor(0xFF, 0xC8, 0x57);

        public static Color GetBackgroundColor(int value)
        {
            switch (value)
            {
                case 0: return UIThemePalette.EmptyCell;
                case 2: return HexColor(0xE8, 0xE2, 0xD8);
                case 4: return HexColor(0xE5, 0xD4, 0xB8);
                case 8: return HexColor(0xF2, 0xA3, 0x59);
                case 16: return HexColor(0xF2, 0x84, 0x44);
                case 32: return HexColor(0xEE, 0x66, 0x48);
                case 64: return HexColor(0xE6, 0x49, 0x35);
                case 128: return HexColor(0xEB, 0xC8, 0x5A);
                case 256: return HexColor(0xEB, 0xBF, 0x45);
                case 512: return HexColor(0xEC, 0xB6, 0x32);
                case 1024: return HexColor(0xED, 0xAC, 0x1F);
                case 2048: return HexColor(0xF5, 0xB7, 0x00);
                default: return HexColor(0x14, 0x18, 0x24);
            }
        }

        public static Color GetTextColor(int value)
        {
            if (value <= 4)
            {
                return DarkTextColor;
            }

            if (value > 2048)
            {
                return PrestigeGoldTextColor;
            }

            return LightTextColor;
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
