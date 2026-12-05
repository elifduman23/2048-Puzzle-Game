using System;
using Puzzle2048.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Puzzle2048.UI
{
    /// <summary>
    /// Renders the 4x4 2048 board, scores, and Win / Game Over overlays.
    /// Contains presentation logic only; all game rules live in BoardModel.
    /// </summary>
    public sealed class BoardUIView : MonoBehaviour
    {
        [Header("Grid Cells (16 elements, row-major top-left to bottom-right)")]
        [SerializeField] private TileCellView[] cellViews = new TileCellView[BoardModel.GridSize * BoardModel.GridSize];

        [Header("Score Display")]
        [SerializeField] private Text scoreValueText;
        [SerializeField] private Text bestScoreValueText;
        [SerializeField] private Button restartButton;

        [Header("Status Overlays")]
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private Text gameOverScoreText;
        [SerializeField] private Button gameOverRestartButton;

        [SerializeField] private GameObject victoryPanel;
        [SerializeField] private Text victoryScoreText;
        [SerializeField] private Button victoryContinueButton;
        [SerializeField] private Button victoryRestartButton;

        public event Action OnRestartClicked;
        public event Action OnContinueClicked;

        private void Awake()
        {
            if (restartButton != null)
            {
                restartButton.onClick.AddListener(HandleRestartClick);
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
        }

        private void OnDestroy()
        {
            if (restartButton != null)
            {
                restartButton.onClick.RemoveListener(HandleRestartClick);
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
        }

        public void Render(BoardModel model)
        {
            if (model == null)
            {
                return;
            }

            if (cellViews != null && cellViews.Length == BoardModel.GridSize * BoardModel.GridSize)
            {
                for (int r = 0; r < BoardModel.GridSize; r++)
                {
                    for (int c = 0; c < BoardModel.GridSize; c++)
                    {
                        int idx = r * BoardModel.GridSize + c;
                        if (cellViews[idx] != null)
                        {
                            cellViews[idx].SetValue(model.GetTile(r, c));
                        }
                    }
                }
            }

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
            if (cellViews == null || cellViews.Length != BoardModel.GridSize * BoardModel.GridSize)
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
                && gameOverPanel != null
                && gameOverRestartButton != null
                && victoryPanel != null
                && victoryContinueButton != null
                && victoryRestartButton != null;
        }

        public void SetReferences(
            TileCellView[] cells,
            Text scoreText,
            Text bestText,
            Button topRestart,
            GameObject goPanel,
            Text goScoreText,
            Button goRestartBtn,
            GameObject winPanel,
            Text winScoreText,
            Button winContinueBtn,
            Button winRestartBtn)
        {
            cellViews = cells;
            scoreValueText = scoreText;
            bestScoreValueText = bestText;
            restartButton = topRestart;
            gameOverPanel = goPanel;
            gameOverScoreText = goScoreText;
            gameOverRestartButton = goRestartBtn;
            victoryPanel = winPanel;
            victoryScoreText = winScoreText;
            victoryContinueButton = winContinueBtn;
            victoryRestartButton = winRestartBtn;
        }

        private void HandleRestartClick()
        {
            OnRestartClicked?.Invoke();
        }

        private void HandleContinueClick()
        {
            OnContinueClicked?.Invoke();
        }
    }
}
