using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Puzzle2048.UI
{
    /// <summary>
    /// Subtle, tactile hover and press scale feedback for UI buttons.
    /// Uses unscaledDeltaTime so it stays responsive when Time.timeScale == 0 (Pause)
    /// and disables Update automatically when idle.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public sealed class UIButtonFeedback : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private float hoverScale = 1.025f;
        [SerializeField] private float pressedScale = 0.96f;
        [SerializeField] private float lerpSpeed = 20f;

        private Button _button;
        private bool _isHovered;
        private bool _isPressed;
        private float _targetScale = 1f;

        private void Awake()
        {
            _button = GetComponent<Button>();
            enabled = false;
        }

        private void OnDisable()
        {
            _isHovered = false;
            _isPressed = false;
            _targetScale = 1f;
            transform.localScale = Vector3.one;
            enabled = false;
        }

        private void Update()
        {
            float current = transform.localScale.x;
            float next = Mathf.Lerp(current, _targetScale, Mathf.Clamp01(Time.unscaledDeltaTime * lerpSpeed));
            if (Mathf.Abs(next - _targetScale) < 0.001f)
            {
                transform.localScale = Vector3.one * _targetScale;
                enabled = false;
                return;
            }

            transform.localScale = Vector3.one * next;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (_button != null && !_button.interactable)
            {
                return;
            }

            _isHovered = true;
            UpdateTargetScale();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _isHovered = false;
            _isPressed = false;
            UpdateTargetScale();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_button != null && !_button.interactable)
            {
                return;
            }

            _isPressed = true;
            UpdateTargetScale();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _isPressed = false;
            UpdateTargetScale();
        }

        private void UpdateTargetScale()
        {
            if (_isPressed)
            {
                _targetScale = pressedScale;
            }
            else if (_isHovered)
            {
                _targetScale = hoverScale;
            }
            else
            {
                _targetScale = 1f;
            }

            enabled = true;
        }
    }
}
