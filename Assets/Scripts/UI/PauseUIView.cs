using System;
using UnityEngine;
using UnityEngine.UI;

namespace Puzzle2048.UI
{
    /// <summary>
    /// Presentation controller for the Pause overlay panel (Resume, Restart, Main Menu).
    /// </summary>
    public sealed class PauseUIView : MonoBehaviour
    {
        [SerializeField] private GameObject rootPanel;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button mainMenuButton;
        [SerializeField] private Text scoreSummaryText;

        public event Action OnResumeClicked;
        public event Action OnRestartClicked;
        public event Action OnMainMenuClicked;

        public bool IsVisible => rootPanel != null && rootPanel.activeSelf;

        private void Awake()
        {
            if (resumeButton != null)
            {
                resumeButton.onClick.AddListener(HandleResumeClick);
            }

            if (restartButton != null)
            {
                restartButton.onClick.AddListener(HandleRestartClick);
            }

            if (mainMenuButton != null)
            {
                mainMenuButton.onClick.AddListener(HandleMainMenuClick);
            }
        }

        private void OnDestroy()
        {
            if (resumeButton != null)
            {
                resumeButton.onClick.RemoveListener(HandleResumeClick);
            }

            if (restartButton != null)
            {
                restartButton.onClick.RemoveListener(HandleRestartClick);
            }

            if (mainMenuButton != null)
            {
                mainMenuButton.onClick.RemoveListener(HandleMainMenuClick);
            }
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
            if (scoreSummaryText != null)
            {
                scoreSummaryText.text = $"Skor: {Mathf.Max(0, score)}   •   En İyi: {Mathf.Max(0, bestScore)}";
            }
        }

        public bool HasValidReferences()
        {
            return rootPanel != null
                && resumeButton != null
                && restartButton != null
                && mainMenuButton != null
                && scoreSummaryText != null;
        }

        public void SetReferences(GameObject root, Button resume, Button restart, Button mainMenu, Text scoreSummary)
        {
            rootPanel = root;
            resumeButton = resume;
            restartButton = restart;
            mainMenuButton = mainMenu;
            scoreSummaryText = scoreSummary;
        }

        public void TriggerResumeForTest() => HandleResumeClick();
        public void TriggerRestartForTest() => HandleRestartClick();
        public void TriggerMainMenuForTest() => HandleMainMenuClick();

        private void HandleResumeClick() => OnResumeClicked?.Invoke();
        private void HandleRestartClick() => OnRestartClicked?.Invoke();
        private void HandleMainMenuClick() => OnMainMenuClicked?.Invoke();
    }
}
