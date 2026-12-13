using System;
using Puzzle2048.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Puzzle2048.UI
{
    /// <summary>
    /// Renders the dynamic NxN (3x3, 4x4, 5x5) 2048 board, scores, Undo/Restart/Pause controls, and Win / Game Over overlays.
    /// Defers Win / Game Over overlays during active move animations until all tiles finish sliding/merging/spawning.
    /// Supports live TR/EN localization via LocalizationManager.
    /// </summary>
    public sealed class BoardUIView : MonoBehaviour
    {
        [Header("Root Gameplay Container")]
        [SerializeField] private GameObject rootContainer;

        [Header("Grid Cells (25 pre-allocated elements for 3x3, 4x4, and 5x5 boards)")]
        [SerializeField] private GridLayoutGroup boardGridLayout;
        [SerializeField] private TileCellView[] cellViews = new TileCellView[BoardModel.MaxCells];
        [SerializeField] private TileAnimationController animationController;

        [Header("Score & Header Controls")]
        [SerializeField] private Text scoreLabelText;
        [SerializeField] private Text scoreValueText;
        [SerializeField] private Text bestLabelText;
        [SerializeField] private Text bestScoreValueText;
        [SerializeField] private Text boardSizeBadgeText;
        [SerializeField] private Text controlsHintText;
        [SerializeField] private Button undoButton;
        [SerializeField] private Text undoButtonLabel;
        [SerializeField] private Button restartButton;
        [SerializeField] private Text restartButtonLabel;
        [SerializeField] private Button pauseButton;
        [SerializeField] private Text pauseButtonLabel;

        [Header("Status Overlays")]
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private Text gameOverTitleText;
        [SerializeField] private Text gameOverScoreText;
        [SerializeField] private Button gameOverUndoButton;
        [SerializeField] private Text gameOverUndoLabel;
        [SerializeField] private Button gameOverRestartButton;
        [SerializeField] private Text gameOverRestartLabel;
        [SerializeField] private Button gameOverMainMenuButton;
        [SerializeField] private Text gameOverMainMenuLabel;

        [SerializeField] private GameObject victoryPanel;
        [SerializeField] private Text victoryTitleText;
        [SerializeField] private Text victoryScoreText;
        [SerializeField] private Button victoryContinueButton;
        [SerializeField] private Text victoryContinueLabel;
        [SerializeField] private Button victoryRestartButton;
        [SerializeField] private Text victoryRestartLabel;
        [SerializeField] private Button victoryMainMenuButton;
        [SerializeField] private Text victoryMainMenuLabel;

        private int _configuredGridSize = -1;
        private int _lastScore;
        private int _lastBestScore;

        public event Action OnRestartClicked;
        public event Action OnContinueClicked;
        public event Action OnPauseClicked;
        public event Action OnMainMenuClicked;
        public event Action OnUndoClicked;

        public bool IsVisible => rootContainer != null && rootContainer.activeSelf;
        public TileAnimationController AnimationController => animationController;
        public TileCellView[] CellViews => cellViews;
        public GridLayoutGroup BoardGridLayout => boardGridLayout;
        public int ActiveGridSize => _configuredGridSize > 0 ? _configuredGridSize : BoardModel.GridSize;
        public Button UndoButton => undoButton;
        public Button GameOverUndoButton => gameOverUndoButton;
        public Button GameOverMainMenuButton => gameOverMainMenuButton;
        public Button VictoryMainMenuButton => victoryMainMenuButton;
        public Text ScoreLabelText => scoreLabelText;
        public Text BestLabelText => bestLabelText;
        public Text UndoButtonLabel => undoButtonLabel;
        public Text GameOverTitleText => gameOverTitleText;
        public Text GameOverScoreText => gameOverScoreText;
        public Text ControlsHintText => controlsHintText;
        public Text VictoryTitleText => victoryTitleText;
        public bool IsGameOverOverlayVisible => gameOverPanel != null && gameOverPanel.activeSelf;
        public bool IsVictoryOverlayVisible => victoryPanel != null && victoryPanel.activeSelf;

        private void Awake()
        {
            if (undoButton != null) undoButton.onClick.AddListener(HandleUndoClick);
            if (gameOverUndoButton != null) gameOverUndoButton.onClick.AddListener(HandleUndoClick);
            if (restartButton != null) restartButton.onClick.AddListener(HandleRestartClick);
            if (pauseButton != null) pauseButton.onClick.AddListener(HandlePauseClick);
            if (gameOverRestartButton != null) gameOverRestartButton.onClick.AddListener(HandleRestartClick);
            if (victoryRestartButton != null) victoryRestartButton.onClick.AddListener(HandleRestartClick);
            if (victoryContinueButton != null) victoryContinueButton.onClick.AddListener(HandleContinueClick);
            if (gameOverMainMenuButton != null) gameOverMainMenuButton.onClick.AddListener(HandleMainMenuClick);
            if (victoryMainMenuButton != null) victoryMainMenuButton.onClick.AddListener(HandleMainMenuClick);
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
            if (undoButton != null) undoButton.onClick.RemoveListener(HandleUndoClick);
            if (gameOverUndoButton != null) gameOverUndoButton.onClick.RemoveListener(HandleUndoClick);
            if (restartButton != null) restartButton.onClick.RemoveListener(HandleRestartClick);
            if (pauseButton != null) pauseButton.onClick.RemoveListener(HandlePauseClick);
            if (gameOverRestartButton != null) gameOverRestartButton.onClick.RemoveListener(HandleRestartClick);
            if (victoryRestartButton != null) victoryRestartButton.onClick.RemoveListener(HandleRestartClick);
            if (victoryContinueButton != null) victoryContinueButton.onClick.RemoveListener(HandleContinueClick);
            if (gameOverMainMenuButton != null) gameOverMainMenuButton.onClick.RemoveListener(HandleMainMenuClick);
            if (victoryMainMenuButton != null) victoryMainMenuButton.onClick.RemoveListener(HandleMainMenuClick);
        }

        public void ApplyLocalization()
        {
            if (scoreLabelText != null) scoreLabelText.text = LocalizationManager.Get("game_score");
            if (bestLabelText != null) bestLabelText.text = LocalizationManager.Get("game_best");
            if (controlsHintText != null) controlsHintText.text = GetPlatformControlsHint(HowToPlayUIView.IsMobileRuntime());
            if (undoButtonLabel != null) undoButtonLabel.text = LocalizationManager.Get("game_undo");
            if (restartButtonLabel != null) restartButtonLabel.text = LocalizationManager.Get("game_new_game");
            if (pauseButtonLabel != null) pauseButtonLabel.text = LocalizationManager.Get("game_pause");

            if (gameOverTitleText != null) gameOverTitleText.text = LocalizationManager.Get("gameover_title");
            if (gameOverScoreText != null) gameOverScoreText.text = LocalizationManager.Format("gameover_score", _lastScore, _lastBestScore);
            if (gameOverUndoLabel != null) gameOverUndoLabel.text = LocalizationManager.Get("gameover_undo");
            if (gameOverRestartLabel != null) gameOverRestartLabel.text = LocalizationManager.Get("gameover_retry");
            if (gameOverMainMenuLabel != null) gameOverMainMenuLabel.text = LocalizationManager.Get("gameover_main_menu");

            if (victoryTitleText != null) victoryTitleText.text = LocalizationManager.Get("victory_title");
            if (victoryScoreText != null) victoryScoreText.text = LocalizationManager.Format("victory_score", _lastScore);
            if (victoryContinueLabel != null) victoryContinueLabel.text = LocalizationManager.Get("victory_continue");
            if (victoryRestartLabel != null) victoryRestartLabel.text = LocalizationManager.Get("victory_new_game");
            if (victoryMainMenuLabel != null) victoryMainMenuLabel.text = LocalizationManager.Get("victory_main_menu");
        }

        public static string GetPlatformControlsHint(bool isMobilePlatform)
        {
            return isMobilePlatform
                ? LocalizationManager.Get("game_controls_hint_mobile")
                : LocalizationManager.Get("game_controls_hint_desktop");
        }

        public void SetVisible(bool visible)
        {
            if (rootContainer != null)
            {
                rootContainer.SetActive(visible);
            }
        }

        public void HideStatusOverlays()
        {
            if (gameOverPanel != null) gameOverPanel.SetActive(false);
            if (victoryPanel != null) victoryPanel.SetActive(false);
        }

        public void SnapAnimations(BoardModel model)
        {
            if (animationController != null)
            {
                animationController.SnapToModel(model, cellViews);
            }
        }

        public void ConfigureGridSize(int size)
        {
            int normalized = BoardModel.NormalizeBoardSize(size);
            if (_configuredGridSize == normalized)
            {
                return;
            }

            _configuredGridSize = normalized;
            GetGridMetrics(normalized, out int pad, out float spacing, out Vector2 cellSize, out float fontScale);

            if (boardGridLayout != null)
            {
                boardGridLayout.padding = new RectOffset(pad, pad, pad, pad);
                boardGridLayout.spacing = new Vector2(spacing, spacing);
                boardGridLayout.cellSize = cellSize;
                boardGridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
                boardGridLayout.constraintCount = normalized;
            }

            int activeCount = normalized * normalized;
            if (cellViews != null)
            {
                for (int i = 0; i < cellViews.Length; i++)
                {
                    TileCellView cell = cellViews[i];
                    if (cell == null) continue;

                    bool active = i < activeCount;
                    cell.gameObject.SetActive(active);
                    cell.ResetVisualScale();
                    cell.SetFontScale(fontScale);
                    if (!active) cell.SetValue(0);
                }
            }

            if (boardGridLayout != null)
            {
                RectTransform gridRt = boardGridLayout.GetComponent<RectTransform>();
                if (gridRt != null)
                {
                    LayoutRebuilder.ForceRebuildLayoutImmediate(gridRt);
                }
            }

            if (animationController != null)
            {
                animationController.ConfigureForGridSize(normalized, cellSize, fontScale);
            }

            if (boardSizeBadgeText != null)
            {
                boardSizeBadgeText.text = $"DUMAN  •  {normalized}×{normalized}";
            }
        }

        public void Render(BoardModel model)
        {
            if (model == null) return;

            ConfigureGridSize(model.Size);

            if (animationController != null)
            {
                animationController.SnapToModel(model, cellViews);
            }
            else if (cellViews != null && cellViews.Length >= model.Size * model.Size)
            {
                for (int r = 0; r < model.Size; r++)
                {
                    for (int c = 0; c < model.Size; c++)
                    {
                        int idx = r * model.Size + c;
                        if (cellViews[idx] != null)
                        {
                            cellViews[idx].ResetVisualScale();
                            cellViews[idx].SetValue(model.GetTile(r, c));
                        }
                    }
                }
            }

            UpdateScoreAndControls(model);
            UpdateOverlays(model);
        }

        public void RenderNewGame(BoardModel model)
        {
            if (model == null) return;

            ConfigureGridSize(model.Size);

            if (animationController != null)
            {
                animationController.PlaySpawnResetAnimation(model, cellViews);
            }
            else
            {
                Render(model);
                return;
            }

            UpdateScoreAndControls(model);
            UpdateOverlays(model);
        }

        public void RenderMove(BoardModel model, MoveResult result)
        {
            if (model == null) return;

            ConfigureGridSize(model.Size);

            if (animationController != null && result.Moved)
            {
                UpdateScoreAndControls(model);
                HideStatusOverlays();

                animationController.PlayMoveAnimation(model, result, cellViews, () =>
                {
                    UpdateScoreAndControls(model);
                    UpdateOverlays(model);
                });
            }
            else
            {
                Render(model);
            }
        }

        public static void GetGridMetrics(int size, out int padding, out float spacing, out Vector2 cellSize, out float fontScale)
        {
            switch (BoardModel.NormalizeBoardSize(size))
            {
                case 3:
                    padding = 28;
                    spacing = 24f;
                    cellSize = new Vector2(265f, 265f);
                    fontScale = 1.20f;
                    break;
                case 5:
                    padding = 18;
                    spacing = 14f;
                    cellSize = new Vector2(161f, 161f);
                    fontScale = 0.78f;
                    break;
                default:
                    padding = 24;
                    spacing = 20f;
                    cellSize = new Vector2(198f, 198f);
                    fontScale = 1.00f;
                    break;
            }
        }

        private void UpdateScoreAndControls(BoardModel model)
        {
            _lastScore = model.Score;
            _lastBestScore = model.BestScore;

            if (scoreValueText != null) scoreValueText.text = model.Score.ToString();
            if (bestScoreValueText != null) bestScoreValueText.text = model.BestScore.ToString();
            if (pauseButton != null) pauseButton.interactable = model.State == GameState.Playing;
            if (undoButton != null) undoButton.interactable = model.CanUndo;
            if (gameOverUndoButton != null) gameOverUndoButton.interactable = model.CanUndo;
        }

        private void UpdateOverlays(BoardModel model)
        {
            _lastScore = model.Score;
            _lastBestScore = model.BestScore;
            bool isGameOver = model.State == GameState.GameOver;
            bool isVictory = model.State == GameState.Won;

            if (gameOverPanel != null) gameOverPanel.SetActive(isGameOver);
            if (isGameOver && gameOverScoreText != null) gameOverScoreText.text = LocalizationManager.Format("gameover_score", model.Score, model.BestScore);
            if (gameOverUndoButton != null) gameOverUndoButton.interactable = model.CanUndo;

            if (victoryPanel != null) victoryPanel.SetActive(isVictory);
            if (isVictory && victoryScoreText != null) victoryScoreText.text = LocalizationManager.Format("victory_score", model.Score);
        }

        public bool HasValidReferences()
        {
            if (rootContainer == null || boardGridLayout == null || cellViews == null || cellViews.Length < BoardModel.MaxCells)
            {
                return false;
            }

            for (int i = 0; i < cellViews.Length; i++)
            {
                if (cellViews[i] == null) return false;
            }

            return scoreValueText != null
                && bestScoreValueText != null
                && undoButton != null
                && restartButton != null
                && pauseButton != null
                && gameOverPanel != null
                && gameOverScoreText != null
                && gameOverUndoButton != null
                && gameOverRestartButton != null
                && gameOverMainMenuButton != null
                && victoryPanel != null
                && victoryScoreText != null
                && victoryContinueButton != null
                && victoryRestartButton != null
                && victoryMainMenuButton != null
                && animationController != null
                && animationController.HasValidReferences();
        }

        public void SetReferences(
            GameObject root,
            TileCellView[] cells,
            TileAnimationController animController,
            Text scoreText,
            Text bestText,
            Button topRestart,
            Button topPause,
            GameObject goPanel,
            Text goScoreText,
            Button goRestartBtn,
            GameObject winPanel,
            Text winScoreText,
            Button winContinueBtn,
            Button winRestartBtn,
            Button goMainMenuBtn = null,
            Button winMainMenuBtn = null,
            GridLayoutGroup gridLayout = null,
            Button topUndoBtn = null,
            Button goUndoBtn = null,
            Text sizeBadgeText = null)
        {
            rootContainer = root;
            boardGridLayout = gridLayout;
            cellViews = cells;
            animationController = animController;
            scoreValueText = scoreText;
            bestScoreValueText = bestText;
            boardSizeBadgeText = sizeBadgeText;
            undoButton = topUndoBtn;
            restartButton = topRestart;
            pauseButton = topPause;
            gameOverPanel = goPanel;
            gameOverScoreText = goScoreText;
            gameOverUndoButton = goUndoBtn;
            gameOverRestartButton = goRestartBtn;
            gameOverMainMenuButton = goMainMenuBtn;
            victoryPanel = winPanel;
            victoryScoreText = winScoreText;
            victoryContinueButton = winContinueBtn;
            victoryRestartButton = winRestartBtn;
            victoryMainMenuButton = winMainMenuBtn;
        }

        public void SetLocalizedLabelReferences(
            Text scoreLbl,
            Text bestLbl,
            Text hintTxt,
            Text undoLbl,
            Text restartLbl,
            Text pauseLbl,
            Text goTitle,
            Text goUndoLbl,
            Text goRestartLbl,
            Text goMainMenuLbl,
            Text winTitle,
            Text winContinueLbl,
            Text winRestartLbl,
            Text winMainMenuLbl)
        {
            scoreLabelText = scoreLbl;
            bestLabelText = bestLbl;
            controlsHintText = hintTxt;
            undoButtonLabel = undoLbl;
            restartButtonLabel = restartLbl;
            pauseButtonLabel = pauseLbl;
            gameOverTitleText = goTitle;
            gameOverUndoLabel = goUndoLbl;
            gameOverRestartLabel = goRestartLbl;
            gameOverMainMenuLabel = goMainMenuLbl;
            victoryTitleText = winTitle;
            victoryContinueLabel = winContinueLbl;
            victoryRestartLabel = winRestartLbl;
            victoryMainMenuLabel = winMainMenuLbl;
        }

        public void TriggerPauseForTest() => HandlePauseClick();
        public void TriggerMainMenuForTest() => HandleMainMenuClick();
        public void TriggerUndoForTest() => HandleUndoClick();

        private void HandleLanguageChanged(AppLanguage _) => ApplyLocalization();
        private void HandleUndoClick() => OnUndoClicked?.Invoke();
        private void HandleRestartClick() => OnRestartClicked?.Invoke();
        private void HandleContinueClick() => OnContinueClicked?.Invoke();
        private void HandlePauseClick() => OnPauseClicked?.Invoke();
        private void HandleMainMenuClick() => OnMainMenuClicked?.Invoke();
    }
}
