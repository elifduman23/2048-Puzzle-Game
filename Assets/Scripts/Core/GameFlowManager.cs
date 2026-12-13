using System;
using Puzzle2048.Audio;
using Puzzle2048.Input;
using Puzzle2048.UI;
using UnityEngine;

namespace Puzzle2048.Core
{
    public enum AppScreen
    {
        Splash,
        MainMenu,
        HowToPlay,
        Settings,
        Themes,
        Gameplay,
        Paused
    }

    /// <summary>
    /// Coordinates screen transitions across Splash, Main Menu, How to Play, Settings, Themes, Gameplay, and Pause,
    /// guaranteeing consistent input locking, live TR/EN localization, instant theme switching, and Time.timeScale restoration.
    /// </summary>
    [DefaultExecutionOrder(50)]
    public sealed class GameFlowManager : MonoBehaviour
    {
        [SerializeField] private GameController gameController;
        [SerializeField] private InputHandler inputHandler;
        [SerializeField] private AudioFeedbackHook audioFeedbackHook;
        [SerializeField] private ThemeManager themeManager;
        [SerializeField] private SplashUIView splashView;
        [SerializeField] private MainMenuUIView mainMenuView;
        [SerializeField] private HowToPlayUIView howToPlayView;
        [SerializeField] private SettingsUIView settingsView;
        [SerializeField] private ThemeSelectionUIView themeSelectionView;
        [SerializeField] private BoardUIView boardUIView;
        [SerializeField] private PauseUIView pauseView;

        public const int MinTargetFrameRate = 60;
        public const int MaxTargetFrameRate = 120;

        private AppScreen _themeReturnScreen = AppScreen.Settings;

        public AppScreen CurrentScreen { get; private set; } = AppScreen.Splash;

        public event Action<AppScreen> OnScreenChanged;

        private void Awake()
        {
            ConfigurePerformanceFrameRate();
            GameSettings.Load();
            ApplyThemeAndLocalization();
        }

        /// <summary>
        /// Unlocks Android/mobile frame rate from Unity's default 30 FPS cap to smooth 60-120 FPS
        /// matching the device's display refresh rate without vertical-sync frame pacing stalls.
        /// </summary>
        public static void ConfigurePerformanceFrameRate()
        {
            QualitySettings.vSyncCount = 0;
            double refreshHz = Screen.currentResolution.refreshRateRatio.value;
            Application.targetFrameRate = ComputeOptimalTargetFrameRate(refreshHz);
        }

        public static int ComputeOptimalTargetFrameRate(double screenRefreshHz)
        {
            if (double.IsNaN(screenRefreshHz) || double.IsInfinity(screenRefreshHz) || screenRefreshHz < MinTargetFrameRate)
            {
                return MinTargetFrameRate;
            }

            int rounded = (int)Math.Round(screenRefreshHz);
            if (rounded < MinTargetFrameRate) return MinTargetFrameRate;
            if (rounded > MaxTargetFrameRate) return MaxTargetFrameRate;
            return rounded;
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
            ApplyThemeAndLocalization();

            if (splashView != null)
            {
                ShowSplash();
            }
            else
            {
                ShowMainMenu();
            }
        }

        private void OnDestroy()
        {
            Time.timeScale = 1f;
        }

        private void Update()
        {
            if (CurrentScreen == AppScreen.Splash)
            {
                if (UnityEngine.Input.GetKeyDown(KeyCode.Escape)
                    || UnityEngine.Input.GetKeyDown(KeyCode.Space)
                    || UnityEngine.Input.GetKeyDown(KeyCode.Return))
                {
                    SkipSplash();
                }

                return;
            }

            if (!UnityEngine.Input.GetKeyDown(KeyCode.Escape))
            {
                return;
            }

            HandleBackAction();
        }

        /// <summary>
        /// Deterministic Back / Escape action handler shared across Android Back button, Windows Escape key, and tests.
        /// </summary>
        public void HandleBackAction()
        {
            switch (CurrentScreen)
            {
                case AppScreen.Splash:
                    SkipSplash();
                    break;
                case AppScreen.Gameplay:
                    if (gameController != null && gameController.Model != null)
                    {
                        if (gameController.Model.State == GameState.GameOver)
                        {
                            ReturnToMainMenuFromPause();
                            return;
                        }

                        if (gameController.Model.State == GameState.Won)
                        {
                            gameController.ContinueAfterWin();
                            return;
                        }
                    }

                    PauseGame();
                    break;
                case AppScreen.Paused:
                    ResumeGame();
                    break;
                case AppScreen.HowToPlay:
                    CloseHowToPlay();
                    break;
                case AppScreen.Settings:
                    CloseSettings();
                    break;
                case AppScreen.Themes:
                    CloseThemes();
                    break;
                case AppScreen.MainMenu:
                    QuitApplication();
                    break;
            }
        }

