using System.Collections.Generic;
using Puzzle2048.Core;
using UnityEngine;

namespace Puzzle2048.UI
{
    /// <summary>
    /// Animates 2048 tile sliding, merge punch, and spawn scale-in using a pre-allocated pool.
    /// Runs Update only while an animation is active (zero idle overhead) and snaps cleanly on rapid moves.
    /// Respects Time.timeScale == 0 during Pause.
    /// </summary>
    public sealed class TileAnimationController : MonoBehaviour
    {
        private enum AnimationPhase
        {
            Idle,
            Sliding,
            Effects
        }

        private struct ActiveGhost
        {
            public TileCellView View;
            public Vector2 StartPos;
            public Vector2 EndPos;
        }

        [Header("Animation Timings (Seconds)")]
        [SerializeField] private float slideDuration = 0.105f;
        [SerializeField] private float effectDuration = 0.14f;
        [SerializeField] private float mergePunchAmplitude = 0.18f;
        [SerializeField] private float spawnInitialScale = 0.20f;

        [Header("Pre-Allocated Slide Pool (Sibling of BoardPanel under GameContainer)")]
        [SerializeField] private RectTransform slideLayer;
        [SerializeField] private TileCellView[] ghostPool = new TileCellView[BoardModel.GridSize * BoardModel.GridSize];

        private readonly List<ActiveGhost> _activeGhosts = new List<ActiveGhost>(BoardModel.GridSize * BoardModel.GridSize);
        private readonly List<int> _mergedCellIndices = new List<int>(8);
        private readonly List<int> _spawnedCellIndices = new List<int>(4);

        private AnimationPhase _phase = AnimationPhase.Idle;
        private float _elapsed;
        private BoardModel _pendingModel;
        private TileCellView[] _targetCells;

        public bool IsAnimating => _phase != AnimationPhase.Idle;
        public int ActiveGhostCount => _activeGhosts.Count;
        public int ActiveMergeEffectCount => _mergedCellIndices.Count;
        public int ActiveSpawnEffectCount => _spawnedCellIndices.Count;

        private void Awake()
        {
            HideAllGhosts();
            enabled = false;
        }

        private void OnDisable()
        {
            if (_phase != AnimationPhase.Idle && _targetCells != null)
            {
                SnapToModel(_pendingModel, _targetCells);
            }
        }

        private void Update()
        {
            if (_phase == AnimationPhase.Idle)
            {
                enabled = false;
                return;
            }

            float dt = Time.deltaTime;
            if (dt <= 0f)
            {
                // Respect Time.timeScale == 0 (Pause freezes gameplay animations cleanly)
                return;
            }

            AdvanceAnimation(dt);
        }

        /// <summary>
        /// Deterministically steps animation time (used both by Update and automated tests).
        /// </summary>
        public void StepForTest(float deltaTime)
        {
            if (_phase == AnimationPhase.Idle || deltaTime <= 0f)
            {
                return;
            }

            AdvanceAnimation(deltaTime);
        }

