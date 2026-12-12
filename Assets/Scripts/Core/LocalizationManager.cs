using System;
using System.Collections.Generic;

namespace Puzzle2048.Core
{
    /// <summary>
    /// Centralized pure C# localization registry supporting Turkish (default) and English.
    /// Broadcasts OnLanguageChanged immediately whenever the active language changes so all UI views update live without restarting.
    /// </summary>
    public static class LocalizationManager
    {
        private static readonly Dictionary<string, string> TurkishStrings = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "brand_subtitle", "PREMIUM SAYI BULMACASI" },
            { "splash_skip", "Geçmek için dokunun" },

            { "menu_best_score", "EN YÜKSEK SKOR: {0}" },
            { "menu_board_size", "TAHTA BOYUTU" },
            { "menu_play", "OYNA" },
            { "menu_settings", "AYARLAR" },
            { "menu_themes", "TEMALAR" },
            { "menu_quit", "ÇIKIŞ" },
            { "menu_footer", "2048: DUMAN  •  KOYU SÜRÜM" },

            { "settings_title", "AYARLAR" },
            { "settings_subtitle", "Dil, tema, ses ve tahta boyutu tercihleri" },
            { "settings_sfx_title", "SES EFEKTLERİ" },
            { "settings_sfx_sub", "Hamle ve birleştirme sesleri" },
            { "settings_music_title", "MÜZİK" },
            { "settings_music_sub", "Arka plan müziği" },
            { "settings_vib_title", "TİTREŞİM" },
            { "settings_vib_sub", "Mobil dokunsal geri bildirim" },
            { "settings_board_size_title", "TAHTA BOYUTU" },
            { "settings_board_size_sub", "Yeni oyunda uygulanır" },
            { "settings_lang_title", "DİL / LANGUAGE" },
            { "settings_lang_sub", "Oyun arayüz dili" },
            { "settings_theme_title", "ARKA PLAN TEMASI" },
            { "settings_theme_sub", "Oyun içi görünümü özelleştir" },
            { "settings_theme_btn", "TEMALAR" },
            { "settings_note", "Tüm tercihler otomatik kaydedilir; boyut değişikliği yeni oyunda uygulanır." },
            { "settings_back", "GERİ DÖN" },
            { "toggle_on", "AÇIK" },
            { "toggle_off", "KAPALI" },
            { "lang_tr_label", "TR" },
            { "lang_en_label", "EN" },

            { "themes_title", "TEMALAR" },
            { "themes_subtitle", "Arka plan anında değişir, mevcut oyun korunur" },
            { "themes_selected", "SEÇİLİ" },
            { "themes_apply_hint", "Seçmek için dokunun" },
            { "theme_duman_name", "Duman" },
            { "theme_duman_sub", "Koyu Antrasit & Altın" },
            { "theme_midnight_name", "Midnight Blue" },
            { "theme_midnight_sub", "Gece Laciverti & Safir" },
            { "theme_emerald_name", "Emerald Forest" },
            { "theme_emerald_sub", "Koyu Zümrüt & Orman" },
            { "theme_crimson_name", "Crimson Night" },
            { "theme_crimson_sub", "Koyu Bordo & Yakut" },

            { "game_score", "SKOR" },
            { "game_best", "EN İYİ" },
            { "game_controls_hint", "Kaydır veya Ok / WASD" },
            { "game_undo", "GERİ AL" },
            { "game_new_game", "YENİ OYUN" },
            { "game_pause", "||  DURAKLAT" },

            { "pause_title", "DURAKLATILDI" },
            { "pause_score_summary", "Skor: {0}   •   En İyi: {1}" },
            { "pause_resume", "DEVAM ET" },
            { "pause_themes", "TEMALAR" },
            { "pause_restart", "YENİDEN BAŞLAT" },
            { "pause_main_menu", "ANA MENÜ" },

            { "gameover_title", "OYUN BİTTİ" },
            { "gameover_score", "Skor: {0}" },
            { "gameover_undo", "SON HAMLEYİ GERİ AL" },
            { "gameover_retry", "TEKRAR OYNA" },
            { "gameover_main_menu", "ANA MENÜ" },

