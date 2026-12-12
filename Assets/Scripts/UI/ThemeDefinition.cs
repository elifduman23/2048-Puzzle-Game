using Puzzle2048.Core;
using UnityEngine;

namespace Puzzle2048.UI
{
    /// <summary>
    /// Coordinated Premium Dark Theme visual palette for each supported GameThemeId.
    /// Preserves high legibility for 2048 tiles and UI controls across all themes.
    /// </summary>
    public readonly struct ThemePalette
    {
        public readonly GameThemeId Id;
        public readonly string NameKey;
        public readonly string SubtitleKey;
        public readonly Color BackgroundFallback;
        public readonly Color BackgroundSpriteTint;
        public readonly Color ScreenBackdropScrim;
        public readonly Color CardSurface;
        public readonly Color BoardBackdrop;
        public readonly Color TopAccentStrip;
        public readonly Color AccentSwatch;

        public ThemePalette(
            GameThemeId id,
            string nameKey,
            string subtitleKey,
            Color backgroundFallback,
            Color backgroundSpriteTint,
            Color screenBackdropScrim,
            Color cardSurface,
            Color boardBackdrop,
            Color topAccentStrip,
            Color accentSwatch)
        {
            Id = id;
            NameKey = nameKey;
            SubtitleKey = subtitleKey;
            BackgroundFallback = backgroundFallback;
            BackgroundSpriteTint = backgroundSpriteTint;
            ScreenBackdropScrim = screenBackdropScrim;
            CardSurface = cardSurface;
            BoardBackdrop = boardBackdrop;
            TopAccentStrip = topAccentStrip;
            AccentSwatch = accentSwatch;
        }

        public static GameThemeId NormalizeTheme(int rawValue)
        {
            if (rawValue < (int)GameThemeId.Duman || rawValue > (int)GameThemeId.CrimsonNight)
            {
                return GameThemeId.Duman;
            }

            return (GameThemeId)rawValue;
        }

        public static ThemePalette Get(GameThemeId id)
        {
            switch (id)
            {
                case GameThemeId.MidnightBlue:
                    return new ThemePalette(
                        id: GameThemeId.MidnightBlue,
                        nameKey: "theme_midnight_name",
                        subtitleKey: "theme_midnight_sub",
                        backgroundFallback: UIThemePalette.Hex(0x08, 0x0E, 0x1E),
                        backgroundSpriteTint: UIThemePalette.Hex(0xE8, 0xF0, 0xFF),
                        screenBackdropScrim: UIThemePalette.Hex(0x07, 0x0D, 0x1D, 148),
                        cardSurface: UIThemePalette.Hex(0x10, 0x1A, 0x32, 236),
                        boardBackdrop: UIThemePalette.Hex(0x13, 0x20, 0x3D, 240),
                        topAccentStrip: UIThemePalette.Hex(0x4E, 0xA8, 0xDE),
                        accentSwatch: UIThemePalette.Hex(0x4E, 0xA8, 0xDE));

                case GameThemeId.EmeraldForest:
                    return new ThemePalette(
                        id: GameThemeId.EmeraldForest,
                        nameKey: "theme_emerald_name",
                        subtitleKey: "theme_emerald_sub",
                        backgroundFallback: UIThemePalette.Hex(0x07, 0x14, 0x10),
                        backgroundSpriteTint: UIThemePalette.Hex(0xE6, 0xFA, 0xF1),
                        screenBackdropScrim: UIThemePalette.Hex(0x06, 0x13, 0x0E, 148),
                        cardSurface: UIThemePalette.Hex(0x0E, 0x22, 0x1B, 236),
                        boardBackdrop: UIThemePalette.Hex(0x13, 0x2D, 0x24, 240),
                        topAccentStrip: UIThemePalette.Hex(0x34, 0xD3, 0x99),
                        accentSwatch: UIThemePalette.Hex(0x34, 0xD3, 0x99));

                case GameThemeId.CrimsonNight:
                    return new ThemePalette(
                        id: GameThemeId.CrimsonNight,
                        nameKey: "theme_crimson_name",
                        subtitleKey: "theme_crimson_sub",
                        backgroundFallback: UIThemePalette.Hex(0x14, 0x08, 0x0D),
                        backgroundSpriteTint: UIThemePalette.Hex(0xFF, 0xEA, 0xEF),
                        screenBackdropScrim: UIThemePalette.Hex(0x13, 0x07, 0x0C, 148),
                        cardSurface: UIThemePalette.Hex(0x23, 0x10, 0x18, 236),
                        boardBackdrop: UIThemePalette.Hex(0x2E, 0x15, 0x20, 240),
                        topAccentStrip: UIThemePalette.Hex(0xE1, 0x4B, 0x6A),
                        accentSwatch: UIThemePalette.Hex(0xE1, 0x4B, 0x6A));

                default:
                    return new ThemePalette(
                        id: GameThemeId.Duman,
                        nameKey: "theme_duman_name",
                        subtitleKey: "theme_duman_sub",
                        backgroundFallback: UIThemePalette.BackgroundDark,
                        backgroundSpriteTint: UIThemePalette.Hex(0xF0, 0xF2, 0xF6),
                        screenBackdropScrim: UIThemePalette.Hex(0x0D, 0x0F, 0x16, 148),
                        cardSurface: UIThemePalette.Hex(0x18, 0x1C, 0x26, 236),
                        boardBackdrop: UIThemePalette.Hex(0x1F, 0x24, 0x33, 242),
                        topAccentStrip: UIThemePalette.AccentGold,
                        accentSwatch: UIThemePalette.AccentGold);
            }
        }
    }
}