        public void ShowSplash()
        {
            Time.timeScale = 1f;
            GameSettings.Load();
            ApplyThemeAndLocalization();

            if (gameController != null) gameController.SetPaused(false);
            if (inputHandler != null) inputHandler.SetInputEnabled(false);
            if (mainMenuView != null) mainMenuView.SetVisible(false);
            if (howToPlayView != null) howToPlayView.SetVisible(false);
            if (settingsView != null) settingsView.SetVisible(false);
            if (themeSelectionView != null) themeSelectionView.SetVisible(false);
            if (pauseView != null) pauseView.SetVisible(false);

            if (boardUIView != null)
            {
                boardUIView.SnapAnimations(gameController != null ? gameController.Model : null);
                boardUIView.HideStatusOverlays();
                boardUIView.SetVisible(false);
            }

            if (audioFeedbackHook != null)
            {
                audioFeedbackHook.SetPaused(false);
                audioFeedbackHook.ApplySettings();
            }

            if (splashView != null)
            {
                splashView.BeginSplash();
                SetScreen(AppScreen.Splash);
            }
            else
            {
                ShowMainMenu();
            }
        }

        public void SkipSplash()
        {
            if (CurrentScreen != AppScreen.Splash) return;

            if (splashView != null)
            {
                splashView.Skip();
            }
            else
            {
                ShowMainMenu();
            }
        }

        public void ShowMainMenu()
        {
            Time.timeScale = 1f;
            GameSettings.Load();
            ApplyThemeAndLocalization();

            if (splashView != null) splashView.SetVisible(false);
            if (gameController != null)
            {
                gameController.FlushBestScoreToDisk();
                gameController.SetPaused(false);
            }
            if (inputHandler != null) inputHandler.SetInputEnabled(false);
            if (pauseView != null) pauseView.SetVisible(false);
            if (howToPlayView != null) howToPlayView.SetVisible(false);
            if (settingsView != null) settingsView.SetVisible(false);
            if (themeSelectionView != null) themeSelectionView.SetVisible(false);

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
                mainMenuView.UpdateBoardSize(GameSettings.BoardSize);
                mainMenuView.ApplyLocalization();
                mainMenuView.SetVisible(true);
            }

            SetScreen(AppScreen.MainMenu);
        }

        public void StartGameplay()
        {
            audioFeedbackHook?.NotifyButtonClick();
            Time.timeScale = 1f;
            ApplyThemeAndLocalization();

            if (splashView != null) splashView.SetVisible(false);
            if (mainMenuView != null) mainMenuView.SetVisible(false);
            if (howToPlayView != null) howToPlayView.SetVisible(false);
            if (settingsView != null) settingsView.SetVisible(false);
            if (themeSelectionView != null) themeSelectionView.SetVisible(false);
            if (pauseView != null) pauseView.SetVisible(false);

            if (boardUIView != null)
            {
                boardUIView.ApplyLocalization();
                boardUIView.SetVisible(true);
            }

            if (gameController != null)
            {
                gameController.StartNewGame(GameSettings.BoardSize);
                gameController.SetPaused(false);
            }
            else if (inputHandler != null)
            {
                inputHandler.SetInputEnabled(true);
            }

            SetScreen(AppScreen.Gameplay);
        }

        public void OpenHowToPlay()
        {
            audioFeedbackHook?.NotifyButtonClick();
            Time.timeScale = 1f;
            ApplyThemeAndLocalization();

            if (inputHandler != null) inputHandler.SetInputEnabled(false);
            if (splashView != null) splashView.SetVisible(false);
            if (mainMenuView != null) mainMenuView.SetVisible(false);
            if (settingsView != null) settingsView.SetVisible(false);
            if (themeSelectionView != null) themeSelectionView.SetVisible(false);
            if (pauseView != null) pauseView.SetVisible(false);
            if (boardUIView != null) boardUIView.SetVisible(false);

            if (howToPlayView != null)
            {
                howToPlayView.ApplyLocalization();
                howToPlayView.SetVisible(true);
            }

            SetScreen(AppScreen.HowToPlay);
        }

