using System;
using UnityEngine;

namespace Puzzle2048.Core
{
    /// <summary>
    /// Persistent user settings (Sound Effects, Music, Vibration) backed by PlayerPrefs.
    /// </summary>
    public static class GameSettings
    {
        public const string SfxEnabledKey = "Puzzle2048_SfxEnabled";
        public const string MusicEnabledKey = "Puzzle2048_MusicEnabled";
        public const string VibrationEnabledKey = "Puzzle2048_VibrationEnabled";

        private static bool _initialized;
        private static bool _sfxEnabled = true;
        private static bool _musicEnabled = true;
        private static bool _vibrationEnabled = true;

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

        public static void Load()
        {
            _sfxEnabled = PlayerPrefs.GetInt(SfxEnabledKey, 1) != 0;
            _musicEnabled = PlayerPrefs.GetInt(MusicEnabledKey, 1) != 0;
            _vibrationEnabled = PlayerPrefs.GetInt(VibrationEnabledKey, 1) != 0;
            _initialized = true;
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

        public static void ResetToDefaults()
        {
            _sfxEnabled = true;
            _musicEnabled = true;
            _vibrationEnabled = true;
            _initialized = true;

            PlayerPrefs.SetInt(SfxEnabledKey, 1);
            PlayerPrefs.SetInt(MusicEnabledKey, 1);
            PlayerPrefs.SetInt(VibrationEnabledKey, 1);
            PlayerPrefs.Save();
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
