using System;
using Puzzle2048.Audio;
using Puzzle2048.Input;
using Puzzle2048.UI;
using UnityEngine;

namespace Puzzle2048.Core
{
    public enum AppScreen
    {
        MainMenu,
        Settings,
        Gameplay,
        Paused
    }

    /// <summary>
    /// Coordinates screen transitions across Main Menu, Settings, Gameplay, and Pause,
    /// guaranteeing consistent input locking and Time.timeScale restoration.
    /// </summary>
    [DefaultExecutionOrder(50)]
    public sealed class GameFlowManager : MonoBehaviour
    {
        [SerializeField] private GameController gameController;
        [SerializeField] private InputHandler inputHandler;
        [SerializeField] private AudioFeedbackHook audioFeedbackHook;
        [SerializeField] private MainMenuUIView mainMenuView;
        [SerializeField] private SettingsUIView settingsView;
        [SerializeField] private BoardUIView boardUIView;
        [SerializeField] private PauseUIView pauseView;

        public AppScreen CurrentScreen { get; private set; } = AppScreen.MainMenu;

        public event Action<AppScreen> OnScreenChanged;

        private void Awake()
        {
            GameSettings.Load();
        }

        private void OnEnable()
        {
            SubscribeEvents();
        }

        private void OnDisable()
        {
            UnsubscribeEvents();
        }

        private void Start()
        {
            ShowMainMenu();
        }

        private void OnDestroy()
        {
            Time.timeScale = 1f;
        }

        private void Update()
        {
            if (!UnityEngine.Input.GetKeyDown(KeyCode.Escape))
            {
                return;
            }

            switch (CurrentScreen)
            {
                case AppScreen.Gameplay:
                    PauseGame();
                    break;
                case AppScreen.Paused:
                    ResumeGame();
                    break;
                case AppScreen.Settings:
                    CloseSettings();
                    break;
            }
        }

        public void ShowMainMenu()
        {
            Time.timeScale = 1f;

            if (gameController != null)
            {
                gameController.SetPaused(false);
            }

            if (inputHandler != null)
            {
                inputHandler.SetInputEnabled(false);
            }

            if (pauseView != null)
            {
                pauseView.SetVisible(false);
            }

            if (settingsView != null)
            {
                settingsView.SetVisible(false);
            }

            if (boardUIView != null)
            {
                boardUIView.SnapAnimations(gameController != null ? gameController.Model : null);
                boardUIView.HideStatusOverlays();
                boardUIView.SetVisible(false);
            }

            audioFeedbackHook?.SetPaused(false);

            if (mainMenuView != null)
            {
                int best = gameController != null ? gameController.GetSavedBestScore() : PlayerPrefs.GetInt(GameController.BestScoreKey, 0);
                mainMenuView.UpdateBestScore(best);
                mainMenuView.SetVisible(true);
            }

            SetScreen(AppScreen.MainMenu);
        }

        public void StartGameplay()
        {
            audioFeedbackHook?.NotifyButtonClick();
            Time.timeScale = 1f;

            if (mainMenuView != null)
            {
                mainMenuView.SetVisible(false);
            }

            if (settingsView != null)
            {
                settingsView.SetVisible(false);
            }

            if (pauseView != null)
            {
                pauseView.SetVisible(false);
            }

            if (boardUIView != null)
            {
                boardUIView.SetVisible(true);
            }

            if (gameController != null)
            {
                gameController.StartNewGame();
                gameController.SetPaused(false);
            }
            else if (inputHandler != null)
            {
                inputHandler.SetInputEnabled(true);
            }

            SetScreen(AppScreen.Gameplay);
        }

        public void OpenSettings()
        {
            audioFeedbackHook?.NotifyButtonClick();
            Time.timeScale = 1f;
            GameSettings.Load();

            if (inputHandler != null)
            {
                inputHandler.SetInputEnabled(false);
            }

            if (mainMenuView != null)
            {
                mainMenuView.SetVisible(false);
            }

            if (pauseView != null)
            {
                pauseView.SetVisible(false);
            }

            if (boardUIView != null)
            {
                boardUIView.SetVisible(false);
            }

            if (settingsView != null)
            {
                settingsView.Render(GameSettings.SfxEnabled, GameSettings.MusicEnabled, GameSettings.VibrationEnabled);
                settingsView.SetVisible(true);
            }

            SetScreen(AppScreen.Settings);
        }

        public void CloseSettings()
        {
            audioFeedbackHook?.NotifyButtonClick();
            ShowMainMenu();
        }

        public void PauseGame()
        {
            if (CurrentScreen != AppScreen.Gameplay)
            {
                return;
            }

            if (gameController != null && gameController.Model != null && gameController.Model.State != GameState.Playing)
            {
                // Never overlap VictoryPanel or GameOverPanel
                return;
            }

            audioFeedbackHook?.NotifyButtonClick();
            Time.timeScale = 0f;

            if (gameController != null)
            {
                gameController.SetPaused(true);
            }
            else
            {
                if (inputHandler != null)
                {
                    inputHandler.SetInputEnabled(false);
                }

                audioFeedbackHook?.SetPaused(true);
            }

            if (pauseView != null)
            {
                int score = gameController != null && gameController.Model != null ? gameController.Model.Score : 0;
                int best = gameController != null ? gameController.GetSavedBestScore() : 0;
                pauseView.UpdateScore(score, best);
                pauseView.SetVisible(true);
            }

            SetScreen(AppScreen.Paused);
        }

