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

        private bool _isPaused;
        private bool _musicPausedBySetting;
        private float _lastMergeSfxUnscaledTime = -10f;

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

#if UNITY_ANDROID && !UNITY_EDITOR
            Handheld.Vibrate();
#endif
        }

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
