using UnityEngine;
using UnityEngine.UI;

namespace Puzzle2048.UI
{
    /// <summary>
    /// Renders a single tile cell on the NxN (3x3, 4x4, 5x5) board with responsive font scaling and animation helpers.
    /// </summary>
    public sealed class TileCellView : MonoBehaviour
    {
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Text valueText;

        private float _fontScale = 1f;

        public int CurrentValue { get; private set; }
        public RectTransform RectTransform => (RectTransform)transform;

        public void SetFontScale(float scale)
        {
            _fontScale = Mathf.Clamp(scale, 0.55f, 1.35f);
            if (valueText != null && CurrentValue > 0)
            {
                valueText.fontSize = Mathf.Max(18, Mathf.RoundToInt(TileVisualStyle.GetFontSize(CurrentValue) * _fontScale));
            }
        }

        public void SetValue(int value)
        {
            CurrentValue = value;

            if (backgroundImage != null)
            {
                backgroundImage.color = TileVisualStyle.GetBackgroundColor(value);
            }

            if (valueText != null)
            {
                if (value <= 0)
                {
                    valueText.text = string.Empty;
                }
                else
                {
                    valueText.text = value.ToString();
                    valueText.color = TileVisualStyle.GetTextColor(value);
                    valueText.fontSize = Mathf.Max(18, Mathf.RoundToInt(TileVisualStyle.GetFontSize(value) * _fontScale));
                }
            }
        }

        public void SetVisualScale(float scale)
        {
            transform.localScale = new Vector3(scale, scale, 1f);
        }

        public void ResetVisualScale()
        {
            transform.localScale = Vector3.one;
        }

        public void SetReferences(Image background, Text label)
        {
            backgroundImage = background;
            valueText = label;
        }
    }
}
