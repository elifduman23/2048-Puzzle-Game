using UnityEngine;

namespace Puzzle2048.UI
{
    /// <summary>
    /// Applies Screen.safeArea insets to the UI container so notches, status bars,
    /// and gesture bars never overlap interactive elements on Android/mobile devices.
    /// Zero per-frame Update overhead; updates only on enable or screen dimension change.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeAreaController : MonoBehaviour
    {
        private RectTransform _rectTransform;
        private Rect _lastAppliedSafeArea;
        private Vector2Int _lastScreenSize;

        public Rect LastAppliedSafeArea => _lastAppliedSafeArea;

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
            RefreshFromScreen();
        }

        private void OnEnable()
        {
            if (_rectTransform == null)
            {
                _rectTransform = GetComponent<RectTransform>();
            }

            RefreshFromScreen();
        }

        private void OnRectTransformDimensionsChange()
        {
            if (_rectTransform == null)
            {
                _rectTransform = GetComponent<RectTransform>();
            }

            RefreshFromScreen();
        }

        public void RefreshFromScreen()
        {
            ApplySafeArea(Screen.safeArea, Screen.width, Screen.height);
        }

        /// <summary>
        /// Deterministically applies normalized safe-area anchors (supports automated multi-device testing).
        /// </summary>
        public void ApplySafeArea(Rect safeAreaPixels, int screenWidth, int screenHeight)
        {
            if (_rectTransform == null)
            {
                _rectTransform = GetComponent<RectTransform>();
            }

            if (_rectTransform == null || screenWidth <= 0 || screenHeight <= 0)
            {
                return;
            }

            Vector2 anchorMin = new Vector2(
                Mathf.Clamp01(safeAreaPixels.x / screenWidth),
                Mathf.Clamp01(safeAreaPixels.y / screenHeight));
            Vector2 anchorMax = new Vector2(
                Mathf.Clamp01((safeAreaPixels.x + safeAreaPixels.width) / screenWidth),
                Mathf.Clamp01((safeAreaPixels.y + safeAreaPixels.height) / screenHeight));

            if (anchorMax.x <= anchorMin.x || anchorMax.y <= anchorMin.y)
            {
                anchorMin = Vector2.zero;
                anchorMax = Vector2.one;
            }

            _rectTransform.anchorMin = anchorMin;
            _rectTransform.anchorMax = anchorMax;
            _rectTransform.offsetMin = Vector2.zero;
            _rectTransform.offsetMax = Vector2.zero;

            _lastAppliedSafeArea = safeAreaPixels;
            _lastScreenSize = new Vector2Int(screenWidth, screenHeight);
        }

        public bool HasValidAnchors()
        {
            if (_rectTransform == null)
            {
                _rectTransform = GetComponent<RectTransform>();
            }

            return _rectTransform != null
                && _rectTransform.anchorMin.x >= 0f
                && _rectTransform.anchorMin.y >= 0f
                && _rectTransform.anchorMax.x <= 1f
                && _rectTransform.anchorMax.y <= 1f
                && _rectTransform.anchorMax.x > _rectTransform.anchorMin.x
                && _rectTransform.anchorMax.y > _rectTransform.anchorMin.y;
        }
    }
}