        public void ResumeGame()
        {
            if (CurrentScreen != AppScreen.Paused)
            {
                return;
            }

            audioFeedbackHook?.NotifyButtonClick();
            Time.timeScale = 1f;

            if (pauseView != null)
            {
                pauseView.SetVisible(false);
            }

            if (gameController != null)
            {
                gameController.SetPaused(false);
            }
            else
            {
                if (inputHandler != null)
                {
                    inputHandler.SetInputEnabled(true);
                }

                audioFeedbackHook?.SetPaused(false);
            }

            SetScreen(AppScreen.Gameplay);
        }

        public void RestartFromPause()
        {
            audioFeedbackHook?.NotifyButtonClick();
            Time.timeScale = 1f;

            if (pauseView != null)
            {
                pauseView.SetVisible(false);
            }

            if (boardUIView != null)
            {
                boardUIView.SetVisible(true);
            }

            if (gameController != null)
            {
                gameController.StartNewGame();
                gameController.SetPaused(false);
            }
            else if (inputHandler != null)
            {
                inputHandler.SetInputEnabled(true);
            }

            SetScreen(AppScreen.Gameplay);
        }

        public void ReturnToMainMenuFromPause()
        {
            audioFeedbackHook?.NotifyButtonClick();
            ShowMainMenu();
        }

        public bool HasValidReferences()
        {
            return gameController != null
                && inputHandler != null
                && audioFeedbackHook != null
                && audioFeedbackHook.HasValidAudioSources()
                && mainMenuView != null
                && settingsView != null
                && boardUIView != null
                && pauseView != null
                && mainMenuView.HasValidReferences()
                && settingsView.HasValidReferences()
                && boardUIView.HasValidReferences()
                && pauseView.HasValidReferences();
        }

        public void SetReferences(
            GameController controller,
            InputHandler input,
            AudioFeedbackHook audioHook,
            MainMenuUIView mainMenu,
            SettingsUIView settings,
            BoardUIView boardUI,
            PauseUIView pause)
        {
            gameController = controller;
            inputHandler = input;
            audioFeedbackHook = audioHook;
            mainMenuView = mainMenu;
            settingsView = settings;
            boardUIView = boardUI;
            pauseView = pause;
        }

        private void HandleToggleSfx()
        {
            GameSettings.SetSfxEnabled(!GameSettings.SfxEnabled);
            audioFeedbackHook?.NotifyButtonClick();
            RefreshSettingsView();
        }

        private void HandleToggleMusic()
        {
            GameSettings.SetMusicEnabled(!GameSettings.MusicEnabled);
            audioFeedbackHook?.NotifyButtonClick();
            RefreshSettingsView();
        }

        private void HandleToggleVibration()
        {
            GameSettings.SetVibrationEnabled(!GameSettings.VibrationEnabled);
            audioFeedbackHook?.NotifyButtonClick();
            audioFeedbackHook?.TriggerHapticIfSupported();
            RefreshSettingsView();
        }

        private void RefreshSettingsView()
        {
            if (settingsView != null)
            {
                settingsView.Render(GameSettings.SfxEnabled, GameSettings.MusicEnabled, GameSettings.VibrationEnabled);
            }
        }

        private void SetScreen(AppScreen screen)
        {
            CurrentScreen = screen;
            OnScreenChanged?.Invoke(screen);
        }

        private void SubscribeEvents()
        {
            if (mainMenuView != null)
            {
                mainMenuView.OnPlayClicked += StartGameplay;
                mainMenuView.OnSettingsClicked += OpenSettings;
            }

            if (settingsView != null)
            {
                settingsView.OnSfxToggleClicked += HandleToggleSfx;
                settingsView.OnMusicToggleClicked += HandleToggleMusic;
                settingsView.OnVibrationToggleClicked += HandleToggleVibration;
                settingsView.OnBackClicked += CloseSettings;
            }

            if (boardUIView != null)
            {
                boardUIView.OnPauseClicked += PauseGame;
            }

            if (pauseView != null)
            {
                pauseView.OnResumeClicked += ResumeGame;
                pauseView.OnRestartClicked += RestartFromPause;
                pauseView.OnMainMenuClicked += ReturnToMainMenuFromPause;
            }
        }

        private void UnsubscribeEvents()
        {
            if (mainMenuView != null)
            {
                mainMenuView.OnPlayClicked -= StartGameplay;
                mainMenuView.OnSettingsClicked -= OpenSettings;
            }

            if (settingsView != null)
            {
                settingsView.OnSfxToggleClicked -= HandleToggleSfx;
                settingsView.OnMusicToggleClicked -= HandleToggleMusic;
                settingsView.OnVibrationToggleClicked -= HandleToggleVibration;
                settingsView.OnBackClicked -= CloseSettings;
            }

            if (boardUIView != null)
            {
                boardUIView.OnPauseClicked -= PauseGame;
            }

            if (pauseView != null)
            {
                pauseView.OnResumeClicked -= ResumeGame;
                pauseView.OnRestartClicked -= RestartFromPause;
                pauseView.OnMainMenuClicked -= ReturnToMainMenuFromPause;
            }
        }
    }
}
