using System;
using UnityEngine;
using UnityEngine.UI;

namespace Puzzle2048.UI
{
    /// <summary>
    /// Presentation controller for the Premium Dark Theme Main Menu screen (2048: Duman).
    /// </summary>
    public sealed class MainMenuUIView : MonoBehaviour
    {
        [SerializeField] private GameObject rootPanel;
        [SerializeField] private Image logoImage;
        [SerializeField] private Button playButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private Text bestScoreText;

        public event Action OnPlayClicked;
        public event Action OnSettingsClicked;
        public event Action OnQuitClicked;

        public bool IsVisible => rootPanel != null && rootPanel.activeSelf;
        public Image LogoImage => logoImage;
        public Button QuitButton => quitButton;

        private void Awake()
        {
            if (playButton != null)
            {
                playButton.onClick.AddListener(HandlePlayClick);
            }

            if (settingsButton != null)
            {
                settingsButton.onClick.AddListener(HandleSettingsClick);
            }

            if (quitButton != null)
            {
                quitButton.onClick.AddListener(HandleQuitClick);
            }
        }

        private void OnDestroy()
        {
            if (playButton != null)
            {
                playButton.onClick.RemoveListener(HandlePlayClick);
            }

            if (settingsButton != null)
            {
                settingsButton.onClick.RemoveListener(HandleSettingsClick);
            }

            if (quitButton != null)
            {
                quitButton.onClick.RemoveListener(HandleQuitClick);
            }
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
            if (bestScoreText != null)
            {
                bestScoreText.text = $"EN YÜKSEK SKOR: {Mathf.Max(0, bestScore)}";
            }
        }

        public bool HasValidReferences()
        {
            return rootPanel != null
                && logoImage != null
                && logoImage.sprite != null
                && logoImage.preserveAspect
                && playButton != null
                && settingsButton != null
                && quitButton != null
                && bestScoreText != null;
        }

        public void SetReferences(GameObject root, Image logo, Button play, Button settings, Text bestScore, Button quit = null)
        {
            rootPanel = root;
            logoImage = logo;
            playButton = play;
            settingsButton = settings;
            bestScoreText = bestScore;
            quitButton = quit;
        }

        public void TriggerPlayForTest()
        {
            HandlePlayClick();
        }

        public void TriggerSettingsForTest()
        {
            HandleSettingsClick();
        }

        public void TriggerQuitForTest()
        {
            HandleQuitClick();
        }

        private void HandlePlayClick()
        {
            OnPlayClicked?.Invoke();
        }

        private void HandleSettingsClick()
        {
            OnSettingsClicked?.Invoke();
        }

        private void HandleQuitClick()
        {
            OnQuitClicked?.Invoke();
        }
    }
}
