using System;
using Puzzle2048.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Puzzle2048.UI
{
    /// <summary>
    /// Presentation controller for the How to Play guide screen (NASIL OYNANIR? / HOW TO PLAY?).
    /// Displays all 9 core 2048 rules and platform-appropriate controls (Android touch vs Windows keyboard)
    /// with live TR/EN localization and zero impact on active game state or saved preferences.
    /// </summary>
    public sealed class HowToPlayUIView : MonoBehaviour
    {
        [SerializeField] private GameObject rootPanel;
        [SerializeField] private Text titleText;
        [SerializeField] private Text subtitleText;
        [SerializeField] private Text controlsBadgeTitleText;
        [SerializeField] private Text controlsPrimaryText;
        [SerializeField] private Text controlsSecondaryText;
        [SerializeField] private Text rulesBodyText;
        [SerializeField] private Button backButton;
        [SerializeField] private Text backButtonLabel;

        public event Action OnBackClicked;

        public bool IsVisible => rootPanel != null && rootPanel.activeSelf;
        public Text TitleText => titleText;
        public Text SubtitleText => subtitleText;
        public Text ControlsPrimaryText => controlsPrimaryText;
        public Text ControlsSecondaryText => controlsSecondaryText;
        public Text RulesBodyText => rulesBodyText;
        public Button BackButton => backButton;
        public Text BackButtonLabel => backButtonLabel;

        private void Awake()
        {
            if (backButton != null)
            {
                backButton.onClick.AddListener(HandleBackClick);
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

        public void ApplyLocalization()
        {
            ApplyLocalizationForPlatform(IsMobileRuntime());
        }

        public void ApplyLocalizationForPlatform(bool isMobilePlatform)
        {
            if (titleText != null) titleText.text = LocalizationManager.Get("howto_title");
            if (subtitleText != null) subtitleText.text = LocalizationManager.Get("howto_subtitle");
            if (controlsBadgeTitleText != null) controlsBadgeTitleText.text = LocalizationManager.Get("howto_controls_title");
            if (controlsPrimaryText != null) controlsPrimaryText.text = GetPlatformControlsText(isMobilePlatform);
            if (controlsSecondaryText != null) controlsSecondaryText.text = GetAlternatePlatformControlsText(isMobilePlatform);
            if (rulesBodyText != null) rulesBodyText.text = BuildLocalizedRulesText();
            if (backButtonLabel != null) backButtonLabel.text = LocalizationManager.Get("howto_back");
        }

        public static bool IsMobileRuntime()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            return true;
#else
            return Application.isMobilePlatform;
#endif
        }

        public static string GetPlatformControlsText(bool isMobilePlatform)
        {
            return isMobilePlatform
                ? LocalizationManager.Get("howto_controls_android")
                : LocalizationManager.Get("howto_controls_windows");
        }

        public static string GetAlternatePlatformControlsText(bool isMobilePlatform)
        {
            return isMobilePlatform
                ? LocalizationManager.Get("howto_controls_windows")
                : LocalizationManager.Get("howto_controls_android");
        }

        public static string BuildLocalizedRulesText()
        {
            return string.Concat(
                "<color=#E8B84B><b>1.</b></color> ", LocalizationManager.Get("howto_rule_1"), "\n",
                "<color=#E8B84B><b>2.</b></color> ", LocalizationManager.Get("howto_rule_2"), "\n",
                "<color=#E8B84B><b>3.</b></color> ", LocalizationManager.Get("howto_rule_3"), "\n",
                "<color=#E8B84B><b>4.</b></color> ", LocalizationManager.Get("howto_rule_4"), "\n",
                "<color=#E8B84B><b>5.</b></color> ", LocalizationManager.Get("howto_rule_5"), "\n",
                "<color=#E8B84B><b>6.</b></color> ", LocalizationManager.Get("howto_rule_6"), "\n",
                "<color=#E8B84B><b>7.</b></color> ", LocalizationManager.Get("howto_rule_7"), "\n",
                "<color=#E8B84B><b>8.</b></color> ", LocalizationManager.Get("howto_rule_8"), "\n",
                "<color=#E8B84B><b>9.</b></color> ", LocalizationManager.Get("howto_rule_9"));
        }

        public bool HasValidReferences()
        {
            return rootPanel != null
                && titleText != null
                && subtitleText != null
                && controlsBadgeTitleText != null
                && controlsPrimaryText != null
                && controlsSecondaryText != null
                && rulesBodyText != null
                && backButton != null
                && backButtonLabel != null;
        }

        public void SetReferences(
            GameObject root,
            Text title,
            Text subtitle,
            Text controlsTitle,
            Text controlsPrimary,
            Text controlsSecondary,
            Text rulesBody,
            Button back,
            Text backLbl)
        {
            rootPanel = root;
            titleText = title;
            subtitleText = subtitle;
            controlsBadgeTitleText = controlsTitle;
            controlsPrimaryText = controlsPrimary;
            controlsSecondaryText = controlsSecondary;
            rulesBodyText = rulesBody;
            backButton = back;
            backButtonLabel = backLbl;
        }

        public void TriggerBackForTest() => HandleBackClick();

        private void HandleLanguageChanged(AppLanguage _) => ApplyLocalization();
        private void HandleBackClick() => OnBackClicked?.Invoke();
    }
}
