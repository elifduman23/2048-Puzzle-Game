using Puzzle2048.Core;
using UnityEngine;

namespace Puzzle2048.Audio
{
    /// <summary>
    /// Audio and haptic feedback integration hooks driven by GameSettings.
    /// AudioClip slots remain optional until AI-generated SFX/music assets are imported.
    /// </summary>
    public sealed class AudioFeedbackHook : MonoBehaviour
    {
        [Header("Optional Audio Sources (Wired When Audio Assets Are Added)")]
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioSource musicSource;

        [Header("Optional Audio Clips (Pending Future Asset Production)")]
        [SerializeField] private AudioClip moveClip;
        [SerializeField] private AudioClip mergeClip;
        [SerializeField] private AudioClip victoryClip;
        [SerializeField] private AudioClip gameOverClip;
        [SerializeField] private AudioClip buttonClickClip;
        [SerializeField] private AudioClip backgroundMusicClip;

        public bool HasAnyAudioClips =>
            moveClip != null
            || mergeClip != null
            || victoryClip != null
            || gameOverClip != null
            || buttonClickClip != null
            || backgroundMusicClip != null;

        private void OnEnable()
        {
            GameSettings.OnSettingsChanged += ApplySettings;
            ApplySettings();
        }

        private void OnDisable()
        {
            GameSettings.OnSettingsChanged -= ApplySettings;
        }

        public void ApplySettings()
        {
            if (sfxSource != null)
            {
                sfxSource.mute = !GameSettings.SfxEnabled;
            }

            if (musicSource != null)
            {
                musicSource.mute = !GameSettings.MusicEnabled;
                if (backgroundMusicClip != null)
                {
                    if (GameSettings.MusicEnabled && !musicSource.isPlaying)
                    {
                        musicSource.clip = backgroundMusicClip;
                        musicSource.loop = true;
                        musicSource.Play();
                    }
                    else if (!GameSettings.MusicEnabled && musicSource.isPlaying)
                    {
                        musicSource.Pause();
                    }
                }
            }
        }

        public void NotifyMove(MoveResult result)
        {
            if (!result.Moved)
            {
                return;
            }

            if (result.WonThisMove)
            {
                PlaySfxIfAvailable(victoryClip);
                TriggerHapticIfSupported();
                return;
            }

            if (result.IsGameOver)
            {
                PlaySfxIfAvailable(gameOverClip);
                TriggerHapticIfSupported();
                return;
            }

            if (result.ScoreGained > 0)
            {
                PlaySfxIfAvailable(mergeClip);
                TriggerHapticIfSupported();
            }
            else
            {
                PlaySfxIfAvailable(moveClip);
            }
        }

        public void NotifyButtonClick()
        {
            PlaySfxIfAvailable(buttonClickClip);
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

        private void PlaySfxIfAvailable(AudioClip clip)
        {
            if (!GameSettings.SfxEnabled || sfxSource == null || clip == null)
            {
                return;
            }

            sfxSource.PlayOneShot(clip);
        }
    }
}