        public void CloseHowToPlay()
        {
            audioFeedbackHook?.NotifyButtonClick();
            if (howToPlayView != null) howToPlayView.SetVisible(false);
            ShowMainMenu();
        }

        public void OpenSettings()
        {
            audioFeedbackHook?.NotifyButtonClick();
            Time.timeScale = 1f;
            GameSettings.Load();
            ApplyThemeAndLocalization();

            if (inputHandler != null) inputHandler.SetInputEnabled(false);
            if (splashView != null) splashView.SetVisible(false);
            if (mainMenuView != null) mainMenuView.SetVisible(false);
            if (howToPlayView != null) howToPlayView.SetVisible(false);
            if (themeSelectionView != null) themeSelectionView.SetVisible(false);
            if (pauseView != null) pauseView.SetVisible(false);
            if (boardUIView != null) boardUIView.SetVisible(false);

            if (settingsView != null)
            {
                settingsView.Render(
                    GameSettings.SfxEnabled,
                    GameSettings.MusicEnabled,
                    GameSettings.VibrationEnabled,
                    GameSettings.BoardSize,
                    GameSettings.Language,
                    GameSettings.Theme);
                settingsView.SetVisible(true);
            }

            SetScreen(AppScreen.Settings);
        }

        public void CloseSettings()
        {
            audioFeedbackHook?.NotifyButtonClick();
            ShowMainMenu();
        }

        /// <summary>
        /// Opens the Theme Selection screen from Settings or Pause.
        /// When opened from Pause, keeps Gameplay state intact so theme applies live without restarting!
        /// </summary>
        public void OpenThemes()
        {
            audioFeedbackHook?.NotifyButtonClick();
            _themeReturnScreen = CurrentScreen == AppScreen.Paused ? AppScreen.Paused : AppScreen.Settings;

            if (settingsView != null) settingsView.SetVisible(false);
            if (howToPlayView != null) howToPlayView.SetVisible(false);
            if (pauseView != null) pauseView.SetVisible(false);
            if (mainMenuView != null) mainMenuView.SetVisible(false);

            if (themeSelectionView != null)
            {
                themeSelectionView.Render(GameSettings.Theme);
                themeSelectionView.SetVisible(true);
            }

            SetScreen(AppScreen.Themes);
        }

        public void CloseThemes()
        {
            audioFeedbackHook?.NotifyButtonClick();
            if (themeSelectionView != null) themeSelectionView.SetVisible(false);

            if (_themeReturnScreen == AppScreen.Paused)
            {
                if (pauseView != null)
                {
                    int score = gameController != null && gameController.Model != null ? gameController.Model.Score : 0;
                    int best = gameController != null ? gameController.GetSavedBestScore() : 0;
                    pauseView.UpdateScore(score, best);
                    pauseView.ApplyLocalization();
                    pauseView.SetVisible(true);
                }

                SetScreen(AppScreen.Paused);
            }
            else
            {
                if (settingsView != null)
                {
                    RefreshSettingsView();
                    settingsView.SetVisible(true);
                }

                SetScreen(AppScreen.Settings);
            }
        }

        public void PauseGame()
        {
            if (CurrentScreen != AppScreen.Gameplay) return;

            if (gameController != null && gameController.Model != null && gameController.Model.State != GameState.Playing)
            {
                return;
            }

            audioFeedbackHook?.NotifyButtonClick();
            Time.timeScale = 0f;

            if (gameController != null)
            {
                gameController.FlushBestScoreToDisk();
                gameController.SetPaused(true);
            }
            else
            {
                if (inputHandler != null) inputHandler.SetInputEnabled(false);
                audioFeedbackHook?.SetPaused(true);
            }

            if (pauseView != null)
            {
                int score = gameController != null && gameController.Model != null ? gameController.Model.Score : 0;
                int best = gameController != null ? gameController.GetSavedBestScore() : 0;
                pauseView.UpdateScore(score, best);
                pauseView.ApplyLocalization();
                pauseView.SetVisible(true);
            }

            SetScreen(AppScreen.Paused);
        }

        public void ResumeGame()
        {
            if (CurrentScreen != AppScreen.Paused) return;

            audioFeedbackHook?.NotifyButtonClick();
            Time.timeScale = 1f;

            if (pauseView != null) pauseView.SetVisible(false);
            if (themeSelectionView != null) themeSelectionView.SetVisible(false);

            if (gameController != null)
            {
                gameController.SetPaused(false);
            }
            else
            {
                if (inputHandler != null) inputHandler.SetInputEnabled(true);
                audioFeedbackHook?.SetPaused(false);
            }

            SetScreen(AppScreen.Gameplay);
        }

