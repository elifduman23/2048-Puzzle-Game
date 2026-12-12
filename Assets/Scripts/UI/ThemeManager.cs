using System;
using Puzzle2048.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Puzzle2048.UI
{
    /// <summary>
    /// Applies the active GameThemeId across the global AI background image, top accent strip,
    /// board backdrop, screen scrims, and UI card surfaces instantaneously without restarting gameplay.
    /// </summary>
    public sealed class ThemeManager : MonoBehaviour
    {
        [Header("AI Theme Background Sprites")]
        [SerializeField] private Sprite dumanBackgroundSprite;
        [SerializeField] private Sprite midnightBlueBackgroundSprite;
        [SerializeField] private Sprite emeraldForestBackgroundSprite;
        [SerializeField] private Sprite crimsonNightBackgroundSprite;

        [Header("Scene Visual Targets")]
        [SerializeField] private Image globalBackgroundImage;
        [SerializeField] private Image topAccentStripImage;
        [SerializeField] private Image boardBackdropImage;
        [SerializeField] private Image[] cardSurfaceImages;
        [SerializeField] private Image[] screenScrimImages;

        public GameThemeId CurrentTheme { get; private set; } = GameThemeId.Duman;

        public event Action<GameThemeId> OnThemeApplied;

        public Image GlobalBackgroundImage => globalBackgroundImage;
        public Image TopAccentStripImage => topAccentStripImage;
        public Image BoardBackdropImage => boardBackdropImage;

        private void Awake()
        {
            GameSettings.Load();
            ApplyTheme(GameSettings.Theme);
        }

        public Sprite GetThemeSprite(GameThemeId themeId)
        {
            switch (themeId)
            {
                case GameThemeId.MidnightBlue:
                    return midnightBlueBackgroundSprite;
                case GameThemeId.EmeraldForest:
                    return emeraldForestBackgroundSprite;
                case GameThemeId.CrimsonNight:
                    return crimsonNightBackgroundSprite;
                default:
                    return dumanBackgroundSprite;
            }
        }

        public void ApplyTheme(GameThemeId themeId)
        {
            CurrentTheme = themeId;
            ThemePalette palette = ThemePalette.Get(themeId);
            Sprite bgSprite = GetThemeSprite(themeId);

            if (globalBackgroundImage != null)
            {
                globalBackgroundImage.sprite = bgSprite;
                globalBackgroundImage.preserveAspect = false;
                globalBackgroundImage.color = bgSprite != null ? palette.BackgroundSpriteTint : palette.BackgroundFallback;
            }

            if (topAccentStripImage != null)
            {
                topAccentStripImage.color = palette.TopAccentStrip;
            }

            if (boardBackdropImage != null)
            {
                boardBackdropImage.color = palette.BoardBackdrop;
            }

            if (cardSurfaceImages != null)
            {
                for (int i = 0; i < cardSurfaceImages.Length; i++)
                {
                    if (cardSurfaceImages[i] != null)
                    {
                        cardSurfaceImages[i].color = palette.CardSurface;
                    }
                }
            }

            if (screenScrimImages != null)
            {
                for (int i = 0; i < screenScrimImages.Length; i++)
                {
                    if (screenScrimImages[i] != null)
                    {
                        screenScrimImages[i].color = palette.ScreenBackdropScrim;
                    }
                }
            }

            OnThemeApplied?.Invoke(CurrentTheme);
        }

        public bool HasValidReferences()
        {
            return globalBackgroundImage != null
                && topAccentStripImage != null
                && boardBackdropImage != null
                && dumanBackgroundSprite != null
                && midnightBlueBackgroundSprite != null
                && emeraldForestBackgroundSprite != null
                && crimsonNightBackgroundSprite != null;
        }

        public void SetReferences(
            Sprite dumanSprite,
            Sprite midnightSprite,
            Sprite emeraldSprite,
            Sprite crimsonSprite,
            Image globalBg,
            Image topStrip,
            Image boardBg,
            Image[] cards,
            Image[] scrims)
        {
            dumanBackgroundSprite = dumanSprite;
            midnightBlueBackgroundSprite = midnightSprite;
            emeraldForestBackgroundSprite = emeraldSprite;
            crimsonNightBackgroundSprite = crimsonSprite;
            globalBackgroundImage = globalBg;
            topAccentStripImage = topStrip;
            boardBackdropImage = boardBg;
            cardSurfaceImages = cards;
            screenScrimImages = scrims;
        }
    }
}
