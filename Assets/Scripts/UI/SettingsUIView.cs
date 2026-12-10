using System;
using Puzzle2048.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Puzzle2048.UI
{
    /// <summary>
    /// Presentation controller for the Settings panel (SFX, Music, Vibration toggles, Board Size 3x3/4x4/5x5 selector, Back button).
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

        [Header("Board Size Selector (3x3 / 4x4 / 5x5)")]
        [SerializeField] private Button size3Button;
        [SerializeField] private Button size4Button;
        [SerializeField] private Button size5Button;
        [SerializeField] private Image size3Bg;
        [SerializeField] private Image size4Bg;
        [SerializeField] private Image size5Bg;
        [SerializeField] private Text size3Label;
        [SerializeField] private Text size4Label;
        [SerializeField] private Text size5Label;

        [SerializeField] private Button backButton;

        public event Action OnSfxToggleClicked;
        public event Action OnMusicToggleClicked;
        public event Action OnVibrationToggleClicked;
        public event Action<int> OnBoardSizeSelected;
        public event Action OnBackClicked;

        public bool IsVisible => rootPanel != null && rootPanel.activeSelf;
        public int SelectedBoardSize { get; private set; } = BoardModel.GridSize;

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

            if (size3Button != null)
            {
                size3Button.onClick.AddListener(HandleSize3Click);
            }

            if (size4Button != null)
            {
                size4Button.onClick.AddListener(HandleSize4Click);
            }

            if (size5Button != null)
            {
                size5Button.onClick.AddListener(HandleSize5Click);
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

            if (size3Button != null)
            {
                size3Button.onClick.RemoveListener(HandleSize3Click);
            }

            if (size4Button != null)
            {
                size4Button.onClick.RemoveListener(HandleSize4Click);
            }

            if (size5Button != null)
            {
                size5Button.onClick.RemoveListener(HandleSize5Click);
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
            Render(sfxEnabled, musicEnabled, vibrationEnabled, GameSettings.BoardSize);
        }

        public void Render(bool sfxEnabled, bool musicEnabled, bool vibrationEnabled, int boardSize)
        {
            ApplyToggleVisual(sfxEnabled, sfxStatusText, sfxTrackImage, sfxKnobRect);
            ApplyToggleVisual(musicEnabled, musicStatusText, musicTrackImage, musicKnobRect);
            ApplyToggleVisual(vibrationEnabled, vibrationStatusText, vibrationTrackImage, vibrationKnobRect);

            SelectedBoardSize = BoardModel.NormalizeBoardSize(boardSize);
            ApplySizeButtonStyle(SelectedBoardSize == 3, size3Bg, size3Label);
            ApplySizeButtonStyle(SelectedBoardSize == 4, size4Bg, size4Label);
            ApplySizeButtonStyle(SelectedBoardSize == 5, size5Bg, size5Label);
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
                && size3Button != null
                && size4Button != null
                && size5Button != null
                && backButton != null;
        }

        public void SetReferences(
            GameObject root,
            Button sfxBtn, Text sfxStatus, Image sfxTrack, RectTransform sfxKnob,
            Button musicBtn, Text musicStatus, Image musicTrack, RectTransform musicKnob,
            Button vibBtn, Text vibStatus, Image vibTrack, RectTransform vibKnob,
            Button back,
            Button s3Btn = null, Image s3Bg = null, Text s3Lbl = null,
            Button s4Btn = null, Image s4Bg = null, Text s4Lbl = null,
            Button s5Btn = null, Image s5Bg = null, Text s5Lbl = null)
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
            size3Button = s3Btn;
            size3Bg = s3Bg;
            size3Label = s3Lbl;
            size4Button = s4Btn;
            size4Bg = s4Bg;
            size4Label = s4Lbl;
            size5Button = s5Btn;
            size5Bg = s5Bg;
            size5Label = s5Lbl;
            backButton = back;
        }

        public void TriggerSfxToggleForTest() => HandleSfxClick();
        public void TriggerMusicToggleForTest() => HandleMusicClick();
        public void TriggerVibrationToggleForTest() => HandleVibrationClick();
        public void TriggerBoardSizeForTest(int size) => OnBoardSizeSelected?.Invoke(BoardModel.NormalizeBoardSize(size));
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

        private static void ApplySizeButtonStyle(bool selected, Image bg, Text label)
        {
            if (bg != null)
            {
                bg.color = selected ? UIThemePalette.AccentGold : UIThemePalette.ElevatedSurface;
            }

            if (label != null)
            {
                label.color = selected ? UIThemePalette.TextOnGold : UIThemePalette.TextPrimary;
            }
        }

        private void HandleSfxClick() => OnSfxToggleClicked?.Invoke();
        private void HandleMusicClick() => OnMusicToggleClicked?.Invoke();
        private void HandleVibrationClick() => OnVibrationToggleClicked?.Invoke();
        private void HandleSize3Click() => OnBoardSizeSelected?.Invoke(3);
        private void HandleSize4Click() => OnBoardSizeSelected?.Invoke(4);
        private void HandleSize5Click() => OnBoardSizeSelected?.Invoke(5);
        private void HandleBackClick() => OnBackClicked?.Invoke();
    }
}
