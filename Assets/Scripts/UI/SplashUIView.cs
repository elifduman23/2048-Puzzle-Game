using System;
using Puzzle2048.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Puzzle2048.UI
{
    /// <summary>
    /// Premium Splash screen controller displaying the 2048: Duman logo with
    /// smooth opacity/scale animation, guaranteed auto-transition (2.4s), tap-to-skip, and live localization.
    /// </summary>
    public sealed class SplashUIView : MonoBehaviour
    {
        [Header("Splash References")]
        [SerializeField] private GameObject rootPanel;
        [SerializeField] private CanvasGroup contentGroup;
        [SerializeField] private RectTransform logoFrameTransform;
        [SerializeField] private Image logoImage;
        [SerializeField] private Image glowRingImage;
        [SerializeField] private Button skipButton;
        [SerializeField] private Text subtitleText;
        [SerializeField] private Text skipHintText;

        [Header("Animation Timings (Seconds)")]
        [SerializeField] private float displayDuration = 2.4f;
        [SerializeField] private float fadeInDuration = 0.45f;
        [SerializeField] private float fadeOutDuration = 0.25f;

        private float _elapsed;
        private bool _running;
        private bool _completed;

        public event Action OnSplashCompleted;

        public bool IsVisible => rootPanel != null && rootPanel.activeSelf;
        public bool IsRunning => _running;
        public float DisplayDuration => displayDuration;
        public Image LogoImage => logoImage;
        public Text SkipHintText => skipHintText;

        private void Awake()
        {
            if (skipButton != null)
            {
                skipButton.onClick.AddListener(HandleSkipClick);
            }

            enabled = false;
        }

        private void OnEnable()
        {
            LocalizationManager.OnLanguageChanged += HandleLanguageChanged;
            ApplyLocalization();
        }

        private void OnDisable()
        {
            LocalizationManager.OnLanguageChanged -= HandleLanguageChanged;
        }

        private void OnDestroy()
        {
            if (skipButton != null)
            {
                skipButton.onClick.RemoveListener(HandleSkipClick);
            }
        }

        public void ApplyLocalization()
        {
            if (subtitleText != null)
            {
                subtitleText.text = LocalizationManager.Get("brand_subtitle");
            }

            if (skipHintText != null)
            {
                skipHintText.text = LocalizationManager.Get("splash_skip");
            }
        }

        public void BeginSplash()
        {
            _elapsed = 0f;
            _completed = false;
            _running = true;
            ApplyLocalization();

            if (rootPanel != null)
            {
                rootPanel.SetActive(true);
            }

            ApplyVisualProgress(0f);
            enabled = true;
        }

        public void SetVisible(bool visible)
        {
            if (rootPanel != null)
            {
                rootPanel.SetActive(visible);
            }

            if (!visible)
            {
                _running = false;
                enabled = false;
            }
        }

        public void Skip()
        {
            if (_completed)
            {
                return;
            }

            CompleteSplash();
        }

        public void StepForTest(float deltaTime)
        {
            if (!_running || _completed || deltaTime <= 0f)
            {
                return;
            }

            Advance(deltaTime);
        }

        private void Update()
        {
            if (!_running || _completed)
            {
                enabled = false;
                return;
            }

            float dt = Time.unscaledDeltaTime;
            if (dt <= 0f)
            {
                return;
            }

            Advance(dt);
        }

        private void Advance(float dt)
        {
            _elapsed += dt;
            ApplyVisualProgress(_elapsed);

            if (_elapsed >= displayDuration)
            {
                CompleteSplash();
            }
        }

        private void ApplyVisualProgress(float elapsed)
        {
            float alpha = 1f;
            if (fadeInDuration > 0f && elapsed < fadeInDuration)
            {
                float t = Mathf.Clamp01(elapsed / fadeInDuration);
                alpha = EaseOutCubic(t);
            }
            else if (fadeOutDuration > 0f && elapsed > displayDuration - fadeOutDuration)
            {
                float t = Mathf.Clamp01((displayDuration - elapsed) / fadeOutDuration);
                alpha = t;
            }

            if (contentGroup != null)
            {
                contentGroup.alpha = alpha;
            }

            if (logoFrameTransform != null)
            {
                float scaleT = fadeInDuration > 0f ? Mathf.Clamp01(elapsed / (fadeInDuration * 1.35f)) : 1f;
                float scale = Mathf.Lerp(0.90f, 1.00f, EaseOutCubic(scaleT));
                logoFrameTransform.localScale = new Vector3(scale, scale, 1f);
            }

            if (glowRingImage != null)
            {
                float wave = (Mathf.Sin(elapsed * 2.6f) + 1f) * 0.5f;
                Color c = glowRingImage.color;
                c.a = Mathf.Lerp(0.10f, 0.24f, wave) * alpha;
                glowRingImage.color = c;
            }
        }

        private void CompleteSplash()
        {
            if (_completed)
            {
                return;
            }

            _completed = true;
            _running = false;
            enabled = false;

            if (rootPanel != null)
            {
                rootPanel.SetActive(false);
            }

            if (contentGroup != null)
            {
                contentGroup.alpha = 1f;
            }

            if (logoFrameTransform != null)
            {
                logoFrameTransform.localScale = Vector3.one;
            }

            OnSplashCompleted?.Invoke();
        }

        public bool HasValidReferences()
        {
            return rootPanel != null
                && contentGroup != null
                && logoFrameTransform != null
                && logoImage != null
                && logoImage.sprite != null
                && logoImage.preserveAspect
                && glowRingImage != null
                && skipButton != null
                && displayDuration >= 1.5f
                && displayDuration <= 3.5f;
        }

        public void SetReferences(
            GameObject root,
            CanvasGroup group,
            RectTransform logoFrame,
            Image logo,
            Image glowRing,
            Button skip,
            Text subtitle = null,
            Text skipHint = null)
        {
            rootPanel = root;
            contentGroup = group;
            logoFrameTransform = logoFrame;
            logoImage = logo;
            glowRingImage = glowRing;
            skipButton = skip;
            subtitleText = subtitle;
            skipHintText = skipHint;
        }

        private void HandleLanguageChanged(AppLanguage _) => ApplyLocalization();
        private void HandleSkipClick() => Skip();

        private static float EaseOutCubic(float t)
        {
            float inv = 1f - t;
            return 1f - inv * inv * inv;
        }
    }
}
