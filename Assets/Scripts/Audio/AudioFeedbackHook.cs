using Puzzle2048.Core;
using UnityEngine;

namespace Puzzle2048.Audio
{
    /// <summary>
    /// Audio and haptic feedback controller driven by GameSettings.
    /// Manages independent SFX and looping BGM channels, merge anti-stacking cooldown,
    /// Pause volume ducking, and Android conditional vibration.
    /// AudioClip slots remain cleanly optional until AI-generated audio assets are supplied.
    /// </summary>
    public sealed class AudioFeedbackHook : MonoBehaviour
    {
        [Header("Audio Sources")]
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioSource musicSource;

        [Header("SFX Clips (6 AI-Generated Slots)")]
        [SerializeField] private AudioClip buttonClickClip;
        [SerializeField] private AudioClip moveClip;
        [SerializeField] private AudioClip mergeClip;
        [SerializeField] private AudioClip spawnClip;
        [SerializeField] private AudioClip victoryClip;
        [SerializeField] private AudioClip gameOverClip;

        [Header("Background Music (Looping)")]
        [SerializeField] private AudioClip backgroundMusicClip;

        [Header("Balanced Volume Levels & Anti-Stacking")]
        [Range(0f, 1f)] [SerializeField] private float sfxVolume = 0.85f;
        [Range(0f, 1f)] [SerializeField] private float musicVolume = 0.55f;
        [Range(0f, 1f)] [SerializeField] private float pausedMusicVolumeMultiplier = 0.40f;
        [SerializeField] private float mergeSfxCooldownSeconds = 0.06f;
        [SerializeField] private float hapticCooldownSeconds = 0.08f;
        [SerializeField] private long androidHapticDurationMs = 18L;

        private bool _isPaused;
        private bool _musicPausedBySetting;
        private float _lastMergeSfxUnscaledTime = -10f;
        private float _lastHapticUnscaledTime = -10f;

#if UNITY_ANDROID && !UNITY_EDITOR
        private bool _androidVibratorInitialized;
        private int _androidSdkInt;
        private AndroidJavaObject _androidVibrator;
        private AndroidJavaClass _vibrationEffectClass;
#endif

        public bool HasAnyAudioClips => AssignedClipCount > 0;
        public bool HasAllAudioClips => AssignedClipCount == 7;
        public int AssignedClipCount
        {
            get
            {
                int count = 0;
                if (buttonClickClip != null) count++;
                if (moveClip != null) count++;
                if (mergeClip != null) count++;
                if (spawnClip != null) count++;
                if (victoryClip != null) count++;
                if (gameOverClip != null) count++;
                if (backgroundMusicClip != null) count++;
                return count;
            }
        }

        public bool IsPausedDucked => _isPaused;
        public float SfxVolume => sfxVolume;
        public float MusicVolume => musicVolume;
        public long AndroidHapticDurationMs => androidHapticDurationMs;
        public float EffectiveMusicVolume => _isPaused ? musicVolume * pausedMusicVolumeMultiplier : musicVolume;
        public int SfxPlayCount { get; private set; }
        public string LastPlayedSfxKey { get; private set; } = string.Empty;
        public AudioSource SfxSource => sfxSource;
        public AudioSource MusicSource => musicSource;
        public AudioClip ButtonClickClip => buttonClickClip;
        public AudioClip MoveClip => moveClip;
        public AudioClip MergeClip => mergeClip;
        public AudioClip SpawnClip => spawnClip;
        public AudioClip VictoryClip => victoryClip;
        public AudioClip GameOverClip => gameOverClip;
        public AudioClip BackgroundMusicClip => backgroundMusicClip;

        private void Awake()
        {
            ConfigureSources();
        }

        private void OnEnable()
        {
            GameSettings.OnSettingsChanged += ApplySettings;
            ApplySettings();
        }

        private void Start()
        {
            ApplySettings();
        }

        private void OnDisable()
        {
            GameSettings.OnSettingsChanged -= ApplySettings;
        }

        private void OnDestroy()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            _androidVibrator?.Dispose();
            _androidVibrator = null;
            _vibrationEffectClass?.Dispose();
            _vibrationEffectClass = null;
            _androidVibratorInitialized = false;
#endif
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (hasFocus)
            {
                ApplyMusicChannelState();
            }
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (!pauseStatus)
            {
                ApplyMusicChannelState();
            }
        }

        public bool HasValidAudioSources()
        {
            return sfxSource != null && musicSource != null;
        }

        public void SetPaused(bool paused)
        {
            _isPaused = paused;
            ApplyMusicChannelState();
        }

        public void SetVolumes(float newSfxVolume, float newMusicVolume)
        {
            sfxVolume = Mathf.Clamp01(newSfxVolume);
            musicVolume = Mathf.Clamp01(newMusicVolume);
            ApplySettings();
        }

        public void ApplySettings()
        {
            ConfigureSources();

            if (sfxSource != null)
            {
                sfxSource.mute = !GameSettings.SfxEnabled;
                sfxSource.volume = sfxVolume;
            }

            ApplyMusicChannelState();
        }

        public void NotifyMove(MoveResult result)
        {
            if (!result.Moved)
            {
                return;
            }

            if (result.WonThisMove)
            {
                PlaySfxIfAvailable(victoryClip, "victory", 1f);
                TriggerHapticIfSupported();
                return;
            }

            if (result.IsGameOver)
            {
                PlaySfxIfAvailable(gameOverClip, "game_over", 1f);
                TriggerHapticIfSupported();
                return;
            }

            if (result.MergeCount > 0 || result.ScoreGained > 0)
            {
                float now = Time.unscaledTime;
                if (now - _lastMergeSfxUnscaledTime >= mergeSfxCooldownSeconds)
                {
                    _lastMergeSfxUnscaledTime = now;
                    PlaySfxIfAvailable(mergeClip, "merge", 1f);
                }

                TriggerHapticIfSupported();
            }
            else
            {
                PlaySfxIfAvailable(moveClip, "move", 0.9f);
            }

            if (result.SpawnedTile)
            {
                PlaySfxIfAvailable(spawnClip, "spawn", 0.65f);
            }
        }