            { "victory_title", "TEBRİKLER! 2048" },
            { "victory_score", "2048'e Ulaştın!\nSkor: {0}" },
            { "victory_continue", "DEVAM ET" },
            { "victory_new_game", "YENİ OYUN" },
            { "victory_main_menu", "ANA MENÜ" }
        };

        private static readonly Dictionary<string, string> EnglishStrings = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "brand_subtitle", "PREMIUM NUMBER PUZZLE" },
            { "splash_skip", "Tap anywhere to skip" },

            { "menu_best_score", "BEST SCORE: {0}" },
            { "menu_board_size", "BOARD SIZE" },
            { "menu_play", "PLAY" },
            { "menu_settings", "SETTINGS" },
            { "menu_themes", "THEMES" },
            { "menu_quit", "EXIT" },
            { "menu_footer", "2048: DUMAN  •  DARK EDITION" },

            { "settings_title", "SETTINGS" },
            { "settings_subtitle", "Language, theme, audio & board size" },
            { "settings_sfx_title", "SOUND EFFECTS" },
            { "settings_sfx_sub", "Move and merge audio feedback" },
            { "settings_music_title", "MUSIC" },
            { "settings_music_sub", "Background soundtrack" },
            { "settings_vib_title", "VIBRATION" },
            { "settings_vib_sub", "Mobile haptic feedback" },
            { "settings_board_size_title", "BOARD SIZE" },
            { "settings_board_size_sub", "Applies on next new game" },
            { "settings_lang_title", "LANGUAGE" },
            { "settings_lang_sub", "Game interface language" },
            { "settings_theme_title", "BACKGROUND THEME" },
            { "settings_theme_sub", "Customize in-game backdrop" },
            { "settings_theme_btn", "THEMES" },
            { "settings_note", "All preferences save automatically; board size applies on new game." },
            { "settings_back", "BACK" },
            { "toggle_on", "ON" },
            { "toggle_off", "OFF" },
            { "lang_tr_label", "TR" },
            { "lang_en_label", "EN" },

            { "themes_title", "THEMES" },
            { "themes_subtitle", "Applies instantly without resetting your game" },
            { "themes_selected", "SELECTED" },
            { "themes_apply_hint", "Tap to apply" },
            { "theme_duman_name", "Duman" },
            { "theme_duman_sub", "Charcoal & Gold" },
            { "theme_midnight_name", "Midnight Blue" },
            { "theme_midnight_sub", "Nocturnal Navy & Sapphire" },
            { "theme_emerald_name", "Emerald Forest" },
            { "theme_emerald_sub", "Velvet Pine & Jade" },
            { "theme_crimson_name", "Crimson Night" },
            { "theme_crimson_sub", "Obsidian Burgundy & Ruby" },

            { "game_score", "SCORE" },
            { "game_best", "BEST" },
            { "game_controls_hint", "Swipe or Arrows / WASD" },
            { "game_undo", "UNDO" },
            { "game_new_game", "NEW GAME" },
            { "game_pause", "||  PAUSE" },

            { "pause_title", "PAUSED" },
            { "pause_score_summary", "Score: {0}   •   Best: {1}" },
            { "pause_resume", "RESUME" },
            { "pause_themes", "THEMES" },
            { "pause_restart", "RESTART" },
            { "pause_main_menu", "MAIN MENU" },

            { "gameover_title", "GAME OVER" },
            { "gameover_score", "Score: {0}" },
            { "gameover_undo", "UNDO LAST MOVE" },
            { "gameover_retry", "PLAY AGAIN" },
            { "gameover_main_menu", "MAIN MENU" },

            { "victory_title", "VICTORY! 2048" },
            { "victory_score", "You Reached 2048!\nScore: {0}" },
            { "victory_continue", "CONTINUE" },
            { "victory_new_game", "NEW GAME" },
            { "victory_main_menu", "MAIN MENU" }
        };

        private static AppLanguage _currentLanguage = AppLanguage.Turkish;

        public static AppLanguage CurrentLanguage => _currentLanguage;

        public static event Action<AppLanguage> OnLanguageChanged;

        public static AppLanguage NormalizeLanguage(int rawValue)
        {
            return rawValue == (int)AppLanguage.English ? AppLanguage.English : AppLanguage.Turkish;
        }

        public static void SetLanguage(AppLanguage language, bool notify = true)
        {
            _currentLanguage = language;
            if (notify)
            {
                OnLanguageChanged?.Invoke(_currentLanguage);
            }
        }

        public static void SyncFromSettings(bool notify = true)
        {
            SetLanguage(GameSettings.Language, notify);
        }

        public static string Get(string key)
        {
            return Get(key, _currentLanguage);
        }

        public static string Get(string key, AppLanguage language)
        {
            if (string.IsNullOrEmpty(key))
            {
                return string.Empty;
            }

            Dictionary<string, string> table = language == AppLanguage.English ? EnglishStrings : TurkishStrings;
            if (table.TryGetValue(key, out string value))
            {
                return value;
            }

            if (TurkishStrings.TryGetValue(key, out string fallback))
            {
                return fallback;
            }

            return key;
        }

        public static string Format(string key, params object[] args)
        {
            string pattern = Get(key);
            if (args == null || args.Length == 0)
            {
                return pattern;
            }

            return string.Format(pattern, args);
        }

        public static bool HasKeyInBothLanguages(string key)
        {
            return !string.IsNullOrEmpty(key)
                && TurkishStrings.ContainsKey(key)
                && EnglishStrings.ContainsKey(key);
        }

        public static IReadOnlyCollection<string> GetAllKeys()
        {
            return TurkishStrings.Keys;
        }

        public static int TurkishKeyCount => TurkishStrings.Count;
        public static int EnglishKeyCount => EnglishStrings.Count;
    }
}
