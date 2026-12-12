using System;
using UnityEngine;

namespace Puzzle2048.Core
{
    /// <summary>
    /// Persistent user settings (Sound Effects, Music, Vibration, Board Size, Language, Theme) backed by PlayerPrefs.
    /// Existing PlayerPrefs keys are strictly preserved and remain completely independent.
    /// </summary>
    public static class GameSettings
    {
        public const string SfxEnabledKey = "Puzzle2048_SfxEnabled";
        public const string MusicEnabledKey = "Puzzle2048_MusicEnabled";
        public const string VibrationEnabledKey = "Puzzle2048_VibrationEnabled";
        public const string BoardSizeKey = "Puzzle2048_BoardSize";
        public const string LanguageKey = "Puzzle2048_Language";
        public const string ThemeKey = "Puzzle2048_Theme";

        private static bool _initialized;
        private static bool _sfxEnabled = true;
        private static bool _musicEnabled = true;
        private static bool _vibrationEnabled = true;
        private static int _boardSize = BoardModel.GridSize;
        private static AppLanguage _language = AppLanguage.Turkish;
        private static GameThemeId _theme = GameThemeId.Duman;

        public static event Action OnSettingsChanged;

        public static bool SfxEnabled
        {
            get
            {
                EnsureLoaded();
                return _sfxEnabled;
            }
        }

        public static bool MusicEnabled
        {
            get
            {
                EnsureLoaded();
                return _musicEnabled;
            }
        }

        public static bool VibrationEnabled
        {
            get
            {
                EnsureLoaded();
                return _vibrationEnabled;
            }
        }

        public static int BoardSize
        {
            get
            {
                EnsureLoaded();
                return _boardSize;
            }
        }

        public static AppLanguage Language
        {
            get
            {
                EnsureLoaded();
                return _language;
            }
        }

        public static GameThemeId Theme
        {
            get
            {
                EnsureLoaded();
                return _theme;
            }
        }

        public static void Load()
        {
            _sfxEnabled = PlayerPrefs.GetInt(SfxEnabledKey, 1) != 0;
            _musicEnabled = PlayerPrefs.GetInt(MusicEnabledKey, 1) != 0;
            _vibrationEnabled = PlayerPrefs.GetInt(VibrationEnabledKey, 1) != 0;
            _boardSize = BoardModel.NormalizeBoardSize(PlayerPrefs.GetInt(BoardSizeKey, BoardModel.GridSize));
            _language = LocalizationManager.NormalizeLanguage(PlayerPrefs.GetInt(LanguageKey, (int)AppLanguage.Turkish));
            int rawTheme = PlayerPrefs.GetInt(ThemeKey, (int)GameThemeId.Duman);
            _theme = (rawTheme >= (int)GameThemeId.Duman && rawTheme <= (int)GameThemeId.CrimsonNight)
                ? (GameThemeId)rawTheme
                : GameThemeId.Duman;
            _initialized = true;

            LocalizationManager.SetLanguage(_language, notify: true);
        }

        public static void SetSfxEnabled(bool enabled)
        {
            EnsureLoaded();
            if (_sfxEnabled == enabled)
            {
                return;
            }

            _sfxEnabled = enabled;
            PlayerPrefs.SetInt(SfxEnabledKey, enabled ? 1 : 0);
            PlayerPrefs.Save();
            OnSettingsChanged?.Invoke();
        }

        public static void SetMusicEnabled(bool enabled)
        {
            EnsureLoaded();
            if (_musicEnabled == enabled)
            {
                return;
            }

            _musicEnabled = enabled;
            PlayerPrefs.SetInt(MusicEnabledKey, enabled ? 1 : 0);
            PlayerPrefs.Save();
            OnSettingsChanged?.Invoke();
        }

        public static void SetVibrationEnabled(bool enabled)
        {
            EnsureLoaded();
            if (_vibrationEnabled == enabled)
            {
                return;
            }

            _vibrationEnabled = enabled;
            PlayerPrefs.SetInt(VibrationEnabledKey, enabled ? 1 : 0);
            PlayerPrefs.Save();
            OnSettingsChanged?.Invoke();
        }

        public static void SetBoardSize(int size)
        {
            EnsureLoaded();
            int normalized = BoardModel.NormalizeBoardSize(size);
            if (_boardSize == normalized)
            {
                return;
            }

            _boardSize = normalized;
            PlayerPrefs.SetInt(BoardSizeKey, normalized);
            PlayerPrefs.Save();
            OnSettingsChanged?.Invoke();
        }

        public static void SetLanguage(AppLanguage language)
        {
            EnsureLoaded();
            AppLanguage normalized = LocalizationManager.NormalizeLanguage((int)language);
            _language = normalized;
            PlayerPrefs.SetInt(LanguageKey, (int)normalized);
            PlayerPrefs.Save();
            LocalizationManager.SetLanguage(normalized, notify: true);
            OnSettingsChanged?.Invoke();
        }

        public static void SetTheme(GameThemeId themeId)
        {
            EnsureLoaded();
            int raw = (int)themeId;
            GameThemeId normalized = (raw >= (int)GameThemeId.Duman && raw <= (int)GameThemeId.CrimsonNight)
                ? (GameThemeId)raw
                : GameThemeId.Duman;
            _theme = normalized;
            PlayerPrefs.SetInt(ThemeKey, (int)normalized);
            PlayerPrefs.Save();
            OnSettingsChanged?.Invoke();
        }

        public static void ResetToDefaults()
        {
            _sfxEnabled = true;
            _musicEnabled = true;
            _vibrationEnabled = true;
            _boardSize = BoardModel.GridSize;
            _language = AppLanguage.Turkish;
            _theme = GameThemeId.Duman;
            _initialized = true;

            PlayerPrefs.SetInt(SfxEnabledKey, 1);
            PlayerPrefs.SetInt(MusicEnabledKey, 1);
            PlayerPrefs.SetInt(VibrationEnabledKey, 1);
            PlayerPrefs.SetInt(BoardSizeKey, BoardModel.GridSize);
            PlayerPrefs.SetInt(LanguageKey, (int)AppLanguage.Turkish);
            PlayerPrefs.SetInt(ThemeKey, (int)GameThemeId.Duman);
            PlayerPrefs.Save();

            LocalizationManager.SetLanguage(_language, notify: true);
            OnSettingsChanged?.Invoke();
        }

        private static void EnsureLoaded()
        {
            if (!_initialized)
            {
                Load();
            }
        }
    }
}