        public void NotifyButtonClick()
        {
            PlaySfxIfAvailable(buttonClickClip, "button_click", 0.9f);
        }

        public void TriggerHapticIfSupported()
        {
            if (!GameSettings.VibrationEnabled)
            {
                return;
            }

            float now = Time.unscaledTime;
            if (now - _lastHapticUnscaledTime < hapticCooldownSeconds)
            {
                return;
            }

            _lastHapticUnscaledTime = now;

#if UNITY_ANDROID && !UNITY_EDITOR
            TriggerAndroidShortHaptic();
#endif
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        private void EnsureAndroidVibratorInitialized()
        {
            if (_androidVibratorInitialized)
            {
                return;
            }

            _androidVibratorInitialized = true;
            try
            {
                using (AndroidJavaClass versionClass = new AndroidJavaClass("android.os.Build$VERSION"))
                {
                    _androidSdkInt = versionClass.GetStatic<int>("SDK_INT");
                }

                using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (AndroidJavaObject activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
                {
                    if (activity == null)
                    {
                        return;
                    }

                    if (_androidSdkInt >= 31)
                    {
                        using (AndroidJavaObject vibratorManager = activity.Call<AndroidJavaObject>("getSystemService", "vibrator_manager"))
                        {
                            if (vibratorManager != null)
                            {
                                _androidVibrator = vibratorManager.Call<AndroidJavaObject>("getDefaultVibrator");
                            }
                        }
                    }

                    if (_androidVibrator == null)
                    {
                        _androidVibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
                    }

                    if (_androidSdkInt >= 26)
                    {
                        _vibrationEffectClass = new AndroidJavaClass("android.os.VibrationEffect");
                    }
                }
            }
            catch
            {
                _androidVibrator = null;
                _vibrationEffectClass = null;
            }
        }

        private void TriggerAndroidShortHaptic()
        {
            EnsureAndroidVibratorInitialized();
            try
            {
                if (_androidVibrator != null)
                {
                    if (_androidSdkInt >= 26 && _vibrationEffectClass != null)
                    {
                        using (AndroidJavaObject effect = _vibrationEffectClass.CallStatic<AndroidJavaObject>("createOneShot", androidHapticDurationMs, -1))
                        {
                            _androidVibrator.Call("vibrate", effect);
                        }
                    }
                    else
                    {
                        _androidVibrator.Call("vibrate", androidHapticDurationMs);
                    }

                    return;
                }
            }
            catch
            {
                // Safe fallback below if vendor vibrator service fails
            }

            Handheld.Vibrate();
        }
#endif

        public void SetAudioSources(AudioSource sfx, AudioSource music)
        {
            sfxSource = sfx;
            musicSource = music;
            ConfigureSources();
        }

        public void SetClips(
            AudioClip buttonClick,
            AudioClip move,
            AudioClip merge,
            AudioClip spawn,
            AudioClip victory,
            AudioClip gameOver,
            AudioClip bgm)
        {
            buttonClickClip = buttonClick;
            moveClip = move;
            mergeClip = merge;
            spawnClip = spawn;
            victoryClip = victory;
            gameOverClip = gameOver;
            backgroundMusicClip = bgm;
            ApplySettings();
        }

        public void ResetDiagnosticsForTest()
        {
            SfxPlayCount = 0;
            LastPlayedSfxKey = string.Empty;
            _lastMergeSfxUnscaledTime = -10f;
        }

        private void ConfigureSources()
        {
            if (sfxSource != null)
            {
                sfxSource.playOnAwake = false;
                sfxSource.loop = false;
                sfxSource.spatialBlend = 0f;
            }

            if (musicSource != null)
            {
                musicSource.playOnAwake = false;
                musicSource.loop = true;
                musicSource.spatialBlend = 0f;
            }
        }

        private void ApplyMusicChannelState()
        {
            if (musicSource == null)
            {
                return;
            }

            musicSource.mute = !GameSettings.MusicEnabled;
            musicSource.volume = EffectiveMusicVolume;

            if (backgroundMusicClip == null)
            {
                return;
            }

            if (musicSource.clip != backgroundMusicClip)
            {
                musicSource.clip = backgroundMusicClip;
            }

            if (backgroundMusicClip.loadState == AudioDataLoadState.Unloaded)
            {
                backgroundMusicClip.LoadAudioData();
            }

            if (GameSettings.MusicEnabled)
            {
                if (!musicSource.isPlaying)
                {
                    if (_musicPausedBySetting && musicSource.time > 0f)
                    {
                        musicSource.UnPause();
                    }
                    else
                    {
                        musicSource.Play();
                    }
                }

                _musicPausedBySetting = false;
            }
            else if (musicSource.isPlaying)
            {
                musicSource.Pause();
                _musicPausedBySetting = true;
            }
        }

        private void PlaySfxIfAvailable(AudioClip clip, string key, float volumeScale)
        {
            if (!GameSettings.SfxEnabled || sfxSource == null || clip == null)
            {
                return;
            }

            sfxSource.PlayOneShot(clip, Mathf.Clamp01(sfxVolume * volumeScale));
            SfxPlayCount++;
            LastPlayedSfxKey = key;
        }
    }
}