        /// <summary>
        /// Plays slide -> merge punch + spawn scale-in for a valid move.
        /// Immediately settles any previous in-flight animation to stay synchronized on rapid inputs.
        /// </summary>
        public void PlayMoveAnimation(BoardModel model, MoveResult result, TileCellView[] staticCells)
        {
            if (model == null || staticCells == null || staticCells.Length != BoardModel.GridSize * BoardModel.GridSize)
            {
                return;
            }

            // Guarantee zero desync on rapid consecutive moves
            SnapToModel(model, staticCells);

            if (!result.Moved)
            {
                return;
            }

            _pendingModel = model;
            _targetCells = staticCells;
            _activeGhosts.Clear();
            _mergedCellIndices.Clear();
            _spawnedCellIndices.Clear();

            bool[] hiddenDestinations = new bool[staticCells.Length];

            if (result.Transitions != null && HasValidPool())
            {
                int ghostIndex = 0;
                for (int i = 0; i < result.Transitions.Count && ghostIndex < ghostPool.Length; i++)
                {
                    TileTransition tr = result.Transitions[i];
                    int fromIdx = tr.FromRow * BoardModel.GridSize + tr.FromCol;
                    int toIdx = tr.ToRow * BoardModel.GridSize + tr.ToCol;

                    if (tr.IsMerge && !_mergedCellIndices.Contains(toIdx))
                    {
                        _mergedCellIndices.Add(toIdx);
                    }

                    bool physicallyMoved = tr.FromRow != tr.ToRow || tr.FromCol != tr.ToCol;
                    if (!physicallyMoved && !tr.IsMerge)
                    {
                        continue;
                    }

                    hiddenDestinations[toIdx] = true;
                    TileCellView ghost = ghostPool[ghostIndex++];
                    ghost.gameObject.SetActive(true);
                    ghost.SetValue(tr.Value);
                    ghost.ResetVisualScale();

                    Vector2 startPos = staticCells[fromIdx].RectTransform.anchoredPosition;
                    Vector2 endPos = staticCells[toIdx].RectTransform.anchoredPosition;
                    ghost.RectTransform.anchoredPosition = startPos;

                    _activeGhosts.Add(new ActiveGhost
                    {
                        View = ghost,
                        StartPos = startPos,
                        EndPos = endPos
                    });
                }
            }

            if (result.SpawnedTile && result.SpawnedRow >= 0 && result.SpawnedCol >= 0)
            {
                int spawnIdx = result.SpawnedRow * BoardModel.GridSize + result.SpawnedCol;
                _spawnedCellIndices.Add(spawnIdx);
                hiddenDestinations[spawnIdx] = true;
            }

            if (_activeGhosts.Count > 0)
            {
                // Keep static board showing stationary tiles while sliding/spawned cells appear empty underneath
                for (int r = 0; r < BoardModel.GridSize; r++)
                {
                    for (int c = 0; c < BoardModel.GridSize; c++)
                    {
                        int idx = r * BoardModel.GridSize + c;
                        staticCells[idx].ResetVisualScale();
                        staticCells[idx].SetValue(hiddenDestinations[idx] ? 0 : model.GetTile(r, c));
                    }
                }

                if (slideLayer != null)
                {
                    slideLayer.gameObject.SetActive(true);
                }

                _phase = AnimationPhase.Sliding;
                _elapsed = 0f;
                enabled = true;
            }
            else if (_mergedCellIndices.Count > 0 || _spawnedCellIndices.Count > 0)
            {
                BeginEffectsPhase();
            }
            else
            {
                SnapToModel(model, staticCells);
            }
        }

        /// <summary>
        /// Plays gentle scale-in on the initial tiles after Reset / StartNewGame.
        /// </summary>
        public void PlaySpawnResetAnimation(BoardModel model, TileCellView[] staticCells)
        {
            if (model == null || staticCells == null || staticCells.Length != BoardModel.GridSize * BoardModel.GridSize)
            {
                return;
            }

            SnapToModel(model, staticCells);

            _pendingModel = model;
            _targetCells = staticCells;
            _activeGhosts.Clear();
            _mergedCellIndices.Clear();
            _spawnedCellIndices.Clear();

            for (int r = 0; r < BoardModel.GridSize; r++)
            {
                for (int c = 0; c < BoardModel.GridSize; c++)
                {
                    if (model.GetTile(r, c) > 0)
                    {
                        int idx = r * BoardModel.GridSize + c;
                        _spawnedCellIndices.Add(idx);
                    }
                }
            }

            if (_spawnedCellIndices.Count > 0)
            {
                BeginEffectsPhase();
            }
        }

        /// <summary>
        /// Immediately cancels active animations and syncs all 16 static tiles to the exact BoardModel state.
        /// </summary>
        public void SnapToModel(BoardModel model, TileCellView[] staticCells)
        {
            _phase = AnimationPhase.Idle;
            _elapsed = 0f;
            _activeGhosts.Clear();
            _mergedCellIndices.Clear();
            _spawnedCellIndices.Clear();
            HideAllGhosts();

            if (staticCells != null && staticCells.Length == BoardModel.GridSize * BoardModel.GridSize)
            {
                for (int r = 0; r < BoardModel.GridSize; r++)
                {
                    for (int c = 0; c < BoardModel.GridSize; c++)
                    {
                        int idx = r * BoardModel.GridSize + c;
                        if (staticCells[idx] != null)
                        {
                            staticCells[idx].ResetVisualScale();
                            if (model != null)
                            {
                                staticCells[idx].SetValue(model.GetTile(r, c));
                            }
                        }
                    }
                }
            }

            enabled = false;
        }

        public bool HasValidReferences()
        {
            return HasValidPool();
        }

