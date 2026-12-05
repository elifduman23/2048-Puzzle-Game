using System;
using System.Collections.Generic;

namespace Puzzle2048.Core
{
    /// <summary>
    /// Describes a single tile's movement (and optional merge) during one board move.
    /// </summary>
    public readonly struct TileTransition
    {
        public int FromRow { get; }
        public int FromCol { get; }
        public int ToRow { get; }
        public int ToCol { get; }
        public int Value { get; }
        public int MergedResultValue { get; }
        public bool IsMerge { get; }

        public TileTransition(
            int fromRow,
            int fromCol,
            int toRow,
            int toCol,
            int value,
            int mergedResultValue,
            bool isMerge)
        {
            FromRow = fromRow;
            FromCol = fromCol;
            ToRow = toRow;
            ToCol = toCol;
            Value = value;
            MergedResultValue = mergedResultValue;
            IsMerge = isMerge;
        }
    }

    public readonly struct MoveResult
    {
        private static readonly TileTransition[] EmptyTransitions = Array.Empty<TileTransition>();

        public bool Moved { get; }
        public int ScoreGained { get; }
        public bool WonThisMove { get; }
        public bool IsGameOver { get; }
        public bool SpawnedTile { get; }
        public int SpawnedRow { get; }
        public int SpawnedCol { get; }
        public int SpawnedValue { get; }
        public int MergeCount { get; }
        public IReadOnlyList<TileTransition> Transitions { get; }

        public MoveResult(
            bool moved,
            int scoreGained,
            bool wonThisMove,
            bool isGameOver,
            bool spawnedTile,
            int spawnedRow,
            int spawnedCol,
            int spawnedValue,
            int mergeCount = 0,
            IReadOnlyList<TileTransition> transitions = null)
        {
            Moved = moved;
            ScoreGained = scoreGained;
            WonThisMove = wonThisMove;
            IsGameOver = isGameOver;
            SpawnedTile = spawnedTile;
            SpawnedRow = spawnedRow;
            SpawnedCol = spawnedCol;
            SpawnedValue = spawnedValue;
            MergeCount = mergeCount;
            Transitions = transitions ?? EmptyTransitions;
        }

        public static MoveResult NotMoved()
        {
            return new MoveResult(false, 0, false, false, false, -1, -1, 0, 0, EmptyTransitions);
        }
    }
}
