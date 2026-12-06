using UnityEngine;

namespace Puzzle2048.UI
{
    /// <summary>
    /// Unified Premium Dark Theme color palette shared across Main Menu, Settings, Gameplay, and Pause UI.
    /// </summary>
    public static class UIThemePalette
    {
        public static readonly Color BackgroundDark = Hex(0x0F, 0x11, 0x17);
        public static readonly Color CardSurface = Hex(0x18, 0x1C, 0x26);
        public static readonly Color ElevatedSurface = Hex(0x22, 0x28, 0x38);
        public static readonly Color BoardBackdrop = Hex(0x1F, 0x24, 0x33);
        public static readonly Color EmptyCell = Hex(0x2A, 0x30, 0x42);

        public static readonly Color AccentGold = Hex(0xF5, 0xA6, 0x23);
        public static readonly Color AccentGoldLight = Hex(0xFF, 0xC8, 0x57);
        public static readonly Color AccentGoldBorder = Hex(0xF5, 0xA6, 0x23, 85);

        public static readonly Color SecondaryButton = Hex(0x26, 0x2C, 0x3D);
        public static readonly Color SubtleButton = Hex(0x1E, 0x23, 0x32);
        public static readonly Color DividerLine = Hex(0x32, 0x3A, 0x50);

        public static readonly Color TextPrimary = Hex(0xF5, 0xF7, 0xFA);
        public static readonly Color TextSecondary = Hex(0x9A, 0xA4, 0xB8);
        public static readonly Color TextOnGold = Hex(0x12, 0x15, 0x1E);

        public static readonly Color ToggleOffTrack = Hex(0x34, 0x3B, 0x4E);
        public static readonly Color ToggleKnob = Hex(0xF5, 0xF7, 0xFA);

        public static readonly Color OverlayBackdrop = Hex(0x0A, 0x0C, 0x12, 224);
        public static readonly Color BoardOverlayDark = Hex(0x0F, 0x11, 0x17, 236);
        public static readonly Color VictoryOverlayDarkGold = Hex(0x1D, 0x16, 0x09, 238);

        // 2048: Duman brand identity accents (silver/graphite — used strictly for logo & Splash branding)
        public static readonly Color BrandSplashBackground = Hex(0x10, 0x11, 0x15);
        public static readonly Color BrandSilver = Hex(0xD0, 0xD6, 0xE0);
        public static readonly Color BrandMetallicGrey = Hex(0x8E, 0x97, 0xA6);
        public static readonly Color BrandSilverBorder = Hex(0xC2, 0xCA, 0xD6, 115);
        public static readonly Color BrandSmokeGlow = Hex(0x9E, 0xA7, 0xB8, 42);

        public static Color Hex(byte r, byte g, byte b, byte a = 255)
        {
            return new Color32(r, g, b, a);
        }
    }
}
