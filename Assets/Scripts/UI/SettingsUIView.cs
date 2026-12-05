using System;
using UnityEngine;
using UnityEngine.UI;

namespace Puzzle2048.UI
{
    /// <summary>
    /// Presentation controller for the Settings panel (SFX, Music, Vibration toggles + Back button).
    /// </summary>
    public sealed class SettingsUIView : MonoBehaviour
    {
        private const float KnobOffsetX = 32f;

        [SerializeField] private GameObject rootPanel;
        [SerializeField] private Button sfxToggleButton;
        [SerializeField] private Text sfxStatusText;
        [SerializeField] private Image sfxTrackImage;
        [SerializeField] private RectTransform sfxKnobRect;

        [SerializeField] private Button musicToggleButton;
        [SerializeField] private Text musicStatusText;
        [SerializeField] private Image musicTrackImage;
        [SerializeField] private RectTransform musicKnobRect;

        [SerializeField] private Button vibrationToggleButton;
        [SerializeField] private Text vibrationStatusText;
        [SerializeField] private Image vibrationTrackImage;
        [SerializeField] private RectTransform vibrationKnobRect;

        [SerializeField] private Button backButton;

        public event Action OnSfxToggleClicked;
        public event Action OnMusicToggleClicked;
        public event Action OnVibrationToggleClicked;
        public event Action OnBackClicked;

        public bool IsVisible => rootPanel != null && rootPanel.activeSelf;

        private void Awake()
        {
            if (sfxToggleButton != null)
            {
                sfxToggleButton.onClick.AddListener(HandleSfxClick);
            }

            if (musicToggleButton != null)
            {
                musicToggleButton.onClick.AddListener(HandleMusicClick);
            }

            if (vibrationToggleButton != null)
            {
                vibrationToggleButton.onClick.AddListener(HandleVibrationClick);
            }

            if (backButton != null)
            {
                backButton.onClick.AddListener(HandleBackClick);
            }
        }

        private void OnDestroy()
        {
            if (sfxToggleButton != null)
            {
                sfxToggleButton.onClick.RemoveListener(HandleSfxClick);
            }

            if (musicToggleButton != null)
            {
                musicToggleButton.onClick.RemoveListener(HandleMusicClick);
            }

            if (vibrationToggleButton != null)
            {
                vibrationToggleButton.onClick.RemoveListener(HandleVibrationClick);
            }

            if (backButton != null)
            {
                backButton.onClick.RemoveListener(HandleBackClick);
            }
        }

        public void SetVisible(bool visible)
        {
            if (rootPanel != null)
            {
                rootPanel.SetActive(visible);
            }
        }

        public void Render(bool sfxEnabled, bool musicEnabled, bool vibrationEnabled)
        {
            ApplyToggleVisual(sfxEnabled, sfxStatusText, sfxTrackImage, sfxKnobRect);
            ApplyToggleVisual(musicEnabled, musicStatusText, musicTrackImage, musicKnobRect);
            ApplyToggleVisual(vibrationEnabled, vibrationStatusText, vibrationTrackImage, vibrationKnobRect);
        }

        public bool HasValidReferences()
        {
            return rootPanel != null
                && sfxToggleButton != null
                && sfxStatusText != null
                && sfxTrackImage != null
                && sfxKnobRect != null
                && musicToggleButton != null
                && musicStatusText != null
                && musicTrackImage != null
                && musicKnobRect != null
                && vibrationToggleButton != null
                && vibrationStatusText != null
                && vibrationTrackImage != null
                && vibrationKnobRect != null
                && backButton != null;
        }

        public void SetReferences(
            GameObject root,
            Button sfxBtn, Text sfxStatus, Image sfxTrack, RectTransform sfxKnob,
            Button musicBtn, Text musicStatus, Image musicTrack, RectTransform musicKnob,
            Button vibBtn, Text vibStatus, Image vibTrack, RectTransform vibKnob,
            Button back)
        {
            rootPanel = root;
            sfxToggleButton = sfxBtn;
            sfxStatusText = sfxStatus;
            sfxTrackImage = sfxTrack;
            sfxKnobRect = sfxKnob;
            musicToggleButton = musicBtn;
            musicStatusText = musicStatus;
            musicTrackImage = musicTrack;
            musicKnobRect = musicKnob;
            vibrationToggleButton = vibBtn;
            vibrationStatusText = vibStatus;
            vibrationTrackImage = vibTrack;
            vibrationKnobRect = vibKnob;
            backButton = back;
        }

        public void TriggerSfxToggleForTest() => HandleSfxClick();
        public void TriggerMusicToggleForTest() => HandleMusicClick();
        public void TriggerVibrationToggleForTest() => HandleVibrationClick();
        public void TriggerBackForTest() => HandleBackClick();

        private static void ApplyToggleVisual(bool enabled, Text statusLabel, Image trackImage, RectTransform knobRect)
        {
            if (statusLabel != null)
            {
                statusLabel.text = enabled ? "AÇIK" : "KAPALI";
                statusLabel.color = enabled ? UIThemePalette.AccentGoldLight : UIThemePalette.TextSecondary;
            }

            if (trackImage != null)
            {
                trackImage.color = enabled ? UIThemePalette.AccentGold : UIThemePalette.ToggleOffTrack;
            }

            if (knobRect != null)
            {
                knobRect.anchoredPosition = new Vector2(enabled ? KnobOffsetX : -KnobOffsetX, 0f);
            }
        }

        private void HandleSfxClick() => OnSfxToggleClicked?.Invoke();
        private void HandleMusicClick() => OnMusicToggleClicked?.Invoke();
        private void HandleVibrationClick() => OnVibrationToggleClicked?.Invoke();
        private void HandleBackClick() => OnBackClicked?.Invoke();
    }
}
