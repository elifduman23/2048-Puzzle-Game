using System;
using Puzzle2048.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Puzzle2048.UI
{
    /// <summary>
    /// Renders the 4x4 2048 board, scores, pause trigger, and Win / Game Over overlays.
    /// Contains presentation logic only; all game rules live in BoardModel.
    /// </summary>
    public sealed class BoardUIView : MonoBehaviour
    {
        [Header("Root Gameplay Container")]
        [SerializeField] private GameObject rootContainer;

        [Header("Grid Cells (16 elements, row-major top-left to bottom-right)")]
        [SerializeField] private TileCellView[] cellViews = new TileCellView[BoardModel.GridSize * BoardModel.GridSize];
        [SerializeField] private TileAnimationController animationController;

        [Header("Score & Header Controls")]
        [SerializeField] private Text scoreValueText;
        [SerializeField] private Text bestScoreValueText;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button pauseButton;

        [Header("Status Overlays")]
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private Text gameOverScoreText;
        [SerializeField] private Button gameOverRestartButton;
        [SerializeField] private Button gameOverMainMenuButton;

        [SerializeField] private GameObject victoryPanel;
        [SerializeField] private Text victoryScoreText;
        [SerializeField] private Button victoryContinueButton;
        [SerializeField] private Button victoryRestartButton;
        [SerializeField] private Button victoryMainMenuButton;

        public event Action OnRestartClicked;
        public event Action OnContinueClicked;
        public event Action OnPauseClicked;
        public event Action OnMainMenuClicked;

        public bool IsVisible => rootContainer != null && rootContainer.activeSelf;
        public TileAnimationController AnimationController => animationController;
        public TileCellView[] CellViews => cellViews;
        public Button GameOverMainMenuButton => gameOverMainMenuButton;
        public Button VictoryMainMenuButton => victoryMainMenuButton;

        private void Awake()
        {
            if (restartButton != null)
            {
                restartButton.onClick.AddListener(HandleRestartClick);
            }

            if (pauseButton != null)
            {
                pauseButton.onClick.AddListener(HandlePauseClick);
            }

            if (gameOverRestartButton != null)
            {
                gameOverRestartButton.onClick.AddListener(HandleRestartClick);
            }

            if (victoryRestartButton != null)
            {
                victoryRestartButton.onClick.AddListener(HandleRestartClick);
            }

            if (victoryContinueButton != null)
            {
                victoryContinueButton.onClick.AddListener(HandleContinueClick);
            }

            if (gameOverMainMenuButton != null)
            {
                gameOverMainMenuButton.onClick.AddListener(HandleMainMenuClick);
            }

            if (victoryMainMenuButton != null)
            {
                victoryMainMenuButton.onClick.AddListener(HandleMainMenuClick);
            }
        }

        private void OnDestroy()
        {
            if (restartButton != null)
            {
                restartButton.onClick.RemoveListener(HandleRestartClick);
            }

            if (pauseButton != null)
            {
                pauseButton.onClick.RemoveListener(HandlePauseClick);
            }

            if (gameOverRestartButton != null)
            {
                gameOverRestartButton.onClick.RemoveListener(HandleRestartClick);
            }

            if (victoryRestartButton != null)
            {
                victoryRestartButton.onClick.RemoveListener(HandleRestartClick);
            }

            if (victoryContinueButton != null)
            {
                victoryContinueButton.onClick.RemoveListener(HandleContinueClick);
            }

            if (gameOverMainMenuButton != null)
            {
                gameOverMainMenuButton.onClick.RemoveListener(HandleMainMenuClick);
            }

            if (victoryMainMenuButton != null)
            {
                victoryMainMenuButton.onClick.RemoveListener(HandleMainMenuClick);
            }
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
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(false);
            }

            if (victoryPanel != null)
            {
                victoryPanel.SetActive(false);
            }
        }

        public void SnapAnimations(BoardModel model)
        {
            if (animationController != null)
            {
                animationController.SnapToModel(model, cellViews);
            }
        }

        public void Render(BoardModel model)
        {
            if (model == null)
            {
                return;
            }

            if (animationController != null)
            {
                animationController.SnapToModel(model, cellViews);
            }
            else if (cellViews != null && cellViews.Length == BoardModel.GridSize * BoardModel.GridSize)
            {
                for (int r = 0; r < BoardModel.GridSize; r++)
                {
                    for (int c = 0; c < BoardModel.GridSize; c++)
                    {
                        int idx = r * BoardModel.GridSize + c;
                        if (cellViews[idx] != null)
                        {
                            cellViews[idx].ResetVisualScale();
                            cellViews[idx].SetValue(model.GetTile(r, c));
                        }
                    }
                }
            }

            UpdateScoreAndOverlays(model);
        }

        public void RenderNewGame(BoardModel model)
        {
            if (model == null)
            {
                return;
            }

            if (animationController != null)
            {
                animationController.PlaySpawnResetAnimation(model, cellViews);
            }
            else
            {
                Render(model);
                return;
            }

            UpdateScoreAndOverlays(model);
        }

        public void RenderMove(BoardModel model, MoveResult result)
        {
            if (model == null)
            {
                return;
            }

            if (animationController != null && result.Moved)
            {
                animationController.PlayMoveAnimation(model, result, cellViews);
            }
            else
            {
                Render(model);
                return;
            }

            UpdateScoreAndOverlays(model);
        }

        private void UpdateScoreAndOverlays(BoardModel model)
        {
            if (scoreValueText != null)
            {
                scoreValueText.text = model.Score.ToString();
            }

            if (bestScoreValueText != null)
            {
                bestScoreValueText.text = model.BestScore.ToString();
            }

            bool isGameOver = model.State == GameState.GameOver;
            bool isVictory = model.State == GameState.Won;

            if (pauseButton != null)
            {
                pauseButton.interactable = model.State == GameState.Playing;
            }

            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(isGameOver);
            }

            if (isGameOver && gameOverScoreText != null)
            {
                gameOverScoreText.text = $"Skor: {model.Score}";
            }

            if (victoryPanel != null)
            {
                victoryPanel.SetActive(isVictory);
            }

            if (isVictory && victoryScoreText != null)
            {
                victoryScoreText.text = $"2048'e Ulaştın!\nSkor: {model.Score}";
            }
        }

        public bool HasValidReferences()
        {
            if (rootContainer == null || cellViews == null || cellViews.Length != BoardModel.GridSize * BoardModel.GridSize)
            {
                return false;
            }

            for (int i = 0; i < cellViews.Length; i++)
            {
                if (cellViews[i] == null)
                {
                    return false;
                }
            }

            return scoreValueText != null
                && bestScoreValueText != null
                && restartButton != null
                && pauseButton != null
                && gameOverPanel != null
                && gameOverScoreText != null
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
            Button winMainMenuBtn = null)
        {
            rootContainer = root;
            cellViews = cells;
            animationController = animController;
            scoreValueText = scoreText;
            bestScoreValueText = bestText;
            restartButton = topRestart;
            pauseButton = topPause;
            gameOverPanel = goPanel;
            gameOverScoreText = goScoreText;
            gameOverRestartButton = goRestartBtn;
            gameOverMainMenuButton = goMainMenuBtn;
            victoryPanel = winPanel;
            victoryScoreText = winScoreText;
            victoryContinueButton = winContinueBtn;
            victoryRestartButton = winRestartBtn;
            victoryMainMenuButton = winMainMenuBtn;
        }

        public void TriggerPauseForTest() => HandlePauseClick();
        public void TriggerMainMenuForTest() => HandleMainMenuClick();

        private void HandleRestartClick() => OnRestartClicked?.Invoke();
        private void HandleContinueClick() => OnContinueClicked?.Invoke();
        private void HandlePauseClick() => OnPauseClicked?.Invoke();
        private void HandleMainMenuClick() => OnMainMenuClicked?.Invoke();
    }
}
