using System;
using Puzzle2048.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Puzzle2048.UI
{
    /// <summary>
    /// Presentation controller for the dedicated Theme Selection screen (4 AI themes with visual preview thumbnails
    /// and a golden highlight frame on the active theme).
    /// </summary>
    public sealed class ThemeSelectionUIView : MonoBehaviour
    {
        [Serializable]
        public sealed class ThemeCardSlot
        {
            public GameThemeId ThemeId;
            public Button Button;
            public Image PreviewImage;
            public Image BorderOutline;
            public Image BadgeBackground;
            public Text BadgeLabel;
            public Text TitleLabel;
            public Text SubtitleLabel;
        }

        [SerializeField] private GameObject rootPanel;
        [SerializeField] private Text titleText;
        [SerializeField] private Text subtitleText;
        [SerializeField] private Button backButton;
        [SerializeField] private Text backButtonLabel;
        [SerializeField] private ThemeCardSlot[] themeCards;

        public event Action<GameThemeId> OnThemeSelected;
        public event Action OnBackClicked;

        public bool IsVisible => rootPanel != null && rootPanel.activeSelf;
        public GameThemeId SelectedTheme { get; private set; } = GameThemeId.Duman;
        public ThemeCardSlot[] ThemeCards => themeCards;

        private void Awake()
        {
            if (backButton != null)
            {
                backButton.onClick.AddListener(HandleBackClick);
            }

            if (themeCards != null)
            {
                for (int i = 0; i < themeCards.Length; i++)
                {
                    ThemeCardSlot slot = themeCards[i];
                    if (slot != null && slot.Button != null)
                    {
                        GameThemeId capturedId = slot.ThemeId;
                        slot.Button.onClick.AddListener(() => HandleThemeClick(capturedId));
                    }
                }
            }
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
            if (backButton != null)
            {
                backButton.onClick.RemoveListener(HandleBackClick);
            }
        }

        public void SetVisible(bool visible)
        {
            if (rootPanel != null)
            {
                rootPanel.SetActive(visible);
            }
        }

        public void Render(GameThemeId selectedTheme)
        {
            SelectedTheme = selectedTheme;
            ApplyLocalization();
            RefreshSelectionVisuals();
        }

        public void ApplyLocalization()
        {
            if (titleText != null)
            {
                titleText.text = LocalizationManager.Get("themes_title");
            }

            if (subtitleText != null)
            {
                subtitleText.text = LocalizationManager.Get("themes_subtitle");
            }

            if (backButtonLabel != null)
            {
                backButtonLabel.text = LocalizationManager.Get("settings_back");
            }

            if (themeCards != null)
            {
                for (int i = 0; i < themeCards.Length; i++)
                {
                    ThemeCardSlot slot = themeCards[i];
                    if (slot == null)
                    {
                        continue;
                    }

                    ThemePalette palette = ThemePalette.Get(slot.ThemeId);
                    if (slot.TitleLabel != null)
                    {
                        slot.TitleLabel.text = LocalizationManager.Get(palette.NameKey);
                    }

                    if (slot.SubtitleLabel != null)
                    {
                        slot.SubtitleLabel.text = LocalizationManager.Get(palette.SubtitleKey);
                    }
                }
            }

            RefreshSelectionVisuals();
        }

        public bool HasValidReferences()
        {
            if (rootPanel == null || titleText == null || subtitleText == null || backButton == null || themeCards == null || themeCards.Length != 4)
            {
                return false;
            }

            for (int i = 0; i < themeCards.Length; i++)
            {
                ThemeCardSlot slot = themeCards[i];
                if (slot == null || slot.Button == null || slot.PreviewImage == null || slot.PreviewImage.sprite == null || slot.BorderOutline == null || slot.TitleLabel == null)
                {
                    return false;
                }
            }

            return true;
        }

        public void SetReferences(
            GameObject root,
            Text title,
            Text subtitle,
            Button back,
            Text backLbl,
            ThemeCardSlot[] cards)
        {
            rootPanel = root;
            titleText = title;
            subtitleText = subtitle;
            backButton = back;
            backButtonLabel = backLbl;
            themeCards = cards;
        }

        public void TriggerThemeForTest(GameThemeId themeId) => HandleThemeClick(themeId);
        public void TriggerBackForTest() => HandleBackClick();

        private void RefreshSelectionVisuals()
        {
            if (themeCards == null)
            {
                return;
            }

            string selectedText = LocalizationManager.Get("themes_selected");
            string hintText = LocalizationManager.Get("themes_apply_hint");

            for (int i = 0; i < themeCards.Length; i++)
            {
                ThemeCardSlot slot = themeCards[i];
                if (slot == null)
                {
                    continue;
                }

                bool isSelected = slot.ThemeId == SelectedTheme;
                if (slot.BorderOutline != null)
                {
                    slot.BorderOutline.color = isSelected ? UIThemePalette.AccentGold : UIThemePalette.DividerLine;
                }

                if (slot.BadgeBackground != null)
                {
                    slot.BadgeBackground.color = isSelected ? UIThemePalette.AccentGold : UIThemePalette.Hex(0x14, 0x18, 0x22, 210);
                }

                if (slot.BadgeLabel != null)
                {
                    slot.BadgeLabel.text = isSelected ? selectedText : hintText;
                    slot.BadgeLabel.color = isSelected ? UIThemePalette.TextOnGold : UIThemePalette.TextSecondary;
                }
            }
        }

        private void HandleLanguageChanged(AppLanguage _)
        {
            ApplyLocalization();
        }

        private void HandleThemeClick(GameThemeId themeId)
        {
            OnThemeSelected?.Invoke(themeId);
        }

        private void HandleBackClick()
        {
            OnBackClicked?.Invoke();
        }
    }
}
