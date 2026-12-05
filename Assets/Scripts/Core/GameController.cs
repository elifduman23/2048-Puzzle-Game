using System;
using Puzzle2048.Audio;
using Puzzle2048.Input;
using Puzzle2048.UI;
using UnityEngine;

namespace Puzzle2048.Core
{
    /// <summary>
    /// Coordinates BoardModel, InputHandler, BoardUIView, and optional AudioFeedbackHook while persisting BestScore.
    /// </summary>
    public sealed class GameController : MonoBehaviour
    {
        public const string BestScoreKey = "Puzzle2048_BestScore";

        [SerializeField] private InputHandler inputHandler;
        [SerializeField] private BoardUIView boardUIView;
        [SerializeField] private AudioFeedbackHook audioFeedbackHook;

        public BoardModel Model { get; private set; }
        public bool IsPaused { get; private set; }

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
            }
        }

        private void OnDisable()
        {
            if (inputHandler != null)
            {
                inputHandler.OnMoveRequested -= HandleMoveRequested;
            }

            if (boardUIView != null)
            {
                boardUIView.OnRestartClicked -= RestartGame;
                boardUIView.OnContinueClicked -= ContinueAfterWin;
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
            EnsureModelInitialized();
            IsPaused = false;
            Model.Reset();
            if (boardUIView != null)
            {
                boardUIView.RenderNewGame(Model);
            }

            OnBoardUpdated?.Invoke(Model, MoveResult.NotMoved());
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
            audioFeedbackHook?.NotifyMove(result);
            RefreshView(result);
            return result;
        }

        private void EnsureModelInitialized()
        {
            if (Model == null)
            {
                int savedBest = PlayerPrefs.GetInt(BestScoreKey, 0);
                Model = new BoardModel(savedBest);
            }
        }

        private void HandleMoveRequested(MoveDirection direction)
        {
            PerformMove(direction);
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
                PlayerPrefs.SetInt(BestScoreKey, Model.BestScore);
                PlayerPrefs.Save();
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
