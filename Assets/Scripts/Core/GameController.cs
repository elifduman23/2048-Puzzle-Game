using System;
using Puzzle2048.Input;
using Puzzle2048.UI;
using UnityEngine;

namespace Puzzle2048.Core
{
    /// <summary>
    /// Coordinates BoardModel, InputHandler, and BoardUIView while persisting BestScore.
    /// </summary>
    public sealed class GameController : MonoBehaviour
    {
        private const string BestScoreKey = "Puzzle2048_BestScore";

        [SerializeField] private InputHandler inputHandler;
        [SerializeField] private BoardUIView boardUIView;

        public BoardModel Model { get; private set; }

        public event Action<BoardModel, MoveResult> OnBoardUpdated;

        private void Awake()
        {
            int savedBest = PlayerPrefs.GetInt(BestScoreKey, 0);
            Model = new BoardModel(savedBest);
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

        public void StartNewGame()
        {
            if (Model == null)
            {
                int savedBest = PlayerPrefs.GetInt(BestScoreKey, 0);
                Model = new BoardModel(savedBest);
            }

            Model.Reset();
            RefreshView(MoveResult.NotMoved());
        }

        public void RestartGame()
        {
            StartNewGame();
        }

        public void ContinueAfterWin()
        {
            if (Model == null)
            {
                return;
            }

            Model.ContinueAfterWin();
            RefreshView(MoveResult.NotMoved());
        }

        public MoveResult PerformMove(MoveDirection direction)
        {
            if (Model == null || Model.State != GameState.Playing)
            {
                return MoveResult.NotMoved();
            }

            MoveResult result = Model.TryMove(direction);
            if (!result.Moved)
            {
                return result;
            }

            SaveBestScoreIfNeeded();
            RefreshView(result);
            return result;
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
                boardUIView.Render(Model);
            }

            OnBoardUpdated?.Invoke(Model, lastResult);
        }

        public void SetReferences(InputHandler input, BoardUIView view)
        {
            inputHandler = input;
            boardUIView = view;
        }
    }
}
