using UnityEngine;
using UnityEngine.UI;

namespace Puzzle2048.UI
{
    /// <summary>
    /// Renders a single tile cell on the 4x4 board.
    /// </summary>
    public sealed class TileCellView : MonoBehaviour
    {
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Text valueText;

        public void SetValue(int value)
        {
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
                    valueText.fontSize = TileVisualStyle.GetFontSize(value);
                }
            }
        }

        public void SetReferences(Image background, Text label)
        {
            backgroundImage = background;
            valueText = label;
        }
    }
}
