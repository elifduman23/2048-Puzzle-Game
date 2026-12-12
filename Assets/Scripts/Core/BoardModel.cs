using System;
using System.Collections.Generic;

namespace Puzzle2048.Core
{
    /// <summary>
    /// Pure C# dynamic NxN (3x3, 4x4, 5x5) 2048 game logic model independent of Unity UI and MonoBehaviour.
    /// Supports single-step Undo per valid move (MaxUndoSteps = 1) without reducing BestScore and strict 4-neighbor Game Over checks.
    /// Row 0 is the top row; Col 0 is the leftmost column.
    /// </summary>
    public sealed class BoardModel
    {
        public const int GridSize = 4;
        public const int MinGridSize = 3;
        public const int MaxGridSize = 5;
        public const int MaxCells = MaxGridSize * MaxGridSize;
        public const int WinTileValue = 2048;
        public const int MaxUndoSteps = 1;
        private const double TwoSpawnProbability = 0.9;

        private readonly struct UndoSnapshot
        {
            public readonly int Size;
            public readonly int[,] Cells;
            public readonly int Score;
            public readonly bool HasWon;

            public UndoSnapshot(int size, int[,] cells, int score, bool hasWon)
            {
                Size = size;
                Cells = cells;
                Score = score;
                HasWon = hasWon;
            }
        }

        private int[,] _cells;
        private readonly Random _random;
        private readonly List<UndoSnapshot> _undoHistory = new List<UndoSnapshot>(MaxUndoSteps);

        public int Size { get; private set; }
        public int Score { get; private set; }
        public int BestScore { get; private set; }
        public GameState State { get; private set; } = GameState.Playing;
        public bool HasWon { get; private set; }
        public bool CanUndo => _undoHistory.Count > 0;
        public int UndoCount => _undoHistory.Count;

        public BoardModel(int initialBestScore = 0, Random random = null, int boardSize = GridSize)
        {
            Size = NormalizeBoardSize(boardSize);
            _cells = new int[Size, Size];
            BestScore = Math.Max(0, initialBestScore);
            _random = random ?? new Random();
        }

        public static bool IsSupportedBoardSize(int size)
        {
            return size >= MinGridSize && size <= MaxGridSize;
        }

        public static int NormalizeBoardSize(int size)
        {
            if (size < MinGridSize)
            {
                return MinGridSize;
            }

            if (size > MaxGridSize)
            {
                return MaxGridSize;
            }

            return size;
        }

        public int GetTile(int row, int col)
        {
            ValidateCoordinates(row, col);
            return _cells[row, col];
        }

        /// <summary>
        /// Changes the active board dimension (3, 4, or 5) and starts a clean new board.
        /// Preserves BestScore.
        /// </summary>
        public void SetBoardSize(int boardSize)
        {
            if (!IsSupportedBoardSize(boardSize))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(boardSize),
                    $"Board size must be between {MinGridSize} and {MaxGridSize} (received {boardSize}).");
            }

