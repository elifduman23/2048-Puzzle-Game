using System;
using System.Collections.Generic;
using Puzzle2048.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using MoveDirection = Puzzle2048.Core.MoveDirection;

namespace Puzzle2048.Input
{
    /// <summary>
    /// Handles both Windows keyboard (Arrow keys + WASD) and Android touch swipes.
    /// Guarantees at most one move per swipe gesture and ignores touches starting on interactive Buttons
    /// while allowing swipes anywhere on the board or dark background UI.
    /// </summary>
    public sealed class InputHandler : MonoBehaviour
    {
        [SerializeField] private float minSwipeDistancePixels = 55f;

        private readonly List<RaycastResult> _uiRaycastBuffer = new List<RaycastResult>(8);
        private EventSystem _cachedEventSystem;
        private PointerEventData _cachedPointerData;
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

            float effectiveThreshold = GetEffectiveSwipeThresholdPixels();

            for (int i = 0; i < touchCount; i++)
            {
                Touch touch = UnityEngine.Input.GetTouch(i);

                if (_activeFingerId == -1 && touch.phase == TouchPhase.Began)
                {
                    if (IsPointerOverInteractiveUI(touch.position))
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
                    MoveDirection? detected = EvaluateSwipe(delta, effectiveThreshold);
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

        private float GetEffectiveSwipeThresholdPixels()
        {
            if (Screen.dpi > 0f)
            {
                // ~0.22 inch swipe across any Android screen DPI (clamped for comfort)
                return Mathf.Clamp(Screen.dpi * 0.22f, 40f, 110f);
            }

            return minSwipeDistancePixels;
        }

        /// <summary>
        /// Returns true ONLY when the touch starts on an active interactive UI control (e.g. Button),
        /// never blocking swipes over non-interactive board/background Canvas images.
        /// </summary>
        public bool IsPointerOverInteractiveUI(Vector2 screenPosition)
        {
            EventSystem eventSystem = EventSystem.current;
            if (eventSystem == null)
            {
                return false;
            }

            if (_cachedPointerData == null || _cachedEventSystem != eventSystem)
            {
                _cachedEventSystem = eventSystem;
                _cachedPointerData = new PointerEventData(eventSystem);
            }

            _cachedPointerData.Reset();
            _cachedPointerData.position = screenPosition;

            _uiRaycastBuffer.Clear();
            eventSystem.RaycastAll(_cachedPointerData, _uiRaycastBuffer);

            for (int i = 0; i < _uiRaycastBuffer.Count; i++)
            {
                GameObject hitObj = _uiRaycastBuffer[i].gameObject;
                if (hitObj == null)
                {
                    continue;
                }

                Selectable selectable = hitObj.GetComponentInParent<Selectable>();
                if (selectable != null && selectable.IsInteractable())
                {
                    return true;
                }
            }

            return false;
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
