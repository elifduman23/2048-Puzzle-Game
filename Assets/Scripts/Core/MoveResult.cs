namespace Puzzle2048.Core
{
    public readonly struct MoveResult
    {
        public bool Moved { get; }
        public int ScoreGained { get; }
        public bool WonThisMove { get; }
        public bool IsGameOver { get; }
        public bool SpawnedTile { get; }
        public int SpawnedRow { get; }
        public int SpawnedCol { get; }
        public int SpawnedValue { get; }

        public MoveResult(
            bool moved,
            int scoreGained,
            bool wonThisMove,
            bool isGameOver,
            bool spawnedTile,
            int spawnedRow,
            int spawnedCol,
            int spawnedValue)
        {
            Moved = moved;
            ScoreGained = scoreGained;
            WonThisMove = wonThisMove;
            IsGameOver = isGameOver;
            SpawnedTile = spawnedTile;
            SpawnedRow = spawnedRow;
            SpawnedCol = spawnedCol;
            SpawnedValue = spawnedValue;
        }

        public static MoveResult NotMoved()
        {
            return new MoveResult(false, 0, false, false, false, -1, -1, 0);
        }
    }
}