        public void SetReferences(RectTransform layer, TileCellView[] pool)
        {
            slideLayer = layer;
            ghostPool = pool;
        }

        private void AdvanceAnimation(float dt)
        {
            _elapsed += dt;

            if (_phase == AnimationPhase.Sliding)
            {
                float t = slideDuration > 0f ? Mathf.Clamp01(_elapsed / slideDuration) : 1f;
                float eased = EaseOutCubic(t);

                for (int i = 0; i < _activeGhosts.Count; i++)
                {
                    ActiveGhost g = _activeGhosts[i];
                    if (g.View != null)
                    {
                        g.View.RectTransform.anchoredPosition = Vector2.LerpUnclamped(g.StartPos, g.EndPos, eased);
                    }
                }

                if (t >= 1f)
                {
                    float remaining = Mathf.Max(0f, _elapsed - slideDuration);
                    HideAllGhosts();
                    _activeGhosts.Clear();
                    BeginEffectsPhase();
                    if (_phase == AnimationPhase.Effects && remaining > 0f)
                    {
                        AdvanceAnimation(remaining);
                    }
                }

                return;
            }

            if (_phase == AnimationPhase.Effects)
            {
                float t = effectDuration > 0f ? Mathf.Clamp01(_elapsed / effectDuration) : 1f;

                float mergeScale = 1f + Mathf.Sin(t * Mathf.PI) * mergePunchAmplitude;
                for (int i = 0; i < _mergedCellIndices.Count; i++)
                {
                    int idx = _mergedCellIndices[i];
                    if (_targetCells != null && _targetCells[idx] != null)
                    {
                        _targetCells[idx].SetVisualScale(mergeScale);
                    }
                }

                float spawnScale = Mathf.LerpUnclamped(spawnInitialScale, 1f, EaseOutBack(t));
                for (int i = 0; i < _spawnedCellIndices.Count; i++)
                {
                    int idx = _spawnedCellIndices[i];
                    if (_targetCells != null && _targetCells[idx] != null)
                    {
                        _targetCells[idx].SetVisualScale(spawnScale);
                    }
                }

                if (t >= 1f)
                {
                    SnapToModel(_pendingModel, _targetCells);
                }
            }
        }

        private void BeginEffectsPhase()
        {
            if (_pendingModel != null && _targetCells != null)
            {
                for (int r = 0; r < BoardModel.GridSize; r++)
                {
                    for (int c = 0; c < BoardModel.GridSize; c++)
                    {
                        int idx = r * BoardModel.GridSize + c;
                        if (_targetCells[idx] != null)
                        {
                            _targetCells[idx].SetValue(_pendingModel.GetTile(r, c));
                            _targetCells[idx].ResetVisualScale();
                        }
                    }
                }

                for (int i = 0; i < _spawnedCellIndices.Count; i++)
                {
                    int idx = _spawnedCellIndices[i];
                    if (_targetCells[idx] != null)
                    {
                        _targetCells[idx].SetVisualScale(spawnInitialScale);
                    }
                }
            }

            if (_mergedCellIndices.Count == 0 && _spawnedCellIndices.Count == 0)
            {
                SnapToModel(_pendingModel, _targetCells);
                return;
            }

            _phase = AnimationPhase.Effects;
            _elapsed = 0f;
            enabled = true;
        }

        private void HideAllGhosts()
        {
            if (ghostPool != null)
            {
                for (int i = 0; i < ghostPool.Length; i++)
                {
                    if (ghostPool[i] != null)
                    {
                        ghostPool[i].gameObject.SetActive(false);
                    }
                }
            }

            if (slideLayer != null)
            {
                slideLayer.gameObject.SetActive(false);
            }
        }

        private bool HasValidPool()
        {
            if (slideLayer == null || ghostPool == null || ghostPool.Length != BoardModel.GridSize * BoardModel.GridSize)
            {
                return false;
            }

            for (int i = 0; i < ghostPool.Length; i++)
            {
                if (ghostPool[i] == null)
                {
                    return false;
                }
            }

            return true;
        }

        private static float EaseOutCubic(float t)
        {
            float inv = 1f - t;
            return 1f - inv * inv * inv;
        }

        private static float EaseOutBack(float t)
        {
            const float c1 = 1.35f;
            const float c3 = c1 + 1f;
            float p = t - 1f;
            return 1f + c3 * p * p * p + c1 * p * p;
        }
    }
}