            Size = boardSize;
            _cells = new int[Size, Size];
            Reset();
        }

        /// <summary>
        /// Resets the board, clears Undo history, and spawns exactly two starting tiles (2 or 4).
        /// Preserves BestScore.
        /// </summary>
        public void Reset()
        {
            if (_cells == null || _cells.GetLength(0) != Size || _cells.GetLength(1) != Size)
            {
                _cells = new int[Size, Size];
            }

            ClearCells();
            _undoHistory.Clear();
            Score = 0;
            HasWon = false;
            State = GameState.Playing;

            SpawnRandomTile(out _, out _, out _);
            SpawnRandomTile(out _, out _, out _);
        }

        /// <summary>
        /// Loads an explicit NxN board state (3x3, 4x4, or 5x5) and clears prior Undo history.
        /// </summary>
        public void LoadState(int[,] grid, int score = 0, bool hasWon = false, GameState state = GameState.Playing)
        {
            if (grid == null)
            {
                throw new ArgumentException("Grid cannot be null.", nameof(grid));
            }

            int rows = grid.GetLength(0);
            int cols = grid.GetLength(1);
            if (rows != cols || !IsSupportedBoardSize(rows))
            {
                throw new ArgumentException(
                    $"Grid must be a square {MinGridSize}x{MinGridSize}, 4x4, or {MaxGridSize}x{MaxGridSize} matrix.",
                    nameof(grid));
            }

            if (Size != rows || _cells == null || _cells.GetLength(0) != rows)
            {
                Size = rows;
                _cells = new int[Size, Size];
            }

            for (int r = 0; r < Size; r++)
            {
                for (int c = 0; c < Size; c++)
                {
                    _cells[r, c] = Math.Max(0, grid[r, c]);
                }
            }

            _undoHistory.Clear();
            Score = Math.Max(0, score);
            if (Score > BestScore)
            {
                BestScore = Score;
            }

            HasWon = hasWon;
            State = state;
        }

        /// <summary>
        /// Clears all saved Undo snapshots.
        /// </summary>
        public void ClearUndoHistory()
        {
            _undoHistory.Clear();
        }

        /// <summary>
        /// Executes a move in the given direction. Only records Undo history and spawns a new tile if the board changes.
        /// </summary>
        public MoveResult TryMove(MoveDirection direction)
        {
            if (State != GameState.Playing)
            {
                return MoveResult.NotMoved();
            }

            UndoSnapshot preMoveSnapshot = CaptureSnapshot();

            bool boardChanged = false;
            int totalScoreGained = 0;
            bool reachedWinTile = false;
            int totalMergeCount = 0;
            List<TileTransition> transitions = new List<TileTransition>(Size * Size);

            int[] line = new int[Size];

            for (int i = 0; i < Size; i++)
            {
                ReadLine(direction, i, line);
                int[] processed = SlideAndMergeLine(
                    Size,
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

            PushUndoSnapshot(preMoveSnapshot);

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

            if (State != GameState.Won)
            {
                RecalculateGameState();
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
        /// Restores the board and current score to the state before the last valid move without spawning a new tile.
        /// Never reduces BestScore. Recalculates Game Over state cleanly so Undo can recover from Game Over or Victory.
        /// </summary>
        public bool TryUndo()
        {
            if (_undoHistory.Count == 0)
            {
                return false;
            }

            int lastIndex = _undoHistory.Count - 1;
            UndoSnapshot snapshot = _undoHistory[lastIndex];
            _undoHistory.RemoveAt(lastIndex);

            if (Size != snapshot.Size || _cells == null || _cells.GetLength(0) != snapshot.Size)
            {
                Size = snapshot.Size;
                _cells = new int[Size, Size];
            }

            for (int r = 0; r < Size; r++)
            {
                for (int c = 0; c < Size; c++)
                {
                    _cells[r, c] = snapshot.Cells[r, c];
                }
            }

            Score = snapshot.Score;
            HasWon = snapshot.HasWon;

            // BestScore is intentionally preserved and never reduced by Undo.
            if (Score > BestScore)
            {
                BestScore = Score;
            }

            // Always recalculate playable state after Undo (never stuck in GameOver or Won overlay).
            State = HasValidMoves() ? GameState.Playing : GameState.GameOver;
            return true;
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

        /// <summary>
        /// Recalculates GameState based on strict Game Over rules (preserves Won state until dismissed).
        /// </summary>
        public void RecalculateGameState()
        {
            if (State == GameState.Won)
            {
                return;
            }

            State = HasValidMoves() ? GameState.Playing : GameState.GameOver;
        }

        /// <summary>
        /// Returns true if at least one empty cell (value 0) exists anywhere on the active board.
        /// </summary>
        public bool HasEmptyCell()
        {
            for (int r = 0; r < Size; r++)
            {
                for (int c = 0; c < Size; c++)
                {
                    if (_cells[r, c] == 0)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Explicitly checks Left, Right, Up, and Down neighbors of every occupied cell for equal mergeable values.
        /// </summary>
        public bool HasAdjacentMergeableTiles()
        {
            for (int r = 0; r < Size; r++)
            {
                for (int c = 0; c < Size; c++)
                {
                    int current = _cells[r, c];
                    if (current <= 0)
                    {
                        continue;
                    }

                    // Left neighbor
                    if (c - 1 >= 0 && _cells[r, c - 1] == current)
                    {
                        return true;
                    }

                    // Right neighbor
                    if (c + 1 < Size && _cells[r, c + 1] == current)
                    {
                        return true;
                    }

                    // Up neighbor
                    if (r - 1 >= 0 && _cells[r - 1, c] == current)
                    {
                        return true;
                    }

                    // Down neighbor
                    if (r + 1 < Size && _cells[r + 1, c] == current)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Game Over occurs ONLY when BOTH HasEmptyCell() == false AND HasAdjacentMergeableTiles() == false.
        /// </summary>
        public bool HasValidMoves()
        {
            return HasEmptyCell() || HasAdjacentMergeableTiles();
        }

        public int CountNonEmptyTiles()
        {
            int count = 0;
            for (int r = 0; r < Size; r++)
            {
                for (int c = 0; c < Size; c++)
                {
                    if (_cells[r, c] != 0)
                    {
                        count++;
                    }
                }
            }

            return count;
        }

        private UndoSnapshot CaptureSnapshot()
        {
            int[,] clone = new int[Size, Size];
            for (int r = 0; r < Size; r++)
            {
                for (int c = 0; c < Size; c++)
                {
                    clone[r, c] = _cells[r, c];
                }
            }

            return new UndoSnapshot(Size, clone, Score, HasWon);
        }

        private void PushUndoSnapshot(UndoSnapshot snapshot)
        {
            while (_undoHistory.Count >= MaxUndoSteps)
            {
                _undoHistory.RemoveAt(0);
            }

            _undoHistory.Add(snapshot);
        }

        private void ClearCells()
        {
            for (int r = 0; r < Size; r++)
            {
                for (int c = 0; c < Size; c++)
                {
                    _cells[r, c] = 0;
                }
            }
        }

        private bool SpawnRandomTile(out int row, out int col, out int value)
        {
            List<(int r, int c)> emptyCells = new List<(int r, int c)>(Size * Size);
            for (int r = 0; r < Size; r++)
            {
                for (int c = 0; c < Size; c++)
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
            for (int k = 0; k < Size; k++)
            {
                switch (direction)
                {
                    case MoveDirection.Left:
                        buffer[k] = _cells[index, k];
                        break;
                    case MoveDirection.Right:
                        buffer[k] = _cells[index, Size - 1 - k];
                        break;
                    case MoveDirection.Up:
                        buffer[k] = _cells[k, index];
                        break;
                    case MoveDirection.Down:
                        buffer[k] = _cells[Size - 1 - k, index];
                        break;
                }
            }
        }

        private void WriteLine(MoveDirection direction, int index, int[] buffer)
        {
            for (int k = 0; k < Size; k++)
            {
                switch (direction)
                {
                    case MoveDirection.Left:
                        _cells[index, k] = buffer[k];
                        break;
                    case MoveDirection.Right:
                        _cells[index, Size - 1 - k] = buffer[k];
                        break;
                    case MoveDirection.Up:
                        _cells[k, index] = buffer[k];
                        break;
                    case MoveDirection.Down:
                        _cells[Size - 1 - k, index] = buffer[k];
                        break;
                }
            }
        }

        private static void LineIndexToCoords(int boardSize, MoveDirection direction, int lineIndex, int offset, out int row, out int col)
        {
            switch (direction)
            {
                case MoveDirection.Left:
                    row = lineIndex;
                    col = offset;
                    break;
                case MoveDirection.Right:
                    row = lineIndex;
                    col = boardSize - 1 - offset;
                    break;
                case MoveDirection.Up:
                    row = offset;
                    col = lineIndex;
                    break;
                default:
                    row = boardSize - 1 - offset;
                    col = lineIndex;
                    break;
            }
        }

        private static int[] SlideAndMergeLine(
            int boardSize,
            MoveDirection direction,
            int lineIndex,
            int[] source,
            List<TileTransition> transitions,
            out bool changed,
            out int scoreGained,
            out bool reachedWinTile,
            out int mergeCount)
        {
            List<(int value, int srcOffset)> nonZero = new List<(int value, int srcOffset)>(boardSize);
            for (int i = 0; i < boardSize; i++)
            {
                if (source[i] != 0)
                {
                    nonZero.Add((source[i], i));
                }
            }

            int[] result = new int[boardSize];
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

                    LineIndexToCoords(boardSize, direction, lineIndex, nonZero[readIndex].srcOffset, out int rA, out int cA);
                    LineIndexToCoords(boardSize, direction, lineIndex, nonZero[readIndex + 1].srcOffset, out int rB, out int cB);
                    LineIndexToCoords(boardSize, direction, lineIndex, destOffset, out int rDest, out int cDest);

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
                        LineIndexToCoords(boardSize, direction, lineIndex, srcOffset, out int rFrom, out int cFrom);
                        LineIndexToCoords(boardSize, direction, lineIndex, destOffset, out int rTo, out int cTo);
                        transitions.Add(new TileTransition(rFrom, cFrom, rTo, cTo, val, val, false));
                    }

                    readIndex += 1;
                }
            }

            changed = false;
            for (int i = 0; i < boardSize; i++)
            {
                if (result[i] != source[i])
                {
                    changed = true;
                    break;
                }
            }

            return result;
        }

        private void ValidateCoordinates(int row, int col)
        {
            if (row < 0 || row >= Size || col < 0 || col >= Size)
            {
                throw new ArgumentOutOfRangeException($"Coordinates ({row}, {col}) are outside the {Size}x{Size} board.");
            }
        }
    }
}