        public void RestartFromPause()
        {
            audioFeedbackHook?.NotifyButtonClick();
            Time.timeScale = 1f;

            if (pauseView != null) pauseView.SetVisible(false);
            if (themeSelectionView != null) themeSelectionView.SetVisible(false);
            if (boardUIView != null) boardUIView.SetVisible(true);

            if (gameController != null)
            {
                gameController.StartNewGame(GameSettings.BoardSize);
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

        public void SelectBoardSize(int boardSize)
        {
            int normalized = BoardModel.NormalizeBoardSize(boardSize);
            GameSettings.SetBoardSize(normalized);
            audioFeedbackHook?.NotifyButtonClick();

            if (mainMenuView != null) mainMenuView.UpdateBoardSize(normalized);
            RefreshSettingsView();
        }

        public void SelectLanguage(AppLanguage language)
        {
            GameSettings.SetLanguage(language);
            audioFeedbackHook?.NotifyButtonClick();
            ApplyLocalizationToAllViews();
            RefreshSettingsView();
        }

        public void SelectTheme(GameThemeId themeId)
        {
            GameSettings.SetTheme(themeId);
            audioFeedbackHook?.NotifyButtonClick();

            if (themeManager != null)
            {
                themeManager.ApplyTheme(GameSettings.Theme);
            }

            if (themeSelectionView != null)
            {
                themeSelectionView.Render(GameSettings.Theme);
            }

            RefreshSettingsView();
        }

        public void ApplyLocalizationToAllViews()
        {
            if (splashView != null) splashView.ApplyLocalization();
            if (mainMenuView != null) mainMenuView.ApplyLocalization();
            if (howToPlayView != null) howToPlayView.ApplyLocalization();
            if (settingsView != null) settingsView.ApplyLocalization();
            if (themeSelectionView != null) themeSelectionView.ApplyLocalization();
            if (boardUIView != null) boardUIView.ApplyLocalization();
            if (pauseView != null) pauseView.ApplyLocalization();
        }

        public bool HasValidReferences()
        {
            return gameController != null
                && inputHandler != null
                && audioFeedbackHook != null
                && audioFeedbackHook.HasValidAudioSources()
                && themeManager != null
                && themeManager.HasValidReferences()
                && splashView != null
                && mainMenuView != null
                && howToPlayView != null
                && settingsView != null
                && themeSelectionView != null
                && boardUIView != null
                && pauseView != null
                && splashView.HasValidReferences()
                && mainMenuView.HasValidReferences()
                && howToPlayView.HasValidReferences()
                && settingsView.HasValidReferences()
                && themeSelectionView.HasValidReferences()
                && boardUIView.HasValidReferences()
                && pauseView.HasValidReferences();
        }

        public void SetReferences(
            GameController controller,
            InputHandler input,
            AudioFeedbackHook audioHook,
            SplashUIView splash,
            MainMenuUIView mainMenu,
            SettingsUIView settings,
            BoardUIView boardUI,
            PauseUIView pause,
            ThemeManager themeMgr = null,
            ThemeSelectionUIView themeView = null,
            HowToPlayUIView howToPlay = null)
        {
            gameController = controller;
            inputHandler = input;
            audioFeedbackHook = audioHook;
            themeManager = themeMgr;
            splashView = splash;
            mainMenuView = mainMenu;
            howToPlayView = howToPlay;
            settingsView = settings;
            themeSelectionView = themeView;
            boardUIView = boardUI;
            pauseView = pause;
        }

        public void QuitApplication()
        {
            audioFeedbackHook?.NotifyButtonClick();
            Time.timeScale = 1f;
            gameController?.FlushBestScoreToDisk();
            PlayerPrefs.Save();

            if (!Application.isBatchMode)
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            }
        }

        private void ApplyThemeAndLocalization()
        {
            LocalizationManager.SyncFromSettings(notify: true);
            ApplyLocalizationToAllViews();
            if (themeManager != null)
            {
                themeManager.ApplyTheme(GameSettings.Theme);
            }
        }

        private void HandleSplashCompleted() => ShowMainMenu();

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

        private void HandleBoardSizeSelected(int size) => SelectBoardSize(size);
        private void HandleLanguageSelected(AppLanguage language) => SelectLanguage(language);
        private void HandleThemeSelected(GameThemeId themeId) => SelectTheme(themeId);

        private void RefreshSettingsView()
        {
            if (settingsView != null)
            {
                settingsView.Render(
                    GameSettings.SfxEnabled,
                    GameSettings.MusicEnabled,
                    GameSettings.VibrationEnabled,
                    GameSettings.BoardSize,
                    GameSettings.Language,
                    GameSettings.Theme);
            }
        }

        private void SetScreen(AppScreen screen)
        {
            CurrentScreen = screen;
            OnScreenChanged?.Invoke(screen);
        }

        private void SubscribeEvents()
        {
            if (splashView != null) splashView.OnSplashCompleted += HandleSplashCompleted;

            if (mainMenuView != null)
            {
                mainMenuView.OnPlayClicked += StartGameplay;
                mainMenuView.OnHowToPlayClicked += OpenHowToPlay;
                mainMenuView.OnSettingsClicked += OpenSettings;
                mainMenuView.OnQuitClicked += QuitApplication;
                mainMenuView.OnBoardSizeSelected += HandleBoardSizeSelected;
            }

            if (howToPlayView != null)
            {
                howToPlayView.OnBackClicked += CloseHowToPlay;
            }

            if (settingsView != null)
            {
                settingsView.OnSfxToggleClicked += HandleToggleSfx;
                settingsView.OnMusicToggleClicked += HandleToggleMusic;
                settingsView.OnVibrationToggleClicked += HandleToggleVibration;
                settingsView.OnBoardSizeSelected += HandleBoardSizeSelected;
                settingsView.OnLanguageSelected += HandleLanguageSelected;
                settingsView.OnThemesClicked += OpenThemes;
                settingsView.OnBackClicked += CloseSettings;
            }

            if (themeSelectionView != null)
            {
                themeSelectionView.OnThemeSelected += HandleThemeSelected;
                themeSelectionView.OnBackClicked += CloseThemes;
            }

            if (boardUIView != null)
            {
                boardUIView.OnPauseClicked += PauseGame;
                boardUIView.OnMainMenuClicked += ReturnToMainMenuFromPause;
            }

            if (pauseView != null)
            {
                pauseView.OnResumeClicked += ResumeGame;
                pauseView.OnThemesClicked += OpenThemes;
                pauseView.OnRestartClicked += RestartFromPause;
                pauseView.OnMainMenuClicked += ReturnToMainMenuFromPause;
            }
        }

        private void UnsubscribeEvents()
        {
            if (splashView != null) splashView.OnSplashCompleted -= HandleSplashCompleted;

            if (mainMenuView != null)
            {
                mainMenuView.OnPlayClicked -= StartGameplay;
                mainMenuView.OnHowToPlayClicked -= OpenHowToPlay;
                mainMenuView.OnSettingsClicked -= OpenSettings;
                mainMenuView.OnQuitClicked -= QuitApplication;
                mainMenuView.OnBoardSizeSelected -= HandleBoardSizeSelected;
            }

            if (howToPlayView != null)
            {
                howToPlayView.OnBackClicked -= CloseHowToPlay;
            }

            if (settingsView != null)
            {
                settingsView.OnSfxToggleClicked -= HandleToggleSfx;
                settingsView.OnMusicToggleClicked -= HandleToggleMusic;
                settingsView.OnVibrationToggleClicked -= HandleToggleVibration;
                settingsView.OnBoardSizeSelected -= HandleBoardSizeSelected;
                settingsView.OnLanguageSelected -= HandleLanguageSelected;
                settingsView.OnThemesClicked -= OpenThemes;
                settingsView.OnBackClicked -= CloseSettings;
            }

            if (themeSelectionView != null)
            {
                themeSelectionView.OnThemeSelected -= HandleThemeSelected;
                themeSelectionView.OnBackClicked -= CloseThemes;
            }

            if (boardUIView != null)
            {
                boardUIView.OnPauseClicked -= PauseGame;
                boardUIView.OnMainMenuClicked -= ReturnToMainMenuFromPause;
            }

            if (pauseView != null)
            {
                pauseView.OnResumeClicked -= ResumeGame;
                pauseView.OnThemesClicked -= OpenThemes;
                pauseView.OnRestartClicked -= RestartFromPause;
                pauseView.OnMainMenuClicked -= ReturnToMainMenuFromPause;
            }
        }
    }
}
