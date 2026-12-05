using System;
using System.Collections.Generic;

namespace Puzzle2048.Core
{
    /// <summary>
    /// Pure C# 4x4 2048 game logic model independent of Unity UI and MonoBehaviour.
    /// Row 0 is the top row; Col 0 is the leftmost column.
    /// </summary>
    public sealed class BoardModel
    {
        public const int GridSize = 4;
        public const int WinTileValue = 2048;
        private const double TwoSpawnProbability = 0.9;

        private readonly int[,] _cells = new int[GridSize, GridSize];
        private readonly Random _random;

        public int Score { get; private set; }
        public int BestScore { get; private set; }
        public GameState State { get; private set; } = GameState.Playing;
        public bool HasWon { get; private set; }

        public BoardModel(int initialBestScore = 0, Random random = null)
        {
            BestScore = Math.Max(0, initialBestScore);
            _random = random ?? new Random();
        }

        public int GetTile(int row, int col)
        {
            ValidateCoordinates(row, col);
            return _cells[row, col];
        }

        /// <summary>
        /// Resets the board and spawns exactly two starting tiles (2 or 4).
        /// </summary>
        public void Reset()
        {
            ClearCells();
            Score = 0;
            HasWon = false;
            State = GameState.Playing;

            SpawnRandomTile(out _, out _, out _);
            SpawnRandomTile(out _, out _, out _);
        }

        /// <summary>
        /// Loads an explicit 4x4 board state (used by automated tests and deterministic setups).
        /// </summary>
        public void LoadState(int[,] grid, int score = 0, bool hasWon = false, GameState state = GameState.Playing)
        {
            if (grid == null || grid.GetLength(0) != GridSize || grid.GetLength(1) != GridSize)
            {
                throw new ArgumentException($"Grid must be {GridSize}x{GridSize}.", nameof(grid));
            }

            for (int r = 0; r < GridSize; r++)
            {
                for (int c = 0; c < GridSize; c++)
                {
                    _cells[r, c] = Math.Max(0, grid[r, c]);
                }
            }

            Score = Math.Max(0, score);
            if (Score > BestScore)
            {
                BestScore = Score;
            }

            HasWon = hasWon;
            State = state;
        }

        /// <summary>
        /// Executes a move in the given direction. Only spawns a new tile if the board changes.
        /// </summary>
        public MoveResult TryMove(MoveDirection direction)
        {
            if (State != GameState.Playing)
            {
                return MoveResult.NotMoved();
            }

            bool boardChanged = false;
            int totalScoreGained = 0;
            bool reachedWinTile = false;
            int totalMergeCount = 0;
            List<TileTransition> transitions = new List<TileTransition>(GridSize * GridSize);

            int[] line = new int[GridSize];

            for (int i = 0; i < GridSize; i++)
            {
                ReadLine(direction, i, line);
                int[] processed = SlideAndMergeLine(
                    direction,
                    i,
                    line,
                    transitions,
                    out bool lineChanged,
                    out int lineScore,
                    out bool lineReachedWin,
                    out int lineMergeCount);

                if (lineChanged)
                {
                    boardChanged = true;
                    WriteLine(direction, i, processed);
                }

                totalScoreGained += lineScore;
                totalMergeCount += lineMergeCount;
                if (lineReachedWin)
                {
                    reachedWinTile = true;
                }
            }

            if (!boardChanged)
            {
                return MoveResult.NotMoved();
            }

            Score += totalScoreGained;
            if (Score > BestScore)
            {
                BestScore = Score;
            }

            bool spawned = SpawnRandomTile(out int spawnedRow, out int spawnedCol, out int spawnedValue);

            bool wonThisMove = false;
            if (reachedWinTile && !HasWon)
            {
                HasWon = true;
                wonThisMove = true;
                State = GameState.Won;
            }

            bool noMovesLeft = !HasValidMoves();
            if (noMovesLeft && State != GameState.Won)
            {
                State = GameState.GameOver;
            }

            return new MoveResult(
                moved: true,
                scoreGained: totalScoreGained,
                wonThisMove: wonThisMove,
                isGameOver: State == GameState.GameOver,
                spawnedTile: spawned,
                spawnedRow: spawnedRow,
                spawnedCol: spawnedCol,
                spawnedValue: spawnedValue,
                mergeCount: totalMergeCount,
                transitions: transitions);
        }

        /// <summary>
        /// Allows the player to keep playing beyond 2048 after reaching Victory.
        /// </summary>
        public void ContinueAfterWin()
        {
            if (State != GameState.Won)
            {
                return;
            }

            State = HasValidMoves() ? GameState.Playing : GameState.GameOver;
        }

