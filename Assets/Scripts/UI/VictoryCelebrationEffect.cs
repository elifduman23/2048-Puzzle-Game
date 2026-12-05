using UnityEngine;
using UnityEngine.UI;

namespace Puzzle2048.UI
{
    /// <summary>
    /// Subtle, non-distracting visual celebration for the 2048 Victory overlay.
    /// Uses unscaledDeltaTime and runs only while the VictoryPanel is active.
    /// </summary>
    public sealed class VictoryCelebrationEffect : MonoBehaviour
    {
        [SerializeField] private RectTransform badgeTransform;
        [SerializeField] private Image haloImage;
        [SerializeField] private float entranceDuration = 0.22f;
        [SerializeField] private float pulseSpeed = 2.4f;
        [SerializeField] private float pulseAmplitude = 0.04f;

        private float _elapsed;

        private void OnEnable()
        {
            _elapsed = 0f;
            transform.localScale = Vector3.one * 0.92f;
            if (badgeTransform != null)
            {
                badgeTransform.localScale = Vector3.one;
            }
        }

        private void OnDisable()
        {
            transform.localScale = Vector3.one;
            if (badgeTransform != null)
            {
                badgeTransform.localScale = Vector3.one;
            }
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            if (dt <= 0f)
            {
                return;
            }

            _elapsed += dt;

            if (_elapsed < entranceDuration)
            {
                float t = Mathf.Clamp01(_elapsed / entranceDuration);
                float inv = 1f - t;
                float eased = 1f - inv * inv * inv;
                transform.localScale = Vector3.one * Mathf.Lerp(0.92f, 1f, eased);
            }
            else
            {
                transform.localScale = Vector3.one;
            }

            float wave = (Mathf.Sin(_elapsed * pulseSpeed) + 1f) * 0.5f;
            if (badgeTransform != null)
            {
                badgeTransform.localScale = Vector3.one * (1f + wave * pulseAmplitude);
            }

            if (haloImage != null)
            {
                Color c = haloImage.color;
                c.a = Mathf.Lerp(0.16f, 0.36f, wave);
                haloImage.color = c;
            }
        }

        public bool HasValidReferences()
        {
            return badgeTransform != null && haloImage != null;
        }

        public void SetReferences(RectTransform badge, Image halo)
        {
            badgeTransform = badge;
            haloImage = halo;
        }
    }
}
