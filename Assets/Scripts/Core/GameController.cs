using System;
using Puzzle2048.Audio;
using Puzzle2048.Input;
using Puzzle2048.UI;
using UnityEngine;

namespace Puzzle2048.Core
{
    /// <summary>
    /// Coordinates BoardModel, InputHandler, BoardUIView, and optional AudioFeedbackHook while persisting BestScore.
    /// Supports Undo and dynamic board sizes (3x3, 4x4, 5x5).
    /// </summary>
    public sealed class GameController : MonoBehaviour
    {
        public const string BestScoreKey = "Puzzle2048_BestScore";

        [SerializeField] private InputHandler inputHandler;
        [SerializeField] private BoardUIView boardUIView;
        [SerializeField] private AudioFeedbackHook audioFeedbackHook;

        private bool _bestScoreDirty;

        public BoardModel Model { get; private set; }
        public bool IsPaused { get; private set; }
        public bool CanUndo => Model != null && Model.CanUndo;
        public bool HasUnsavedBestScore => _bestScoreDirty;
        public int CurrentBoardSize => Model != null ? Model.Size : GameSettings.BoardSize;

        public event Action<BoardModel, MoveResult> OnBoardUpdated;

        private void Awake()
        {
            EnsureModelInitialized();
        }

        private void OnEnable()
        {
            if (inputHandler != null)
            {
                inputHandler.OnMoveRequested += HandleMoveRequested;
            }

            if (boardUIView != null)
            {
                boardUIView.OnRestartClicked += RestartGame;
                boardUIView.OnContinueClicked += ContinueAfterWin;
                boardUIView.OnUndoClicked += HandleUndoClicked;
            }
        }

        private void OnDisable()
        {
            FlushBestScoreToDisk();

            if (inputHandler != null)
            {
                inputHandler.OnMoveRequested -= HandleMoveRequested;
            }

            if (boardUIView != null)
            {
                boardUIView.OnRestartClicked -= RestartGame;
                boardUIView.OnContinueClicked -= ContinueAfterWin;
                boardUIView.OnUndoClicked -= HandleUndoClicked;
            }
        }

        private void Start()
        {
            StartNewGame();
        }

        public int GetSavedBestScore()
        {
            int stored = PlayerPrefs.GetInt(BestScoreKey, 0);
            return Model != null ? Math.Max(stored, Model.BestScore) : stored;
        }

        public void SetPaused(bool paused)
        {
            IsPaused = paused;
            if (inputHandler != null)
            {
                inputHandler.SetInputEnabled(!paused);
            }

            audioFeedbackHook?.SetPaused(paused);
        }

        public void StartNewGame()
        {
            StartNewGame(GameSettings.BoardSize);
        }

        public void StartNewGame(int boardSize)
        {
            int normalizedSize = BoardModel.NormalizeBoardSize(boardSize);
            GameSettings.SetBoardSize(normalizedSize);

            EnsureModelInitialized();
            IsPaused = false;

            if (Model.Size != normalizedSize)
            {
                Model.SetBoardSize(normalizedSize);
            }
            else
            {
                Model.Reset();
            }

            if (boardUIView != null)
            {
                boardUIView.RenderNewGame(Model);
            }

            OnBoardUpdated?.Invoke(Model, MoveResult.NotMoved());
        }

        /// <summary>
        /// Updates preferred board size. Never silently wipes an active mid-game board unless startImmediately is true.
        /// </summary>
        public void SetBoardSizePreference(int boardSize, bool startImmediately = false)
        {
            int normalizedSize = BoardModel.NormalizeBoardSize(boardSize);
            GameSettings.SetBoardSize(normalizedSize);

            if (startImmediately)
            {
                StartNewGame(normalizedSize);
            }
        }

        public void RestartGame()
        {
            audioFeedbackHook?.NotifyButtonClick();
            StartNewGame();
        }

        public void ContinueAfterWin()
        {
            if (Model == null)
            {
                return;
            }

            audioFeedbackHook?.NotifyButtonClick();
            Model.ContinueAfterWin();
            RefreshView(MoveResult.NotMoved());
        }

        /// <summary>
        /// Undoes the last valid move, restoring board tiles and score without spawning a tile or lowering BestScore.
        /// </summary>
        public bool PerformUndo()
        {
            if (IsPaused || Model == null || !Model.CanUndo)
            {
                return false;
            }

            if (boardUIView != null)
            {
                boardUIView.SnapAnimations(Model);
            }

            bool undone = Model.TryUndo();
            if (!undone)
            {
                return false;
            }

            audioFeedbackHook?.NotifyButtonClick();
            RefreshView(MoveResult.NotMoved());
            return true;
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                FlushBestScoreToDisk();
            }
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
            {
                FlushBestScoreToDisk();
            }
        }

        private void OnApplicationQuit()
        {
            FlushBestScoreToDisk();
        }

        public void FlushBestScoreToDisk()
        {
            if (!_bestScoreDirty)
            {
                return;
            }

            PlayerPrefs.Save();
            _bestScoreDirty = false;
        }

        public MoveResult PerformMove(MoveDirection direction)
        {
            if (IsPaused || Model == null || Model.State != GameState.Playing)
            {
                return MoveResult.NotMoved();
            }

            MoveResult result = Model.TryMove(direction);
            if (!result.Moved)
            {
                return result;
            }

            SaveBestScoreIfNeeded();
            if (result.IsGameOver || result.WonThisMove)
            {
                FlushBestScoreToDisk();
            }

            audioFeedbackHook?.NotifyMove(result);
            RefreshView(result);
            return result;
        }

        private void EnsureModelInitialized()
        {
            if (Model == null)
            {
                int savedBest = PlayerPrefs.GetInt(BestScoreKey, 0);
                Model = new BoardModel(savedBest, null, GameSettings.BoardSize);
            }
        }

        private void HandleMoveRequested(MoveDirection direction)
        {
            PerformMove(direction);
        }

        private void HandleUndoClicked()
        {
            PerformUndo();
        }

        private void SaveBestScoreIfNeeded()
        {
            if (Model == null)
            {
                return;
            }

            int storedBest = PlayerPrefs.GetInt(BestScoreKey, 0);
            if (Model.BestScore > storedBest)
            {
                // Update in-memory PlayerPrefs immediately without blocking the main thread with synchronous disk I/O every merge.
                // Flushed to disk cleanly on Pause, GameOver, Victory, MainMenu, or app background/quit.
                PlayerPrefs.SetInt(BestScoreKey, Model.BestScore);
                _bestScoreDirty = true;
            }
        }

        private void RefreshView(MoveResult lastResult)
        {
            if (boardUIView != null)
            {
                if (lastResult.Moved)
                {
                    boardUIView.RenderMove(Model, lastResult);
                }
                else
                {
                    boardUIView.Render(Model);
                }
            }

            OnBoardUpdated?.Invoke(Model, lastResult);
        }

        public void SetReferences(InputHandler input, BoardUIView view, AudioFeedbackHook feedbackHook = null)
        {
            inputHandler = input;
            boardUIView = view;
            audioFeedbackHook = feedbackHook;
        }
    }
}