        public bool HasValidMoves()
        {
            for (int r = 0; r < GridSize; r++)
            {
                for (int c = 0; c < GridSize; c++)
                {
                    int current = _cells[r, c];
                    if (current == 0)
                    {
                        return true;
                    }

                    if (c + 1 < GridSize && _cells[r, c + 1] == current)
                    {
                        return true;
                    }

                    if (r + 1 < GridSize && _cells[r + 1, c] == current)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public int CountNonEmptyTiles()
        {
            int count = 0;
            for (int r = 0; r < GridSize; r++)
            {
                for (int c = 0; c < GridSize; c++)
                {
                    if (_cells[r, c] != 0)
                    {
                        count++;
                    }
                }
            }

            return count;
        }

        private void ClearCells()
        {
            for (int r = 0; r < GridSize; r++)
            {
                for (int c = 0; c < GridSize; c++)
                {
                    _cells[r, c] = 0;
                }
            }
        }

        private bool SpawnRandomTile(out int row, out int col, out int value)
        {
            List<(int r, int c)> emptyCells = new List<(int r, int c)>(GridSize * GridSize);
            for (int r = 0; r < GridSize; r++)
            {
                for (int c = 0; c < GridSize; c++)
                {
                    if (_cells[r, c] == 0)
                    {
                        emptyCells.Add((r, c));
                    }
                }
            }

            if (emptyCells.Count == 0)
            {
                row = -1;
                col = -1;
                value = 0;
                return false;
            }

            (int chosenRow, int chosenCol) = emptyCells[_random.Next(emptyCells.Count)];
            int newValue = _random.NextDouble() < TwoSpawnProbability ? 2 : 4;
            _cells[chosenRow, chosenCol] = newValue;

            row = chosenRow;
            col = chosenCol;
            value = newValue;
            return true;
        }

        private void ReadLine(MoveDirection direction, int index, int[] buffer)
        {
            for (int k = 0; k < GridSize; k++)
            {
                switch (direction)
                {
                    case MoveDirection.Left:
                        buffer[k] = _cells[index, k];
                        break;
                    case MoveDirection.Right:
                        buffer[k] = _cells[index, GridSize - 1 - k];
                        break;
                    case MoveDirection.Up:
                        buffer[k] = _cells[k, index];
                        break;
                    case MoveDirection.Down:
                        buffer[k] = _cells[GridSize - 1 - k, index];
                        break;
                }
            }
        }

        private void WriteLine(MoveDirection direction, int index, int[] buffer)
        {
            for (int k = 0; k < GridSize; k++)
            {
                switch (direction)
                {
                    case MoveDirection.Left:
                        _cells[index, k] = buffer[k];
                        break;
                    case MoveDirection.Right:
                        _cells[index, GridSize - 1 - k] = buffer[k];
                        break;
                    case MoveDirection.Up:
                        _cells[k, index] = buffer[k];
                        break;
                    case MoveDirection.Down:
                        _cells[GridSize - 1 - k, index] = buffer[k];
                        break;
                }
            }
        }

        private static void LineIndexToCoords(MoveDirection direction, int lineIndex, int offset, out int row, out int col)
        {
            switch (direction)
            {
                case MoveDirection.Left:
                    row = lineIndex;
                    col = offset;
                    break;
                case MoveDirection.Right:
                    row = lineIndex;
                    col = GridSize - 1 - offset;
                    break;
                case MoveDirection.Up:
                    row = offset;
                    col = lineIndex;
                    break;
                default:
                    row = GridSize - 1 - offset;
                    col = lineIndex;
                    break;
            }
        }

        private static int[] SlideAndMergeLine(
            MoveDirection direction,
            int lineIndex,
            int[] source,
            List<TileTransition> transitions,
            out bool changed,
            out int scoreGained,
            out bool reachedWinTile,
            out int mergeCount)
        {
            List<(int value, int srcOffset)> nonZero = new List<(int value, int srcOffset)>(GridSize);
            for (int i = 0; i < GridSize; i++)
            {
                if (source[i] != 0)
                {
                    nonZero.Add((source[i], i));
                }
            }

            int[] result = new int[GridSize];
            int writeIndex = 0;
            scoreGained = 0;
            reachedWinTile = false;
            mergeCount = 0;

            int readIndex = 0;
            while (readIndex < nonZero.Count)
            {
                if (readIndex + 1 < nonZero.Count && nonZero[readIndex].value == nonZero[readIndex + 1].value)
                {
                    int baseVal = nonZero[readIndex].value;
                    int merged = baseVal * 2;
                    int destOffset = writeIndex;
                    result[writeIndex++] = merged;
                    scoreGained += merged;
                    mergeCount++;

                    if (merged >= WinTileValue)
                    {
                        reachedWinTile = true;
                    }

                    LineIndexToCoords(direction, lineIndex, nonZero[readIndex].srcOffset, out int rA, out int cA);
                    LineIndexToCoords(direction, lineIndex, nonZero[readIndex + 1].srcOffset, out int rB, out int cB);
                    LineIndexToCoords(direction, lineIndex, destOffset, out int rDest, out int cDest);

                    transitions.Add(new TileTransition(rA, cA, rDest, cDest, baseVal, merged, true));
                    transitions.Add(new TileTransition(rB, cB, rDest, cDest, baseVal, merged, true));

                    // Skip both merged tiles so a tile can never merge twice in one move.
                    readIndex += 2;
                }
                else
                {
                    int val = nonZero[readIndex].value;
                    int srcOffset = nonZero[readIndex].srcOffset;
                    int destOffset = writeIndex;
                    result[writeIndex++] = val;

                    if (srcOffset != destOffset)
                    {
                        LineIndexToCoords(direction, lineIndex, srcOffset, out int rFrom, out int cFrom);
                        LineIndexToCoords(direction, lineIndex, destOffset, out int rTo, out int cTo);
                        transitions.Add(new TileTransition(rFrom, cFrom, rTo, cTo, val, val, false));
                    }

                    readIndex += 1;
                }
            }

            changed = false;
            for (int i = 0; i < GridSize; i++)
            {
                if (result[i] != source[i])
                {
                    changed = true;
                    break;
                }
            }

            return result;
        }

        private static void ValidateCoordinates(int row, int col)
        {
            if (row < 0 || row >= GridSize || col < 0 || col >= GridSize)
            {
                throw new ArgumentOutOfRangeException($"Coordinates ({row}, {col}) are outside the {GridSize}x{GridSize} board.");
            }
        }
    }
}
