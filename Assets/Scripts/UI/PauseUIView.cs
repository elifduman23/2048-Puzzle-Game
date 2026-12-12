using System;
using Puzzle2048.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Puzzle2048.UI
{
    /// <summary>
    /// Presentation controller for the Pause overlay panel (Resume, Themes, Restart, Main Menu) with live TR/EN localization.
    /// </summary>
    public sealed class PauseUIView : MonoBehaviour
    {
        [SerializeField] private GameObject rootPanel;
        [SerializeField] private Text titleText;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Text resumeButtonLabel;
        [SerializeField] private Button themesButton;
        [SerializeField] private Text themesButtonLabel;
        [SerializeField] private Button restartButton;
        [SerializeField] private Text restartButtonLabel;
        [SerializeField] private Button mainMenuButton;
        [SerializeField] private Text mainMenuButtonLabel;
        [SerializeField] private Text scoreSummaryText;

        private int _lastScore;
        private int _lastBestScore;

        public event Action OnResumeClicked;
        public event Action OnThemesClicked;
        public event Action OnRestartClicked;
        public event Action OnMainMenuClicked;

        public bool IsVisible => rootPanel != null && rootPanel.activeSelf;
        public Text TitleText => titleText;
        public Button ThemesButton => themesButton;

        private void Awake()
        {
            if (resumeButton != null) resumeButton.onClick.AddListener(HandleResumeClick);
            if (themesButton != null) themesButton.onClick.AddListener(HandleThemesClick);
            if (restartButton != null) restartButton.onClick.AddListener(HandleRestartClick);
            if (mainMenuButton != null) mainMenuButton.onClick.AddListener(HandleMainMenuClick);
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
            if (resumeButton != null) resumeButton.onClick.RemoveListener(HandleResumeClick);
            if (themesButton != null) themesButton.onClick.RemoveListener(HandleThemesClick);
            if (restartButton != null) restartButton.onClick.RemoveListener(HandleRestartClick);
            if (mainMenuButton != null) mainMenuButton.onClick.RemoveListener(HandleMainMenuClick);
        }

        public void SetVisible(bool visible)
        {
            if (rootPanel != null)
            {
                rootPanel.SetActive(visible);
            }
        }

        public void UpdateScore(int score, int bestScore)
        {
            _lastScore = Mathf.Max(0, score);
            _lastBestScore = Mathf.Max(0, bestScore);
            if (scoreSummaryText != null)
            {
                scoreSummaryText.text = LocalizationManager.Format("pause_score_summary", _lastScore, _lastBestScore);
            }
        }

        public void ApplyLocalization()
        {
            if (titleText != null) titleText.text = LocalizationManager.Get("pause_title");
            if (resumeButtonLabel != null) resumeButtonLabel.text = LocalizationManager.Get("pause_resume");
            if (themesButtonLabel != null) themesButtonLabel.text = LocalizationManager.Get("pause_themes");
            if (restartButtonLabel != null) restartButtonLabel.text = LocalizationManager.Get("pause_restart");
            if (mainMenuButtonLabel != null) mainMenuButtonLabel.text = LocalizationManager.Get("pause_main_menu");
            if (scoreSummaryText != null) scoreSummaryText.text = LocalizationManager.Format("pause_score_summary", _lastScore, _lastBestScore);
        }

        public bool HasValidReferences()
        {
            return rootPanel != null
                && resumeButton != null
                && themesButton != null
                && restartButton != null
                && mainMenuButton != null
                && scoreSummaryText != null;
        }

        public void SetReferences(
            GameObject root,
            Button resume,
            Button restart,
            Button mainMenu,
            Text scoreSummary,
            Button themes = null,
            Text title = null,
            Text resumeLbl = null,
            Text themesLbl = null,
            Text restartLbl = null,
            Text mainMenuLbl = null)
        {
            rootPanel = root;
            resumeButton = resume;
            themesButton = themes;
            restartButton = restart;
            mainMenuButton = mainMenu;
            scoreSummaryText = scoreSummary;
            titleText = title;
            resumeButtonLabel = resumeLbl;
            themesButtonLabel = themesLbl;
            restartButtonLabel = restartLbl;
            mainMenuButtonLabel = mainMenuLbl;
        }

        public void TriggerResumeForTest() => HandleResumeClick();
        public void TriggerThemesForTest() => HandleThemesClick();
        public void TriggerRestartForTest() => HandleRestartClick();
        public void TriggerMainMenuForTest() => HandleMainMenuClick();

        private void HandleLanguageChanged(AppLanguage _) => ApplyLocalization();
        private void HandleResumeClick() => OnResumeClicked?.Invoke();
        private void HandleThemesClick() => OnThemesClicked?.Invoke();
        private void HandleRestartClick() => OnRestartClicked?.Invoke();
        private void HandleMainMenuClick() => OnMainMenuClicked?.Invoke();
    }
}
