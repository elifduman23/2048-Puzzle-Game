using System;
using Puzzle2048.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using MoveDirection = Puzzle2048.Core.MoveDirection;

namespace Puzzle2048.Input
{
    /// <summary>
    /// Handles both Windows keyboard (Arrow keys + WASD) and Android touch swipes.
    /// Guarantees at most one move per swipe gesture and avoids conflicts between inputs.
    /// </summary>
    public sealed class InputHandler : MonoBehaviour
    {
        [SerializeField] private float minSwipeDistancePixels = 60f;

        private int _activeFingerId = -1;
        private Vector2 _touchStartPosition;
        private bool _swipeConsumed;
        private bool _inputEnabled = true;

        public event Action<MoveDirection> OnMoveRequested;

        public float MinSwipeDistancePixels => minSwipeDistancePixels;
        public bool IsInputEnabled => _inputEnabled;

        public void SetInputEnabled(bool enabled)
        {
            _inputEnabled = enabled;
            if (!enabled)
            {
                _activeFingerId = -1;
                _swipeConsumed = false;
            }
        }

        private void Update()
        {
            if (!_inputEnabled)
            {
                return;
            }

            if (TryReadKeyboard(out MoveDirection keyDirection))
            {
                OnMoveRequested?.Invoke(keyDirection);
                return;
            }

            ProcessTouchInput();
        }

        private static bool TryReadKeyboard(out MoveDirection direction)
        {
            if (UnityEngine.Input.GetKeyDown(KeyCode.UpArrow) || UnityEngine.Input.GetKeyDown(KeyCode.W))
            {
                direction = MoveDirection.Up;
                return true;
            }

            if (UnityEngine.Input.GetKeyDown(KeyCode.DownArrow) || UnityEngine.Input.GetKeyDown(KeyCode.S))
            {
                direction = MoveDirection.Down;
                return true;
            }

            if (UnityEngine.Input.GetKeyDown(KeyCode.LeftArrow) || UnityEngine.Input.GetKeyDown(KeyCode.A))
            {
                direction = MoveDirection.Left;
                return true;
            }

            if (UnityEngine.Input.GetKeyDown(KeyCode.RightArrow) || UnityEngine.Input.GetKeyDown(KeyCode.D))
            {
                direction = MoveDirection.Right;
                return true;
            }

            direction = default;
            return false;
        }

        private void ProcessTouchInput()
        {
            int touchCount = UnityEngine.Input.touchCount;
            if (touchCount == 0)
            {
                _activeFingerId = -1;
                _swipeConsumed = false;
                return;
            }

            for (int i = 0; i < touchCount; i++)
            {
                Touch touch = UnityEngine.Input.GetTouch(i);

                if (_activeFingerId == -1 && touch.phase == TouchPhase.Began)
                {
                    if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.fingerId))
                    {
                        continue;
                    }

                    _activeFingerId = touch.fingerId;
                    _touchStartPosition = touch.position;
                    _swipeConsumed = false;
                    continue;
                }

                if (touch.fingerId != _activeFingerId)
                {
                    continue;
                }

                if (!_swipeConsumed && (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Ended))
                {
                    Vector2 delta = touch.position - _touchStartPosition;
                    MoveDirection? detected = EvaluateSwipe(delta, minSwipeDistancePixels);
                    if (detected.HasValue)
                    {
                        _swipeConsumed = true;
                        OnMoveRequested?.Invoke(detected.Value);
                    }
                }

                if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    _activeFingerId = -1;
                    _swipeConsumed = false;
                }
            }
        }

        /// <summary>
        /// Pure swipe direction evaluator for deterministic testing.
        /// </summary>
        public static MoveDirection? EvaluateSwipe(Vector2 delta, float minThresholdPixels)
        {
            if (delta.magnitude < minThresholdPixels)
            {
                return null;
            }

            if (Mathf.Abs(delta.x) >= Mathf.Abs(delta.y))
            {
                return delta.x > 0f ? MoveDirection.Right : MoveDirection.Left;
            }

            return delta.y > 0f ? MoveDirection.Up : MoveDirection.Down;
        }
    }
}
