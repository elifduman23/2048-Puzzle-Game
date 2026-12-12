using System;
using Puzzle2048.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Puzzle2048.UI
{
    /// <summary>
    /// Presentation controller for the Settings panel:
    /// SFX, Music, Vibration, Board Size (3x3/4x4/5x5), Language (TR/EN), Themes trigger, and Back button.
    /// </summary>
    public sealed class SettingsUIView : MonoBehaviour
    {
        private const float KnobOffsetX = 32f;

        [SerializeField] private GameObject rootPanel;

        [Header("Localized Headers & Row Titles")]
        [SerializeField] private Text titleText;
        [SerializeField] private Text subtitleText;
        [SerializeField] private Text sfxTitleText;
        [SerializeField] private Text sfxSubtitleText;
        [SerializeField] private Text musicTitleText;
        [SerializeField] private Text musicSubtitleText;
        [SerializeField] private Text vibrationTitleText;
        [SerializeField] private Text vibrationSubtitleText;
        [SerializeField] private Text boardSizeTitleText;
        [SerializeField] private Text boardSizeSubtitleText;
        [SerializeField] private Text languageTitleText;
        [SerializeField] private Text languageSubtitleText;
        [SerializeField] private Text themeTitleText;
        [SerializeField] private Text themeSubtitleText;
        [SerializeField] private Text themeButtonLabel;
        [SerializeField] private Text audioNoteText;
        [SerializeField] private Text backButtonLabel;

        [Header("Audio & Haptic Toggles")]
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

        [Header("Language Selector (TR / EN)")]
        [SerializeField] private Button languageTrButton;
        [SerializeField] private Button languageEnButton;
        [SerializeField] private Image languageTrBg;
        [SerializeField] private Image languageEnBg;
        [SerializeField] private Text languageTrLabel;
        [SerializeField] private Text languageEnLabel;

        [Header("Theme Selection Row")]
        [SerializeField] private Button openThemesButton;

        [SerializeField] private Button backButton;

        private bool _lastSfx = true;
        private bool _lastMusic = true;
        private bool _lastVibration = true;

        public event Action OnSfxToggleClicked;
        public event Action OnMusicToggleClicked;
        public event Action OnVibrationToggleClicked;
        public event Action<int> OnBoardSizeSelected;
        public event Action<AppLanguage> OnLanguageSelected;
        public event Action OnThemesClicked;
        public event Action OnBackClicked;

        public bool IsVisible => rootPanel != null && rootPanel.activeSelf;
        public int SelectedBoardSize { get; private set; } = BoardModel.GridSize;
        public AppLanguage SelectedLanguage { get; private set; } = AppLanguage.Turkish;
        public GameThemeId SelectedTheme { get; private set; } = GameThemeId.Duman;
        public Text TitleText => titleText;
        public Button LanguageTrButton => languageTrButton;
        public Button LanguageEnButton => languageEnButton;
        public Button OpenThemesButton => openThemesButton;

        private void Awake()
        {
            if (sfxToggleButton != null) sfxToggleButton.onClick.AddListener(HandleSfxClick);
            if (musicToggleButton != null) musicToggleButton.onClick.AddListener(HandleMusicClick);
            if (vibrationToggleButton != null) vibrationToggleButton.onClick.AddListener(HandleVibrationClick);
            if (size3Button != null) size3Button.onClick.AddListener(HandleSize3Click);
            if (size4Button != null) size4Button.onClick.AddListener(HandleSize4Click);
            if (size5Button != null) size5Button.onClick.AddListener(HandleSize5Click);
            if (languageTrButton != null) languageTrButton.onClick.AddListener(HandleLangTrClick);
            if (languageEnButton != null) languageEnButton.onClick.AddListener(HandleLangEnClick);
            if (openThemesButton != null) openThemesButton.onClick.AddListener(HandleThemesClick);
            if (backButton != null) backButton.onClick.AddListener(HandleBackClick);
        }

        private void OnEnable()
        {
            LocalizationManager.OnLanguageChanged += HandleLanguageChanged;
            ApplyLocalization();
        }

        private void OnDisable()
        {
            LocalizationManager.OnLanguageChanged -= HandleLanguageChanged;
        }

        private void OnDestroy()
        {
            if (sfxToggleButton != null) sfxToggleButton.onClick.RemoveListener(HandleSfxClick);
            if (musicToggleButton != null) musicToggleButton.onClick.RemoveListener(HandleMusicClick);
            if (vibrationToggleButton != null) vibrationToggleButton.onClick.RemoveListener(HandleVibrationClick);
            if (size3Button != null) size3Button.onClick.RemoveListener(HandleSize3Click);
            if (size4Button != null) size4Button.onClick.RemoveListener(HandleSize4Click);
            if (size5Button != null) size5Button.onClick.RemoveListener(HandleSize5Click);
            if (languageTrButton != null) languageTrButton.onClick.RemoveListener(HandleLangTrClick);
            if (languageEnButton != null) languageEnButton.onClick.RemoveListener(HandleLangEnClick);
            if (openThemesButton != null) openThemesButton.onClick.RemoveListener(HandleThemesClick);
            if (backButton != null) backButton.onClick.RemoveListener(HandleBackClick);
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
            Render(sfxEnabled, musicEnabled, vibrationEnabled, GameSettings.BoardSize, GameSettings.Language, GameSettings.Theme);
        }

        public void Render(bool sfxEnabled, bool musicEnabled, bool vibrationEnabled, int boardSize)
        {
            Render(sfxEnabled, musicEnabled, vibrationEnabled, boardSize, GameSettings.Language, GameSettings.Theme);
        }

        public void Render(
            bool sfxEnabled,
            bool musicEnabled,
            bool vibrationEnabled,
            int boardSize,
            AppLanguage language,
            GameThemeId themeId)
        {
            _lastSfx = sfxEnabled;
            _lastMusic = musicEnabled;
            _lastVibration = vibrationEnabled;
            SelectedBoardSize = BoardModel.NormalizeBoardSize(boardSize);
            SelectedLanguage = language;
            SelectedTheme = themeId;

            ApplyLocalization();

            ApplyToggleVisual(sfxEnabled, sfxStatusText, sfxTrackImage, sfxKnobRect);
            ApplyToggleVisual(musicEnabled, musicStatusText, musicTrackImage, musicKnobRect);
            ApplyToggleVisual(vibrationEnabled, vibrationStatusText, vibrationTrackImage, vibrationKnobRect);

            ApplyPillStyle(SelectedBoardSize == 3, size3Bg, size3Label);
            ApplyPillStyle(SelectedBoardSize == 4, size4Bg, size4Label);
            ApplyPillStyle(SelectedBoardSize == 5, size5Bg, size5Label);

            ApplyPillStyle(SelectedLanguage == AppLanguage.Turkish, languageTrBg, languageTrLabel);
            ApplyPillStyle(SelectedLanguage == AppLanguage.English, languageEnBg, languageEnLabel);
        }

        public void ApplyLocalization()
        {
            if (titleText != null) titleText.text = LocalizationManager.Get("settings_title");
            if (subtitleText != null) subtitleText.text = LocalizationManager.Get("settings_subtitle");
            if (sfxTitleText != null) sfxTitleText.text = LocalizationManager.Get("settings_sfx_title");
            if (sfxSubtitleText != null) sfxSubtitleText.text = LocalizationManager.Get("settings_sfx_sub");
            if (musicTitleText != null) musicTitleText.text = LocalizationManager.Get("settings_music_title");
            if (musicSubtitleText != null) musicSubtitleText.text = LocalizationManager.Get("settings_music_sub");
            if (vibrationTitleText != null) vibrationTitleText.text = LocalizationManager.Get("settings_vib_title");
            if (vibrationSubtitleText != null) vibrationSubtitleText.text = LocalizationManager.Get("settings_vib_sub");
            if (boardSizeTitleText != null) boardSizeTitleText.text = LocalizationManager.Get("settings_board_size_title");
            if (boardSizeSubtitleText != null) boardSizeSubtitleText.text = LocalizationManager.Get("settings_board_size_sub");
            if (languageTitleText != null) languageTitleText.text = LocalizationManager.Get("settings_lang_title");
            if (languageSubtitleText != null) languageSubtitleText.text = LocalizationManager.Get("settings_lang_sub");
            if (themeTitleText != null) themeTitleText.text = LocalizationManager.Get("settings_theme_title");
            if (themeSubtitleText != null)
            {
                ThemePalette activePal = ThemePalette.Get(SelectedTheme);
                themeSubtitleText.text = LocalizationManager.Get(activePal.NameKey);
            }
            if (themeButtonLabel != null) themeButtonLabel.text = LocalizationManager.Get("settings_theme_btn");
            if (audioNoteText != null) audioNoteText.text = LocalizationManager.Get("settings_note");
            if (backButtonLabel != null) backButtonLabel.text = LocalizationManager.Get("settings_back");

            ApplyToggleVisual(_lastSfx, sfxStatusText, sfxTrackImage, sfxKnobRect);
            ApplyToggleVisual(_lastMusic, musicStatusText, musicTrackImage, musicKnobRect);
            ApplyToggleVisual(_lastVibration, vibrationStatusText, vibrationTrackImage, vibrationKnobRect);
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
                && languageTrButton != null
                && languageEnButton != null
                && openThemesButton != null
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
            Button s5Btn = null, Image s5Bg = null, Text s5Lbl = null,
            Button langTrBtn = null, Image langTrBg = null, Text langTrLbl = null,
            Button langEnBtn = null, Image langEnBg = null, Text langEnLbl = null,
            Button themesBtn = null, Text themesBtnLbl = null)
        {
            rootPanel = root;
            sfxToggleButton = sfxBtn; sfxStatusText = sfxStatus; sfxTrackImage = sfxTrack; sfxKnobRect = sfxKnob;
            musicToggleButton = musicBtn; musicStatusText = musicStatus; musicTrackImage = musicTrack; musicKnobRect = musicKnob;
            vibrationToggleButton = vibBtn; vibrationStatusText = vibStatus; vibrationTrackImage = vibTrack; vibrationKnobRect = vibKnob;
            size3Button = s3Btn; size3Bg = s3Bg; size3Label = s3Lbl;
            size4Button = s4Btn; size4Bg = s4Bg; size4Label = s4Lbl;
            size5Button = s5Btn; size5Bg = s5Bg; size5Label = s5Lbl;
            languageTrButton = langTrBtn; languageTrBg = langTrBg; languageTrLabel = langTrLbl;
            languageEnButton = langEnBtn; languageEnBg = langEnBg; languageEnLabel = langEnLbl;
            openThemesButton = themesBtn; themeButtonLabel = themesBtnLbl;
            backButton = back;
        }

        public void SetLocalizedLabelReferences(
            Text title, Text subtitle,
            Text sfxTitle, Text sfxSub,
            Text musicTitle, Text musicSub,
            Text vibTitle, Text vibSub,
            Text sizeTitle, Text sizeSub,
            Text langTitle, Text langSub,
            Text themeTitle, Text themeSub,
            Text noteTxt, Text backLbl)
        {
            titleText = title; subtitleText = subtitle;
            sfxTitleText = sfxTitle; sfxSubtitleText = sfxSub;
            musicTitleText = musicTitle; musicSubtitleText = musicSub;
            vibrationTitleText = vibTitle; vibrationSubtitleText = vibSub;
            boardSizeTitleText = sizeTitle; boardSizeSubtitleText = sizeSub;
            languageTitleText = langTitle; languageSubtitleText = langSub;
            themeTitleText = themeTitle; themeSubtitleText = themeSub;
            audioNoteText = noteTxt; backButtonLabel = backLbl;
        }

        public void TriggerSfxToggleForTest() => HandleSfxClick();
        public void TriggerMusicToggleForTest() => HandleMusicClick();
        public void TriggerVibrationToggleForTest() => HandleVibrationClick();
        public void TriggerBoardSizeForTest(int size) => OnBoardSizeSelected?.Invoke(BoardModel.NormalizeBoardSize(size));
        public void TriggerLanguageForTest(AppLanguage lang) => OnLanguageSelected?.Invoke(lang);
        public void TriggerThemesForTest() => HandleThemesClick();
        public void TriggerBackForTest() => HandleBackClick();

        private static void ApplyToggleVisual(bool enabled, Text statusLabel, Image trackImage, RectTransform knobRect)
        {
            if (statusLabel != null)
            {
                statusLabel.text = enabled ? LocalizationManager.Get("toggle_on") : LocalizationManager.Get("toggle_off");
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

        private static void ApplyPillStyle(bool selected, Image bg, Text label)
        {
            if (bg != null) bg.color = selected ? UIThemePalette.AccentGold : UIThemePalette.CardSurface;
            if (label != null) label.color = selected ? UIThemePalette.TextOnGold : UIThemePalette.TextPrimary;
        }

        private void HandleLanguageChanged(AppLanguage _) => ApplyLocalization();
        private void HandleSfxClick() => OnSfxToggleClicked?.Invoke();
        private void HandleMusicClick() => OnMusicToggleClicked?.Invoke();
        private void HandleVibrationClick() => OnVibrationToggleClicked?.Invoke();
        private void HandleSize3Click() => OnBoardSizeSelected?.Invoke(3);
        private void HandleSize4Click() => OnBoardSizeSelected?.Invoke(4);
        private void HandleSize5Click() => OnBoardSizeSelected?.Invoke(5);
        private void HandleLangTrClick() => OnLanguageSelected?.Invoke(AppLanguage.Turkish);
        private void HandleLangEnClick() => OnLanguageSelected?.Invoke(AppLanguage.English);
        private void HandleThemesClick() => OnThemesClicked?.Invoke();
        private void HandleBackClick() => OnBackClicked?.Invoke();
    }
}
