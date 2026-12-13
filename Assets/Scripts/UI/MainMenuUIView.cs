using System;
using Puzzle2048.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Puzzle2048.UI
{
    /// <summary>
    /// Presentation controller for the Premium Dark Theme Main Menu screen (2048: Duman).
    /// Supports quick board size selection (3x3, 4x4, 5x5) and live TR/EN localization.
    /// </summary>
    public sealed class MainMenuUIView : MonoBehaviour
    {
        [SerializeField] private GameObject rootPanel;
        [SerializeField] private Image logoImage;
        [SerializeField] private Button playButton;
        [SerializeField] private Button howToPlayButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private Text bestScoreText;

        [Header("Localized Labels")]
        [SerializeField] private Text subtitleText;
        [SerializeField] private Text boardSizeTitleText;
        [SerializeField] private Text playButtonLabel;
        [SerializeField] private Text howToPlayButtonLabel;
        [SerializeField] private Text settingsButtonLabel;
        [SerializeField] private Text quitButtonLabel;
        [SerializeField] private Text footerText;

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

        private int _lastBestScore;

        public event Action OnPlayClicked;
        public event Action OnHowToPlayClicked;
        public event Action OnSettingsClicked;
        public event Action OnQuitClicked;
        public event Action<int> OnBoardSizeSelected;

        public bool IsVisible => rootPanel != null && rootPanel.activeSelf;
        public Image LogoImage => logoImage;
        public Button PlayButton => playButton;
        public Button HowToPlayButton => howToPlayButton;
        public Button SettingsButton => settingsButton;
        public Button QuitButton => quitButton;
        public Button Size3Button => size3Button;
        public Button Size4Button => size4Button;
        public Button Size5Button => size5Button;
        public Text BestScoreText => bestScoreText;
        public int SelectedBoardSize { get; private set; } = BoardModel.GridSize;

        private void Awake()
        {
            if (playButton != null) playButton.onClick.AddListener(HandlePlayClick);
            if (howToPlayButton != null) howToPlayButton.onClick.AddListener(HandleHowToPlayClick);
            if (settingsButton != null) settingsButton.onClick.AddListener(HandleSettingsClick);
            if (quitButton != null) quitButton.onClick.AddListener(HandleQuitClick);
            if (size3Button != null) size3Button.onClick.AddListener(HandleSize3Click);
            if (size4Button != null) size4Button.onClick.AddListener(HandleSize4Click);
            if (size5Button != null) size5Button.onClick.AddListener(HandleSize5Click);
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
            if (playButton != null) playButton.onClick.RemoveListener(HandlePlayClick);
            if (howToPlayButton != null) howToPlayButton.onClick.RemoveListener(HandleHowToPlayClick);
            if (settingsButton != null) settingsButton.onClick.RemoveListener(HandleSettingsClick);
            if (quitButton != null) quitButton.onClick.RemoveListener(HandleQuitClick);
            if (size3Button != null) size3Button.onClick.RemoveListener(HandleSize3Click);
            if (size4Button != null) size4Button.onClick.RemoveListener(HandleSize4Click);
            if (size5Button != null) size5Button.onClick.RemoveListener(HandleSize5Click);
        }

        public void SetVisible(bool visible)
        {
            if (rootPanel != null)
            {
                rootPanel.SetActive(visible);
            }
        }

        public void UpdateBestScore(int bestScore)
        {
            _lastBestScore = Mathf.Max(0, bestScore);
            if (bestScoreText != null)
            {
                bestScoreText.text = LocalizationManager.Format("menu_best_score", _lastBestScore);
            }
        }

        public void UpdateBoardSize(int boardSize)
        {
            SelectedBoardSize = BoardModel.NormalizeBoardSize(boardSize);
            ApplySizeButtonStyle(SelectedBoardSize == 3, size3Bg, size3Label);
            ApplySizeButtonStyle(SelectedBoardSize == 4, size4Bg, size4Label);
            ApplySizeButtonStyle(SelectedBoardSize == 5, size5Bg, size5Label);
        }

        public void ApplyLocalization()
        {
            if (subtitleText != null) subtitleText.text = LocalizationManager.Get("brand_subtitle");
            if (boardSizeTitleText != null) boardSizeTitleText.text = LocalizationManager.Get("menu_board_size");
            if (playButtonLabel != null) playButtonLabel.text = LocalizationManager.Get("menu_play");
            if (howToPlayButtonLabel != null) howToPlayButtonLabel.text = LocalizationManager.Get("menu_how_to_play");
            if (settingsButtonLabel != null) settingsButtonLabel.text = LocalizationManager.Get("menu_settings");
            if (quitButtonLabel != null) quitButtonLabel.text = LocalizationManager.Get("menu_quit");
            if (footerText != null) footerText.text = LocalizationManager.Get("menu_footer");
            if (bestScoreText != null) bestScoreText.text = LocalizationManager.Format("menu_best_score", _lastBestScore);
        }

        public bool HasValidReferences()
        {
            return rootPanel != null
                && logoImage != null
                && logoImage.sprite != null
                && logoImage.preserveAspect
                && playButton != null
                && howToPlayButton != null
                && settingsButton != null
                && quitButton != null
                && bestScoreText != null
                && size3Button != null
                && size4Button != null
                && size5Button != null;
        }

        public void SetReferences(
            GameObject root,
            Image logo,
            Button play,
            Button settings,
            Text bestScore,
            Button quit = null,
            Button s3Btn = null, Image s3Bg = null, Text s3Lbl = null,
            Button s4Btn = null, Image s4Bg = null, Text s4Lbl = null,
            Button s5Btn = null, Image s5Bg = null, Text s5Lbl = null,
            Text subTxt = null,
            Text sizeTitleTxt = null,
            Text playLbl = null,
            Text settingsLbl = null,
            Text quitLbl = null,
            Text footerLbl = null,
            Button howToPlay = null,
            Text howToPlayLbl = null)
        {
            rootPanel = root;
            logoImage = logo;
            playButton = play;
            howToPlayButton = howToPlay;
            settingsButton = settings;
            bestScoreText = bestScore;
            quitButton = quit;
            size3Button = s3Btn; size3Bg = s3Bg; size3Label = s3Lbl;
            size4Button = s4Btn; size4Bg = s4Bg; size4Label = s4Lbl;
            size5Button = s5Btn; size5Bg = s5Bg; size5Label = s5Lbl;
            subtitleText = subTxt;
            boardSizeTitleText = sizeTitleTxt;
            playButtonLabel = playLbl;
            howToPlayButtonLabel = howToPlayLbl;
            settingsButtonLabel = settingsLbl;
            quitButtonLabel = quitLbl;
            footerText = footerLbl;
        }

        public void TriggerPlayForTest() => HandlePlayClick();
        public void TriggerHowToPlayForTest() => HandleHowToPlayClick();
        public void TriggerSettingsForTest() => HandleSettingsClick();
        public void TriggerQuitForTest() => HandleQuitClick();
        public void TriggerBoardSizeForTest(int size) => OnBoardSizeSelected?.Invoke(BoardModel.NormalizeBoardSize(size));

        private static void ApplySizeButtonStyle(bool selected, Image bg, Text label)
        {
            if (bg != null) bg.color = selected ? UIThemePalette.AccentGold : UIThemePalette.ElevatedSurface;
            if (label != null) label.color = selected ? UIThemePalette.TextOnGold : UIThemePalette.TextPrimary;
        }

        private void HandleLanguageChanged(AppLanguage _) => ApplyLocalization();
        private void HandlePlayClick() => OnPlayClicked?.Invoke();
        private void HandleHowToPlayClick() => OnHowToPlayClicked?.Invoke();
        private void HandleSettingsClick() => OnSettingsClicked?.Invoke();
        private void HandleQuitClick() => OnQuitClicked?.Invoke();
        private void HandleSize3Click() => OnBoardSizeSelected?.Invoke(3);
        private void HandleSize4Click() => OnBoardSizeSelected?.Invoke(4);
        private void HandleSize5Click() => OnBoardSizeSelected?.Invoke(5);
    }
}
