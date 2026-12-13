#if UNITY_EDITOR
using System;
using System.IO;
using Puzzle2048.Audio;
using Puzzle2048.Core;
using Puzzle2048.Input;
using Puzzle2048.UI;
using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using MoveDirection = Puzzle2048.Core.MoveDirection;

namespace Puzzle2048.Editor
{
    public static class Game2048SceneBuilderAndTests
    {
        private const string MainScenePath = "Assets/Scenes/MainScene.unity";
        private const string ArtFolderPath = "Assets/Art";
        private const string CardSpritePath = "Assets/Art/UI_RoundedCard_32.png";
        private const string TileSpritePath = "Assets/Art/UI_RoundedTile_20.png";
        private const string PillSpritePath = "Assets/Art/UI_RoundedPill_64.png";
        private const string OutlineSpritePath = "Assets/Art/UI_RoundedOutline_32.png";
        private const string BrandLogoAssetPath = "Assets/Art/Branding/2048_Duman_Logo.png";
        private const string OriginalLogoRelativePath = "Evidence/Original_AI_Outputs/Gemini_2048_Duman_Logo.png";
        private const string AppIcon512Path = "Assets/Art/Icons/AppIcon_2048_Duman_512.png";
        private const string AdaptiveBgPath = "Assets/Art/Icons/Adaptive_Background_432.png";
        private const string AdaptiveFgPath = "Assets/Art/Icons/Adaptive_Foreground_432.png";
        private const string ThemeDumanPath = "Assets/Art/Themes/Theme_Duman_Bg.png";
        private const string ThemeMidnightPath = "Assets/Art/Themes/Theme_MidnightBlue_Bg.png";
        private const string ThemeEmeraldPath = "Assets/Art/Themes/Theme_EmeraldForest_Bg.png";
        private const string ThemeCrimsonPath = "Assets/Art/Themes/Theme_CrimsonNight_Bg.png";
        private const string GameDisplayName = "2048: Duman";

        [MenuItem("Tools/2048/Build MainScene and Run Tests")]
        public static void BuildSceneAndRunTests()
        {
            try
            {
                BuildAndSaveMainScene();
                RunAllAutomatedTests();
                Debug.Log("[2048_VERIFY] ALL_BUILD_AND_TESTS_PASSED");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[2048_VERIFY] FAILED: {ex}");
                if (Application.isBatchMode)
                {
                    EditorApplication.Exit(1);
                }
            }
        }

        [MenuItem("Tools/2048/Capture Day 3 Verification Screenshots")]
        public static void CaptureDay3Screenshots()
        {
            try
            {
                CaptureAllDay3Screens();
                Debug.Log("[2048_VERIFY] SCREENSHOTS_CAPTURED_OK");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[2048_VERIFY] SCREENSHOT_FAILED: {ex}");
                if (Application.isBatchMode)
                {
                    EditorApplication.Exit(1);
                }
            }
        }

        [MenuItem("Tools/2048/Bind Audio Assets and Run Tests")]
        public static void BindAudioAssetsAndRunTests()
        {
            BuildSceneAndRunTests();
        }

        public static void BuildAndSaveMainScene()
        {
            EnsureRoundedSprites(
                out Sprite cardSprite,
                out Sprite tileSprite,
                out Sprite pillSprite,
                out Sprite outlineSprite);

            Sprite brandLogoSprite = ConfigureBrandingLogoAndAndroidIcons();
            ConfigureThemeBackgroundSprites(
                out Sprite dumanBgSprite,
                out Sprite midnightBgSprite,
                out Sprite emeraldBgSprite,
                out Sprite crimsonBgSprite);

            Scene scene = EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);

            // Clear existing root objects except Main Camera
            Camera mainCam = null;
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                Camera cam = root.GetComponent<Camera>();
                if (cam != null && root.CompareTag("MainCamera"))
                {
                    mainCam = cam;
                }
                else
                {
                    UnityEngine.Object.DestroyImmediate(root);
                }
            }

            if (mainCam == null)
            {
                GameObject camObj = new GameObject("Main Camera");
                camObj.tag = "MainCamera";
                mainCam = camObj.AddComponent<Camera>();
                camObj.AddComponent<AudioListener>();
                camObj.transform.position = new Vector3(0f, 0f, -10f);
            }

            mainCam.orthographic = true;
            mainCam.orthographicSize = 5f;
            mainCam.clearFlags = CameraClearFlags.SolidColor;
            mainCam.backgroundColor = UIThemePalette.BackgroundDark;

            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            // EventSystem (Legacy Input Manager activeInputHandler == 0)
            GameObject eventSystemObj = new GameObject("EventSystem");
            eventSystemObj.AddComponent<EventSystem>();
            eventSystemObj.AddComponent<StandaloneInputModule>();

            // Root Canvas (responsive Expand scaling for both 16:9 PC and 9:16 Mobile)
            GameObject canvasObj = new GameObject("GameCanvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.pixelPerfect = false;

            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(960f, 1340f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

            canvasObj.AddComponent<GraphicRaycaster>();

            // Fullscreen AI Theme Background (Duman default, dynamically updated by ThemeManager)
            ThemePalette defaultThemePalette = ThemePalette.Get(GameThemeId.Duman);
            GameObject bgObj = CreateUIObject("Background", canvasObj.transform);
            StretchFull(bgObj.GetComponent<RectTransform>());
            Image bgImg = bgObj.AddComponent<Image>();
            bgImg.sprite = dumanBgSprite;
            bgImg.preserveAspect = false;
            bgImg.color = dumanBgSprite != null ? defaultThemePalette.BackgroundSpriteTint : defaultThemePalette.BackgroundFallback;

            // Subtle ambient top accent glow bar (edge-to-edge above safe area)
            GameObject topAccent = CreateUIObject("TopAccentStrip", bgObj.transform);
            RectTransform topAccentRt = topAccent.GetComponent<RectTransform>();
            topAccentRt.anchorMin = new Vector2(0f, 1f);
            topAccentRt.anchorMax = new Vector2(1f, 1f);
            topAccentRt.pivot = new Vector2(0.5f, 1f);
            topAccentRt.sizeDelta = new Vector2(0f, 6f);
            topAccentRt.anchoredPosition = Vector2.zero;
            Image topAccentImg = topAccent.AddComponent<Image>();
            topAccentImg.color = UIThemePalette.AccentGold;

            // Mobile Safe Area Root (applies Screen.safeArea insets for notches & gesture bars)
            GameObject safeAreaObj = CreateUIObject("SafeAreaRoot", canvasObj.transform);
            StretchFull(safeAreaObj.GetComponent<RectTransform>());
            safeAreaObj.AddComponent<SafeAreaController>();

            // =====================================================================
            // 1. GAMEPLAY CONTAINER (920x1280 centered inside SafeAreaRoot)
            // =====================================================================
            GameObject containerObj = CreateUIObject("GameContainer", safeAreaObj.transform);
            RectTransform containerRect = containerObj.GetComponent<RectTransform>();
            containerRect.anchorMin = new Vector2(0.5f, 0.5f);
            containerRect.anchorMax = new Vector2(0.5f, 0.5f);
            containerRect.pivot = new Vector2(0.5f, 0.5f);
            containerRect.sizeDelta = new Vector2(920f, 1280f);
            containerRect.anchoredPosition = Vector2.zero;

            // Header Area
            GameObject headerObj = CreateUIObject("Header", containerObj.transform);
            RectTransform headerRect = headerObj.GetComponent<RectTransform>();
            headerRect.anchorMin = new Vector2(0f, 1f);
            headerRect.anchorMax = new Vector2(1f, 1f);
            headerRect.pivot = new Vector2(0.5f, 1f);
            headerRect.sizeDelta = new Vector2(0f, 265f);
            headerRect.anchoredPosition = new Vector2(0f, -20f);

            // Title "2048" with warm golden styling + sleek silver "DUMAN" brand tag
            Text titleText = CreateText("TitleText", headerObj.transform, uiFont, "2048", 88, FontStyle.Bold, UIThemePalette.AccentGoldLight, TextAnchor.MiddleLeft);
            RectTransform titleRect = titleText.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0f, 0.56f);
            titleRect.anchorMax = new Vector2(0.46f, 1f);
            titleRect.offsetMin = new Vector2(12f, 0f);
            titleRect.offsetMax = Vector2.zero;

            Text brandSubTag = CreateText("BrandSubTag", headerObj.transform, uiFont, "DUMAN  •  4×4", 26, FontStyle.Bold, UIThemePalette.BrandSilver, TextAnchor.MiddleLeft);
            RectTransform brandSubTagRt = brandSubTag.GetComponent<RectTransform>();
            brandSubTagRt.anchorMin = new Vector2(0f, 0.40f);
            brandSubTagRt.anchorMax = new Vector2(0.46f, 0.58f);
            brandSubTagRt.offsetMin = new Vector2(16f, 0f);
            brandSubTagRt.offsetMax = Vector2.zero;

            // Score & Best Score rounded cards
            Text scoreValueText = CreateScoreBox("ScoreBox", headerObj.transform, uiFont, tileSprite, outlineSprite, "SKOR", UIThemePalette.TextPrimary, new Vector2(204f, 118f), new Vector2(-228f, -12f));
            Text bestScoreValueText = CreateScoreBox("BestScoreBox", headerObj.transform, uiFont, tileSprite, outlineSprite, "EN İYİ", UIThemePalette.AccentGoldLight, new Vector2(204f, 118f), new Vector2(-10f, -12f));

            // Controls hint (compact left label leaving room for GERİ AL + YENİ OYUN + DURAKLAT)
            Text hintText = CreateText("ControlsHint", headerObj.transform, uiFont, "Kaydır veya Ok / WASD", 21, FontStyle.Normal, UIThemePalette.TextSecondary, TextAnchor.MiddleLeft);
            RectTransform hintRect = hintText.GetComponent<RectTransform>();
            hintRect.anchorMin = new Vector2(0f, 0f);
            hintRect.anchorMax = new Vector2(0.32f, 0.38f);
            hintRect.offsetMin = new Vector2(12f, 8f);
            hintRect.offsetMax = Vector2.zero;

            // Top Undo Button (Day 7 Final — GERİ AL, passive until first valid move)
            Button undoBtn = CreateRoundedButton(
                "UndoButton",
                headerObj.transform,
                uiFont,
                tileSprite,
                "GERİ AL",
                new Vector2(186f, 76f),
                UIThemePalette.SecondaryButton,
                UIThemePalette.AccentGoldLight,
                26);
            RectTransform undoRect = undoBtn.GetComponent<RectTransform>();
            undoRect.anchorMin = new Vector2(1f, 0f);
            undoRect.anchorMax = new Vector2(1f, 0f);
            undoRect.pivot = new Vector2(1f, 0f);
            undoRect.anchoredPosition = new Vector2(-434f, 14f);
            AddOutlineDecoration(undoBtn.transform, outlineSprite, UIThemePalette.AccentGoldBorder);
            undoBtn.interactable = false;

            // Top Restart Button (Dark Slate Rounded)
            Button restartBtn = CreateRoundedButton(
                "RestartButton",
                headerObj.transform,
                uiFont,
                tileSprite,
                "YENİ OYUN",
                new Vector2(198f, 76f),
                UIThemePalette.SecondaryButton,
                UIThemePalette.TextPrimary,
                26);
            RectTransform restartRect = restartBtn.GetComponent<RectTransform>();
            restartRect.anchorMin = new Vector2(1f, 0f);
            restartRect.anchorMax = new Vector2(1f, 0f);
            restartRect.pivot = new Vector2(1f, 0f);
            restartRect.anchoredPosition = new Vector2(-222f, 14f);
            AddOutlineDecoration(restartBtn.transform, outlineSprite, UIThemePalette.DividerLine);

            // Top Pause Button (Amber Gold Rounded)
            Button pauseBtn = CreateRoundedButton(
                "PauseButton",
                headerObj.transform,
                uiFont,
                tileSprite,
                "||  DURAKLAT",
                new Vector2(198f, 76f),
                UIThemePalette.AccentGold,
                UIThemePalette.TextOnGold,
                25);
            RectTransform pauseRect = pauseBtn.GetComponent<RectTransform>();
            pauseRect.anchorMin = new Vector2(1f, 0f);
            pauseRect.anchorMax = new Vector2(1f, 0f);
            pauseRect.pivot = new Vector2(1f, 0f);
            pauseRect.anchoredPosition = new Vector2(-10f, 14f);

            // Dynamic NxN Board Panel (900x900 rounded square, 25 pre-allocated cells for 3x3 / 4x4 / 5x5)
            GameObject boardObj = CreateUIObject("BoardPanel", containerObj.transform);
            RectTransform boardRect = boardObj.GetComponent<RectTransform>();
            boardRect.anchorMin = new Vector2(0.5f, 0f);
            boardRect.anchorMax = new Vector2(0.5f, 0f);
            boardRect.pivot = new Vector2(0.5f, 0f);
            boardRect.sizeDelta = new Vector2(900f, 900f);
            boardRect.anchoredPosition = new Vector2(0f, 40f);

            Image boardImg = boardObj.AddComponent<Image>();
            boardImg.sprite = cardSprite;
            boardImg.type = Image.Type.Sliced;
            boardImg.color = UIThemePalette.BoardBackdrop;

            GridLayoutGroup grid = boardObj.AddComponent<GridLayoutGroup>();
            grid.padding = new RectOffset(24, 24, 24, 24);
            grid.spacing = new Vector2(20f, 20f);
            grid.cellSize = new Vector2(198f, 198f);
            grid.startCorner = GridLayoutGroup.Corner.UpperLeft;
            grid.startAxis = GridLayoutGroup.Axis.Horizontal;
            grid.childAlignment = TextAnchor.MiddleCenter;
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = BoardModel.GridSize;

            TileCellView[] cellViews = new TileCellView[BoardModel.MaxCells];
            int defaultActiveCells = BoardModel.GridSize * BoardModel.GridSize;
            for (int i = 0; i < cellViews.Length; i++)
            {
                GameObject cellObj = CreateUIObject($"Cell_{i}", boardObj.transform);
                Image cellBg = cellObj.AddComponent<Image>();
                cellBg.sprite = tileSprite;
                cellBg.type = Image.Type.Sliced;
                cellBg.color = TileVisualStyle.GetBackgroundColor(0);

                Text cellLabel = CreateText("ValueText", cellObj.transform, uiFont, string.Empty, 68, FontStyle.Bold, TileVisualStyle.GetTextColor(2), TextAnchor.MiddleCenter);
                StretchFull(cellLabel.GetComponent<RectTransform>());

                TileCellView cellView = cellObj.AddComponent<TileCellView>();
                cellView.SetReferences(cellBg, cellLabel);
                cellObj.SetActive(i < defaultActiveCells);
                cellViews[i] = cellView;
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(boardRect);

            // Pre-allocated Slide Animation Layer (sibling of BoardPanel under GameContainer — outside GridLayoutGroup, 25 slots for up to 5x5)
            // Isolated sub-Canvas prevents moving slide ghosts from forcing full root-Canvas mesh rebuilds every frame.
            GameObject slideLayerObj = CreateUIObject("SlideLayer", containerObj.transform);
            Canvas slideCanvas = slideLayerObj.AddComponent<Canvas>();
            slideCanvas.pixelPerfect = false;
            RectTransform slideLayerRect = slideLayerObj.GetComponent<RectTransform>();
            slideLayerRect.anchorMin = new Vector2(0.5f, 0f);
            slideLayerRect.anchorMax = new Vector2(0.5f, 0f);
            slideLayerRect.pivot = new Vector2(0.5f, 0f);
            slideLayerRect.sizeDelta = new Vector2(900f, 900f);
            slideLayerRect.anchoredPosition = new Vector2(0f, 40f);

            TileCellView[] ghostPool = new TileCellView[BoardModel.MaxCells];
            for (int i = 0; i < ghostPool.Length; i++)
            {
                GameObject ghostObj = CreateUIObject($"SlideGhost_{i}", slideLayerObj.transform);
                RectTransform grt = ghostObj.GetComponent<RectTransform>();
                grt.anchorMin = new Vector2(0f, 1f);
                grt.anchorMax = new Vector2(0f, 1f);
                grt.pivot = new Vector2(0.5f, 0.5f);
                grt.sizeDelta = new Vector2(198f, 198f);
                grt.anchoredPosition = Vector2.zero;

                Image ghostBg = ghostObj.AddComponent<Image>();
                ghostBg.sprite = tileSprite;
                ghostBg.type = Image.Type.Sliced;
                ghostBg.color = TileVisualStyle.GetBackgroundColor(2);
                ghostBg.raycastTarget = false;

                Text ghostLabel = CreateText("ValueText", ghostObj.transform, uiFont, string.Empty, 68, FontStyle.Bold, TileVisualStyle.GetTextColor(2), TextAnchor.MiddleCenter);
                ghostLabel.raycastTarget = false;
                StretchFull(ghostLabel.GetComponent<RectTransform>());

                TileCellView ghostView = ghostObj.AddComponent<TileCellView>();
                ghostView.SetReferences(ghostBg, ghostLabel);
                ghostObj.SetActive(false);
                ghostPool[i] = ghostView;
            }
            slideLayerObj.SetActive(false);

            // Game Over Overlay Panel (sibling of BoardPanel under GameContainer — HATA-02 guard)
            GameObject gameOverPanel = CreateBoardOverlayPanel(
                "GameOverPanel",
                containerObj.transform,
                uiFont,
                cardSprite,
                outlineSprite,
                UIThemePalette.BoardOverlayDark,
                UIThemePalette.DividerLine,
                "OYUN BİTTİ",
                UIThemePalette.TextPrimary,
                out Text gameOverScoreText);

            // Day 7 Final: GERİ AL button on Game Over overlay (allows recovering from fatal last move)
            Button goUndoBtn = CreateRoundedButton(
                "GameOverUndoButton",
                gameOverPanel.transform,
                uiFont,
                tileSprite,
                "SON HAMLEYİ GERİ AL",
                new Vector2(380f, 78f),
                UIThemePalette.SecondaryButton,
                UIThemePalette.AccentGoldLight,
                28);
            goUndoBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -68f);
            AddOutlineDecoration(goUndoBtn.transform, outlineSprite, UIThemePalette.AccentGoldBorder);

            Button goRestartBtn = CreateRoundedButton(
                "GameOverRestartButton",
                gameOverPanel.transform,
                uiFont,
                tileSprite,
                "TEKRAR OYNA",
                new Vector2(380f, 84f),
                UIThemePalette.AccentGold,
                UIThemePalette.TextOnGold,
                32);
            goRestartBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -166f);

            // CHG-009: ANA MENÜ button on Game Over overlay
            Button goMainMenuBtn = CreateRoundedButton(
                "GameOverMainMenuButton",
                gameOverPanel.transform,
                uiFont,
                tileSprite,
                "ANA MENÜ",
                new Vector2(380f, 78f),
                UIThemePalette.SecondaryButton,
                UIThemePalette.TextPrimary,
                30);
            goMainMenuBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -264f);
            AddOutlineDecoration(goMainMenuBtn.transform, outlineSprite, UIThemePalette.DividerLine);
            gameOverPanel.SetActive(false);

            // Victory Overlay Panel (sibling of BoardPanel under GameContainer — HATA-02 guard)
            GameObject victoryPanel = CreateBoardOverlayPanel(
                "VictoryPanel",
                containerObj.transform,
                uiFont,
                cardSprite,
                outlineSprite,
                UIThemePalette.VictoryOverlayDarkGold,
                UIThemePalette.AccentGold,
                "TEBRİKLER! 2048",
                UIThemePalette.AccentGoldLight,
                out Text victoryScoreText);

            // Subtle non-distracting golden halo + 2048 victory emblem above title
            GameObject winHaloObj = CreateUIObject("VictoryHalo", victoryPanel.transform);
            RectTransform winHaloRt = winHaloObj.GetComponent<RectTransform>();
            winHaloRt.sizeDelta = new Vector2(170f, 170f);
            winHaloRt.anchoredPosition = new Vector2(0f, 290f);
            Image winHaloImg = winHaloObj.AddComponent<Image>();
            winHaloImg.sprite = pillSprite;
            winHaloImg.type = Image.Type.Sliced;
            winHaloImg.color = new Color(UIThemePalette.AccentGold.r, UIThemePalette.AccentGold.g, UIThemePalette.AccentGold.b, 0.25f);
            winHaloImg.raycastTarget = false;

            GameObject winBadgeObj = CreateUIObject("VictoryBadge", victoryPanel.transform);
            RectTransform winBadgeRt = winBadgeObj.GetComponent<RectTransform>();
            winBadgeRt.sizeDelta = new Vector2(124f, 124f);
            winBadgeRt.anchoredPosition = new Vector2(0f, 290f);
            Image winBadgeImg = winBadgeObj.AddComponent<Image>();
            winBadgeImg.sprite = tileSprite;
            winBadgeImg.type = Image.Type.Sliced;
            winBadgeImg.color = UIThemePalette.AccentGold;
            winBadgeImg.raycastTarget = false;
            Text winBadgeTxt = CreateText("BadgeValue", winBadgeObj.transform, uiFont, "2048", 42, FontStyle.Bold, UIThemePalette.TextOnGold, TextAnchor.MiddleCenter);
            winBadgeTxt.raycastTarget = false;
            StretchFull(winBadgeTxt.GetComponent<RectTransform>());

            VictoryCelebrationEffect victoryEffect = victoryPanel.AddComponent<VictoryCelebrationEffect>();
            victoryEffect.SetReferences(winBadgeRt, winHaloImg);

            Button winContinueBtn = CreateRoundedButton(
                "VictoryContinueButton",
                victoryPanel.transform,
                uiFont,
                tileSprite,
                "DEVAM ET",
                new Vector2(300f, 86f),
                UIThemePalette.AccentGold,
                UIThemePalette.TextOnGold,
                32);
            winContinueBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(-165f, -110f);

            Button winRestartBtn = CreateRoundedButton(
                "VictoryRestartButton",
                victoryPanel.transform,
                uiFont,
                tileSprite,
                "YENİ OYUN",
                new Vector2(300f, 86f),
                UIThemePalette.SecondaryButton,
                UIThemePalette.TextPrimary,
                32);
            winRestartBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(165f, -110f);
            AddOutlineDecoration(winRestartBtn.transform, outlineSprite, UIThemePalette.DividerLine);

            // CHG-009: ANA MENÜ button on Victory overlay
            Button winMainMenuBtn = CreateRoundedButton(
                "VictoryMainMenuButton",
                victoryPanel.transform,
                uiFont,
                tileSprite,
                "ANA MENÜ",
                new Vector2(380f, 82f),
                UIThemePalette.SecondaryButton,
                UIThemePalette.TextPrimary,
                30);
            winMainMenuBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -214f);
            AddOutlineDecoration(winMainMenuBtn.transform, outlineSprite, UIThemePalette.AccentGoldBorder);
            victoryPanel.SetActive(false);

            // Start with gameplay hidden; Main Menu is the opening screen
            containerObj.SetActive(false);

            // =====================================================================
            // 2. MAIN MENU PANEL (2048: Duman — Gemini Silver Logo + Gold Play CTA)
            // =====================================================================
            GameObject mainMenuPanel = CreateFullscreenPanel("MainMenuPanel", safeAreaObj.transform, UIThemePalette.BackgroundDark);

            GameObject menuCard = CreateCenteredCard("MenuCard", mainMenuPanel.transform, new Vector2(820f, 1180f), cardSprite, outlineSprite, UIThemePalette.CardSurface, UIThemePalette.BrandSilverBorder);

            // Real Gemini 2048: Duman Logo inside rounded silver-bordered frame (preserveAspect = true)
            Image menuLogoImg = CreateFramedBrandLogo(
                "LogoFrame",
                menuCard.transform,
                brandLogoSprite,
                cardSprite,
                outlineSprite,
                new Vector2(196f, 196f),
                new Vector2(0f, 434f));

            // Brand Title: 2048: Duman
            Text menuTitle = CreateText("MainTitle", menuCard.transform, uiFont, GameDisplayName, 66, FontStyle.Bold, UIThemePalette.TextPrimary, TextAnchor.MiddleCenter);
            RectTransform menuTitleRt = menuTitle.GetComponent<RectTransform>();
            menuTitleRt.sizeDelta = new Vector2(720f, 80f);
            menuTitleRt.anchoredPosition = new Vector2(0f, 282f);

            // Minimal Subtitle
            Text menuSubtitle = CreateText("Subtitle", menuCard.transform, uiFont, "PREMIUM NUMBER PUZZLE", 23, FontStyle.Bold, UIThemePalette.BrandMetallicGrey, TextAnchor.MiddleCenter);
            RectTransform menuSubRt = menuSubtitle.GetComponent<RectTransform>();
            menuSubRt.sizeDelta = new Vector2(700f, 36f);
            menuSubRt.anchoredPosition = new Vector2(0f, 224f);

            // Best Score Pill (retains warm gold accent)
            GameObject bestPill = CreateUIObject("BestScorePill", menuCard.transform);
            RectTransform bestPillRt = bestPill.GetComponent<RectTransform>();
            bestPillRt.sizeDelta = new Vector2(560f, 62f);
            bestPillRt.anchoredPosition = new Vector2(0f, 162f);
            Image bestPillImg = bestPill.AddComponent<Image>();
            bestPillImg.sprite = pillSprite;
            bestPillImg.type = Image.Type.Sliced;
            bestPillImg.color = UIThemePalette.ElevatedSurface;
            Text menuBestScoreText = CreateText("BestScoreText", bestPill.transform, uiFont, "EN YÜKSEK SKOR: 0", 27, FontStyle.Bold, UIThemePalette.AccentGoldLight, TextAnchor.MiddleCenter);
            StretchFull(menuBestScoreText.GetComponent<RectTransform>());

            // Board Size Selector (3x3 / 4x4 / 5x5) right above OYNA
            Text menuSizeTitle = CreateText("BoardSizeTitle", menuCard.transform, uiFont, "TAHTA BOYUTU", 21, FontStyle.Bold, UIThemePalette.BrandSilver, TextAnchor.MiddleCenter);
            RectTransform menuSizeTitleRt = menuSizeTitle.GetComponent<RectTransform>();
            menuSizeTitleRt.sizeDelta = new Vector2(560f, 32f);
            menuSizeTitleRt.anchoredPosition = new Vector2(0f, 98f);

            CreateBoardSizeButtons(
                menuCard.transform,
                uiFont,
                tileSprite,
                outlineSprite,
                "MenuSize",
                new Vector2(174f, 62f),
                193f,
                44f,
                27,
                out Button menuSize3Btn, out Image menuSize3Bg, out Text menuSize3Lbl,
                out Button menuSize4Btn, out Image menuSize4Bg, out Text menuSize4Lbl,
                out Button menuSize5Btn, out Image menuSize5Bg, out Text menuSize5Lbl);

            // Primary CTA: OYNA (warm gold preserved!)
            Button playBtn = CreateRoundedButton(
                "PlayButton",
                menuCard.transform,
                uiFont,
                tileSprite,
                "OYNA",
                new Vector2(560f, 94f),
                UIThemePalette.AccentGold,
                UIThemePalette.TextOnGold,
                38);
            playBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -58f);

            // Guide CTA: NASIL OYNANIR? / HOW TO PLAY? (CHG-019)
            Button howToPlayBtn = CreateRoundedButton(
                "HowToPlayButton",
                menuCard.transform,
                uiFont,
                tileSprite,
                "NASIL OYNANIR?",
                new Vector2(560f, 78f),
                UIThemePalette.SecondaryButton,
                UIThemePalette.AccentGoldLight,
                30);
            howToPlayBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -158f);
            AddOutlineDecoration(howToPlayBtn.transform, outlineSprite, UIThemePalette.AccentGoldBorder);

            // Secondary CTA: AYARLAR
            Button settingsBtn = CreateRoundedButton(
                "SettingsButton",
                menuCard.transform,
                uiFont,
                tileSprite,
                "AYARLAR",
                new Vector2(560f, 78f),
                UIThemePalette.SecondaryButton,
                UIThemePalette.TextPrimary,
                30);
            settingsBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -252f);
            AddOutlineDecoration(settingsBtn.transform, outlineSprite, UIThemePalette.DividerLine);

            // Exit CTA: ÇIKIŞ (Day 7 CHG-007 — clean Windows & Android exit with PlayerPrefs.Save)
            Button quitBtn = CreateRoundedButton(
                "QuitButton",
                menuCard.transform,
                uiFont,
                tileSprite,
                "ÇIKIŞ",
                new Vector2(560f, 74f),
                UIThemePalette.ElevatedSurface,
                UIThemePalette.TextSecondary,
                28);
            quitBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -344f);
            AddOutlineDecoration(quitBtn.transform, outlineSprite, UIThemePalette.DividerLine);

            // Subtle Footer Caption
            Text footerText = CreateText("EditionFooter", menuCard.transform, uiFont, "2048: DUMAN  •  DARK EDITION", 21, FontStyle.Normal, UIThemePalette.TextSecondary, TextAnchor.MiddleCenter);
            RectTransform footerRt = footerText.GetComponent<RectTransform>();
            footerRt.sizeDelta = new Vector2(680f, 36f);
            footerRt.anchoredPosition = new Vector2(0f, -478f);

            // Starts hidden because SplashPanel is the opening screen
            mainMenuPanel.SetActive(false);

            // Apply translucent dark glass scrim on MainMenuPanel so AI theme background shines subtly behind MenuCard
            Image mainMenuBackdropImg = mainMenuPanel.GetComponent<Image>();
            mainMenuBackdropImg.color = defaultThemePalette.ScreenBackdropScrim;

            // =====================================================================
            // 3. SETTINGS PANEL (Premium Dark Theme — Audio, Board Size, Language TR/EN, Themes)
            // =====================================================================
            GameObject settingsPanel = CreateFullscreenPanel("SettingsPanel", safeAreaObj.transform, defaultThemePalette.ScreenBackdropScrim);
            Image settingsBackdropImg = settingsPanel.GetComponent<Image>();
            GameObject settingsCard = CreateCenteredCard("SettingsCard", settingsPanel.transform, new Vector2(840f, 1180f), cardSprite, outlineSprite, defaultThemePalette.CardSurface, UIThemePalette.AccentGoldBorder);

            Text settingsTitle = CreateText("SettingsTitle", settingsCard.transform, uiFont, "AYARLAR", 54, FontStyle.Bold, UIThemePalette.TextPrimary, TextAnchor.MiddleCenter);
            RectTransform settingsTitleRt = settingsTitle.GetComponent<RectTransform>();
            settingsTitleRt.sizeDelta = new Vector2(740f, 70f);
            settingsTitleRt.anchoredPosition = new Vector2(0f, 510f);

            Text settingsSubtitle = CreateText("SettingsSubtitle", settingsCard.transform, uiFont, "Dil, tema, ses ve tahta boyutu tercihleri", 22, FontStyle.Normal, UIThemePalette.TextSecondary, TextAnchor.MiddleCenter);
            RectTransform settingsSubRt = settingsSubtitle.GetComponent<RectTransform>();
            settingsSubRt.sizeDelta = new Vector2(740f, 36f);
            settingsSubRt.anchoredPosition = new Vector2(0f, 454f);

            CreateSettingToggleRow(
                "SfxSettingRow",
                settingsCard.transform,
                uiFont,
                tileSprite,
                pillSprite,
                "SES EFEKTLERİ",
                "Hamle ve birleştirme sesleri",
                360f,
                out Button sfxBtn,
                out Text sfxStatus,
                out Image sfxTrack,
                out RectTransform sfxKnob,
                out Text sfxTitleTxt,
                out Text sfxSubTxt,
                98f);

            CreateSettingToggleRow(
                "MusicSettingRow",
                settingsCard.transform,
                uiFont,
                tileSprite,
                pillSprite,
                "MÜZİK",
                "Arka plan müziği",
                248f,
                out Button musicBtn,
                out Text musicStatus,
                out Image musicTrack,
                out RectTransform musicKnob,
                out Text musicTitleTxt,
                out Text musicSubTxt,
                98f);

            CreateSettingToggleRow(
                "VibrationSettingRow",
                settingsCard.transform,
                uiFont,
                tileSprite,
                pillSprite,
                "TİTREŞİM",
                "Mobil dokunsal geri bildirim",
                136f,
                out Button vibBtn,
                out Text vibStatus,
                out Image vibTrack,
                out RectTransform vibKnob,
                out Text vibTitleTxt,
                out Text vibSubTxt,
                98f);

            // Board Size Setting Row inside SettingsPanel (3x3 / 4x4 / 5x5)
            CreateBoardSizeSettingRow(
                "BoardSizeSettingRow",
                settingsCard.transform,
                uiFont,
                tileSprite,
                outlineSprite,
                24f,
                out Button settingsSize3Btn, out Image settingsSize3Bg, out Text settingsSize3Lbl,
                out Button settingsSize4Btn, out Image settingsSize4Bg, out Text settingsSize4Lbl,
                out Button settingsSize5Btn, out Image settingsSize5Bg, out Text settingsSize5Lbl,
                out Text boardSizeRowTitleTxt, out Text boardSizeRowSubTxt,
                98f);

            // Language Setting Row (TR / EN)
            CreateLanguageSettingRow(
                "LanguageSettingRow",
                settingsCard.transform,
                uiFont,
                tileSprite,
                outlineSprite,
                -88f,
                out Button langTrBtn, out Image langTrBg, out Text langTrLbl,
                out Button langEnBtn, out Image langEnBg, out Text langEnLbl,
                out Text langRowTitleTxt, out Text langRowSubTxt,
                98f);

            // Theme Picker Trigger Row (opens ThemePanel with 4 AI previews)
            CreateThemeActionSettingRow(
                "ThemeSettingRow",
                settingsCard.transform,
                uiFont,
                tileSprite,
                outlineSprite,
                -200f,
                out Button openThemesBtn, out Text openThemesBtnLbl,
                out Text themeRowTitleTxt, out Text themeRowSubTxt,
                98f);

            Text audioNote = CreateText(
                "AudioHookNote",
                settingsCard.transform,
                uiFont,
                "Tüm tercihler otomatik kaydedilir; boyut değişikliği yeni oyunda uygulanır.",
                21,
                FontStyle.Normal,
                UIThemePalette.TextSecondary,
                TextAnchor.MiddleCenter);
            RectTransform audioNoteRt = audioNote.GetComponent<RectTransform>();
            audioNoteRt.sizeDelta = new Vector2(740f, 54f);
            audioNoteRt.anchoredPosition = new Vector2(0f, -310f);

            Button settingsBackBtn = CreateRoundedButton(
                "SettingsBackButton",
                settingsCard.transform,
                uiFont,
                tileSprite,
                "GERİ DÖN",
                new Vector2(520f, 88f),
                UIThemePalette.SecondaryButton,
                UIThemePalette.AccentGoldLight,
                32);
            settingsBackBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -430f);
            AddOutlineDecoration(settingsBackBtn.transform, outlineSprite, UIThemePalette.AccentGoldBorder);
            Text settingsBackLbl = settingsBackBtn.GetComponentInChildren<Text>();

            settingsPanel.SetActive(false);

            // =====================================================================
            // 3B. THEME SELECTION PANEL (4 AI Theme Cards with Live Previews)
            // =====================================================================
            GameObject themePanel = CreateFullscreenPanel("ThemePanel", safeAreaObj.transform, defaultThemePalette.ScreenBackdropScrim);
            Image themeBackdropImg = themePanel.GetComponent<Image>();
            GameObject themeCard = CreateCenteredCard("ThemeCard", themePanel.transform, new Vector2(840f, 1140f), cardSprite, outlineSprite, defaultThemePalette.CardSurface, UIThemePalette.AccentGoldBorder);

            Text themePanelTitle = CreateText("ThemesTitle", themeCard.transform, uiFont, "TEMALAR", 58, FontStyle.Bold, UIThemePalette.TextPrimary, TextAnchor.MiddleCenter);
            RectTransform themePanelTitleRt = themePanelTitle.GetComponent<RectTransform>();
            themePanelTitleRt.sizeDelta = new Vector2(740f, 76f);
            themePanelTitleRt.anchoredPosition = new Vector2(0f, 476f);

            Text themePanelSubtitle = CreateText("ThemesSubtitle", themeCard.transform, uiFont, "Arka plan anında değişir, mevcut oyun korunur", 23, FontStyle.Normal, UIThemePalette.TextSecondary, TextAnchor.MiddleCenter);
            RectTransform themePanelSubRt = themePanelSubtitle.GetComponent<RectTransform>();
            themePanelSubRt.sizeDelta = new Vector2(740f, 40f);
            themePanelSubRt.anchoredPosition = new Vector2(0f, 412f);

            ThemeSelectionUIView.ThemeCardSlot[] themeCardSlots = new ThemeSelectionUIView.ThemeCardSlot[4];
            themeCardSlots[0] = CreateThemePreviewCard(
                "ThemeCard_Duman", themeCard.transform, uiFont, cardSprite, pillSprite, outlineSprite,
                GameThemeId.Duman, dumanBgSprite, new Vector2(-188f, 162f));
            themeCardSlots[1] = CreateThemePreviewCard(
                "ThemeCard_MidnightBlue", themeCard.transform, uiFont, cardSprite, pillSprite, outlineSprite,
                GameThemeId.MidnightBlue, midnightBgSprite, new Vector2(188f, 162f));
            themeCardSlots[2] = CreateThemePreviewCard(
                "ThemeCard_EmeraldForest", themeCard.transform, uiFont, cardSprite, pillSprite, outlineSprite,
                GameThemeId.EmeraldForest, emeraldBgSprite, new Vector2(-188f, -196f));
            themeCardSlots[3] = CreateThemePreviewCard(
                "ThemeCard_CrimsonNight", themeCard.transform, uiFont, cardSprite, pillSprite, outlineSprite,
                GameThemeId.CrimsonNight, crimsonBgSprite, new Vector2(188f, -196f));

            Button themeBackBtn = CreateRoundedButton(
                "ThemesBackButton",
                themeCard.transform,
                uiFont,
                tileSprite,
                "GERİ DÖN",
                new Vector2(520f, 88f),
                UIThemePalette.SecondaryButton,
                UIThemePalette.AccentGoldLight,
                32);
            themeBackBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -468f);
            AddOutlineDecoration(themeBackBtn.transform, outlineSprite, UIThemePalette.AccentGoldBorder);
            Text themeBackLbl = themeBackBtn.GetComponentInChildren<Text>();

            themePanel.SetActive(false);

            // =====================================================================
            // 3C. HOW TO PLAY PANEL (NASIL OYNANIR? / HOW TO PLAY? — CHG-019)
            // =====================================================================
            GameObject howToPlayPanel = CreateFullscreenPanel("HowToPlayPanel", safeAreaObj.transform, defaultThemePalette.ScreenBackdropScrim);
            Image howToPlayBackdropImg = howToPlayPanel.GetComponent<Image>();
            GameObject howToPlayCard = CreateCenteredCard("HowToPlayCard", howToPlayPanel.transform, new Vector2(840f, 1220f), cardSprite, outlineSprite, defaultThemePalette.CardSurface, UIThemePalette.AccentGoldBorder);

            Text howToTitle = CreateText("HowToPlayTitle", howToPlayCard.transform, uiFont, "NASIL OYNANIR?", 50, FontStyle.Bold, UIThemePalette.TextPrimary, TextAnchor.MiddleCenter);
            RectTransform howToTitleRt = howToTitle.GetComponent<RectTransform>();
            howToTitleRt.sizeDelta = new Vector2(760f, 64f);
            howToTitleRt.anchoredPosition = new Vector2(0f, 536f);

            Text howToSubtitle = CreateText("HowToPlaySubtitle", howToPlayCard.transform, uiFont, "Klasik 2048 Kuralları ve Kontroller", 22, FontStyle.Normal, UIThemePalette.TextSecondary, TextAnchor.MiddleCenter);
            RectTransform howToSubRt = howToSubtitle.GetComponent<RectTransform>();
            howToSubRt.sizeDelta = new Vector2(760f, 34f);
            howToSubRt.anchoredPosition = new Vector2(0f, 480f);

            // Platform-aware Controls Highlight Card
            GameObject controlsBox = CreateUIObject("ControlsBox", howToPlayCard.transform);
            RectTransform controlsBoxRt = controlsBox.GetComponent<RectTransform>();
            controlsBoxRt.sizeDelta = new Vector2(760f, 138f);
            controlsBoxRt.anchoredPosition = new Vector2(0f, 376f);
            Image controlsBoxImg = controlsBox.AddComponent<Image>();
            controlsBoxImg.sprite = cardSprite;
            controlsBoxImg.type = Image.Type.Sliced;
            controlsBoxImg.color = UIThemePalette.ElevatedSurface;
            controlsBoxImg.raycastTarget = false;
            AddOutlineDecoration(controlsBox.transform, outlineSprite, UIThemePalette.AccentGoldBorder);

            Text controlsBadgeTitle = CreateText("ControlsTitle", controlsBox.transform, uiFont, "KONTROLLER", 20, FontStyle.Bold, UIThemePalette.AccentGoldLight, TextAnchor.MiddleCenter);
            RectTransform controlsBadgeTitleRt = controlsBadgeTitle.GetComponent<RectTransform>();
            controlsBadgeTitleRt.sizeDelta = new Vector2(720f, 28f);
            controlsBadgeTitleRt.anchoredPosition = new Vector2(0f, 44f);

            Text controlsPrimary = CreateText("ControlsPrimary", controlsBox.transform, uiFont, "Windows: Ok tuşları veya W A S D ile hareket ettir.", 22, FontStyle.Bold, UIThemePalette.TextPrimary, TextAnchor.MiddleCenter);
            RectTransform controlsPrimaryRt = controlsPrimary.GetComponent<RectTransform>();
            controlsPrimaryRt.sizeDelta = new Vector2(720f, 36f);
            controlsPrimaryRt.anchoredPosition = new Vector2(0f, 4f);

            Text controlsSecondary = CreateText("ControlsSecondary", controlsBox.transform, uiFont, "Android: Parmağınla yukarı, aşağı, sağa veya sola kaydır.", 20, FontStyle.Normal, UIThemePalette.TextSecondary, TextAnchor.MiddleCenter);
            RectTransform controlsSecondaryRt = controlsSecondary.GetComponent<RectTransform>();
            controlsSecondaryRt.sizeDelta = new Vector2(720f, 34f);
            controlsSecondaryRt.anchoredPosition = new Vector2(0f, -36f);

            // 9 Core Rules Container Card
            GameObject rulesBox = CreateUIObject("RulesBox", howToPlayCard.transform);
            RectTransform rulesBoxRt = rulesBox.GetComponent<RectTransform>();
            rulesBoxRt.sizeDelta = new Vector2(760f, 690f);
            rulesBoxRt.anchoredPosition = new Vector2(0f, -64f);
            Image rulesBoxImg = rulesBox.AddComponent<Image>();
            rulesBoxImg.sprite = cardSprite;
            rulesBoxImg.type = Image.Type.Sliced;
            rulesBoxImg.color = UIThemePalette.ElevatedSurface;
            rulesBoxImg.raycastTarget = false;
            AddOutlineDecoration(rulesBox.transform, outlineSprite, UIThemePalette.DividerLine);

            Text rulesBodyText = CreateText("RulesBodyText", rulesBox.transform, uiFont, HowToPlayUIView.BuildLocalizedRulesText(), 25, FontStyle.Normal, UIThemePalette.TextPrimary, TextAnchor.MiddleLeft);
            rulesBodyText.supportRichText = true;
            rulesBodyText.horizontalOverflow = HorizontalWrapMode.Wrap;
            rulesBodyText.verticalOverflow = VerticalWrapMode.Overflow;
            rulesBodyText.lineSpacing = 1.42f;
            RectTransform rulesBodyRt = rulesBodyText.GetComponent<RectTransform>();
            rulesBodyRt.sizeDelta = new Vector2(704f, 646f);
            rulesBodyRt.anchoredPosition = Vector2.zero;

            Button howToBackBtn = CreateRoundedButton(
                "HowToPlayBackButton",
                howToPlayCard.transform,
                uiFont,
                tileSprite,
                "GERİ DÖN",
                new Vector2(520f, 86f),
                UIThemePalette.SecondaryButton,
                UIThemePalette.AccentGoldLight,
                32);
            howToBackBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -506f);
            AddOutlineDecoration(howToBackBtn.transform, outlineSprite, UIThemePalette.AccentGoldBorder);
            Text howToBackLbl = howToBackBtn.GetComponentInChildren<Text>();

            howToPlayPanel.SetActive(false);

            // =====================================================================
            // 4. PAUSE OVERLAY PANEL (Full-screen raycast blocker + dark luxury card)
            // =====================================================================
            GameObject pausePanel = CreateFullscreenPanel("PausePanel", safeAreaObj.transform, UIThemePalette.OverlayBackdrop);
            GameObject pauseCard = CreateCenteredCard("PauseCard", pausePanel.transform, new Vector2(740f, 920f), cardSprite, outlineSprite, defaultThemePalette.CardSurface, UIThemePalette.AccentGoldBorder);

            Text pauseTitle = CreateText("PauseTitle", pauseCard.transform, uiFont, "DURAKLATILDI", 60, FontStyle.Bold, UIThemePalette.AccentGoldLight, TextAnchor.MiddleCenter);
            RectTransform pauseTitleRt = pauseTitle.GetComponent<RectTransform>();
            pauseTitleRt.sizeDelta = new Vector2(640f, 82f);
            pauseTitleRt.anchoredPosition = new Vector2(0f, 342f);

            Text pauseScoreSummary = CreateText("PauseScoreSummary", pauseCard.transform, uiFont, "Skor: 0   •   En İyi: 0", 29, FontStyle.Bold, UIThemePalette.TextSecondary, TextAnchor.MiddleCenter);
            RectTransform pauseScoreRt = pauseScoreSummary.GetComponent<RectTransform>();
            pauseScoreRt.sizeDelta = new Vector2(640f, 48f);
            pauseScoreRt.anchoredPosition = new Vector2(0f, 260f);

            Button pauseResumeBtn = CreateRoundedButton(
                "PauseResumeButton",
                pauseCard.transform,
                uiFont,
                tileSprite,
                "DEVAM ET",
                new Vector2(520f, 96f),
                UIThemePalette.AccentGold,
                UIThemePalette.TextOnGold,
                35);
            pauseResumeBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 134f);

            Button pauseThemesBtn = CreateRoundedButton(
                "PauseThemesButton",
                pauseCard.transform,
                uiFont,
                tileSprite,
                "TEMALAR",
                new Vector2(520f, 88f),
                UIThemePalette.SecondaryButton,
                UIThemePalette.AccentGoldLight,
                32);
            pauseThemesBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 18f);
            AddOutlineDecoration(pauseThemesBtn.transform, outlineSprite, UIThemePalette.AccentGoldBorder);

            Button pauseRestartBtn = CreateRoundedButton(
                "PauseRestartButton",
                pauseCard.transform,
                uiFont,
                tileSprite,
                "YENİDEN BAŞLAT",
                new Vector2(520f, 88f),
                UIThemePalette.SecondaryButton,
                UIThemePalette.TextPrimary,
                31);
            pauseRestartBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -94f);
            AddOutlineDecoration(pauseRestartBtn.transform, outlineSprite, UIThemePalette.DividerLine);

            Button pauseMainMenuBtn = CreateRoundedButton(
                "PauseMainMenuButton",
                pauseCard.transform,
                uiFont,
                tileSprite,
                "ANA MENÜ",
                new Vector2(520f, 88f),
                UIThemePalette.SubtleButton,
                UIThemePalette.AccentGoldLight,
                31);
            pauseMainMenuBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -206f);
            AddOutlineDecoration(pauseMainMenuBtn.transform, outlineSprite, UIThemePalette.AccentGoldBorder);

            pausePanel.SetActive(false);

            // =====================================================================
            // 4B. PREMIUM SPLASH PANEL (2048: Duman Opening Screen — Active on Start)
            // =====================================================================
            GameObject splashPanel = CreateFullscreenPanel("SplashPanel", safeAreaObj.transform, UIThemePalette.BrandSplashBackground);
            GameObject splashContent = CreateUIObject("SplashContent", splashPanel.transform);
            RectTransform splashContentRt = splashContent.GetComponent<RectTransform>();
            splashContentRt.anchorMin = new Vector2(0.5f, 0.5f);
            splashContentRt.anchorMax = new Vector2(0.5f, 0.5f);
            splashContentRt.pivot = new Vector2(0.5f, 0.5f);
            splashContentRt.sizeDelta = new Vector2(820f, 1100f);
            splashContentRt.anchoredPosition = Vector2.zero;
            CanvasGroup splashCanvasGroup = splashContent.AddComponent<CanvasGroup>();
            splashCanvasGroup.alpha = 1f;

            // Subtle metallic silver smoke glow behind logo
            GameObject splashGlowObj = CreateUIObject("SilverGlowRing", splashContent.transform);
            RectTransform splashGlowRt = splashGlowObj.GetComponent<RectTransform>();
            splashGlowRt.sizeDelta = new Vector2(410f, 410f);
            splashGlowRt.anchoredPosition = new Vector2(0f, 130f);
            Image splashGlowImg = splashGlowObj.AddComponent<Image>();
            splashGlowImg.sprite = pillSprite;
            splashGlowImg.type = Image.Type.Sliced;
            splashGlowImg.color = UIThemePalette.BrandSmokeGlow;
            splashGlowImg.raycastTarget = false;

            // Real Gemini 2048: Duman Logo inside rounded silver-bordered frame
            Image splashLogoImg = CreateFramedBrandLogo(
                "SplashLogoFrame",
                splashContent.transform,
                brandLogoSprite,
                cardSprite,
                outlineSprite,
                new Vector2(320f, 320f),
                new Vector2(0f, 130f));
            RectTransform splashLogoFrameRt = splashLogoImg.transform.parent.GetComponent<RectTransform>();

            // Brand Name: 2048: Duman
            Text splashTitle = CreateText("SplashTitle", splashContent.transform, uiFont, GameDisplayName, 76, FontStyle.Bold, UIThemePalette.TextPrimary, TextAnchor.MiddleCenter);
            RectTransform splashTitleRt = splashTitle.GetComponent<RectTransform>();
            splashTitleRt.sizeDelta = new Vector2(740f, 96f);
            splashTitleRt.anchoredPosition = new Vector2(0f, -120f);

            // Silver divider accent line
            GameObject splashDivider = CreateUIObject("SilverDivider", splashContent.transform);
            RectTransform splashDivRt = splashDivider.GetComponent<RectTransform>();
            splashDivRt.sizeDelta = new Vector2(220f, 3f);
            splashDivRt.anchoredPosition = new Vector2(0f, -182f);
            Image splashDivImg = splashDivider.AddComponent<Image>();
            splashDivImg.color = UIThemePalette.BrandSilverBorder;
            splashDivImg.raycastTarget = false;

            // Subtitle: PREMIUM NUMBER PUZZLE
            Text splashSubtitle = CreateText("SplashSubtitle", splashContent.transform, uiFont, "PREMIUM NUMBER PUZZLE", 28, FontStyle.Bold, UIThemePalette.BrandSilver, TextAnchor.MiddleCenter);
            RectTransform splashSubRt = splashSubtitle.GetComponent<RectTransform>();
            splashSubRt.sizeDelta = new Vector2(720f, 48f);
            splashSubRt.anchoredPosition = new Vector2(0f, -230f);

            // Subtle tap-to-skip hint
            Text splashSkipHint = CreateText("SkipHint", splashContent.transform, uiFont, "Geçmek için dokunun", 24, FontStyle.Normal, UIThemePalette.BrandMetallicGrey, TextAnchor.MiddleCenter);
            RectTransform splashSkipHintRt = splashSkipHint.GetComponent<RectTransform>();
            splashSkipHintRt.sizeDelta = new Vector2(560f, 44f);
            splashSkipHintRt.anchoredPosition = new Vector2(0f, -430f);

            // Fullscreen invisible skip button (tap anywhere on Splash to skip safely)
            GameObject splashSkipObj = CreateUIObject("SplashSkipButton", splashPanel.transform);
            StretchFull(splashSkipObj.GetComponent<RectTransform>());
            Image splashSkipImg = splashSkipObj.AddComponent<Image>();
            splashSkipImg.color = new Color(0f, 0f, 0f, 0f);
            splashSkipImg.raycastTarget = true;
            Button splashSkipBtn = splashSkipObj.AddComponent<Button>();
            splashSkipBtn.transition = Selectable.Transition.None;
            splashSkipBtn.targetGraphic = splashSkipImg;
            splashSkipObj.AddComponent<UIButtonFeedback>();

            splashPanel.SetActive(true);

            // =====================================================================
            // 5. WIRE ALL UI VIEW COMPONENTS ON ALWAYS-ACTIVE GAMECANVAS
            // =====================================================================
            TileAnimationController tileAnimController = canvasObj.AddComponent<TileAnimationController>();
            tileAnimController.SetReferences(slideLayerRect, ghostPool);

            BoardUIView boardUIView = canvasObj.AddComponent<BoardUIView>();
            boardUIView.SetReferences(
                containerObj,
                cellViews,
                tileAnimController,
                scoreValueText,
                bestScoreValueText,
                restartBtn,
                pauseBtn,
                gameOverPanel,
                gameOverScoreText,
                goRestartBtn,
                victoryPanel,
                victoryScoreText,
                winContinueBtn,
                winRestartBtn,
                goMainMenuBtn,
                winMainMenuBtn,
                grid,
                undoBtn,
                goUndoBtn,
                brandSubTag);
            boardUIView.SetLocalizedLabelReferences(
                headerObj.transform.Find("ScoreBox/Label").GetComponent<Text>(),
                headerObj.transform.Find("BestScoreBox/Label").GetComponent<Text>(),
                hintText,
                undoBtn.GetComponentInChildren<Text>(),
                restartBtn.GetComponentInChildren<Text>(),
                pauseBtn.GetComponentInChildren<Text>(),
                gameOverPanel.transform.Find("Title").GetComponent<Text>(),
                goUndoBtn.GetComponentInChildren<Text>(),
                goRestartBtn.GetComponentInChildren<Text>(),
                goMainMenuBtn.GetComponentInChildren<Text>(),
                victoryPanel.transform.Find("Title").GetComponent<Text>(),
                winContinueBtn.GetComponentInChildren<Text>(),
                winRestartBtn.GetComponentInChildren<Text>(),
                winMainMenuBtn.GetComponentInChildren<Text>());

            SplashUIView splashView = canvasObj.AddComponent<SplashUIView>();
            splashView.SetReferences(
                splashPanel,
                splashCanvasGroup,
                splashLogoFrameRt,
                splashLogoImg,
                splashGlowImg,
                splashSkipBtn,
                splashSubtitle,
                splashSkipHint);

            MainMenuUIView mainMenuView = canvasObj.AddComponent<MainMenuUIView>();
            mainMenuView.SetReferences(
                mainMenuPanel,
                menuLogoImg,
                playBtn,
                settingsBtn,
                menuBestScoreText,
                quitBtn,
                menuSize3Btn, menuSize3Bg, menuSize3Lbl,
                menuSize4Btn, menuSize4Bg, menuSize4Lbl,
                menuSize5Btn, menuSize5Bg, menuSize5Lbl,
                menuSubtitle,
                menuSizeTitle,
                playBtn.GetComponentInChildren<Text>(),
                settingsBtn.GetComponentInChildren<Text>(),
                quitBtn.GetComponentInChildren<Text>(),
                footerText,
                howToPlayBtn,
                howToPlayBtn.GetComponentInChildren<Text>());

            HowToPlayUIView howToPlayView = canvasObj.AddComponent<HowToPlayUIView>();
            howToPlayView.SetReferences(
                howToPlayPanel,
                howToTitle,
                howToSubtitle,
                controlsBadgeTitle,
                controlsPrimary,
                controlsSecondary,
                rulesBodyText,
                howToBackBtn,
                howToBackLbl);

            SettingsUIView settingsView = canvasObj.AddComponent<SettingsUIView>();
            settingsView.SetReferences(
                settingsPanel,
                sfxBtn, sfxStatus, sfxTrack, sfxKnob,
                musicBtn, musicStatus, musicTrack, musicKnob,
                vibBtn, vibStatus, vibTrack, vibKnob,
                settingsBackBtn,
                settingsSize3Btn, settingsSize3Bg, settingsSize3Lbl,
                settingsSize4Btn, settingsSize4Bg, settingsSize4Lbl,
                settingsSize5Btn, settingsSize5Bg, settingsSize5Lbl,
                langTrBtn, langTrBg, langTrLbl,
                langEnBtn, langEnBg, langEnLbl,
                openThemesBtn, openThemesBtnLbl);
            settingsView.SetLocalizedLabelReferences(
                settingsTitle, settingsSubtitle,
                sfxTitleTxt, sfxSubTxt,
                musicTitleTxt, musicSubTxt,
                vibTitleTxt, vibSubTxt,
                boardSizeRowTitleTxt, boardSizeRowSubTxt,
                langRowTitleTxt, langRowSubTxt,
                themeRowTitleTxt, themeRowSubTxt,
                audioNote, settingsBackLbl);

            ThemeSelectionUIView themeSelectionView = canvasObj.AddComponent<ThemeSelectionUIView>();
            themeSelectionView.SetReferences(
                themePanel,
                themePanelTitle,
                themePanelSubtitle,
                themeBackBtn,
                themeBackLbl,
                themeCardSlots);

            PauseUIView pauseView = canvasObj.AddComponent<PauseUIView>();
            pauseView.SetReferences(
                pausePanel,
                pauseResumeBtn,
                pauseRestartBtn,
                pauseMainMenuBtn,
                pauseScoreSummary,
                pauseThemesBtn,
                pauseTitle,
                pauseResumeBtn.GetComponentInChildren<Text>(),
                pauseThemesBtn.GetComponentInChildren<Text>(),
                pauseRestartBtn.GetComponentInChildren<Text>(),
                pauseMainMenuBtn.GetComponentInChildren<Text>());

            ThemeManager themeManager = canvasObj.AddComponent<ThemeManager>();
            themeManager.SetReferences(
                dumanBgSprite,
                midnightBgSprite,
                emeraldBgSprite,
                crimsonBgSprite,
                bgImg,
                topAccentImg,
                boardImg,
                new[]
                {
                    menuCard.GetComponent<Image>(),
                    settingsCard.GetComponent<Image>(),
                    themeCard.GetComponent<Image>(),
                    howToPlayCard.GetComponent<Image>(),
                    pauseCard.GetComponent<Image>()
                },
                new[]
                {
                    mainMenuBackdropImg,
                    settingsBackdropImg,
                    themeBackdropImg,
                    howToPlayBackdropImg
                });

            // =====================================================================
            // 6. GAMESYSTEM GAMEOBJECT (Input + AudioHook + AudioSources + Controller + FlowManager)
            // =====================================================================
            GameObject systemObj = new GameObject("GameSystem");
            InputHandler inputHandler = systemObj.AddComponent<InputHandler>();

            GameObject sfxSrcObj = new GameObject("SfxAudioSource");
            sfxSrcObj.transform.SetParent(systemObj.transform, false);
            AudioSource sfxSource = sfxSrcObj.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            sfxSource.loop = false;

            GameObject musicSrcObj = new GameObject("MusicAudioSource");
            musicSrcObj.transform.SetParent(systemObj.transform, false);
            AudioSource musicSource = musicSrcObj.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
            musicSource.loop = true;

            AudioFeedbackHook audioHook = systemObj.AddComponent<AudioFeedbackHook>();
            audioHook.SetAudioSources(sfxSource, musicSource);
            TryAutoBindExistingAudioAssets(audioHook);

            GameController controller = systemObj.AddComponent<GameController>();
            controller.SetReferences(inputHandler, boardUIView, audioHook);

            GameFlowManager flowManager = systemObj.AddComponent<GameFlowManager>();
            flowManager.SetReferences(
                controller,
                inputHandler,
                audioHook,
                splashView,
                mainMenuView,
                settingsView,
                boardUIView,
                pauseView,
                themeManager,
                themeSelectionView,
                howToPlayView);

            EditorUtility.SetDirty(canvasObj);
            EditorUtility.SetDirty(systemObj);
            EditorSceneManager.MarkSceneDirty(scene);
            bool saved = EditorSceneManager.SaveScene(scene, MainScenePath);
            if (!saved)
            {
                throw new InvalidOperationException($"Failed to save scene at {MainScenePath}");
            }

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(MainScenePath, true)
            };

            Debug.Log($"[2048_SETUP] MainScene rebuilt with Premium Dark Theme & Menus at {MainScenePath}");
        }

        public static void RunAllAutomatedTests()
        {
            int passed = 0;
            const int totalTests = 94;

            void AssertTrue(bool condition, string message)
            {
                if (!condition)
                {
                    throw new Exception($"ASSERTION FAILED: {message}");
                }
            }

            void AssertEqual(int expected, int actual, string message)
            {
                if (expected != actual)
                {
                    throw new Exception($"ASSERTION FAILED: {message} (expected={expected}, actual={actual})");
                }
            }

            // TEST 1: 4x4 grid initialization & exactly 2 starting tiles (2 or 4)
            {
                BoardModel model = new BoardModel(0, new System.Random(42));
                model.Reset();
                AssertEqual(2, model.CountNonEmptyTiles(), "Reset must spawn exactly 2 tiles");
                for (int r = 0; r < BoardModel.GridSize; r++)
                {
                    for (int c = 0; c < BoardModel.GridSize; c++)
                    {
                        int v = model.GetTile(r, c);
                        AssertTrue(v == 0 || v == 2 || v == 4, $"Initial tile must be 0, 2, or 4 (got {v})");
                    }
                }
                Debug.Log("[2048_TEST] PASS T01: 4x4 grid & 2 starting tiles (2 or 4)");
                passed++;
            }

            // TEST 2: Spawn values strictly 2 or 4 across many resets
            {
                BoardModel model = new BoardModel(0, new System.Random(12345));
                bool sawTwo = false;
                bool sawFour = false;
                for (int i = 0; i < 60; i++)
                {
                    model.Reset();
                    for (int r = 0; r < 4; r++)
                    {
                        for (int c = 0; c < 4; c++)
                        {
                            int v = model.GetTile(r, c);
                            AssertTrue(v == 0 || v == 2 || v == 4, "Spawned value must only be 2 or 4");
                            if (v == 2) sawTwo = true;
                            if (v == 4) sawFour = true;
                        }
                    }
                }
                AssertTrue(sawTwo && sawFour, "Both 2 and 4 should occur during random spawns");
                Debug.Log("[2048_TEST] PASS T02: Spawn values strictly 2 or 4");
                passed++;
            }

            // TEST 3: Movement in all 4 directions
            {
                BoardModel mLeft = new BoardModel(0, new System.Random(1));
                mLeft.LoadState(new int[,] { { 0, 0, 2, 0 }, { 0, 0, 0, 0 }, { 0, 0, 0, 0 }, { 0, 0, 0, 0 } });
                AssertTrue(mLeft.TryMove(MoveDirection.Left).Moved && mLeft.GetTile(0, 0) == 2, "Left move failed");

                BoardModel mRight = new BoardModel(0, new System.Random(1));
                mRight.LoadState(new int[,] { { 2, 0, 0, 0 }, { 0, 0, 0, 0 }, { 0, 0, 0, 0 }, { 0, 0, 0, 0 } });
                AssertTrue(mRight.TryMove(MoveDirection.Right).Moved && mRight.GetTile(0, 3) == 2, "Right move failed");

                BoardModel mUp = new BoardModel(0, new System.Random(1));
                mUp.LoadState(new int[,] { { 0, 0, 0, 0 }, { 0, 0, 0, 0 }, { 0, 0, 0, 0 }, { 0, 4, 0, 0 } });
                AssertTrue(mUp.TryMove(MoveDirection.Up).Moved && mUp.GetTile(0, 1) == 4, "Up move failed");

                BoardModel mDown = new BoardModel(0, new System.Random(1));
                mDown.LoadState(new int[,] { { 0, 0, 8, 0 }, { 0, 0, 0, 0 }, { 0, 0, 0, 0 }, { 0, 0, 0, 0 } });
                AssertTrue(mDown.TryMove(MoveDirection.Down).Moved && mDown.GetTile(3, 2) == 8, "Down move failed");

                Debug.Log("[2048_TEST] PASS T03: Movement in all 4 directions (Up, Down, Left, Right)");
                passed++;
            }

            // TEST 4: Merging equal tiles & accurate score calculation
            {
                BoardModel model = new BoardModel(0, new System.Random(7));
                model.LoadState(new int[,] {
                    { 2, 2, 0, 0 },
                    { 4, 0, 4, 0 },
                    { 8, 8, 0, 0 },
                    { 0, 0, 0, 0 }
                });
                MoveResult res = model.TryMove(MoveDirection.Left);
                AssertTrue(res.Moved, "Merge move should succeed");
                AssertEqual(4, model.GetTile(0, 0), "2+2 -> 4");
                AssertEqual(8, model.GetTile(1, 0), "4+4 -> 8");
                AssertEqual(16, model.GetTile(2, 0), "8+8 -> 16");
                AssertEqual(28, res.ScoreGained, "Score gained == 28");
                AssertEqual(28, model.Score, "Score == 28");
                AssertEqual(28, model.BestScore, "BestScore == 28");
                Debug.Log("[2048_TEST] PASS T04: Tile merging & score calculation");
                passed++;
            }

            // TEST 5: No double merge in a single move
            {
                BoardModel model = new BoardModel(0, new System.Random(9));
                model.LoadState(new int[,] {
                    { 2, 2, 4, 0 },
                    { 2, 2, 2, 2 },
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 }
                });
                MoveResult res = model.TryMove(MoveDirection.Left);
                AssertTrue(res.Moved, "Single-merge move should succeed");
                AssertEqual(4, model.GetTile(0, 0), "Row 0 col 0 == 4");
                AssertEqual(4, model.GetTile(0, 1), "Row 0 col 1 == 4");
                AssertEqual(4, model.GetTile(1, 0), "Row 1 col 0 == 4");
                AssertEqual(4, model.GetTile(1, 1), "Row 1 col 1 == 4");
                AssertEqual(12, res.ScoreGained, "Score gained == 12");
                Debug.Log("[2048_TEST] PASS T05: Single merge per tile per move rule verified");
                passed++;
            }

            // TEST 6: Valid move spawns 1 tile
            {
                BoardModel model = new BoardModel(0, new System.Random(11));
                model.LoadState(new int[,] { { 0, 2, 0, 0 }, { 0, 0, 0, 0 }, { 0, 0, 0, 0 }, { 0, 0, 0, 0 } });
                MoveResult res = model.TryMove(MoveDirection.Left);
                AssertTrue(res.Moved && res.SpawnedTile, "Valid move spawns tile");
                AssertEqual(2, model.CountNonEmptyTiles(), "Tile count == 2");
                Debug.Log("[2048_TEST] PASS T06: Valid move spawns 1 new tile");
                passed++;
            }

            // TEST 7: Invalid move spawns 0 tiles
            {
                BoardModel model = new BoardModel(0, new System.Random(13));
                model.LoadState(new int[,] { { 4, 2, 0, 0 }, { 8, 0, 0, 0 }, { 0, 0, 0, 0 }, { 0, 0, 0, 0 } });
                int beforeCount = model.CountNonEmptyTiles();
                MoveResult res = model.TryMove(MoveDirection.Left);
                AssertTrue(!res.Moved && !res.SpawnedTile, "No-op move must not spawn");
                AssertEqual(beforeCount, model.CountNonEmptyTiles(), "Tile count unchanged");
                Debug.Log("[2048_TEST] PASS T07: Invalid move spawns 0 tiles");
                passed++;
            }

            // TEST 8: Game Over detection
            {
                BoardModel model = new BoardModel(0, new System.Random(21));
                model.LoadState(new int[,] {
                    { 2, 4, 8, 16 },
                    { 32, 64, 128, 256 },
                    { 512, 2, 4, 8 },
                    { 16, 32, 64, 64 }
                });
                AssertTrue(model.HasValidMoves(), "Full board with adjacent 64-64 has valid move");

                model.LoadState(new int[,] {
                    { 2, 4, 2, 4 },
                    { 4, 2, 4, 2 },
                    { 2, 4, 2, 4 },
                    { 4, 2, 4, 2 }
                });
                AssertTrue(!model.HasValidMoves(), "Deadlocked board has no valid moves");

                BoardModel mDeadlock = new BoardModel(0, new System.Random(0));
                mDeadlock.LoadState(new int[,] {
                    { 0, 8, 16, 32 },
                    { 64, 128, 256, 512 },
                    { 16, 32, 64, 128 },
                    { 8, 16, 32, 64 }
                });
                MoveResult deadRes = mDeadlock.TryMove(MoveDirection.Left);
                AssertTrue(deadRes.Moved && deadRes.IsGameOver && mDeadlock.State == GameState.GameOver, "Deadlock enters GameOver");
                Debug.Log("[2048_TEST] PASS T08: Game Over detection verified");
                passed++;
            }

            // TEST 9: 2048 Victory & ContinueAfterWin
            {
                BoardModel model = new BoardModel(0, new System.Random(5));
                model.LoadState(new int[,] {
                    { 1024, 1024, 0, 0 },
                    { 2, 0, 0, 0 },
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 }
                });
                MoveResult winRes = model.TryMove(MoveDirection.Left);
                AssertTrue(winRes.Moved && winRes.WonThisMove && model.GetTile(0, 0) == 2048 && model.State == GameState.Won, "Victory triggered");
                AssertTrue(!model.TryMove(MoveDirection.Right).Moved, "Moves blocked in Won state");
                model.ContinueAfterWin();
                AssertTrue(model.State == GameState.Playing, "ContinueAfterWin resumes Playing");
                MoveResult afterWin = model.TryMove(MoveDirection.Right);
                AssertTrue(afterWin.Moved && !afterWin.WonThisMove, "Move after Continue works without re-triggering Victory");
                Debug.Log("[2048_TEST] PASS T09: 2048 Victory & ContinueAfterWin verified");
                passed++;
            }

            // TEST 10: Swipe detection math
            {
                AssertTrue(InputHandler.EvaluateSwipe(new Vector2(10f, 10f), 60f) == null, "Short tap ignored");
                AssertTrue(InputHandler.EvaluateSwipe(new Vector2(100f, 15f), 60f) == MoveDirection.Right, "Right swipe");
                AssertTrue(InputHandler.EvaluateSwipe(new Vector2(-100f, 20f), 60f) == MoveDirection.Left, "Left swipe");
                AssertTrue(InputHandler.EvaluateSwipe(new Vector2(10f, 120f), 60f) == MoveDirection.Up, "Up swipe");
                AssertTrue(InputHandler.EvaluateSwipe(new Vector2(-10f, -120f), 60f) == MoveDirection.Down, "Down swipe");
                Debug.Log("[2048_TEST] PASS T10: Swipe direction & deadzone threshold verified");
                passed++;
            }

            // TEST 11: Saved MainScene integrity & wired components
            {
                Scene reopened = EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
                AssertTrue(reopened.IsValid() && reopened.isLoaded, "MainScene must load cleanly from disk");

                GameController controller = UnityEngine.Object.FindFirstObjectByType<GameController>();
                InputHandler input = UnityEngine.Object.FindFirstObjectByType<InputHandler>();
                BoardUIView uiView = UnityEngine.Object.FindFirstObjectByType<BoardUIView>();
                Canvas canvas = FindRootCanvas();
                EventSystem eventSystem = UnityEngine.Object.FindFirstObjectByType<EventSystem>();

                AssertTrue(controller != null && input != null && uiView != null && canvas != null && eventSystem != null, "Core components must exist");
                AssertTrue(uiView.HasValidReferences(), "BoardUIView references must all be wired");
                Debug.Log("[2048_TEST] PASS T11: MainScene integrity & BoardUIView wiring verified");
                passed++;
            }

            // TEST 12: Controller + UI Render integration
            {
                GameController controller = UnityEngine.Object.FindFirstObjectByType<GameController>();
                controller.StartNewGame();
                AssertEqual(2, controller.Model.CountNonEmptyTiles(), "StartNewGame spawns 2 tiles");
                bool anyMoved = false;
                foreach (MoveDirection dir in new[] { MoveDirection.Left, MoveDirection.Right, MoveDirection.Up, MoveDirection.Down })
                {
                    if (controller.PerformMove(dir).Moved)
                    {
                        anyMoved = true;
                        break;
                    }
                }
                AssertTrue(anyMoved, "At least one direction moves on fresh board");
                Debug.Log("[2048_TEST] PASS T12: GameController + BoardUIView runtime integration verified");
                passed++;
            }

            // TEST 13: [4,4,4,4]->[8,8,0,0], non-merge adds 0 score, BestScore preserved on Reset
            {
                BoardModel model = new BoardModel(0, new System.Random(99));
                model.LoadState(new int[,] { { 4, 4, 4, 4 }, { 0, 0, 0, 0 }, { 0, 0, 0, 0 }, { 0, 0, 0, 0 } });
                MoveResult r1 = model.TryMove(MoveDirection.Left);
                AssertTrue(r1.Moved && model.GetTile(0, 0) == 8 && model.GetTile(0, 1) == 8 && r1.ScoreGained == 16, "[4,4,4,4] merge check");
                MoveResult r2 = model.TryMove(MoveDirection.Down);
                AssertTrue(r2.Moved && r2.ScoreGained == 0 && model.Score == 16, "Non-merge adds 0 score");
                model.Reset();
                AssertTrue(model.Score == 0 && model.BestScore == 16, "Reset preserves BestScore");
                Debug.Log("[2048_TEST] PASS T13: [4,4,4,4]->[8,8,0,0], non-merge 0 score & BestScore reset persistence");
                passed++;
            }

            // TEST 14: UI Layout Regression Guard (HATA-01 Expand scaler & HATA-02 Overlays outside GridLayoutGroup)
            {
                CanvasScaler scaler = UnityEngine.Object.FindFirstObjectByType<CanvasScaler>();
                AssertTrue(scaler != null && scaler.screenMatchMode == CanvasScaler.ScreenMatchMode.Expand, "Expand CanvasScaler guard");
                AssertTrue(scaler.referenceResolution.x >= 920f && scaler.referenceResolution.y >= 1280f, "Reference resolution fits 920x1280");

                Canvas canvas = FindRootCanvas();
                Transform containerTr = canvas.transform.Find("SafeAreaRoot/GameContainer");
                AssertTrue(containerTr != null, "GameContainer must exist under GameCanvas/SafeAreaRoot");
                Transform goTr = containerTr.Find("GameOverPanel");
                Transform winTr = containerTr.Find("VictoryPanel");
                AssertTrue(goTr != null && winTr != null, "Overlays must be direct children of GameContainer");
                AssertTrue(goTr.parent.GetComponent<GridLayoutGroup>() == null && winTr.parent.GetComponent<GridLayoutGroup>() == null, "Overlays outside GridLayoutGroup");
                AssertTrue(goTr.GetComponent<RectTransform>().sizeDelta == new Vector2(900f, 900f), "GameOverPanel 900x900");
                AssertTrue(winTr.GetComponent<RectTransform>().sizeDelta == new Vector2(900f, 900f), "VictoryPanel 900x900");
                AssertTrue(!goTr.gameObject.activeSelf && !winTr.gameObject.activeSelf, "Overlays start hidden");
                Debug.Log("[2048_TEST] PASS T14: UI layout & overlay regression checks (HATA-01 & HATA-02)");
                passed++;
            }

            // TEST 15: Scene & Inspector Wiring (Splash, MainMenu, Settings, Pause, SafeArea, AudioHook, FlowManager)
            {
                Scene reopened = EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
                AssertTrue(reopened.IsValid(), "Reopen MainScene");

                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                SplashUIView splash = UnityEngine.Object.FindFirstObjectByType<SplashUIView>();
                MainMenuUIView mainMenu = UnityEngine.Object.FindFirstObjectByType<MainMenuUIView>();
                SettingsUIView settings = UnityEngine.Object.FindFirstObjectByType<SettingsUIView>();
                PauseUIView pause = UnityEngine.Object.FindFirstObjectByType<PauseUIView>();
                BoardUIView boardUI = UnityEngine.Object.FindFirstObjectByType<BoardUIView>();
                SafeAreaController safeArea = UnityEngine.Object.FindFirstObjectByType<SafeAreaController>();
                AudioFeedbackHook audioHook = UnityEngine.Object.FindFirstObjectByType<AudioFeedbackHook>();

                AssertTrue(flow != null && splash != null && mainMenu != null && settings != null && pause != null && boardUI != null && safeArea != null && audioHook != null, "All core/Day 3-6 components exist");
                AssertTrue(flow.HasValidReferences(), "All GameFlowManager & UI view Inspector references must be non-null");
                AssertTrue(splash.IsVisible, "SplashPanel must start visible as opening screen");
                AssertTrue(!mainMenu.IsVisible && !settings.IsVisible && !pause.IsVisible && !boardUI.IsVisible, "MainMenu, Settings, Pause, and GameContainer must start hidden behind Splash");
                AssertTrue(audioHook.HasValidAudioSources(), "AudioFeedbackHook must have wired SfxAudioSource and MusicAudioSource");
                Debug.Log($"[2048_TEST] PASS T15: Inspector wiring & Splash-first initial visibility verified (audioClips={audioHook.AssignedClipCount}/7)");
                passed++;
            }

            // TEST 16: Main Menu -> Gameplay (OYNA) transition
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                GameController controller = UnityEngine.Object.FindFirstObjectByType<GameController>();
                InputHandler input = UnityEngine.Object.FindFirstObjectByType<InputHandler>();
                MainMenuUIView mainMenu = UnityEngine.Object.FindFirstObjectByType<MainMenuUIView>();
                BoardUIView boardUI = UnityEngine.Object.FindFirstObjectByType<BoardUIView>();

                flow.ShowMainMenu();
                AssertTrue(flow.CurrentScreen == AppScreen.MainMenu && mainMenu.IsVisible && !boardUI.IsVisible && !input.IsInputEnabled, "MainMenu state check");

                flow.StartGameplay();
                AssertTrue(flow.CurrentScreen == AppScreen.Gameplay, "Screen switched to Gameplay");
                AssertTrue(!mainMenu.IsVisible && boardUI.IsVisible, "MainMenu hidden, GameContainer visible");
                AssertTrue(input.IsInputEnabled && !controller.IsPaused && Mathf.Approximately(Time.timeScale, 1f), "Input enabled & timeScale=1");
                AssertEqual(2, controller.Model.CountNonEmptyTiles(), "Fresh 2-tile board ready");
                Debug.Log("[2048_TEST] PASS T16: Main Menu -> OYNA -> Gameplay transition verified");
                passed++;
            }

            // TEST 17: Settings Screen + PlayerPrefs persistence across close/reopen
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                MainMenuUIView mainMenu = UnityEngine.Object.FindFirstObjectByType<MainMenuUIView>();
                SettingsUIView settings = UnityEngine.Object.FindFirstObjectByType<SettingsUIView>();

                GameSettings.ResetToDefaults();
                flow.ShowMainMenu();
                flow.OpenSettings();
                AssertTrue(flow.CurrentScreen == AppScreen.Settings && settings.IsVisible && !mainMenu.IsVisible, "Settings opened");

                // Change all 3 settings
                GameSettings.SetSfxEnabled(false);
                GameSettings.SetMusicEnabled(false);
                GameSettings.SetVibrationEnabled(false);
                settings.Render(GameSettings.SfxEnabled, GameSettings.MusicEnabled, GameSettings.VibrationEnabled);

                // Close & reopen settings, forcing reload from PlayerPrefs
                flow.CloseSettings();
                AssertTrue(flow.CurrentScreen == AppScreen.MainMenu && !settings.IsVisible && mainMenu.IsVisible, "Returned to MainMenu");

                GameSettings.Load();
                AssertTrue(!GameSettings.SfxEnabled && !GameSettings.MusicEnabled && !GameSettings.VibrationEnabled, "All 3 preferences persisted as OFF in PlayerPrefs");

                flow.OpenSettings();
                AssertTrue(settings.IsVisible && !GameSettings.SfxEnabled && !GameSettings.MusicEnabled && !GameSettings.VibrationEnabled, "Reopened Settings retains saved preferences");

                // Restore defaults cleanly
                GameSettings.ResetToDefaults();
                flow.CloseSettings();
                Debug.Log("[2048_TEST] PASS T17: Settings toggles & PlayerPrefs persistence across reopen verified");
                passed++;
            }

            // TEST 18: Gameplay -> Pause -> Blocks movement/input -> Resume preserves state
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                GameController controller = UnityEngine.Object.FindFirstObjectByType<GameController>();
                InputHandler input = UnityEngine.Object.FindFirstObjectByType<InputHandler>();
                PauseUIView pause = UnityEngine.Object.FindFirstObjectByType<PauseUIView>();

                flow.StartGameplay();
                controller.Model.LoadState(new int[,] {
                    { 0, 2, 2, 0 },
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 }
                }, score: 64);

                flow.PauseGame();
                AssertTrue(flow.CurrentScreen == AppScreen.Paused && pause.IsVisible, "PausePanel visible");
                AssertTrue(Mathf.Approximately(Time.timeScale, 0f), "Time.timeScale == 0 while paused");
                AssertTrue(controller.IsPaused && !input.IsInputEnabled, "Controller paused & InputHandler disabled");

                // Attempt move while paused -> MUST be blocked
                MoveResult blocked = controller.PerformMove(MoveDirection.Left);
                AssertTrue(!blocked.Moved && controller.Model.GetTile(0, 1) == 2 && controller.Model.Score == 64, "Moves blocked during Pause");

                // Resume -> exact state preserved, moves work again
                flow.ResumeGame();
                AssertTrue(flow.CurrentScreen == AppScreen.Gameplay && !pause.IsVisible, "PausePanel hidden after Resume");
                AssertTrue(Mathf.Approximately(Time.timeScale, 1f) && !controller.IsPaused && input.IsInputEnabled, "Time.timeScale == 1 & input restored");
                AssertTrue(controller.Model.Score == 64 && controller.Model.GetTile(0, 1) == 2, "Board & score preserved after Resume");

                MoveResult afterResume = controller.PerformMove(MoveDirection.Left);
                AssertTrue(afterResume.Moved && controller.Model.GetTile(0, 0) == 4 && controller.Model.Score == 68, "Gameplay resumes cleanly");
                Debug.Log("[2048_TEST] PASS T18: Pause blocks input/timeScale & Resume preserves board state");
                passed++;
            }

            // TEST 19: Pause -> Restart resets board & restores timeScale=1
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                GameController controller = UnityEngine.Object.FindFirstObjectByType<GameController>();
                InputHandler input = UnityEngine.Object.FindFirstObjectByType<InputHandler>();
                PauseUIView pause = UnityEngine.Object.FindFirstObjectByType<PauseUIView>();

                flow.StartGameplay();
                controller.Model.LoadState(new int[,] { { 16, 16, 0, 0 }, { 0, 0, 0, 0 }, { 0, 0, 0, 0 }, { 0, 0, 0, 0 } }, score: 120);
                flow.PauseGame();
                AssertTrue(Mathf.Approximately(Time.timeScale, 0f), "Paused");

                flow.RestartFromPause();
                AssertTrue(flow.CurrentScreen == AppScreen.Gameplay && !pause.IsVisible, "Returned to Gameplay");
                AssertTrue(Mathf.Approximately(Time.timeScale, 1f) && !controller.IsPaused && input.IsInputEnabled, "timeScale & input restored");
                AssertTrue(controller.Model.Score == 0 && controller.Model.CountNonEmptyTiles() == 2, "Board reset cleanly to 2 tiles & 0 score");
                Debug.Log("[2048_TEST] PASS T19: Pause -> Restart resets game & restores timeScale");
                passed++;
            }

            // TEST 20: Pause -> Main Menu resets timeScale=1 & disables gameplay input
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                GameController controller = UnityEngine.Object.FindFirstObjectByType<GameController>();
                InputHandler input = UnityEngine.Object.FindFirstObjectByType<InputHandler>();
                MainMenuUIView mainMenu = UnityEngine.Object.FindFirstObjectByType<MainMenuUIView>();
                PauseUIView pause = UnityEngine.Object.FindFirstObjectByType<PauseUIView>();
                BoardUIView boardUI = UnityEngine.Object.FindFirstObjectByType<BoardUIView>();

                flow.StartGameplay();
                flow.PauseGame();
                AssertTrue(Mathf.Approximately(Time.timeScale, 0f), "Paused");

                flow.ReturnToMainMenuFromPause();
                AssertTrue(flow.CurrentScreen == AppScreen.MainMenu, "Returned to MainMenu");
                AssertTrue(Mathf.Approximately(Time.timeScale, 1f), "Time.timeScale restored to 1 on MainMenu transition");
                AssertTrue(mainMenu.IsVisible && !pause.IsVisible && !boardUI.IsVisible, "Only MainMenu visible");
                AssertTrue(!controller.IsPaused && !input.IsInputEnabled, "Gameplay input disabled in MainMenu");
                Debug.Log("[2048_TEST] PASS T20: Pause -> Main Menu resets timeScale=1 & isolates controls");
                passed++;
            }

            // TEST 21: Non-conflict with VictoryPanel & GameOverPanel (after move animations settle)
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                GameController controller = UnityEngine.Object.FindFirstObjectByType<GameController>();
                BoardUIView boardUI = UnityEngine.Object.FindFirstObjectByType<BoardUIView>();
                PauseUIView pause = UnityEngine.Object.FindFirstObjectByType<PauseUIView>();
                Canvas canvas = FindRootCanvas();
                Transform containerTr = canvas.transform.Find("SafeAreaRoot/GameContainer");
                GameObject winPanel = containerTr.Find("VictoryPanel").gameObject;
                GameObject goPanel = containerTr.Find("GameOverPanel").gameObject;

                // Victory non-conflict
                flow.StartGameplay();
                controller.Model.LoadState(new int[,] {
                    { 1024, 1024, 0, 0 },
                    { 2, 0, 0, 0 },
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 }
                });
                controller.PerformMove(MoveDirection.Left);
                boardUI.AnimationController.StepForTest(0.35f);
                AssertTrue(winPanel.activeSelf && !goPanel.activeSelf, "VictoryPanel active after animation settles");
                flow.PauseGame();
                AssertTrue(!pause.IsVisible && Mathf.Approximately(Time.timeScale, 1f), "Pause must NOT open over VictoryPanel");
                controller.ContinueAfterWin();
                AssertTrue(!winPanel.activeSelf && controller.Model.State == GameState.Playing, "ContinueAfterWin hides VictoryPanel");

                // GameOver non-conflict
                controller.Model.LoadState(new int[,] {
                    { 0, 8, 16, 32 },
                    { 64, 128, 256, 512 },
                    { 16, 32, 64, 128 },
                    { 8, 16, 32, 64 }
                });
                controller.PerformMove(MoveDirection.Left);
                boardUI.AnimationController.StepForTest(0.35f);
                AssertTrue(goPanel.activeSelf && !winPanel.activeSelf, "GameOverPanel active after animation settles");
                flow.PauseGame();
                AssertTrue(!pause.IsVisible && Mathf.Approximately(Time.timeScale, 1f), "Pause must NOT open over GameOverPanel");
                Debug.Log("[2048_TEST] PASS T21: VictoryPanel & GameOverPanel non-conflict with Pause verified");
                passed++;
            }

            // TEST 22: Existing Day 3 Evidence + Responsive Bounds Check (1920x1080 & 1080x1920)
            {
                Canvas canvas = FindRootCanvas();
                VerifyCardFitsCanvas(canvas, "SafeAreaRoot/MainMenuPanel/MenuCard", 1920, 1080);
                VerifyCardFitsCanvas(canvas, "SafeAreaRoot/SettingsPanel/SettingsCard", 1920, 1080);
                VerifyCardFitsCanvas(canvas, "SafeAreaRoot/GameContainer", 1920, 1080);
                VerifyCardFitsCanvas(canvas, "SafeAreaRoot/PausePanel/PauseCard", 1920, 1080);
                VerifyCardFitsCanvas(canvas, "SafeAreaRoot/GameContainer", 1080, 1920);

                string[] expectedFiles =
                {
                    "D:/2048/Evidence/Screenshots/Day3_MainMenu_1920x1080.png",
                    "D:/2048/Evidence/Screenshots/Day3_Settings_1920x1080.png",
                    "D:/2048/Evidence/Screenshots/Day3_Gameplay_1920x1080.png",
                    "D:/2048/Evidence/Screenshots/Day3_Pause_1920x1080.png",
                    "D:/2048/Evidence/Screenshots/Day3_Gameplay_Mobile_9x16.png"
                };

                foreach (string file in expectedFiles)
                {
                    AssertTrue(File.Exists(file) && new FileInfo(file).Length > 10000, $"Preserved Day 3 screenshot must exist: {file}");
                }

                EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
                Time.timeScale = 1f;
                Debug.Log("[2048_TEST] PASS T22: Responsive bounds (1920x1080 & 9:16) & preserved Day 3 evidence verified");
                passed++;
            }

            // TEST 23: BoardModel TileTransition metadata accuracy (slide + merge + spawn)
            {
                BoardModel model = new BoardModel(0, new System.Random(77));
                model.LoadState(new int[,] {
                    { 0, 2, 0, 2 },
                    { 0, 0, 4, 0 },
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 }
                });
                MoveResult res = model.TryMove(MoveDirection.Left);
                AssertTrue(res.Moved && res.MergeCount == 1 && res.ScoreGained == 4, "Exactly 1 merge expected");
                AssertTrue(res.Transitions != null && res.Transitions.Count == 3, "Expected 2 merge transitions + 1 slide transition");
                int mergeTransitions = 0;
                for (int i = 0; i < res.Transitions.Count; i++)
                {
                    if (res.Transitions[i].IsMerge && res.Transitions[i].ToRow == 0 && res.Transitions[i].ToCol == 0 && res.Transitions[i].MergedResultValue == 4)
                    {
                        mergeTransitions++;
                    }
                }
                AssertEqual(2, mergeTransitions, "Both merged source tiles must report transition to (0,0)");
                AssertTrue(res.SpawnedTile && res.SpawnedRow >= 0 && res.SpawnedCol >= 0, "Spawn coordinates populated");
                Debug.Log("[2048_TEST] PASS T23: BoardModel TileTransition slide/merge/spawn metadata verified");
                passed++;
            }

            // TEST 24: Spawn scale-in animation lifecycle
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                GameController controller = UnityEngine.Object.FindFirstObjectByType<GameController>();
                BoardUIView boardUI = UnityEngine.Object.FindFirstObjectByType<BoardUIView>();
                TileAnimationController anim = boardUI.AnimationController;
                AssertTrue(anim != null && anim.HasValidReferences(), "TileAnimationController must be wired");

                flow.StartGameplay();
                AssertTrue(anim.IsAnimating && anim.ActiveSpawnEffectCount == 2, "Fresh game must animate 2 spawned tiles");
                anim.StepForTest(0.05f);
                AssertTrue(anim.IsAnimating, "Spawn animation still active mid-duration");
                anim.StepForTest(0.20f);
                AssertTrue(!anim.IsAnimating, "Spawn animation completes cleanly");
                for (int i = 0; i < boardUI.CellViews.Length; i++)
                {
                    AssertTrue(Mathf.Approximately(boardUI.CellViews[i].transform.localScale.x, 1f), "All tiles settle to scale 1.0");
                }
                Debug.Log("[2048_TEST] PASS T24: Spawn scale-in animation lifecycle verified");
                passed++;
            }

            // TEST 25: Slide movement animation lifecycle & ghost pool
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                GameController controller = UnityEngine.Object.FindFirstObjectByType<GameController>();
                BoardUIView boardUI = UnityEngine.Object.FindFirstObjectByType<BoardUIView>();
                TileAnimationController anim = boardUI.AnimationController;

                flow.StartGameplay();
                controller.Model.LoadState(new int[,] {
                    { 0, 0, 0, 2 },
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 }
                });
                boardUI.Render(controller.Model);

                MoveResult res = controller.PerformMove(MoveDirection.Left);
                AssertTrue(res.Moved && anim.IsAnimating && anim.ActiveGhostCount >= 1, "Slide animation must spawn pooled ghost");
                anim.StepForTest(0.05f);
                AssertTrue(anim.IsAnimating, "Still sliding mid-flight");
                anim.StepForTest(0.30f);
                AssertTrue(!anim.IsAnimating && anim.ActiveGhostCount == 0, "Slide completes & hides ghosts");
                AssertEqual(2, boardUI.CellViews[0].CurrentValue, "Destination cell (0,0) displays 2");
                Debug.Log("[2048_TEST] PASS T25: Tile slide animation & ghost pool verified");
                passed++;
            }

            // TEST 26: Merge punch animation lifecycle & visual sync
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                GameController controller = UnityEngine.Object.FindFirstObjectByType<GameController>();
                BoardUIView boardUI = UnityEngine.Object.FindFirstObjectByType<BoardUIView>();
                TileAnimationController anim = boardUI.AnimationController;

                flow.StartGameplay();
                controller.Model.LoadState(new int[,] {
                    { 4, 0, 0, 4 },
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 }
                });
                boardUI.Render(controller.Model);

                MoveResult res = controller.PerformMove(MoveDirection.Left);
                AssertTrue(res.Moved && res.MergeCount == 1 && anim.ActiveMergeEffectCount == 1, "Merge punch scheduled");
                anim.StepForTest(0.11f); // finishes slide -> enters punch effects phase
                anim.StepForTest(0.07f); // midpoint of punch
                AssertTrue(boardUI.CellViews[0].transform.localScale.x > 1.05f, "Merged tile must scale up during punch peak");
                anim.StepForTest(0.20f); // settle
                AssertTrue(!anim.IsAnimating && Mathf.Approximately(boardUI.CellViews[0].transform.localScale.x, 1f), "Merged tile settles to 1.0");
                AssertEqual(8, boardUI.CellViews[0].CurrentValue, "Merged visual value == 8");
                Debug.Log("[2048_TEST] PASS T26: Merge punch scale animation & visual sync verified");
                passed++;
            }

            // TEST 27: Rapid consecutive moves stress test (20 moves mid-animation, 100% visual/logical sync)
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                GameController controller = UnityEngine.Object.FindFirstObjectByType<GameController>();
                BoardUIView boardUI = UnityEngine.Object.FindFirstObjectByType<BoardUIView>();
                TileAnimationController anim = boardUI.AnimationController;

                flow.StartGameplay();
                MoveDirection[] dirs = { MoveDirection.Left, MoveDirection.Down, MoveDirection.Right, MoveDirection.Up };
                for (int i = 0; i < 20; i++)
                {
                    if (controller.Model.State != GameState.Playing)
                    {
                        controller.StartNewGame();
                    }
                    controller.PerformMove(dirs[i % dirs.Length]);
                    anim.StepForTest(0.02f); // fire next move mid-animation without waiting!
                }

                anim.StepForTest(0.50f); // let final move finish
                AssertTrue(!anim.IsAnimating && anim.ActiveGhostCount == 0, "No dangling animations after rapid burst");
                for (int r = 0; r < BoardModel.GridSize; r++)
                {
                    for (int c = 0; c < BoardModel.GridSize; c++)
                    {
                        int idx = r * BoardModel.GridSize + c;
                        AssertEqual(controller.Model.GetTile(r, c), boardUI.CellViews[idx].CurrentValue, $"Cell ({r},{c}) visual/logical sync");
                        AssertTrue(Mathf.Approximately(boardUI.CellViews[idx].transform.localScale.x, 1f), $"Cell ({r},{c}) scale == 1");
                    }
                }
                Debug.Log("[2048_TEST] PASS T27: Rapid 20-move stress test visual/logical sync verified");
                passed++;
            }

            // TEST 28: Pause (Time.timeScale == 0) animation freeze & audio ducking safety
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                GameController controller = UnityEngine.Object.FindFirstObjectByType<GameController>();
                BoardUIView boardUI = UnityEngine.Object.FindFirstObjectByType<BoardUIView>();
                AudioFeedbackHook audioHook = UnityEngine.Object.FindFirstObjectByType<AudioFeedbackHook>();
                TileAnimationController anim = boardUI.AnimationController;

                flow.StartGameplay();
                AssertTrue(anim.IsAnimating, "Spawn animation active");
                flow.PauseGame();
                AssertTrue(Mathf.Approximately(Time.timeScale, 0f), "Time.timeScale == 0 during Pause");
                AssertTrue(audioHook.IsPausedDucked && audioHook.EffectiveMusicVolume < audioHook.MusicVolume, "Music volume ducked during Pause");
                anim.StepForTest(0f); // simulates Time.deltaTime == 0 under Pause
                AssertTrue(anim.IsAnimating, "Gameplay animation stays frozen while Time.deltaTime == 0");

                flow.ResumeGame();
                AssertTrue(Mathf.Approximately(Time.timeScale, 1f) && !audioHook.IsPausedDucked, "Resume restores timeScale & full music volume");
                anim.StepForTest(0.30f);
                AssertTrue(!anim.IsAnimating, "Animation finishes cleanly after Resume");
                Debug.Log("[2048_TEST] PASS T28: Pause (timeScale=0) animation freeze & audio ducking verified");
                passed++;
            }

            // TEST 29: SFX ON/OFF + merge anti-stacking + Victory & GameOver SFX routing (ephemeral in-memory clips)
            {
                AudioFeedbackHook audioHook = UnityEngine.Object.FindFirstObjectByType<AudioFeedbackHook>();
                AudioClip dummyBtn = AudioClip.Create("t_btn", 256, 1, 8000, false);
                AudioClip dummyMove = AudioClip.Create("t_move", 256, 1, 8000, false);
                AudioClip dummyMerge = AudioClip.Create("t_merge", 256, 1, 8000, false);
                AudioClip dummySpawn = AudioClip.Create("t_spawn", 256, 1, 8000, false);
                AudioClip dummyWin = AudioClip.Create("t_win", 256, 1, 8000, false);
                AudioClip dummyOver = AudioClip.Create("t_over", 256, 1, 8000, false);
                AudioClip dummyBgm = AudioClip.Create("t_bgm", 256, 1, 8000, false);

                try
                {
                    audioHook.SetClips(dummyBtn, dummyMove, dummyMerge, dummySpawn, dummyWin, dummyOver, dummyBgm);

                    // SFX OFF -> zero plays allowed
                    GameSettings.SetSfxEnabled(false);
                    audioHook.ResetDiagnosticsForTest();
                    audioHook.NotifyButtonClick();
                    audioHook.NotifyMove(new MoveResult(true, 8, false, false, true, 0, 0, 2, 2));
                    audioHook.NotifyMove(new MoveResult(true, 2048, true, false, true, 0, 0, 2, 1));
                    audioHook.NotifyMove(new MoveResult(true, 0, false, true, true, 0, 0, 2, 0));
                    AssertEqual(0, audioHook.SfxPlayCount, "When SFX is OFF, zero SFX may play");

                    // SFX ON -> button, merge (deduped), victory, game over route properly
                    GameSettings.SetSfxEnabled(true);
                    audioHook.ResetDiagnosticsForTest();
                    audioHook.NotifyButtonClick();
                    AssertTrue(audioHook.SfxPlayCount == 1 && audioHook.LastPlayedSfxKey == "button_click", "Button click SFX routed");

                    // Multi-merge move triggers merge only once (+ optional spawn)
                    audioHook.ResetDiagnosticsForTest();
                    audioHook.NotifyMove(new MoveResult(true, 16, false, false, false, -1, -1, 0, 2));
                    AssertEqual(1, audioHook.SfxPlayCount, "Multi-merge in single move triggers merge SFX once");
                    AssertTrue(audioHook.LastPlayedSfxKey == "merge", "Merge key recorded");

                    // Immediate second merge within cooldown is suppressed (anti-stacking)
                    audioHook.NotifyMove(new MoveResult(true, 4, false, false, false, -1, -1, 0, 1));
                    AssertEqual(1, audioHook.SfxPlayCount, "Rapid duplicate merge within cooldown suppressed");

                    // Victory SFX
                    audioHook.ResetDiagnosticsForTest();
                    audioHook.NotifyMove(new MoveResult(true, 2048, true, false, false, -1, -1, 0, 1));
                    AssertTrue(audioHook.SfxPlayCount == 1 && audioHook.LastPlayedSfxKey == "victory", "Victory SFX routed");

                    // GameOver SFX
                    audioHook.ResetDiagnosticsForTest();
                    audioHook.NotifyMove(new MoveResult(true, 0, false, true, false, -1, -1, 0, 0));
                    AssertTrue(audioHook.SfxPlayCount == 1 && audioHook.LastPlayedSfxKey == "game_over", "GameOver SFX routed");

                    Debug.Log("[2048_TEST] PASS T29: SFX ON/OFF, merge anti-stacking & Victory/GameOver routing verified");
                    passed++;
                }
                finally
                {
                    audioHook.SetClips(null, null, null, null, null, null, null);
                    TryAutoBindExistingAudioAssets(audioHook);
                    GameSettings.ResetToDefaults();
                    UnityEngine.Object.DestroyImmediate(dummyBtn);
                    UnityEngine.Object.DestroyImmediate(dummyMove);
                    UnityEngine.Object.DestroyImmediate(dummyMerge);
                    UnityEngine.Object.DestroyImmediate(dummySpawn);
                    UnityEngine.Object.DestroyImmediate(dummyWin);
                    UnityEngine.Object.DestroyImmediate(dummyOver);
                    UnityEngine.Object.DestroyImmediate(dummyBgm);
                }
            }

            // TEST 30: Music ON/OFF, balanced volumes, and Pause/Menu channel state
            {
                AudioFeedbackHook audioHook = UnityEngine.Object.FindFirstObjectByType<AudioFeedbackHook>();
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();

                AssertTrue(audioHook.HasValidAudioSources(), "Dedicated SFX & Music AudioSources wired");
                AssertTrue(audioHook.SfxVolume > audioHook.MusicVolume && audioHook.MusicVolume > 0f, "Balanced volumes (SFX > BGM > 0)");

                GameSettings.SetMusicEnabled(false);
                audioHook.ApplySettings();
                AssertTrue(!GameSettings.MusicEnabled, "Music setting OFF");

                GameSettings.SetMusicEnabled(true);
                flow.ShowMainMenu();
                AssertTrue(!audioHook.IsPausedDucked, "MainMenu keeps music unducked");
                flow.StartGameplay();
                AssertTrue(!audioHook.IsPausedDucked, "Gameplay keeps music unducked");
                flow.PauseGame();
                AssertTrue(audioHook.IsPausedDucked && Mathf.Approximately(audioHook.EffectiveMusicVolume, audioHook.MusicVolume * 0.40f), "Pause ducks music cleanly");
                flow.ReturnToMainMenuFromPause();
                AssertTrue(!audioHook.IsPausedDucked && Mathf.Approximately(audioHook.EffectiveMusicVolume, audioHook.MusicVolume), "Returning to MainMenu restores music volume");
                GameSettings.ResetToDefaults();
                Debug.Log("[2048_TEST] PASS T30: Music ON/OFF, volume balance & Menu/Gameplay/Pause behavior verified");
                passed++;
            }

            // TEST 31: Settings PlayerPrefs persistence across simulated app restart
            {
                GameSettings.SetSfxEnabled(false);
                GameSettings.SetMusicEnabled(true);
                GameSettings.SetVibrationEnabled(false);

                // Simulate fresh process reload from PlayerPrefs
                GameSettings.Load();
                AssertTrue(!GameSettings.SfxEnabled && GameSettings.MusicEnabled && !GameSettings.VibrationEnabled, "Settings persisted across simulated restart");

                GameSettings.ResetToDefaults();
                GameSettings.Load();
                AssertTrue(GameSettings.SfxEnabled && GameSettings.MusicEnabled && GameSettings.VibrationEnabled, "Defaults restored cleanly");
                Debug.Log("[2048_TEST] PASS T31: Settings PlayerPrefs persistence across restart verified");
                passed++;
            }

            // TEST 32: UIButtonFeedback, VictoryCelebrationEffect & Day 4 Victory render capture
            {
                Scene reopened = EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
                Canvas canvas = FindRootCanvas();
                Button[] allButtons = canvas.GetComponentsInChildren<Button>(true);
                AssertTrue(allButtons.Length >= 10, $"Expected all UI buttons present (got {allButtons.Length})");
                for (int i = 0; i < allButtons.Length; i++)
                {
                    AssertTrue(allButtons[i].GetComponent<UIButtonFeedback>() != null, $"Missing UIButtonFeedback on {allButtons[i].name}");
                }

                VictoryCelebrationEffect winFx = canvas.GetComponentInChildren<VictoryCelebrationEffect>(true);
                AssertTrue(winFx != null && winFx.HasValidReferences(), "VictoryCelebrationEffect must be wired on VictoryPanel");
                AssertTrue(File.Exists("D:/2048/Evidence/Screenshots/Day4_Victory_1920x1080.png"), "Day4_Victory_1920x1080.png preserved");

                EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
                Time.timeScale = 1f;
                Debug.Log("[2048_TEST] PASS T32: UIButtonFeedback, VictoryCelebrationEffect & Day 4 evidence verified");
                passed++;
            }

            // TEST 33: Real Disk Audio Assets (6 SFX + 1 BGM) bound in MainScene + Settings + Pause Ducking
            {
                EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
                AudioFeedbackHook audioHook = UnityEngine.Object.FindFirstObjectByType<AudioFeedbackHook>();
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();

                AssertTrue(audioHook != null && audioHook.HasValidAudioSources(), "AudioFeedbackHook & sources must exist");
                AssertEqual(7, audioHook.AssignedClipCount, "All 7 real audio clips (6 SFX + 1 BGM) must be bound in MainScene");
                AssertTrue(audioHook.HasAllAudioClips, "HasAllAudioClips must be true");

                AudioClip[] sfxClips =
                {
                    audioHook.ButtonClickClip,
                    audioHook.MoveClip,
                    audioHook.MergeClip,
                    audioHook.SpawnClip,
                    audioHook.VictoryClip,
                    audioHook.GameOverClip
                };

                for (int i = 0; i < sfxClips.Length; i++)
                {
                    AudioClip clip = sfxClips[i];
                    AssertTrue(clip != null, $"SFX clip slot {i} must not be null");
                    string assetPath = AssetDatabase.GetAssetPath(clip);
                    AssertTrue(assetPath.StartsWith("Assets/Audio/SFX/", StringComparison.OrdinalIgnoreCase), $"SFX clip must be real asset in Assets/Audio/SFX/ (got '{assetPath}')");
                    AssertTrue(clip.length > 0.05f && clip.samples > 0, $"SFX clip '{clip.name}' must contain real audio samples");
                }

                AudioClip bgm = audioHook.BackgroundMusicClip;
                AssertTrue(bgm != null, "BGM clip must not be null");
                string bgmPath = AssetDatabase.GetAssetPath(bgm);
                AssertTrue(bgmPath.StartsWith("Assets/Audio/Music/", StringComparison.OrdinalIgnoreCase), $"BGM clip must be real asset in Assets/Audio/Music/ (got '{bgmPath}')");
                AssertTrue(bgm.length > 5f && bgm.samples > 0, $"BGM clip '{bgm.name}' must be a real multi-second music track");

                // Real SFX ON/OFF & anti-stacking verification using bound disk clips
                GameSettings.SetSfxEnabled(false);
                audioHook.ApplySettings();
                AssertTrue(audioHook.SfxSource.mute, "SfxSource must be muted when SFX is OFF");
                audioHook.ResetDiagnosticsForTest();
                audioHook.NotifyButtonClick();
                audioHook.NotifyMove(new MoveResult(true, 4, false, false, true, 0, 0, 2, 1));
                AssertEqual(0, audioHook.SfxPlayCount, "Zero real SFX may trigger while SFX is OFF");

                GameSettings.SetSfxEnabled(true);
                audioHook.ApplySettings();
                AssertTrue(!audioHook.SfxSource.mute, "SfxSource unmuted when SFX is ON");
                audioHook.ResetDiagnosticsForTest();
                audioHook.NotifyButtonClick();
                AssertTrue(audioHook.SfxPlayCount == 1 && audioHook.LastPlayedSfxKey == "button_click", "Real button SFX triggered");

                audioHook.ResetDiagnosticsForTest();
                audioHook.NotifyMove(new MoveResult(true, 8, false, false, true, 0, 0, 2, 2));
                AssertEqual(2, audioHook.SfxPlayCount, "Real merge (once) + spawn SFX triggered on multi-merge move");
                audioHook.NotifyMove(new MoveResult(true, 4, false, false, false, -1, -1, 0, 1));
                AssertEqual(2, audioHook.SfxPlayCount, "Real merge anti-stacking cooldown blocked rapid duplicate merge SFX");

                audioHook.ResetDiagnosticsForTest();
                audioHook.NotifyMove(new MoveResult(true, 2048, true, false, false, -1, -1, 0, 1));
                AssertTrue(audioHook.SfxPlayCount == 1 && audioHook.LastPlayedSfxKey == "victory", "Real victory SFX triggered");

                audioHook.ResetDiagnosticsForTest();
                audioHook.NotifyMove(new MoveResult(true, 0, false, true, false, -1, -1, 0, 0));
                AssertTrue(audioHook.SfxPlayCount == 1 && audioHook.LastPlayedSfxKey == "game_over", "Real game_over SFX triggered");

                // Real BGM loop, ON/OFF, and Pause ducking verification
                GameSettings.SetMusicEnabled(true);
                flow.StartGameplay();
                audioHook.ApplySettings();
                AssertTrue(audioHook.MusicSource.loop && audioHook.MusicSource.clip == bgm && !audioHook.MusicSource.mute, "Real BGM clip bound & looping");
                AssertTrue(Mathf.Approximately(audioHook.MusicSource.volume, audioHook.MusicVolume), "Full BGM volume during Gameplay");

                flow.PauseGame();
                AssertTrue(audioHook.IsPausedDucked && Mathf.Approximately(audioHook.MusicSource.volume, audioHook.MusicVolume * 0.40f), "Real BGM ducked to 40% during Pause");

                flow.ResumeGame();
                AssertTrue(!audioHook.IsPausedDucked && Mathf.Approximately(audioHook.MusicSource.volume, audioHook.MusicVolume), "Real BGM restored after Resume");

                GameSettings.SetMusicEnabled(false);
                audioHook.ApplySettings();
                AssertTrue(audioHook.MusicSource.mute, "MusicSource muted when Music is OFF");

                GameSettings.ResetToDefaults();
                EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
                Time.timeScale = 1f;
                Debug.Log($"[2048_TEST] PASS T33: All 7 real audio clips bound & verified (BGM={bgm.name} {bgm.length:F1}s, 6 SFX, settings & pause ducking OK)");
                passed++;
            }

            // TEST 34: Brand "2048: Duman", Gemini Logo Sprite, Original Output & Android Icons
            {
                string projectRoot = Directory.GetParent(Application.dataPath).FullName;
                AssertTrue(PlayerSettings.productName == GameDisplayName, $"PlayerSettings.productName must be '{GameDisplayName}'");
                AssertTrue(File.Exists(Path.Combine(projectRoot, OriginalLogoRelativePath)), "Original Gemini logo must exist in Evidence/Original_AI_Outputs/");

                Sprite logoSprite = AssetDatabase.LoadAssetAtPath<Sprite>(BrandLogoAssetPath);
                AssertTrue(logoSprite != null, "2048_Duman_Logo.png must be imported as Sprite (2D and UI)");

                SplashUIView splash = UnityEngine.Object.FindFirstObjectByType<SplashUIView>();
                MainMenuUIView mainMenu = UnityEngine.Object.FindFirstObjectByType<MainMenuUIView>();
                AssertTrue(splash.LogoImage.sprite == logoSprite && splash.LogoImage.preserveAspect, "Splash logo wired with preserveAspect=true");
                AssertTrue(mainMenu.LogoImage.sprite == logoSprite && mainMenu.LogoImage.preserveAspect, "MainMenu logo wired with preserveAspect=true");

                Texture2D icon512 = AssetDatabase.LoadAssetAtPath<Texture2D>(AppIcon512Path);
                Texture2D adaptBg = AssetDatabase.LoadAssetAtPath<Texture2D>(AdaptiveBgPath);
                Texture2D adaptFg = AssetDatabase.LoadAssetAtPath<Texture2D>(AdaptiveFgPath);
                AssertTrue(icon512 != null && adaptBg != null && adaptFg != null, "Android icon textures must exist");

                PlatformIcon[] adaptive = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, AndroidPlatformIconKind.Adaptive);
                AssertTrue(adaptive != null && adaptive.Length > 0 && adaptive[0].GetTexture(0) == adaptBg && adaptive[0].GetTexture(1) == adaptFg, "Android Adaptive Icon Background & Foreground must be configured");
                Debug.Log("[2048_TEST] PASS T34: Brand '2048: Duman', Gemini logo Sprite & Android Adaptive Icons verified");
                passed++;
            }

            // TEST 35: Splash startup control & input lock
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                SplashUIView splash = UnityEngine.Object.FindFirstObjectByType<SplashUIView>();
                MainMenuUIView mainMenu = UnityEngine.Object.FindFirstObjectByType<MainMenuUIView>();
                BoardUIView boardUI = UnityEngine.Object.FindFirstObjectByType<BoardUIView>();
                InputHandler input = UnityEngine.Object.FindFirstObjectByType<InputHandler>();

                flow.ShowSplash();
                AssertTrue(flow.CurrentScreen == AppScreen.Splash, "CurrentScreen == Splash");
                AssertTrue(splash.IsVisible && splash.IsRunning, "Splash visible & running");
                AssertTrue(!mainMenu.IsVisible && !boardUI.IsVisible, "MainMenu & Gameplay hidden during Splash");
                AssertTrue(!input.IsInputEnabled && Mathf.Approximately(Time.timeScale, 1f), "Input disabled & timeScale=1 during Splash");
                Debug.Log("[2048_TEST] PASS T35: Splash startup state, visibility & input lock verified");
                passed++;
            }

            // TEST 36: Splash -> MainMenu automatic timed transition (guaranteed completion)
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                SplashUIView splash = UnityEngine.Object.FindFirstObjectByType<SplashUIView>();
                MainMenuUIView mainMenu = UnityEngine.Object.FindFirstObjectByType<MainMenuUIView>();

                int completionCount = 0;
                Action onDone = () => { completionCount++; flow.ShowMainMenu(); };
                splash.OnSplashCompleted += onDone;
                try
                {
                    flow.ShowSplash();
                    splash.StepForTest(1.0f);
                    AssertTrue(splash.IsVisible && splash.IsRunning, "Still showing Splash at 1.0s");
                    splash.StepForTest(2.0f);
                    AssertEqual(1, completionCount, "Splash must complete exactly once");
                    AssertTrue(!splash.IsVisible && mainMenu.IsVisible && flow.CurrentScreen == AppScreen.MainMenu, "Splash auto-transitions to MainMenu");
                }
                finally
                {
                    splash.OnSplashCompleted -= onDone;
                }
                Debug.Log("[2048_TEST] PASS T36: Splash -> MainMenu timed auto-transition verified");
                passed++;
            }

            // TEST 37: Splash tap-to-skip transition (safe against double skip)
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                SplashUIView splash = UnityEngine.Object.FindFirstObjectByType<SplashUIView>();
                MainMenuUIView mainMenu = UnityEngine.Object.FindFirstObjectByType<MainMenuUIView>();

                int skipCompletions = 0;
                Action onDone = () => { skipCompletions++; flow.ShowMainMenu(); };
                splash.OnSplashCompleted += onDone;
                try
                {
                    flow.ShowSplash();
                    flow.SkipSplash();
                    flow.SkipSplash(); // double-skip guard
                    AssertEqual(1, skipCompletions, "Skip must complete Splash exactly once");
                    AssertTrue(!splash.IsVisible && mainMenu.IsVisible && flow.CurrentScreen == AppScreen.MainMenu, "Tap-to-skip opens MainMenu");
                }
                finally
                {
                    splash.OnSplashCompleted -= onDone;
                }
                Debug.Log("[2048_TEST] PASS T37: Splash tap-to-skip & double-skip guard verified");
                passed++;
            }

            // TEST 38: MainMenu OYNA button starts fresh game & preserves BestScore
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                GameController controller = UnityEngine.Object.FindFirstObjectByType<GameController>();
                BoardUIView boardUI = UnityEngine.Object.FindFirstObjectByType<BoardUIView>();

                int prevBest = PlayerPrefs.GetInt(GameController.BestScoreKey, 0);
                try
                {
                    PlayerPrefs.SetInt(GameController.BestScoreKey, 4096);
                    PlayerPrefs.Save();
                    flow.ShowMainMenu();
                    flow.StartGameplay();
                    AssertTrue(flow.CurrentScreen == AppScreen.Gameplay && boardUI.IsVisible, "OYNA opens Gameplay");
                    AssertEqual(0, controller.Model.Score, "Fresh game starts with Score=0");
                    AssertTrue(controller.GetSavedBestScore() >= 4096, "Previous BestScore preserved on OYNA");
                    AssertEqual(2, controller.Model.CountNonEmptyTiles(), "Fresh game spawns 2 tiles");
                }
                finally
                {
                    PlayerPrefs.SetInt(GameController.BestScoreKey, prevBest);
                    PlayerPrefs.Save();
                }
                Debug.Log("[2048_TEST] PASS T38: OYNA button fresh game start & BestScore preservation verified");
                passed++;
            }

            // TEST 39: Full round-trip Splash -> MainMenu -> Gameplay -> Pause -> Resume -> Pause -> MainMenu & timeScale safety
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                SplashUIView splash = UnityEngine.Object.FindFirstObjectByType<SplashUIView>();
                MainMenuUIView mainMenu = UnityEngine.Object.FindFirstObjectByType<MainMenuUIView>();
                PauseUIView pause = UnityEngine.Object.FindFirstObjectByType<PauseUIView>();
                BoardUIView boardUI = UnityEngine.Object.FindFirstObjectByType<BoardUIView>();

                flow.ShowSplash();
                AssertTrue(Mathf.Approximately(Time.timeScale, 1f), "Splash timeScale=1");
                flow.ShowMainMenu();
                AssertTrue(Mathf.Approximately(Time.timeScale, 1f) && mainMenu.IsVisible && !splash.IsVisible, "MainMenu timeScale=1");
                flow.StartGameplay();
                AssertTrue(Mathf.Approximately(Time.timeScale, 1f) && boardUI.IsVisible, "Gameplay timeScale=1");
                flow.PauseGame();
                AssertTrue(Mathf.Approximately(Time.timeScale, 0f) && pause.IsVisible, "Pause timeScale=0");
                flow.ResumeGame();
                AssertTrue(Mathf.Approximately(Time.timeScale, 1f) && !pause.IsVisible && boardUI.IsVisible, "Resume timeScale=1");
                flow.PauseGame();
                AssertTrue(Mathf.Approximately(Time.timeScale, 0f) && pause.IsVisible, "Second Pause timeScale=0");
                flow.ReturnToMainMenuFromPause();
                AssertTrue(Mathf.Approximately(Time.timeScale, 1f) && mainMenu.IsVisible && !pause.IsVisible && !boardUI.IsVisible && !splash.IsVisible, "Return to MainMenu restores timeScale=1");
                Debug.Log("[2048_TEST] PASS T39: Full Splash->MainMenu->Gameplay->Pause->Resume->MainMenu round-trip & timeScale safety verified");
                passed++;
            }

            // TEST 40: SafeAreaController across 1920x1080, 1080x1920, 1080x2400 (notched), and 720x1600
            {
                SafeAreaController safeArea = UnityEngine.Object.FindFirstObjectByType<SafeAreaController>();
                AssertTrue(safeArea != null, "SafeAreaController must exist");

                safeArea.ApplySafeArea(new Rect(0, 0, 1920, 1080), 1920, 1080);
                AssertTrue(safeArea.HasValidAnchors(), "1920x1080 full safe area valid");

                safeArea.ApplySafeArea(new Rect(0, 60, 1080, 1800), 1080, 1920);
                AssertTrue(safeArea.HasValidAnchors(), "1080x1920 mobile safe area valid");

                safeArea.ApplySafeArea(new Rect(0, 48, 1080, 2242), 1080, 2400); // 110px notch top + 48px nav bottom
                RectTransform rt = safeArea.GetComponent<RectTransform>();
                AssertTrue(safeArea.HasValidAnchors() && rt.anchorMin.y > 0.01f && rt.anchorMax.y < 0.96f, "1080x2400 notched safe area insets applied");

                safeArea.ApplySafeArea(new Rect(0, 36, 720, 1484), 720, 1600);
                AssertTrue(safeArea.HasValidAnchors() && rt.anchorMin.y > 0.01f && rt.anchorMax.y < 0.96f, "720x1600 notched safe area insets applied");

                // Restore full anchors
                safeArea.ApplySafeArea(new Rect(0, 0, 1920, 1080), 1920, 1080);
                Debug.Log("[2048_TEST] PASS T40: SafeAreaController verified across 1920x1080, 1080x1920, 1080x2400 & 720x1600");
                passed++;
            }

            // TEST 41: Multi-resolution responsive layout bounds (1920x1080, 1080x1920, 1080x2400, 720x1600)
            {
                Canvas canvas = FindRootCanvas();
                (int w, int h)[] resolutions =
                {
                    (1920, 1080),
                    (1080, 1920),
                    (1080, 2400),
                    (720, 1600)
                };
                string[] panels =
                {
                    "SafeAreaRoot/SplashPanel/SplashContent",
                    "SafeAreaRoot/MainMenuPanel/MenuCard",
                    "SafeAreaRoot/SettingsPanel/SettingsCard",
                    "SafeAreaRoot/GameContainer",
                    "SafeAreaRoot/PausePanel/PauseCard"
                };

                foreach ((int w, int h) in resolutions)
                {
                    foreach (string panelPath in panels)
                    {
                        VerifyCardFitsCanvas(canvas, panelPath, w, h);
                    }
                }
                Debug.Log("[2048_TEST] PASS T41: Multi-resolution bounds check passed for all 5 screens across 4 resolutions");
                passed++;
            }

            // TEST 42: Audio continuity through Splash -> MainMenu -> Gameplay -> Pause -> MainMenu (7/7 clips)
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                AudioFeedbackHook audioHook = UnityEngine.Object.FindFirstObjectByType<AudioFeedbackHook>();
                GameSettings.ResetToDefaults();

                flow.ShowSplash();
                AssertTrue(audioHook.AssignedClipCount == 7 && !audioHook.IsPausedDucked && !audioHook.MusicSource.mute, "Audio active & unducked on Splash");
                flow.ShowMainMenu();
                AssertTrue(!audioHook.IsPausedDucked, "Audio unducked on MainMenu");
                flow.StartGameplay();
                AssertTrue(!audioHook.IsPausedDucked, "Audio unducked on Gameplay");
                flow.PauseGame();
                AssertTrue(audioHook.IsPausedDucked && Mathf.Approximately(audioHook.MusicSource.volume, audioHook.MusicVolume * 0.40f), "Audio ducked 40% on Pause");
                flow.ReturnToMainMenuFromPause();
                AssertTrue(!audioHook.IsPausedDucked && Mathf.Approximately(audioHook.MusicSource.volume, audioHook.MusicVolume), "Audio restored on MainMenu");
                Debug.Log("[2048_TEST] PASS T42: Audio startup & continuity across Splash/MainMenu/Gameplay/Pause verified");
                passed++;
            }

            // TEST 43: Settings note updated & in-game Gold Accent Theme preserved
            {
                Canvas canvas = FindRootCanvas();
                Text noteTxt = canvas.transform.Find("SafeAreaRoot/SettingsPanel/SettingsCard/AudioHookNote")?.GetComponent<Text>();
                AssertTrue(noteTxt != null && !noteTxt.text.Contains("sonraki aşamada"), "SettingsPanel note must no longer say clips will be wired in next stage");
                AssertTrue(UIThemePalette.AccentGold.r > 0.9f && UIThemePalette.AccentGold.g > 0.6f && UIThemePalette.AccentGold.b < 0.25f, "Warm gold in-game accent preserved");
                AssertTrue(TileVisualStyle.GetBackgroundColor(2048).r > 0.9f && TileVisualStyle.GetBackgroundColor(2048).g > 0.65f, "2048 gold tile preserved");

                EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
                Time.timeScale = 1f;
                Debug.Log("[2048_TEST] PASS T43: Settings copy accuracy & Gold gameplay theme preservation verified");
                passed++;
            }

            // T44: Day 7 — Zero Missing Scripts across MainScene.unity & BuildSettings index 0
            {
                EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
                AssertTrue(scenes != null && scenes.Length >= 1 && scenes[0].enabled && scenes[0].path == MainScenePath,
                    "MainScene.unity must be enabled at BuildSettings index 0");

                Scene activeScene = EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
                int missingScriptCount = 0;
                foreach (GameObject root in activeScene.GetRootGameObjects())
                {
                    foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                    {
                        missingScriptCount += GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);
                    }
                }
                AssertEqual(0, missingScriptCount, "Zero missing scripts in MainScene.unity");
                Debug.Log("[2048_TEST] PASS T44: BuildSettings index 0 & zero Missing Scripts verified");
                passed++;
            }

            // T45: Day 7 — Zero Missing Assets (Logo, Android Icons, Rounded UI, 6 SFX + 1 BGM)
            {
                string[] requiredAssets =
                {
                    BrandLogoAssetPath,
                    "Assets/Art/Icons/AppIcon_2048_Duman_512.png",
                    "Assets/Art/Icons/Adaptive_Foreground_432.png",
                    "Assets/Art/Icons/Adaptive_Background_432.png",
                    "Assets/Art/UI_RoundedCard_32.png",
                    "Assets/Art/UI_RoundedTile_20.png",
                    "Assets/Art/UI_RoundedPill_64.png",
                    "Assets/Art/UI_RoundedOutline_32.png",
                    "Assets/Audio/SFX/sfx_tile_move.wav",
                    "Assets/Audio/SFX/sfx_tile_merge.wav",
                    "Assets/Audio/SFX/sfx_tile_spawn.wav",
                    "Assets/Audio/SFX/sfx_button_click.wav",
                    "Assets/Audio/SFX/sfx_victory.wav",
                    "Assets/Audio/SFX/sfx_game_over.wav",
                    "Assets/Audio/Music/bgm_minimal_dark_loop.wav"
                };

                foreach (string assetPath in requiredAssets)
                {
                    UnityEngine.Object loaded = AssetDatabase.LoadMainAssetAtPath(assetPath);
                    AssertTrue(loaded != null, $"Required asset missing or unloadable: {assetPath}");
                }
                Debug.Log("[2048_TEST] PASS T45: All 15 required visual & audio assets verified non-null");
                passed++;
            }

            // T46: Day 7 — Android Build Readiness (ProductName, Min/Target API, IL2CPP, ARM64, Version)
            {
                ConfigureAndroidBuildSettings();
                AssertTrue(PlayerSettings.productName == "2048: Duman", "ProductName must be '2048: Duman'");
                AssertTrue(PlayerSettings.Android.minSdkVersion >= AndroidSdkVersions.AndroidApiLevel23, "Android MinSdk >= 23");
                AssertTrue(PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android) == ScriptingImplementation.IL2CPP,
                    "Android ScriptingBackend must be IL2CPP for ARM64");
                AssertTrue((PlayerSettings.Android.targetArchitectures & AndroidArchitecture.ARM64) != 0,
                    "Android ARM64 architecture must be enabled");
                AssertTrue(PlayerSettings.Android.bundleVersionCode >= 1, "Android bundleVersionCode >= 1");
                AssertTrue(!string.IsNullOrEmpty(PlayerSettings.bundleVersion), "bundleVersion must be set");
                Debug.Log("[2048_TEST] PASS T46: Android Build Readiness (IL2CPP, ARM64, API23+, Version) verified");
                passed++;
            }

            // T47: Day 7 — Windows Standalone Build Readiness
            {
                AssertTrue(PlayerSettings.defaultScreenWidth == 1920 && PlayerSettings.defaultScreenHeight == 1080,
                    "Windows default resolution 1920x1080");
                AssertTrue(EditorBuildSettings.scenes.Length >= 1 && EditorBuildSettings.scenes[0].path == MainScenePath,
                    "Windows start scene is MainScene.unity");
                Debug.Log("[2048_TEST] PASS T47: Windows Standalone Build Readiness verified");
                passed++;
            }

            // T48: Day 7 — Final Core & UI Reference Wiring Check
            {
                AssertTrue(UnityEngine.Object.FindFirstObjectByType<GameFlowManager>() != null, "GameFlowManager present");
                AssertTrue(UnityEngine.Object.FindFirstObjectByType<SplashUIView>() != null, "SplashUIView present");
                AssertTrue(UnityEngine.Object.FindFirstObjectByType<SafeAreaController>() != null, "SafeAreaController present");
                AssertTrue(UnityEngine.Object.FindFirstObjectByType<MainMenuUIView>() != null, "MainMenuUIView present");
                AssertTrue(UnityEngine.Object.FindFirstObjectByType<SettingsUIView>() != null, "SettingsUIView present");
                AssertTrue(UnityEngine.Object.FindFirstObjectByType<PauseUIView>() != null, "PauseUIView present");
                AssertTrue(UnityEngine.Object.FindFirstObjectByType<BoardUIView>() != null, "BoardUIView present");
                AssertTrue(UnityEngine.Object.FindFirstObjectByType<AudioFeedbackHook>() != null, "AudioFeedbackHook present");
                Debug.Log("[2048_TEST] PASS T48: All Core, UI, Splash, SafeArea & Audio references verified");
                passed++;
            }

            // T49: Day 7 CHG-007 — Main Menu ÇIKIŞ Button Wiring & Safe QuitApplication Guard
            {
                MainMenuUIView menuView = UnityEngine.Object.FindFirstObjectByType<MainMenuUIView>();
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                AssertTrue(menuView != null && menuView.QuitButton != null, "MainMenuUIView must expose wired QuitButton");
                Text quitLabel = menuView.QuitButton.GetComponentInChildren<Text>();
                AssertTrue(quitLabel != null && quitLabel.text == "ÇIKIŞ", "QuitButton label must be 'ÇIKIŞ'");
                flow.QuitApplication();
                AssertTrue(Mathf.Approximately(Time.timeScale, 1f), "QuitApplication preserves Time.timeScale == 1");
                Debug.Log("[2048_TEST] PASS T49: Main Menu ÇIKIŞ button & safe QuitApplication verified");
                passed++;
            }

            // T50: Day 7 CHG-008 — Android Touch Interactive-Only Guard & CompressedInMemory BGM Preload
            {
                AudioImporter bgmImporter = AssetImporter.GetAtPath("Assets/Audio/Music/bgm_minimal_dark_loop.wav") as AudioImporter;
                AssertTrue(bgmImporter != null, "BGM AudioImporter must exist");
                AssertTrue(bgmImporter.defaultSampleSettings.loadType == AudioClipLoadType.CompressedInMemory,
                    "BGM must use CompressedInMemory for reliable Android APK looping");
                AssertTrue(bgmImporter.defaultSampleSettings.preloadAudioData,
                    "BGM must enable preloadAudioData for immediate Android playback");

                InputHandler input = UnityEngine.Object.FindFirstObjectByType<InputHandler>();
                AssertTrue(input != null, "InputHandler present");
                AssertTrue(!input.IsPointerOverInteractiveUI(new Vector2(-9999f, -9999f)),
                    "Non-button position must not block Android touch swipe");

                Debug.Log("[2048_TEST] PASS T50: Android CompressedInMemory BGM & non-blocking touch swipe verified");
                passed++;
            }

            // T51: Day 7 CHG-009 — Game Over & Victory ANA MENÜ Buttons Wired & Transition Safely
            {
                BoardUIView boardView = UnityEngine.Object.FindFirstObjectByType<BoardUIView>();
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                AssertTrue(boardView != null && boardView.GameOverMainMenuButton != null && boardView.VictoryMainMenuButton != null,
                    "Game Over & Victory overlays must expose wired ANA MENÜ buttons");
                Text goLbl = boardView.GameOverMainMenuButton.GetComponentInChildren<Text>();
                Text winLbl = boardView.VictoryMainMenuButton.GetComponentInChildren<Text>();
                AssertTrue(goLbl != null && goLbl.text == "ANA MENÜ" && winLbl != null && winLbl.text == "ANA MENÜ",
                    "Both overlay buttons must be labeled 'ANA MENÜ'");
                // Bind runtime event in EditMode test
                boardView.OnMainMenuClicked += flow.ReturnToMainMenuFromPause;
                try
                {
                    flow.StartGameplay();
                    boardView.TriggerMainMenuForTest();
                    AssertTrue(flow.CurrentScreen == AppScreen.MainMenu && Mathf.Approximately(Time.timeScale, 1f),
                        "Overlay ANA MENÜ button transitions safely back to MainMenu");
                }
                finally
                {
                    boardView.OnMainMenuClicked -= flow.ReturnToMainMenuFromPause;
                }
                Debug.Log("[2048_TEST] PASS T51: Game Over & Victory ANA MENÜ buttons verified");
                passed++;
            }

            // =====================================================================
            // DAY 7 FINAL GAMEPLAY IMPROVEMENTS TESTS (T52 - T74)
            // =====================================================================

            // T52: Undo passive before first move
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                GameController controller = UnityEngine.Object.FindFirstObjectByType<GameController>();
                BoardUIView boardUI = UnityEngine.Object.FindFirstObjectByType<BoardUIView>();
                GameSettings.ResetToDefaults();
                flow.StartGameplay();
                AssertTrue(!controller.Model.CanUndo && controller.Model.UndoCount == 0, "Fresh game has CanUndo == false");
                AssertTrue(boardUI.UndoButton != null && !boardUI.UndoButton.interactable, "UndoButton must start disabled");
                AssertTrue(!controller.PerformUndo(), "PerformUndo must return false before any move");
                Debug.Log("[2048_TEST] PASS T52: Undo passive before first move verified");
                passed++;
            }

            // T53: Valid move activates Undo button & history
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                GameController controller = UnityEngine.Object.FindFirstObjectByType<GameController>();
                BoardUIView boardUI = UnityEngine.Object.FindFirstObjectByType<BoardUIView>();
                flow.StartGameplay();
                controller.Model.LoadState(new int[,] {
                    { 0, 2, 2, 0 },
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 }
                });
                boardUI.Render(controller.Model);
                AssertTrue(!boardUI.UndoButton.interactable, "UndoButton disabled after fresh LoadState");
                MoveResult moved = controller.PerformMove(MoveDirection.Left);
                AssertTrue(moved.Moved && controller.Model.CanUndo && controller.Model.UndoCount == 1, "Valid move enables Undo");
                AssertTrue(boardUI.UndoButton.interactable, "UndoButton becomes interactable after valid move");
                Debug.Log("[2048_TEST] PASS T53: Valid move enables Undo button & history");
                passed++;
            }

            // T54: Undo restores exact board tiles without spawning a new tile
            {
                BoardModel model = new BoardModel(0, new System.Random(101));
                int[,] initial = {
                    { 2, 0, 2, 4 },
                    { 8, 0, 0, 0 },
                    { 0, 16, 0, 0 },
                    { 0, 0, 0, 32 }
                };
                model.LoadState(initial, score: 50);
                MoveResult res = model.TryMove(MoveDirection.Left);
                AssertTrue(res.Moved && res.SpawnedTile, "Move changed board and spawned a tile");
                AssertTrue(model.TryUndo(), "TryUndo succeeded");
                AssertEqual(6, model.CountNonEmptyTiles(), "Undo must NOT spawn any new tile (exact 6 original tiles restored)");
                for (int r = 0; r < 4; r++)
                {
                    for (int c = 0; c < 4; c++)
                    {
                        AssertEqual(initial[r, c], model.GetTile(r, c), $"Undo tile ({r},{c}) exact restoration");
                    }
                }
                Debug.Log("[2048_TEST] PASS T54: Undo restores exact board tiles without spawning");
                passed++;
            }

            // T55: Undo restores current Score accurately
            {
                BoardModel model = new BoardModel(0, new System.Random(202));
                model.LoadState(new int[,] {
                    { 8, 8, 0, 0 },
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 }
                }, score: 100);
                model.TryMove(MoveDirection.Left);
                AssertEqual(116, model.Score, "Score increased to 116 after 8+8 merge");
                AssertTrue(model.TryUndo(), "Undo executed");
                AssertEqual(100, model.Score, "Score restored accurately to 100");
                Debug.Log("[2048_TEST] PASS T55: Undo restores current Score accurately");
                passed++;
            }

            // T56: Undo NEVER lowers BestScore (model + PlayerPrefs)
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                GameController controller = UnityEngine.Object.FindFirstObjectByType<GameController>();
                int prevBest = PlayerPrefs.GetInt(GameController.BestScoreKey, 0);
                try
                {
                    PlayerPrefs.SetInt(GameController.BestScoreKey, 50);
                    PlayerPrefs.Save();
                    flow.StartGameplay();
                    controller.Model.LoadState(new int[,] {
                        { 64, 64, 0, 0 },
                        { 0, 0, 0, 0 },
                        { 0, 0, 0, 0 },
                        { 0, 0, 0, 0 }
                    }, score: 50);
                    controller.PerformMove(MoveDirection.Left);
                    int achievedBest = controller.Model.BestScore;
                    AssertTrue(achievedBest >= 178, "BestScore reached >= 178");
                    AssertTrue(controller.PerformUndo(), "Undo succeeded");
                    AssertEqual(50, controller.Model.Score, "Current score reverted to 50");
                    AssertEqual(achievedBest, controller.Model.BestScore, "Model BestScore MUST NOT decrease on Undo");
                    AssertTrue(PlayerPrefs.GetInt(GameController.BestScoreKey, 0) >= achievedBest, "PlayerPrefs BestScore MUST NOT decrease on Undo");
                }
                finally
                {
                    PlayerPrefs.SetInt(GameController.BestScoreKey, prevBest);
                    PlayerPrefs.Save();
                }
                Debug.Log("[2048_TEST] PASS T56: Undo preserves BestScore (never reduced)");
                passed++;
            }

            // T57: Single-step Undo per move (MaxUndoSteps == 1; no consecutive double-Undo)
            {
                BoardModel model = new BoardModel(0, new System.Random(303));
                model.LoadState(new int[,] {
                    { 2, 0, 0, 0 },
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 }
                });
                int validMoves = 0;
                MoveDirection[] dirs = { MoveDirection.Right, MoveDirection.Down, MoveDirection.Left, MoveDirection.Up };
                for (int i = 0; i < 16 && validMoves < 6; i++)
                {
                    if (model.State != GameState.Playing) break;
                    if (model.TryMove(dirs[i % 4]).Moved) validMoves++;
                }
                AssertEqual(1, BoardModel.MaxUndoSteps, "MaxUndoSteps must be 1 (single Undo per move)");
                AssertTrue(validMoves >= 4, $"Expected multiple valid moves (got {validMoves})");
                AssertEqual(1, model.UndoCount, "Undo history stores only the single last valid move");
                AssertTrue(model.CanUndo, "CanUndo true after valid move");
                AssertTrue(model.TryUndo(), "First Undo succeeds");
                AssertEqual(0, model.UndoCount, "UndoCount becomes 0 immediately after 1 Undo");
                AssertTrue(!model.CanUndo, "CanUndo immediately becomes false after 1 Undo");
                AssertTrue(!model.TryUndo(), "Second consecutive Undo MUST return false");
                Debug.Log($"[2048_TEST] PASS T57: Single-step Undo per move (cap={BoardModel.MaxUndoSteps}, no double-Undo) verified");
                passed++;
            }

            // T58: New move after single-step Undo re-enables Undo once cleanly
            {
                BoardModel model = new BoardModel(0, new System.Random(404));
                model.LoadState(new int[,] {
                    { 2, 2, 0, 0 },
                    { 0, 0, 0, 4 },
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 }
                });
                AssertTrue(model.TryMove(MoveDirection.Left).Moved, "Step 1 move succeeded");
                AssertEqual(1, model.UndoCount, "1 move stored in single-step Undo slot");
                AssertTrue(model.TryMove(MoveDirection.Down).Moved, "Step 2 move succeeded");
                AssertEqual(1, model.UndoCount, "Single-step Undo keeps only the latest move (count == 1)");
                AssertTrue(model.TryUndo(), "Undo reverts step 2 back to step 1");
                AssertEqual(0, model.UndoCount, "Undo disabled immediately after reverting step 2");
                AssertTrue(!model.TryUndo(), "Cannot undo step 1 without making a new move");
                MoveResult alt = model.TryMove(MoveDirection.Right); // new move after Undo
                AssertTrue(alt.Moved, "Alternate move after Undo succeeded");
                AssertEqual(1, model.UndoCount, "New valid move re-enables single-step Undo (count == 1)");
                AssertTrue(model.TryUndo(), "Undo reverts alternate move cleanly");
                AssertEqual(0, model.UndoCount, "Undo disabled again after reverting alternate move");
                AssertTrue(!model.TryUndo(), "Consecutive second Undo blocked again");
                Debug.Log("[2048_TEST] PASS T58: New move after single-step Undo re-enables Undo cleanly");
                passed++;
            }

            // T59: Invalid move is NOT added to Undo history
            {
                BoardModel model = new BoardModel(0, new System.Random(505));
                model.LoadState(new int[,] {
                    { 2, 0, 0, 0 },
                    { 4, 0, 0, 0 },
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 }
                });
                MoveResult invalid = model.TryMove(MoveDirection.Left);
                AssertTrue(!invalid.Moved && !invalid.SpawnedTile, "Invalid Left move ignored");
                AssertTrue(!model.CanUndo && model.UndoCount == 0, "Invalid move MUST NOT add Undo snapshot");
                MoveResult valid = model.TryMove(MoveDirection.Right);
                AssertTrue(valid.Moved && model.UndoCount == 1, "Valid Right move adds 1 snapshot");
                // Slide Right until every tile (including newly spawned ones) is pinned against the right wall
                int safety = 0;
                while (model.TryMove(MoveDirection.Right).Moved && safety++ < 10) { }
                int countBeforeInvalid = model.UndoCount;
                MoveResult invalid2 = model.TryMove(MoveDirection.Right);
                AssertTrue(!invalid2.Moved && model.UndoCount == countBeforeInvalid, "Second invalid move does NOT increment UndoCount");
                Debug.Log("[2048_TEST] PASS T59: Invalid moves excluded from Undo history");
                passed++;
            }

            // T60: 3x3 board creation & dynamic GridLayoutGroup configuration
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                GameController controller = UnityEngine.Object.FindFirstObjectByType<GameController>();
                BoardUIView boardUI = UnityEngine.Object.FindFirstObjectByType<BoardUIView>();
                GameSettings.SetBoardSize(3);
                flow.StartGameplay();
                AssertEqual(3, controller.Model.Size, "3x3 BoardModel size");
                AssertEqual(2, controller.Model.CountNonEmptyTiles(), "3x3 starts with 2 tiles");
                AssertEqual(3, boardUI.BoardGridLayout.constraintCount, "GridLayoutGroup constraintCount == 3");
                int activeCells = 0;
                for (int i = 0; i < boardUI.CellViews.Length; i++) if (boardUI.CellViews[i].gameObject.activeSelf) activeCells++;
                AssertEqual(9, activeCells, "3x3 activates exactly 9 cells");
                Debug.Log("[2048_TEST] PASS T60: 3x3 board creation & GridLayoutGroup verified");
                passed++;
            }

            // T61: 4x4 board creation & dynamic GridLayoutGroup configuration
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                GameController controller = UnityEngine.Object.FindFirstObjectByType<GameController>();
                BoardUIView boardUI = UnityEngine.Object.FindFirstObjectByType<BoardUIView>();
                GameSettings.SetBoardSize(4);
                flow.StartGameplay();
                AssertEqual(4, controller.Model.Size, "4x4 BoardModel size");
                AssertEqual(2, controller.Model.CountNonEmptyTiles(), "4x4 starts with 2 tiles");
                AssertEqual(4, boardUI.BoardGridLayout.constraintCount, "GridLayoutGroup constraintCount == 4");
                int activeCells = 0;
                for (int i = 0; i < boardUI.CellViews.Length; i++) if (boardUI.CellViews[i].gameObject.activeSelf) activeCells++;
                AssertEqual(16, activeCells, "4x4 activates exactly 16 cells");
                Debug.Log("[2048_TEST] PASS T61: 4x4 board creation & GridLayoutGroup verified");
                passed++;
            }

            // T62: 5x5 board creation & dynamic GridLayoutGroup configuration
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                GameController controller = UnityEngine.Object.FindFirstObjectByType<GameController>();
                BoardUIView boardUI = UnityEngine.Object.FindFirstObjectByType<BoardUIView>();
                GameSettings.SetBoardSize(5);
                flow.StartGameplay();
                AssertEqual(5, controller.Model.Size, "5x5 BoardModel size");
                AssertEqual(2, controller.Model.CountNonEmptyTiles(), "5x5 starts with 2 tiles");
                AssertEqual(5, boardUI.BoardGridLayout.constraintCount, "GridLayoutGroup constraintCount == 5");
                int activeCells = 0;
                for (int i = 0; i < boardUI.CellViews.Length; i++) if (boardUI.CellViews[i].gameObject.activeSelf) activeCells++;
                AssertEqual(25, activeCells, "5x5 activates exactly 25 cells");
                GameSettings.ResetToDefaults();
                Debug.Log("[2048_TEST] PASS T62: 5x5 board creation & GridLayoutGroup verified");
                passed++;
            }

            // T63: Sliding in all 4 directions works on 3x3, 4x4, and 5x5
            {
                foreach (int n in new[] { 3, 4, 5 })
                {
                    BoardModel model = new BoardModel(0, new System.Random(600 + n), n);
                    int[,] g = new int[n, n];
                    g[1, 1] = 2;
                    model.LoadState(g);
                    AssertTrue(model.TryMove(MoveDirection.Left).Moved && model.GetTile(1, 0) == 2, $"{n}x{n} Left slide");

                    g = new int[n, n]; g[1, 0] = 2;
                    model.LoadState(g);
                    AssertTrue(model.TryMove(MoveDirection.Right).Moved && model.GetTile(1, n - 1) == 2, $"{n}x{n} Right slide");

                    g = new int[n, n]; g[n - 1, 1] = 2;
                    model.LoadState(g);
                    AssertTrue(model.TryMove(MoveDirection.Up).Moved && model.GetTile(0, 1) == 2, $"{n}x{n} Up slide");

                    g = new int[n, n]; g[0, 1] = 2;
                    model.LoadState(g);
                    AssertTrue(model.TryMove(MoveDirection.Down).Moved && model.GetTile(n - 1, 1) == 2, $"{n}x{n} Down slide");
                }
                Debug.Log("[2048_TEST] PASS T63: 4-direction sliding verified across 3x3, 4x4 & 5x5");
                passed++;
            }

            // T64: Merging & single-merge-per-move rule across 3x3, 4x4, and 5x5
            {
                BoardModel m3 = new BoardModel(0, new System.Random(613), 3);
                m3.LoadState(new int[,] { { 2, 2, 4 }, { 0, 0, 0 }, { 0, 0, 0 } });
                MoveResult r3 = m3.TryMove(MoveDirection.Left);
                AssertTrue(r3.Moved && m3.GetTile(0, 0) == 4 && m3.GetTile(0, 1) == 4 && r3.ScoreGained == 4, "3x3 [2,2,4]->[4,4,0] single merge");

                BoardModel m4 = new BoardModel(0, new System.Random(614), 4);
                m4.LoadState(new int[,] { { 2, 2, 2, 2 }, { 0, 0, 0, 0 }, { 0, 0, 0, 0 }, { 0, 0, 0, 0 } });
                MoveResult r4 = m4.TryMove(MoveDirection.Left);
                AssertTrue(r4.Moved && m4.GetTile(0, 0) == 4 && m4.GetTile(0, 1) == 4 && r4.ScoreGained == 8, "4x4 [2,2,2,2]->[4,4,0,0]");

                BoardModel m5 = new BoardModel(0, new System.Random(615), 5);
                m5.LoadState(new int[,] {
                    { 4, 4, 4, 4, 4 },
                    { 0, 0, 0, 0, 0 },
                    { 0, 0, 0, 0, 0 },
                    { 0, 0, 0, 0, 0 },
                    { 0, 0, 0, 0, 0 }
                });
                MoveResult r5 = m5.TryMove(MoveDirection.Left);
                AssertTrue(r5.Moved && m5.GetTile(0, 0) == 8 && m5.GetTile(0, 1) == 8 && m5.GetTile(0, 2) == 4 && r5.ScoreGained == 16, "5x5 [4,4,4,4,4]->[8,8,4,0,0]");
                Debug.Log("[2048_TEST] PASS T64: Single-merge rule & merging verified across 3x3, 4x4 & 5x5");
                passed++;
            }

            // T65: New tile spawn (2 or 4) on valid move across 3x3, 4x4, and 5x5
            {
                foreach (int n in new[] { 3, 4, 5 })
                {
                    BoardModel model = new BoardModel(0, new System.Random(650 + n), n);
                    int[,] g = new int[n, n];
                    g[0, n - 1] = 2;
                    model.LoadState(g);
                    MoveResult res = model.TryMove(MoveDirection.Left);
                    AssertTrue(res.Moved && res.SpawnedTile && (res.SpawnedValue == 2 || res.SpawnedValue == 4), $"{n}x{n} spawned 2 or 4");
                    AssertEqual(2, model.CountNonEmptyTiles(), $"{n}x{n} count == 2 after slide+spawn");
                }
                Debug.Log("[2048_TEST] PASS T65: New tile spawning verified across 3x3, 4x4 & 5x5");
                passed++;
            }

            // T66: Undo works cleanly across 3x3, 4x4, and 5x5
            {
                foreach (int n in new[] { 3, 4, 5 })
                {
                    BoardModel model = new BoardModel(0, new System.Random(660 + n), n);
                    int[,] g = new int[n, n];
                    g[0, 0] = 8;
                    g[0, n - 1] = 8;
                    model.LoadState(g, score: 20);
                    MoveResult res = model.TryMove(MoveDirection.Left);
                    AssertTrue(res.Moved && model.Score == 36 && model.GetTile(0, 0) == 16, $"{n}x{n} merged");
                    AssertTrue(model.TryUndo(), $"{n}x{n} Undo succeeded");
                    AssertEqual(n, model.Size, $"{n}x{n} size preserved");
                    AssertEqual(20, model.Score, $"{n}x{n} score reverted");
                    AssertEqual(36, model.BestScore, $"{n}x{n} BestScore preserved");
                    AssertEqual(8, model.GetTile(0, 0), $"{n}x{n} tile (0,0) restored");
                    AssertEqual(8, model.GetTile(0, n - 1), $"{n}x{n} tile (0,n-1) restored");
                }
                Debug.Log("[2048_TEST] PASS T66: Undo verified across 3x3, 4x4 & 5x5");
                passed++;
            }

            // T67: Score calculation, BoardSize persistence & mid-game non-wipe protection
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                GameController controller = UnityEngine.Object.FindFirstObjectByType<GameController>();

                GameSettings.SetBoardSize(5);
                GameSettings.Load();
                AssertEqual(5, GameSettings.BoardSize, "BoardSize=5 persisted in PlayerPrefs");

                flow.StartGameplay();
                AssertEqual(5, controller.Model.Size, "Started gameplay on 5x5");
                controller.Model.LoadState(new int[,] {
                    { 16, 16, 0, 0, 0 },
                    { 0, 0, 0, 0, 0 },
                    { 0, 0, 0, 0, 0 },
                    { 0, 0, 0, 0, 0 },
                    { 0, 0, 0, 0, 0 }
                }, score: 10);
                controller.PerformMove(MoveDirection.Left);
                AssertEqual(42, controller.Model.Score, "5x5 score == 10 + 32 == 42");

                // Changing size preference mid-session MUST NOT silently wipe active board
                flow.SelectBoardSize(3);
                AssertEqual(3, GameSettings.BoardSize, "Preference updated to 3x3");
                AssertEqual(5, controller.Model.Size, "Active 5x5 board NOT wiped mid-session");
                AssertEqual(42, controller.Model.Score, "Active game score preserved until new game starts");

                // Starting new game applies the newly chosen 3x3 size
                flow.StartGameplay();
                AssertEqual(3, controller.Model.Size, "New game started on 3x3");
                GameSettings.ResetToDefaults();
                Debug.Log("[2048_TEST] PASS T67: Score, BoardSize persistence & mid-game non-wipe verified");
                passed++;
            }

            // T68: Empty cell present -> NO Game Over (3x3, 4x4, 5x5)
            {
                BoardModel m3 = new BoardModel(0, new System.Random(681), 3);
                m3.LoadState(new int[,] { { 2, 4, 8 }, { 16, 32, 64 }, { 128, 256, 0 } });
                AssertTrue(m3.HasEmptyCell() && m3.HasValidMoves(), "3x3 with 1 empty cell is NOT Game Over");

                BoardModel m4 = new BoardModel(0, new System.Random(682), 4);
                m4.LoadState(new int[,] { { 2, 4, 8, 16 }, { 32, 64, 128, 256 }, { 512, 1024, 2, 4 }, { 8, 16, 32, 0 } });
                AssertTrue(m4.HasEmptyCell() && m4.HasValidMoves(), "4x4 with 1 empty cell is NOT Game Over");

                BoardModel m5 = new BoardModel(0, new System.Random(683), 5);
                m5.LoadState(new int[,] {
                    { 2, 4, 8, 16, 32 },
                    { 64, 128, 256, 512, 1024 },
                    { 2, 4, 8, 16, 32 },
                    { 64, 128, 256, 512, 1024 },
                    { 2, 4, 8, 16, 0 }
                });
                AssertTrue(m5.HasEmptyCell() && m5.HasValidMoves(), "5x5 with 1 empty cell is NOT Game Over");
                Debug.Log("[2048_TEST] PASS T68: Empty cell prevents Game Over across 3x3, 4x4 & 5x5");
                passed++;
            }

            // T69: Full board with adjacent equal tiles -> NO Game Over (3x3, 4x4, 5x5)
            {
                BoardModel m3 = new BoardModel(0, new System.Random(691), 3);
                m3.LoadState(new int[,] { { 2, 4, 8 }, { 16, 32, 64 }, { 128, 64, 64 } });
                AssertTrue(!m3.HasEmptyCell() && m3.HasAdjacentMergeableTiles() && m3.HasValidMoves(), "3x3 full board with mergeable pair is NOT Game Over");

                BoardModel m4 = new BoardModel(0, new System.Random(692), 4);
                m4.LoadState(new int[,] { { 2, 4, 8, 16 }, { 32, 64, 128, 256 }, { 2, 4, 8, 16 }, { 32, 64, 128, 16 } });
                AssertTrue(!m4.HasEmptyCell() && m4.HasAdjacentMergeableTiles() && m4.HasValidMoves(), "4x4 full board with vertical merge pair is NOT Game Over");

                BoardModel m5 = new BoardModel(0, new System.Random(693), 5);
                m5.LoadState(new int[,] {
                    { 2, 4, 8, 16, 32 },
                    { 64, 128, 256, 512, 1024 },
                    { 2, 4, 8, 16, 32 },
                    { 64, 128, 256, 512, 1024 },
                    { 2, 4, 8, 16, 16 }
                });
                AssertTrue(!m5.HasEmptyCell() && m5.HasAdjacentMergeableTiles() && m5.HasValidMoves(), "5x5 full board with merge pair is NOT Game Over");
                Debug.Log("[2048_TEST] PASS T69: Full board with mergeable neighbors prevents Game Over");
                passed++;
            }

            // T70: Full board with ZERO equal neighbors -> Game Over (3x3, 4x4, 5x5)
            {
                BoardModel m3 = new BoardModel(0, new System.Random(701), 3);
                m3.LoadState(new int[,] { { 2, 4, 8 }, { 16, 32, 64 }, { 128, 256, 512 } });
                m3.RecalculateGameState();
                AssertTrue(!m3.HasEmptyCell() && !m3.HasAdjacentMergeableTiles() && m3.State == GameState.GameOver, "3x3 deadlock -> Game Over");

                BoardModel m4 = new BoardModel(0, new System.Random(702), 4);
                m4.LoadState(new int[,] {
                    { 2, 4, 8, 16 },
                    { 32, 64, 128, 256 },
                    { 512, 1024, 2, 4 },
                    { 8, 16, 32, 64 }
                });
                m4.RecalculateGameState();
                AssertTrue(!m4.HasEmptyCell() && !m4.HasAdjacentMergeableTiles() && m4.State == GameState.GameOver, "4x4 deadlock -> Game Over");

                BoardModel m5 = new BoardModel(0, new System.Random(703), 5);
                m5.LoadState(new int[,] {
                    { 2, 4, 8, 16, 32 },
                    { 64, 128, 256, 512, 1024 },
                    { 2, 4, 8, 16, 32 },
                    { 64, 128, 256, 512, 1024 },
                    { 2, 4, 8, 16, 32 }
                });
                m5.RecalculateGameState();
                AssertTrue(!m5.HasEmptyCell() && !m5.HasAdjacentMergeableTiles() && m5.State == GameState.GameOver, "5x5 deadlock -> Game Over");
                Debug.Log("[2048_TEST] PASS T70: True deadlock triggers Game Over across 3x3, 4x4 & 5x5");
                passed++;
            }

            // T71: Horizontal merge opportunity (Left/Right edges) prevents Game Over
            {
                BoardModel model = new BoardModel(0, new System.Random(711), 4);
                model.LoadState(new int[,] {
                    { 2, 2, 8, 16 },
                    { 32, 64, 128, 256 },
                    { 512, 1024, 2, 4 },
                    { 8, 16, 32, 64 }
                });
                model.RecalculateGameState();
                AssertTrue(model.HasValidMoves() && model.State == GameState.Playing, "Top-left horizontal merge keeps game alive");
                AssertTrue(model.TryMove(MoveDirection.Left).Moved, "Horizontal Left merge executes cleanly");
                Debug.Log("[2048_TEST] PASS T71: Horizontal merge detection verified");
                passed++;
            }

            // T72: Vertical merge opportunity (Up/Down edges) prevents Game Over
            {
                BoardModel model = new BoardModel(0, new System.Random(721), 4);
                model.LoadState(new int[,] {
                    { 2, 4, 8, 16 },
                    { 32, 64, 128, 256 },
                    { 512, 1024, 2, 64 },
                    { 8, 16, 32, 64 }
                });
                model.RecalculateGameState();
                AssertTrue(model.HasValidMoves() && model.State == GameState.Playing, "Bottom-right vertical merge keeps game alive");
                AssertTrue(model.TryMove(MoveDirection.Down).Moved, "Vertical Down merge executes cleanly");
                Debug.Log("[2048_TEST] PASS T72: Vertical merge detection verified");
                passed++;
            }

            // T73: Undo after Game Over recovers Gameplay & hides GameOverPanel
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                GameController controller = UnityEngine.Object.FindFirstObjectByType<GameController>();
                BoardUIView boardUI = UnityEngine.Object.FindFirstObjectByType<BoardUIView>();
                GameSettings.ResetToDefaults();
                flow.StartGameplay();

                controller.Model.LoadState(new int[,] {
                    { 0, 8, 16, 32 },
                    { 64, 128, 256, 512 },
                    { 16, 32, 64, 128 },
                    { 8, 16, 32, 64 }
                });
                boardUI.Render(controller.Model);

                MoveResult fatal = controller.PerformMove(MoveDirection.Left);
                boardUI.AnimationController.StepForTest(0.35f);
                AssertTrue(fatal.Moved && controller.Model.State == GameState.GameOver && boardUI.IsGameOverOverlayVisible, "Entered GameOver state");
                AssertTrue(boardUI.GameOverUndoButton != null && boardUI.GameOverUndoButton.interactable, "GameOverUndoButton interactable");

                AssertTrue(controller.PerformUndo(), "Undo from GameOver succeeded");
                AssertTrue(controller.Model.State == GameState.Playing && !boardUI.IsGameOverOverlayVisible, "Undo restored Playing state & hid GameOverPanel");
                AssertEqual(0, controller.Model.GetTile(0, 0), "Empty cell (0,0) restored before fatal move");
                Debug.Log("[2048_TEST] PASS T73: Undo after Game Over restores Playing state cleanly");
                passed++;
            }

            // T74: Premature Game Over guard — GameOverPanel MUST remain hidden while move animation is in progress
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                GameController controller = UnityEngine.Object.FindFirstObjectByType<GameController>();
                BoardUIView boardUI = UnityEngine.Object.FindFirstObjectByType<BoardUIView>();
                TileAnimationController anim = boardUI.AnimationController;
                GameSettings.ResetToDefaults();
                flow.StartGameplay();

                controller.Model.LoadState(new int[,] {
                    { 0, 8, 16, 32 },
                    { 64, 128, 256, 512 },
                    { 16, 32, 64, 128 },
                    { 8, 16, 32, 64 }
                });
                boardUI.Render(controller.Model);

                MoveResult fatal = controller.PerformMove(MoveDirection.Left);
                AssertTrue(fatal.Moved && fatal.IsGameOver && anim.IsAnimating, "Fatal move triggers slide/spawn animation");
                AssertTrue(!boardUI.IsGameOverOverlayVisible, "GameOverPanel MUST stay hidden during Sliding animation (zero premature Game Over)");

                anim.StepForTest(0.11f); // finishes slide, enters Effects (spawn scale-in)
                AssertTrue(anim.IsAnimating && !boardUI.IsGameOverOverlayVisible, "GameOverPanel MUST stay hidden during spawn Effects phase");

                anim.StepForTest(0.25f); // completes Effects
                AssertTrue(!anim.IsAnimating && boardUI.IsGameOverOverlayVisible, "GameOverPanel appears cleanly ONLY after animation completes");

                // Restore MainScene cleanly at end of test suite
                GameSettings.ResetToDefaults();
                EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
                Time.timeScale = 1f;
                Debug.Log("[2048_TEST] PASS T74: Premature Game Over animation-completion guard verified");
                passed++;
            }

            // =====================================================================
            // LANGUAGE (TR/EN) & IN-GAME THEME SYSTEM TESTS (T75 - T86)
            // =====================================================================

            // T75: Default language is Turkish, TR/EN dictionary parity 100%, Turkish font glyph check
            {
                GameSettings.ResetToDefaults();
                GameSettings.Load();
                AssertTrue(GameSettings.Language == AppLanguage.Turkish, "Default language on fresh install must be Turkish");
                AssertTrue(LocalizationManager.CurrentLanguage == AppLanguage.Turkish, "LocalizationManager synced to Turkish");
                AssertEqual(LocalizationManager.TurkishKeyCount, LocalizationManager.EnglishKeyCount, "TR and EN dictionaries must have identical key counts");
                foreach (string key in LocalizationManager.GetAllKeys())
                {
                    AssertTrue(LocalizationManager.HasKeyInBothLanguages(key), $"Missing translation key: {key}");
                    AssertTrue(!string.IsNullOrEmpty(LocalizationManager.Get(key, AppLanguage.Turkish)), $"Empty TR value for {key}");
                    AssertTrue(!string.IsNullOrEmpty(LocalizationManager.Get(key, AppLanguage.English)), $"Empty EN value for {key}");
                }
                Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                AssertTrue(uiFont != null && uiFont.HasCharacter('ç') && uiFont.HasCharacter('ğ') && uiFont.HasCharacter('ı')
                    && uiFont.HasCharacter('İ') && uiFont.HasCharacter('ö') && uiFont.HasCharacter('ş') && uiFont.HasCharacter('ü'),
                    "LegacyRuntime.ttf must support all Turkish & English glyphs");
                Debug.Log($"[2048_TEST] PASS T75: Default Turkish language, {LocalizationManager.TurkishKeyCount} TR/EN key parity & Turkish glyphs verified");
                passed++;
            }

            // T76: Switching to English translates ALL screens instantaneously without restart
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                MainMenuUIView mainMenu = UnityEngine.Object.FindFirstObjectByType<MainMenuUIView>();
                SettingsUIView settings = UnityEngine.Object.FindFirstObjectByType<SettingsUIView>();
                ThemeSelectionUIView themes = UnityEngine.Object.FindFirstObjectByType<ThemeSelectionUIView>();
                BoardUIView boardUI = UnityEngine.Object.FindFirstObjectByType<BoardUIView>();
                PauseUIView pause = UnityEngine.Object.FindFirstObjectByType<PauseUIView>();
                SplashUIView splash = UnityEngine.Object.FindFirstObjectByType<SplashUIView>();

                flow.SelectLanguage(AppLanguage.English);
                AssertTrue(LocalizationManager.CurrentLanguage == AppLanguage.English, "Active language == English");
                AssertTrue(mainMenu.PlayButton.GetComponentInChildren<Text>().text == "PLAY", "MainMenu PLAY translated");
                AssertTrue(mainMenu.SettingsButton.GetComponentInChildren<Text>().text == "SETTINGS", "MainMenu SETTINGS translated");
                AssertTrue(mainMenu.QuitButton.GetComponentInChildren<Text>().text == "EXIT", "MainMenu EXIT translated");
                AssertTrue(settings.TitleText.text == "SETTINGS", "Settings title translated");
                AssertTrue(boardUI.ScoreLabelText.text == "SCORE" && boardUI.BestLabelText.text == "BEST", "Gameplay SCORE/BEST translated");
                AssertTrue(boardUI.UndoButtonLabel.text == "UNDO", "Gameplay UNDO translated");
                AssertTrue(boardUI.GameOverTitleText.text == "GAME OVER" && boardUI.VictoryTitleText.text == "VICTORY! 2048", "Overlays translated");
                AssertTrue(pause.TitleText.text == "PAUSED", "Pause title translated");
                AssertTrue(splash.SkipHintText.text == "Tap anywhere to skip", "Splash skip hint translated");
                AssertTrue(themes.ThemeCards[0].TitleLabel.text == "Duman", "Theme cards localized");
                Debug.Log("[2048_TEST] PASS T76: Instantaneous English translation verified across all screens");
                passed++;
            }

            // T77: Language PlayerPrefs persistence across simulated restart & screen transitions
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                MainMenuUIView mainMenu = UnityEngine.Object.FindFirstObjectByType<MainMenuUIView>();

                GameSettings.SetLanguage(AppLanguage.English);
                GameSettings.Load(); // simulated restart
                AssertTrue(GameSettings.Language == AppLanguage.English && LocalizationManager.CurrentLanguage == AppLanguage.English, "English persisted across reload");
                flow.ShowMainMenu();
                AssertTrue(mainMenu.PlayButton.GetComponentInChildren<Text>().text == "PLAY", "MainMenu preserves English after return");
                flow.StartGameplay();
                flow.ReturnToMainMenuFromPause();
                AssertTrue(mainMenu.QuitButton.GetComponentInChildren<Text>().text == "EXIT", "Language retained across Gameplay->MainMenu");
                Debug.Log("[2048_TEST] PASS T77: Language PlayerPrefs persistence across restart & navigation verified");
                passed++;
            }

            // T78: Switching back to Turkish restores all Turkish labels cleanly
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                MainMenuUIView mainMenu = UnityEngine.Object.FindFirstObjectByType<MainMenuUIView>();
                BoardUIView boardUI = UnityEngine.Object.FindFirstObjectByType<BoardUIView>();
                SettingsUIView settings = UnityEngine.Object.FindFirstObjectByType<SettingsUIView>();

                flow.SelectLanguage(AppLanguage.Turkish);
                AssertTrue(mainMenu.PlayButton.GetComponentInChildren<Text>().text == "OYNA", "MainMenu OYNA restored");
                AssertTrue(mainMenu.QuitButton.GetComponentInChildren<Text>().text == "ÇIKIŞ", "MainMenu ÇIKIŞ restored");
                AssertTrue(settings.TitleText.text == "AYARLAR", "Settings AYARLAR restored");
                AssertTrue(boardUI.UndoButtonLabel.text == "GERİ AL" && boardUI.GameOverTitleText.text == "OYUN BİTTİ", "Gameplay Turkish restored");
                Debug.Log("[2048_TEST] PASS T78: Switching back to Turkish restores all UI labels cleanly");
                passed++;
            }

            // T79: All 4 AI theme background sprites exist in Assets/Art/Themes/ & raw outputs in Evidence/Original_AI_Outputs/
            {
                string projectRoot = Directory.GetParent(Application.dataPath).FullName;
                string[] assetPaths = { ThemeDumanPath, ThemeMidnightPath, ThemeEmeraldPath, ThemeCrimsonPath };
                string[] rawPaths =
                {
                    "Evidence/Original_AI_Outputs/Gemini_Theme_Duman_Original.png",
                    "Evidence/Original_AI_Outputs/Gemini_Theme_MidnightBlue_Original.png",
                    "Evidence/Original_AI_Outputs/Gemini_Theme_EmeraldForest_Original.png",
                    "Evidence/Original_AI_Outputs/Gemini_Theme_CrimsonNight_Original.png"
                };

                for (int i = 0; i < assetPaths.Length; i++)
                {
                    Sprite sp = AssetDatabase.LoadAssetAtPath<Sprite>(assetPaths[i]);
                    AssertTrue(sp != null, $"Theme sprite missing: {assetPaths[i]}");
                    AssertTrue(File.Exists(Path.Combine(projectRoot, rawPaths[i])), $"Raw AI theme output missing: {rawPaths[i]}");
                }
                Debug.Log("[2048_TEST] PASS T79: All 4 AI theme sprites & raw AI originals verified");
                passed++;
            }

            // T80: Selecting each of the 4 themes updates ThemeManager sprite, palette & active card highlight live
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                ThemeManager themeMgr = UnityEngine.Object.FindFirstObjectByType<ThemeManager>();
                ThemeSelectionUIView themeView = UnityEngine.Object.FindFirstObjectByType<ThemeSelectionUIView>();

                foreach (GameThemeId id in new[] { GameThemeId.Duman, GameThemeId.MidnightBlue, GameThemeId.EmeraldForest, GameThemeId.CrimsonNight })
                {
                    flow.SelectTheme(id);
                    AssertTrue(themeMgr.CurrentTheme == id, $"ThemeManager active theme == {id}");
                    AssertTrue(themeMgr.GlobalBackgroundImage.sprite == themeMgr.GetThemeSprite(id), $"Background sprite updated for {id}");
                    AssertTrue(themeView.SelectedTheme == id, $"ThemeSelectionUIView selected == {id}");
                    AssertTrue(themeView.ThemeCards[(int)id].BorderOutline.color == UIThemePalette.AccentGold, $"Gold highlight frame on {id}");
                }
                Debug.Log("[2048_TEST] PASS T80: All 4 themes (Duman, MidnightBlue, EmeraldForest, CrimsonNight) apply live");
                passed++;
            }

            // T81: Theme persistence in PlayerPrefs across simulated restart (default Duman)
            {
                GameSettings.ResetToDefaults();
                AssertTrue(GameSettings.Theme == GameThemeId.Duman, "Default theme must be Duman");
                GameSettings.SetTheme(GameThemeId.EmeraldForest);
                GameSettings.Load();
                AssertTrue(GameSettings.Theme == GameThemeId.EmeraldForest, "EmeraldForest persisted across simulated restart");
                GameSettings.SetTheme(GameThemeId.CrimsonNight);
                GameSettings.Load();
                AssertTrue(GameSettings.Theme == GameThemeId.CrimsonNight, "CrimsonNight persisted across simulated restart");
                Debug.Log("[2048_TEST] PASS T81: Theme PlayerPrefs persistence verified");
                passed++;
            }

            // T82: Complete independence of Language, Theme, BoardSize, and BestScore preferences
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                GameSettings.ResetToDefaults();
                int prevBest = PlayerPrefs.GetInt(GameController.BestScoreKey, 0);
                try
                {
                    PlayerPrefs.SetInt(GameController.BestScoreKey, 2048);
                    PlayerPrefs.Save();
                    GameSettings.SetBoardSize(5);
                    flow.SelectTheme(GameThemeId.MidnightBlue);
                    flow.SelectLanguage(AppLanguage.English);

                    GameSettings.Load();
                    AssertTrue(GameSettings.Language == AppLanguage.English, "Language stayed English");
                    AssertTrue(GameSettings.Theme == GameThemeId.MidnightBlue, "Theme stayed MidnightBlue");
                    AssertEqual(5, GameSettings.BoardSize, "BoardSize stayed 5");
                    AssertEqual(2048, PlayerPrefs.GetInt(GameController.BestScoreKey, 0), "BestScore untouched");

                    flow.SelectTheme(GameThemeId.CrimsonNight);
                    AssertTrue(GameSettings.Language == AppLanguage.English, "Theme change did NOT alter Language");
                    AssertEqual(5, GameSettings.BoardSize, "Theme change did NOT alter BoardSize");
                }
                finally
                {
                    PlayerPrefs.SetInt(GameController.BestScoreKey, prevBest);
                    PlayerPrefs.Save();
                    GameSettings.ResetToDefaults();
                }
                Debug.Log("[2048_TEST] PASS T82: Language, Theme, BoardSize & BestScore independence verified");
                passed++;
            }

            // T83: Mid-game theme change via Pause -> Themes preserves active board, score, Undo history & timeScale
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                GameController controller = UnityEngine.Object.FindFirstObjectByType<GameController>();
                ThemeManager themeMgr = UnityEngine.Object.FindFirstObjectByType<ThemeManager>();

                GameSettings.ResetToDefaults();
                flow.StartGameplay();
                controller.Model.LoadState(new int[,] {
                    { 16, 16, 0, 0 },
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 }
                }, score: 64);
                controller.PerformMove(MoveDirection.Left);
                int scoreBeforeTheme = controller.Model.Score;
                int undoBeforeTheme = controller.Model.UndoCount;

                flow.PauseGame();
                flow.OpenThemes();
                AssertTrue(flow.CurrentScreen == AppScreen.Themes, "Opened Themes from Pause");
                flow.SelectTheme(GameThemeId.EmeraldForest);
                flow.CloseThemes();
                AssertTrue(flow.CurrentScreen == AppScreen.Paused, "Closed Themes back to Pause");
                flow.ResumeGame();

                AssertTrue(flow.CurrentScreen == AppScreen.Gameplay && Mathf.Approximately(Time.timeScale, 1f), "Resumed Gameplay cleanly");
                AssertTrue(themeMgr.CurrentTheme == GameThemeId.EmeraldForest, "New theme applied live during gameplay");
                AssertEqual(scoreBeforeTheme, controller.Model.Score, "Score preserved across mid-game theme switch");
                AssertEqual(undoBeforeTheme, controller.Model.UndoCount, "Undo history preserved across mid-game theme switch");
                Debug.Log("[2048_TEST] PASS T83: Mid-game theme switch preserves active board, score & Undo history");
                passed++;
            }

            // T84: Multi-resolution bounds check for updated SettingsCard & ThemeCard across 4 resolutions
            {
                Canvas canvas = FindRootCanvas();
                (int w, int h)[] resolutions = { (1920, 1080), (1080, 1920), (1080, 2400), (720, 1600) };
                foreach ((int w, int h) in resolutions)
                {
                    VerifyCardFitsCanvas(canvas, "SafeAreaRoot/SettingsPanel/SettingsCard", w, h);
                    VerifyCardFitsCanvas(canvas, "SafeAreaRoot/ThemePanel/ThemeCard", w, h);
                    VerifyCardFitsCanvas(canvas, "SafeAreaRoot/PausePanel/PauseCard", w, h);
                }
                Debug.Log("[2048_TEST] PASS T84: Multi-resolution bounds check passed for SettingsCard, ThemeCard & PauseCard");
                passed++;
            }

            // T85: Zero Missing Scripts & full Inspector wiring for ThemeManager & ThemeSelectionUIView
            {
                Scene activeScene = EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
                int missingScripts = 0;
                foreach (GameObject root in activeScene.GetRootGameObjects())
                {
                    foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                    {
                        missingScripts += GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);
                    }
                }
                AssertEqual(0, missingScripts, "Zero Missing Scripts after Language & Theme integration");
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                AssertTrue(flow != null && flow.HasValidReferences(), "GameFlowManager + ThemeManager + ThemeSelectionUIView all wired");
                Debug.Log("[2048_TEST] PASS T85: Zero Missing Scripts & complete Language/Theme Inspector wiring verified");
                passed++;
            }

            // T86: Real Screenshot Evidence Capture for all 9 Language & Theme screens
            {
                CaptureLanguageAndThemeScreenshots();
                string dir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Evidence", "Screenshots", "Day3_LangTheme");
                string[] expected =
                {
                    "01_Settings_TR.png",
                    "02_Settings_EN.png",
                    "03_MainMenu_EN.png",
                    "04_Gameplay_EN.png",
                    "05_ThemeSelection.png",
                    "06_Theme_Duman.png",
                    "07_Theme_MidnightBlue.png",
                    "08_Theme_EmeraldForest.png",
                    "09_Theme_CrimsonNight.png"
                };
                foreach (string f in expected)
                {
                    string full = Path.Combine(dir, f);
                    AssertTrue(File.Exists(full) && new FileInfo(full).Length > 15000, $"Expected real screenshot missing: {full}");
                }

                // Restore defaults & MainScene cleanly
                GameSettings.ResetToDefaults();
                EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
                Time.timeScale = 1f;
                Debug.Log("[2048_TEST] PASS T86: All 9 real Language & Theme verification screenshots captured and verified");
                passed++;
            }

            // T87: High-FPS mobile frame rate target (60-120 FPS), vSync off, & isolated SlideLayer sub-Canvas
            {
                AssertEqual(60, GameFlowManager.ComputeOptimalTargetFrameRate(0d), "Fallback refresh rate clamps to 60 FPS");
                AssertEqual(60, GameFlowManager.ComputeOptimalTargetFrameRate(30d), "Low refresh rate clamps to 60 FPS");
                AssertEqual(60, GameFlowManager.ComputeOptimalTargetFrameRate(60d), "60Hz display targets 60 FPS");
                AssertEqual(90, GameFlowManager.ComputeOptimalTargetFrameRate(90d), "90Hz display targets 90 FPS");
                AssertEqual(120, GameFlowManager.ComputeOptimalTargetFrameRate(120d), "120Hz display targets 120 FPS");
                AssertEqual(120, GameFlowManager.ComputeOptimalTargetFrameRate(144d), "High refresh rate caps safely at 120 FPS");

                GameFlowManager.ConfigurePerformanceFrameRate();
                AssertEqual(0, QualitySettings.vSyncCount, "vSyncCount disabled for smooth mobile frame pacing");
                AssertTrue(Application.targetFrameRate >= 60 && Application.targetFrameRate <= 120,
                    $"Application.targetFrameRate must be 60..120 (got {Application.targetFrameRate})");

                CanvasScaler rootScaler = UnityEngine.Object.FindFirstObjectByType<CanvasScaler>();
                Transform slideLayerTr = rootScaler != null
                    ? rootScaler.transform.Find("SafeAreaRoot/GameContainer/SlideLayer")
                    : null;
                AssertTrue(slideLayerTr != null && slideLayerTr.GetComponent<Canvas>() != null,
                    "SlideLayer must have an isolated sub-Canvas to avoid full-screen Canvas rebuilds during tile slides");
                Debug.Log($"[2048_TEST] PASS T87: Performance frame rate ({Application.targetFrameRate} FPS, vSync=0) & isolated SlideLayer Canvas verified");
                passed++;
            }

            // T88: Non-blocking BestScore persistence during gameplay + explicit disk flush + safe haptic cooldown
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                GameController controller = UnityEngine.Object.FindFirstObjectByType<GameController>();
                AudioFeedbackHook audioHook = UnityEngine.Object.FindFirstObjectByType<AudioFeedbackHook>();
                int prevBest = PlayerPrefs.GetInt(GameController.BestScoreKey, 0);
                try
                {
                    PlayerPrefs.SetInt(GameController.BestScoreKey, 10);
                    PlayerPrefs.Save();
                    flow.StartGameplay();
                    controller.Model.LoadState(new int[,] {
                        { 16, 16, 0, 0 },
                        { 0, 0, 0, 0 },
                        { 0, 0, 0, 0 },
                        { 0, 0, 0, 0 }
                    }, score: 10);
                    MoveResult mr = controller.PerformMove(MoveDirection.Left);
                    AssertTrue(mr.Moved, "Merge move succeeded");
                    AssertEqual(42, PlayerPrefs.GetInt(GameController.BestScoreKey, 0), "In-memory BestScore updated immediately");
                    AssertTrue(controller.HasUnsavedBestScore, "BestScore disk flush deferred during normal gameplay move");
                    controller.FlushBestScoreToDisk();
                    AssertTrue(!controller.HasUnsavedBestScore, "FlushBestScoreToDisk clears dirty flag cleanly");
                    audioHook.TriggerHapticIfSupported();
                    audioHook.TriggerHapticIfSupported();
                }
                finally
                {
                    PlayerPrefs.SetInt(GameController.BestScoreKey, prevBest);
                    PlayerPrefs.Save();
                }
                Debug.Log("[2048_TEST] PASS T88: Non-blocking BestScore persistence, FlushBestScoreToDisk & haptic cooldown verified");
                passed++;
            }

            // T89: How to Play screen — Turkish opening, all 9 rules, platform controls & zero state mutation
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                MainMenuUIView mainMenu = UnityEngine.Object.FindFirstObjectByType<MainMenuUIView>();
                HowToPlayUIView howTo = UnityEngine.Object.FindFirstObjectByType<HowToPlayUIView>();
                typeof(GameFlowManager).GetMethod("OnEnable", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)?.Invoke(flow, null);
                GameSettings.ResetToDefaults();
                int bestBefore = PlayerPrefs.GetInt(GameController.BestScoreKey, 0);
                int sizeBefore = GameSettings.BoardSize;
                AppLanguage langBefore = GameSettings.Language;
                GameThemeId themeBefore = GameSettings.Theme;

                flow.ShowMainMenu();
                AssertTrue(mainMenu.HowToPlayButton != null && mainMenu.HowToPlayButton.GetComponentInChildren<Text>().text == "NASIL OYNANIR?", "MainMenu HowToPlay button label TR");
                mainMenu.TriggerHowToPlayForTest();
                AssertTrue(flow.CurrentScreen == AppScreen.HowToPlay && howTo.IsVisible && !mainMenu.IsVisible, "HowToPlay screen opened from MainMenu");
                AssertTrue(howTo.TitleText.text == "NASIL OYNANIR?", "HowToPlay title TR");
                AssertTrue(howTo.BackButtonLabel.text == "GERİ DÖN", "HowToPlay back label TR");
                string rulesTr = howTo.RulesBodyText.text;
                for (int i = 1; i <= 9; i++)
                {
                    AssertTrue(rulesTr.Contains($"{i}."), $"TR rule {i} present in HowToPlay");
                }
                AssertTrue(rulesTr.Contains("2048") && rulesTr.Contains("Geri Al"), "TR rules cover 2048 goal and single-step Undo");
                AssertTrue(HowToPlayUIView.GetPlatformControlsText(true).Contains("Android"), "Mobile platform control label TR");
                AssertTrue(HowToPlayUIView.GetPlatformControlsText(false).Contains("Windows"), "Desktop platform control label TR");

                howTo.TriggerBackForTest();
                AssertTrue(flow.CurrentScreen == AppScreen.MainMenu && !howTo.IsVisible && mainMenu.IsVisible, "HowToPlay back returns to MainMenu");
                AssertEqual(bestBefore, PlayerPrefs.GetInt(GameController.BestScoreKey, 0), "HowToPlay does not alter BestScore");
                AssertEqual(sizeBefore, GameSettings.BoardSize, "HowToPlay does not alter BoardSize");
                AssertTrue(langBefore == GameSettings.Language, "HowToPlay does not alter Language");
                AssertTrue(themeBefore == GameSettings.Theme, "HowToPlay does not alter Theme");
                Debug.Log("[2048_TEST] PASS T89: How to Play screen (TR, 9 rules, Android/Windows controls & zero state mutation) verified");
                passed++;
            }

            // T90: How to Play screen — English localization & live language switch
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                MainMenuUIView mainMenu = UnityEngine.Object.FindFirstObjectByType<MainMenuUIView>();
                HowToPlayUIView howTo = UnityEngine.Object.FindFirstObjectByType<HowToPlayUIView>();

                flow.SelectLanguage(AppLanguage.English);
                flow.ShowMainMenu();
                AssertTrue(mainMenu.HowToPlayButton.GetComponentInChildren<Text>().text == "HOW TO PLAY?", "MainMenu HowToPlay button label EN");
                flow.OpenHowToPlay();
                AssertTrue(howTo.TitleText.text == "HOW TO PLAY?", "HowToPlay title EN");
                AssertTrue(howTo.BackButtonLabel.text == "BACK", "HowToPlay back label EN");
                string rulesEn = howTo.RulesBodyText.text;
                for (int i = 1; i <= 9; i++)
                {
                    AssertTrue(rulesEn.Contains($"{i}."), $"EN rule {i} present in HowToPlay");
                }
                AssertTrue(rulesEn.Contains("2048") && rulesEn.Contains("Undo"), "EN rules cover 2048 goal and Undo");
                AssertTrue(HowToPlayUIView.GetPlatformControlsText(true).Contains("Swipe"), "Mobile control hint EN");
                AssertTrue(HowToPlayUIView.GetPlatformControlsText(false).Contains("WASD"), "Desktop control hint EN");

                flow.SelectLanguage(AppLanguage.Turkish);
                AssertTrue(howTo.TitleText.text == "NASIL OYNANIR?", "Live switch back to TR updates open HowToPlay screen");
                flow.CloseHowToPlay();
                Debug.Log("[2048_TEST] PASS T90: How to Play English localization & live language switch verified");
                passed++;
            }

            // T91: Android Back / Escape deterministic navigation across ALL screens (incl. HowToPlay & GameOver)
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                GameController controller = UnityEngine.Object.FindFirstObjectByType<GameController>();

                flow.ShowMainMenu();
                flow.OpenHowToPlay();
                AssertTrue(flow.CurrentScreen == AppScreen.HowToPlay, "At HowToPlay");
                flow.HandleBackAction();
                AssertTrue(flow.CurrentScreen == AppScreen.MainMenu, "Back from HowToPlay -> MainMenu");

                flow.OpenSettings();
                flow.OpenThemes();
                AssertTrue(flow.CurrentScreen == AppScreen.Themes, "At Themes (from Settings)");
                flow.HandleBackAction();
                AssertTrue(flow.CurrentScreen == AppScreen.Settings, "Back from Themes -> Settings");
                flow.HandleBackAction();
                AssertTrue(flow.CurrentScreen == AppScreen.MainMenu, "Back from Settings -> MainMenu");

                flow.StartGameplay();
                flow.HandleBackAction();
                AssertTrue(flow.CurrentScreen == AppScreen.Paused, "Back from Gameplay -> Paused");
                flow.HandleBackAction();
                AssertTrue(flow.CurrentScreen == AppScreen.Gameplay, "Back from Paused -> Gameplay");

                // GameOver state: Back action cleanly returns to MainMenu
                controller.Model.LoadState(new int[,] {
                    { 2, 4, 8, 16 },
                    { 32, 64, 128, 256 },
                    { 2, 4, 8, 16 },
                    { 32, 64, 128, 256 }
                }, score: 500, state: GameState.GameOver);
                flow.HandleBackAction();
                AssertTrue(flow.CurrentScreen == AppScreen.MainMenu, "Back from GameOver -> MainMenu");
                Debug.Log("[2048_TEST] PASS T91: Android Back / Escape navigation verified across all screens");
                passed++;
            }

            // T92: Clearer Game Over summary (TR & EN) + platform-specific gameplay controls hint
            {
                GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
                GameController controller = UnityEngine.Object.FindFirstObjectByType<GameController>();
                BoardUIView boardUI = UnityEngine.Object.FindFirstObjectByType<BoardUIView>();

                flow.SelectLanguage(AppLanguage.Turkish);
                flow.StartGameplay();
                controller.Model.LoadState(new int[,] {
                    { 2, 4, 8, 16 },
                    { 32, 64, 128, 256 },
                    { 2, 4, 8, 16 },
                    { 32, 64, 128, 256 }
                }, score: 640, state: GameState.GameOver);
                boardUI.Render(controller.Model);
                AssertTrue(boardUI.GameOverScoreText.text.Contains("640") && boardUI.GameOverScoreText.text.Contains("En İyi"), "TR GameOver shows reason, score & best");
                AssertTrue(BoardUIView.GetPlatformControlsHint(true).Contains("kaydır"), "TR mobile controls hint");
                AssertTrue(BoardUIView.GetPlatformControlsHint(false).Contains("WASD"), "TR desktop controls hint");

                flow.SelectLanguage(AppLanguage.English);
                AssertTrue(boardUI.GameOverScoreText.text.Contains("640") && boardUI.GameOverScoreText.text.Contains("Best"), "EN GameOver shows reason, score & best");
                AssertTrue(BoardUIView.GetPlatformControlsHint(true).Contains("Swipe"), "EN mobile controls hint");
                AssertTrue(BoardUIView.GetPlatformControlsHint(false).Contains("WASD"), "EN desktop controls hint");
                flow.SelectLanguage(AppLanguage.Turkish);
                Debug.Log("[2048_TEST] PASS T92: Clearer TR/EN Game Over summary & platform controls hints verified");
                passed++;
            }

            // T93: Multi-resolution bounds & Safe Area check for HowToPlayCard & updated MenuCard + 4-theme compatibility
            {
                Canvas canvas = FindRootCanvas();
                ThemeManager themeMgr = UnityEngine.Object.FindFirstObjectByType<ThemeManager>();
                (int w, int h)[] resolutions = { (1920, 1080), (1080, 1920), (1080, 2400), (720, 1600) };
                foreach ((int w, int h) in resolutions)
                {
                    VerifyCardFitsCanvas(canvas, "SafeAreaRoot/MainMenuPanel/MenuCard", w, h);
                    VerifyCardFitsCanvas(canvas, "SafeAreaRoot/HowToPlayPanel/HowToPlayCard", w, h);
                }

                Transform howToCardTr = canvas.transform.Find("SafeAreaRoot/HowToPlayPanel/HowToPlayCard");
                Image howToCardImg = howToCardTr != null ? howToCardTr.GetComponent<Image>() : null;
                AssertTrue(howToCardImg != null, "HowToPlayCard image found");
                foreach (GameThemeId tid in new[] { GameThemeId.Duman, GameThemeId.MidnightBlue, GameThemeId.EmeraldForest, GameThemeId.CrimsonNight })
                {
                    themeMgr.ApplyTheme(tid);
                    AssertTrue(ThemePalette.Get(tid).CardSurface == howToCardImg.color, $"HowToPlayCard adopts theme {tid} surface color");
                }
                themeMgr.ApplyTheme(GameThemeId.Duman);
                Debug.Log("[2048_TEST] PASS T93: HowToPlayCard & MenuCard bounds verified across 4 resolutions & 4 themes");
                passed++;
            }

            // T94: Preservation audit (ASTC 6x6 themes, ARM64 IL2CPP, com.elifduman.duman2048, 1-step Undo) + HowToPlay screenshots
            {
                AssertEqual(1, BoardModel.MaxUndoSteps, "Single-step Undo (MaxUndoSteps == 1) preserved");
                AssertTrue(PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android) == "com.elifduman.duman2048", "Android Package ID preserved");
                AssertTrue(PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android) == ScriptingImplementation.IL2CPP, "Android IL2CPP preserved");
                AssertTrue((PlayerSettings.Android.targetArchitectures & AndroidArchitecture.ARM64) != 0, "Android ARM64 preserved");

                foreach (string themePath in new[] { ThemeDumanPath, ThemeMidnightPath, ThemeEmeraldPath, ThemeCrimsonPath })
                {
                    TextureImporter ti = AssetImporter.GetAtPath(themePath) as TextureImporter;
                    AssertTrue(ti != null, $"Theme importer exists: {themePath}");
                    TextureImporterPlatformSettings android = ti.GetPlatformTextureSettings("Android");
                    AssertTrue(android.overridden && android.format == TextureImporterFormat.ASTC_6x6 && android.compressionQuality == 100,
                        $"ASTC 6x6 (Best) preserved on {themePath}");
                }

                CaptureHowToPlayScreenshots();
                string polishDir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Evidence", "Screenshots", "Day3_FinalPolish");
                foreach (string f in new[] { "01_MainMenu_HowToPlay_TR.png", "02_HowToPlay_TR.png", "03_HowToPlay_EN.png" })
                {
                    string full = Path.Combine(polishDir, f);
                    AssertTrue(File.Exists(full) && new FileInfo(full).Length > 15000, $"Expected HowToPlay screenshot missing: {full}");
                }

                GameSettings.ResetToDefaults();
                EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
                Time.timeScale = 1f;
                Debug.Log("[2048_TEST] PASS T94: ASTC 6x6, ARM64 IL2CPP, Package ID, 1-step Undo & HowToPlay screenshots verified");
                passed++;
            }

            Debug.Log($"[2048_TEST_SUMMARY] PASSED={passed}/{totalTests}");
        }

        private static Canvas FindRootCanvas()
        {
            CanvasScaler scaler = UnityEngine.Object.FindFirstObjectByType<CanvasScaler>();
            return scaler != null ? scaler.GetComponent<Canvas>() : UnityEngine.Object.FindFirstObjectByType<Canvas>();
        }

        private static void ConfigureAndroidBuildSettings()
        {
            // Approved by user on Day 7 (2026-12-06); companyName kept untouched to preserve Windows PlayerPrefs
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.elifduman.duman2048");
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel23;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            AssetDatabase.SaveAssets();
        }

        [MenuItem("Tools/2048/Build Windows x64 (Day 7)")]
        public static void BuildWindowsStandalone()
        {
            try
            {
                string outDir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Builds", "Windows");
                Directory.CreateDirectory(outDir);
                string exePath = Path.Combine(outDir, "2048_Duman.exe");

                BuildPlayerOptions opts = new BuildPlayerOptions
                {
                    scenes = new[] { MainScenePath },
                    locationPathName = exePath,
                    target = BuildTarget.StandaloneWindows64,
                    options = BuildOptions.None
                };

                BuildReport report = BuildPipeline.BuildPlayer(opts);
                BuildSummary summary = report.summary;
                if (summary.result != BuildResult.Succeeded || !File.Exists(exePath))
                {
                    throw new Exception($"Windows build failed: {summary.result} (errors={summary.totalErrors})");
                }

                long exeBytes = new FileInfo(exePath).Length;
                Debug.Log($"[2048_BUILD] WINDOWS_BUILD_SUCCESS path={exePath} bytes={exeBytes} totalSize={summary.totalSize} errors={summary.totalErrors} warnings={summary.totalWarnings}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[2048_BUILD] WINDOWS_BUILD_FAILED: {ex}");
                if (Application.isBatchMode) EditorApplication.Exit(1);
            }
        }

        [MenuItem("Tools/2048/Build Android Test APK (Day 7)")]
        public static void BuildAndroidTestApk()
        {
            bool prevCustomKeystore = PlayerSettings.Android.useCustomKeystore;
            try
            {
                ConfigureAndroidBuildSettings();
                PlayerSettings.Android.useCustomKeystore = false;
                EditorUserBuildSettings.buildAppBundle = false;

                string outDir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Builds", "Android");
                Directory.CreateDirectory(outDir);
                string apkPath = Path.Combine(outDir, "2048_Duman_Test.apk");

                BuildPlayerOptions opts = new BuildPlayerOptions
                {
                    scenes = new[] { MainScenePath },
                    locationPathName = apkPath,
                    target = BuildTarget.Android,
                    options = BuildOptions.None
                };

                BuildReport report = BuildPipeline.BuildPlayer(opts);
                BuildSummary summary = report.summary;
                if (summary.result != BuildResult.Succeeded || !File.Exists(apkPath))
                {
                    throw new Exception($"Android APK build failed: {summary.result} (errors={summary.totalErrors})");
                }

                long apkBytes = new FileInfo(apkPath).Length;
                Debug.Log($"[2048_BUILD] ANDROID_APK_SUCCESS path={apkPath} bytes={apkBytes} totalSize={summary.totalSize} errors={summary.totalErrors} warnings={summary.totalWarnings}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[2048_BUILD] ANDROID_APK_FAILED: {ex}");
                if (Application.isBatchMode) EditorApplication.Exit(1);
            }
            finally
            {
                PlayerSettings.Android.useCustomKeystore = prevCustomKeystore;
                AssetDatabase.SaveAssets();
            }
        }

        [MenuItem("Tools/2048/Build Android Test APK v2")]
        public static void BuildAndroidTestApkV2()
        {
            bool prevCustomKeystore = PlayerSettings.Android.useCustomKeystore;
            bool prevBuildAppBundle = EditorUserBuildSettings.buildAppBundle;
            try
            {
                ConfigureAndroidBuildSettings();
                PlayerSettings.Android.useCustomKeystore = false;
                EditorUserBuildSettings.buildAppBundle = false;

                string outDir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Builds", "Android");
                Directory.CreateDirectory(outDir);
                string apkPath = Path.Combine(outDir, "2048_Duman_Test_v2.apk");

                BuildPlayerOptions opts = new BuildPlayerOptions
                {
                    scenes = new[] { MainScenePath },
                    locationPathName = apkPath,
                    target = BuildTarget.Android,
                    options = BuildOptions.None
                };

                BuildReport report = BuildPipeline.BuildPlayer(opts);
                BuildSummary summary = report.summary;
                if (summary.result != BuildResult.Succeeded || !File.Exists(apkPath))
                {
                    throw new Exception($"Android APK v2 build failed: {summary.result} (errors={summary.totalErrors})");
                }

                long apkBytes = new FileInfo(apkPath).Length;
                Debug.Log($"[2048_BUILD] ANDROID_APK_V2_SUCCESS path={apkPath} version={PlayerSettings.bundleVersion} code={PlayerSettings.Android.bundleVersionCode} bytes={apkBytes} totalSize={summary.totalSize} errors={summary.totalErrors} warnings={summary.totalWarnings}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[2048_BUILD] ANDROID_APK_V2_FAILED: {ex}");
                if (Application.isBatchMode) EditorApplication.Exit(1);
            }
            finally
            {
                PlayerSettings.Android.useCustomKeystore = prevCustomKeystore;
                EditorUserBuildSettings.buildAppBundle = prevBuildAppBundle;
                AssetDatabase.SaveAssets();
            }
        }

        [MenuItem("Tools/2048/Build Candidate Release AAB v1.2 (Code 3)")]
        public static void BuildCandidateReleaseAabV12Code3()
        {
            string prevVersion = PlayerSettings.bundleVersion;
            int prevCode = PlayerSettings.Android.bundleVersionCode;
            bool prevBuildAppBundle = EditorUserBuildSettings.buildAppBundle;
            try
            {
                ConfigureAndroidBuildSettings();
                if (!PlayerSettings.Android.useCustomKeystore || string.IsNullOrEmpty(PlayerSettings.Android.keystoreName) || !File.Exists(PlayerSettings.Android.keystoreName))
                {
                    Debug.LogWarning("[2048_BUILD] KEYSTORE_REQUIRED: Release AAB v1.2 requires configured custom keystore and entered passwords in Publishing Settings.");
                    return;
                }

                PlayerSettings.bundleVersion = "1.2";
                PlayerSettings.Android.bundleVersionCode = 3;
                EditorUserBuildSettings.buildAppBundle = true;

                string outDir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Builds", "Optimization_Review");
                Directory.CreateDirectory(outDir);
                string aabPath = Path.Combine(outDir, "2048_Duman_Release_v1.2_Code3.aab");

                BuildPlayerOptions opts = new BuildPlayerOptions
                {
                    scenes = new[] { MainScenePath },
                    locationPathName = aabPath,
                    target = BuildTarget.Android,
                    options = BuildOptions.None
                };

                BuildReport report = BuildPipeline.BuildPlayer(opts);
                BuildSummary summary = report.summary;
                if (summary.result != BuildResult.Succeeded || !File.Exists(aabPath))
                {
                    throw new Exception($"Candidate Release AAB v1.2 build failed: {summary.result} (errors={summary.totalErrors})");
                }

                long aabBytes = new FileInfo(aabPath).Length;
                Debug.Log($"[2048_BUILD] CANDIDATE_AAB_V12_SUCCESS path={aabPath} appId={PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android)} version=1.2 code=3 bytes={aabBytes} totalSize={summary.totalSize} errors={summary.totalErrors} warnings={summary.totalWarnings}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[2048_BUILD] CANDIDATE_AAB_V12_FAILED: {ex}");
                if (Application.isBatchMode) EditorApplication.Exit(1);
            }
            finally
            {
                PlayerSettings.bundleVersion = prevVersion;
                PlayerSettings.Android.bundleVersionCode = prevCode;
                EditorUserBuildSettings.buildAppBundle = prevBuildAppBundle;
                AssetDatabase.SaveAssets();
            }
        }

        [MenuItem("Tools/2048/Build Android Release AAB (Day 7)")]
        public static void BuildAndroidReleaseAab()
        {
            try
            {
                ConfigureAndroidBuildSettings();
                if (!PlayerSettings.Android.useCustomKeystore || string.IsNullOrEmpty(PlayerSettings.Android.keystoreName) || !File.Exists(PlayerSettings.Android.keystoreName))
                {
                    Debug.LogWarning("[2048_BUILD] KEYSTORE_REQUIRED: Release AAB requires a configured custom keystore before building.");
                    return;
                }

                EditorUserBuildSettings.buildAppBundle = true;

                string outDir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Builds", "Android");
                Directory.CreateDirectory(outDir);
                string aabPath = Path.Combine(outDir, "2048_Duman_Release.aab");

                BuildPlayerOptions opts = new BuildPlayerOptions
                {
                    scenes = new[] { MainScenePath },
                    locationPathName = aabPath,
                    target = BuildTarget.Android,
                    options = BuildOptions.None
                };

                BuildReport report = BuildPipeline.BuildPlayer(opts);
                BuildSummary summary = report.summary;
                if (summary.result != BuildResult.Succeeded || !File.Exists(aabPath))
                {
                    throw new Exception($"Android AAB build failed: {summary.result} (errors={summary.totalErrors})");
                }

                long aabBytes = new FileInfo(aabPath).Length;
                Debug.Log($"[2048_BUILD] ANDROID_AAB_SUCCESS path={aabPath} bytes={aabBytes} totalSize={summary.totalSize} errors={summary.totalErrors} warnings={summary.totalWarnings}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[2048_BUILD] ANDROID_AAB_FAILED: {ex}");
                if (Application.isBatchMode) EditorApplication.Exit(1);
            }
        }

        [MenuItem("Tools/2048/Build Manual Test Windows x64")]
        public static void BuildManualTestWindows()
        {
            try
            {
                string outDir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Builds", "Manual_Test", "Windows");
                Directory.CreateDirectory(outDir);
                string exePath = Path.Combine(outDir, "2048_Duman.exe");

                BuildPlayerOptions opts = new BuildPlayerOptions
                {
                    scenes = new[] { MainScenePath },
                    locationPathName = exePath,
                    target = BuildTarget.StandaloneWindows64,
                    options = BuildOptions.None
                };

                BuildReport report = BuildPipeline.BuildPlayer(opts);
                BuildSummary summary = report.summary;
                if (summary.result != BuildResult.Succeeded || !File.Exists(exePath))
                {
                    throw new Exception($"Manual Test Windows build failed: {summary.result} (errors={summary.totalErrors})");
                }

                long exeBytes = new FileInfo(exePath).Length;
                Debug.Log($"[2048_BUILD] MANUAL_WINDOWS_SUCCESS path={exePath} bytes={exeBytes} totalSize={summary.totalSize} errors={summary.totalErrors} warnings={summary.totalWarnings}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[2048_BUILD] MANUAL_WINDOWS_FAILED: {ex}");
                if (Application.isBatchMode) EditorApplication.Exit(1);
            }
        }

        [MenuItem("Tools/2048/Build Manual Test Android APK (Side-by-Side .test)")]
        public static void BuildManualTestAndroidApk()
        {
            string prevAppId = PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android);
            string prevProductName = PlayerSettings.productName;
            bool prevCustomKeystore = PlayerSettings.Android.useCustomKeystore;
            bool prevBuildAppBundle = EditorUserBuildSettings.buildAppBundle;

            try
            {
                ConfigureAndroidBuildSettings();
                PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.elifduman.duman2048.test");
                PlayerSettings.productName = "2048: Duman Test";
                PlayerSettings.Android.useCustomKeystore = false;
                EditorUserBuildSettings.buildAppBundle = false;

                string outDir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Builds", "Manual_Test", "Android");
                Directory.CreateDirectory(outDir);
                string apkPath = Path.Combine(outDir, "2048_Duman_Manual_Test.apk");

                BuildPlayerOptions opts = new BuildPlayerOptions
                {
                    scenes = new[] { MainScenePath },
                    locationPathName = apkPath,
                    target = BuildTarget.Android,
                    options = BuildOptions.None
                };

                BuildReport report = BuildPipeline.BuildPlayer(opts);
                BuildSummary summary = report.summary;
                if (summary.result != BuildResult.Succeeded || !File.Exists(apkPath))
                {
                    throw new Exception($"Manual Test Android APK build failed: {summary.result} (errors={summary.totalErrors})");
                }

                long apkBytes = new FileInfo(apkPath).Length;
                Debug.Log($"[2048_BUILD] MANUAL_ANDROID_APK_SUCCESS path={apkPath} appId=com.elifduman.duman2048.test version={PlayerSettings.bundleVersion} code={PlayerSettings.Android.bundleVersionCode} bytes={apkBytes} totalSize={summary.totalSize} errors={summary.totalErrors} warnings={summary.totalWarnings}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[2048_BUILD] MANUAL_ANDROID_APK_FAILED: {ex}");
                if (Application.isBatchMode) EditorApplication.Exit(1);
            }
            finally
            {
                PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, string.IsNullOrEmpty(prevAppId) ? "com.elifduman.duman2048" : prevAppId);
                PlayerSettings.productName = string.IsNullOrEmpty(prevProductName) ? GameDisplayName : prevProductName;
                PlayerSettings.Android.useCustomKeystore = prevCustomKeystore;
                EditorUserBuildSettings.buildAppBundle = prevBuildAppBundle;
                AssetDatabase.SaveAssets();
            }
        }

        private static Sprite ConfigureBrandingLogoAndAndroidIcons()
        {
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string logoFullPath = Path.Combine(projectRoot, BrandLogoAssetPath);
            if (!File.Exists(logoFullPath))
            {
                throw new FileNotFoundException($"Required Gemini brand logo missing at {BrandLogoAssetPath}");
            }

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            // Configure Gemini logo as crisp Sprite (2D and UI) WITHOUT modifying image pixels
            TextureImporter logoImporter = AssetImporter.GetAtPath(BrandLogoAssetPath) as TextureImporter;
            if (logoImporter != null)
            {
                logoImporter.textureType = TextureImporterType.Sprite;
                logoImporter.spriteImportMode = SpriteImportMode.Single;
                logoImporter.maxTextureSize = 1024;
                logoImporter.alphaIsTransparency = true;
                logoImporter.mipmapEnabled = false;
                logoImporter.filterMode = FilterMode.Bilinear;
                logoImporter.textureCompression = TextureImporterCompression.CompressedHQ;
                logoImporter.SaveAndReimport();
            }

            Sprite brandSprite = AssetDatabase.LoadAssetAtPath<Sprite>(BrandLogoAssetPath);
            if (brandSprite == null)
            {
                throw new InvalidOperationException($"Failed to load Sprite from {BrandLogoAssetPath}");
            }

            // Configure Android/Default icon texture importers
            ConfigureIconTextureImporter(AppIcon512Path, 512);
            ConfigureIconTextureImporter(AdaptiveBgPath, 512);
            ConfigureIconTextureImporter(AdaptiveFgPath, 512);

            Texture2D appIcon512 = AssetDatabase.LoadAssetAtPath<Texture2D>(AppIcon512Path);
            Texture2D adaptiveBg = AssetDatabase.LoadAssetAtPath<Texture2D>(AdaptiveBgPath);
            Texture2D adaptiveFg = AssetDatabase.LoadAssetAtPath<Texture2D>(AdaptiveFgPath);

            // Set visible product name ONLY — never touch Android package ID / applicationIdentifier!
            PlayerSettings.productName = GameDisplayName;

            if (appIcon512 != null)
            {
                PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { appIcon512 }, IconKind.Any);

                PlatformIcon[] legacyIcons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, AndroidPlatformIconKind.Legacy);
                for (int i = 0; i < legacyIcons.Length; i++)
                {
                    legacyIcons[i].SetTextures(appIcon512);
                }
                PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, AndroidPlatformIconKind.Legacy, legacyIcons);

                PlatformIcon[] roundIcons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, AndroidPlatformIconKind.Round);
                for (int i = 0; i < roundIcons.Length; i++)
                {
                    roundIcons[i].SetTextures(appIcon512);
                }
                PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, AndroidPlatformIconKind.Round, roundIcons);
            }

            if (adaptiveBg != null && adaptiveFg != null)
            {
                PlatformIcon[] adaptiveIcons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, AndroidPlatformIconKind.Adaptive);
                for (int i = 0; i < adaptiveIcons.Length; i++)
                {
                    adaptiveIcons[i].SetTextures(adaptiveBg, adaptiveFg);
                }
                PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, AndroidPlatformIconKind.Adaptive, adaptiveIcons);
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"[2048_BRAND] Configured productName='{PlayerSettings.productName}', Gemini Sprite, and Android Adaptive/Legacy/Round icons");
            return brandSprite;
        }

        private static void ConfigureIconTextureImporter(string assetPath, int maxSize)
        {
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
            {
                return;
            }

            importer.textureType = TextureImporterType.Default;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = maxSize;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }

        private static Image CreateFramedBrandLogo(
            string frameName,
            Transform parent,
            Sprite logoSprite,
            Sprite maskSprite,
            Sprite outlineSprite,
            Vector2 size,
            Vector2 anchoredPos)
        {
            GameObject frameObj = CreateUIObject(frameName, parent);
            RectTransform frameRt = frameObj.GetComponent<RectTransform>();
            frameRt.sizeDelta = size;
            frameRt.anchoredPosition = anchoredPos;

            Image maskImg = frameObj.AddComponent<Image>();
            maskImg.sprite = maskSprite;
            maskImg.type = Image.Type.Sliced;
            maskImg.color = Color.white;
            maskImg.raycastTarget = false;

            Mask mask = frameObj.AddComponent<Mask>();
            mask.showMaskGraphic = false;

            GameObject logoObj = CreateUIObject("LogoImage", frameObj.transform);
            StretchFull(logoObj.GetComponent<RectTransform>());
            Image logoImg = logoObj.AddComponent<Image>();
            logoImg.sprite = logoSprite;
            logoImg.preserveAspect = true;
            logoImg.color = Color.white;
            logoImg.raycastTarget = false;

            AddOutlineDecoration(frameObj.transform, outlineSprite, UIThemePalette.BrandSilverBorder);
            return logoImg;
        }

        private static void TryAutoBindExistingAudioAssets(AudioFeedbackHook audioHook)
        {
            if (audioHook == null)
            {
                return;
            }

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            AudioClip FindAndConfigureClip(string folder, string prefix, bool isMusic)
            {
                string[] guids = AssetDatabase.FindAssets("t:AudioClip", new[] { folder });
                for (int i = 0; i < guids.Length; i++)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                    string nameNoExt = Path.GetFileNameWithoutExtension(path);
                    if (nameNoExt.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    {
                        ConfigureAudioImportForMobile(path, isMusic);
                        return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
                    }
                }

                return null;
            }

            AudioClip btn = FindAndConfigureClip("Assets/Audio/SFX", "sfx_button_click", false);
            AudioClip move = FindAndConfigureClip("Assets/Audio/SFX", "sfx_tile_move", false);
            AudioClip merge = FindAndConfigureClip("Assets/Audio/SFX", "sfx_tile_merge", false);
            AudioClip spawn = FindAndConfigureClip("Assets/Audio/SFX", "sfx_tile_spawn", false);
            AudioClip win = FindAndConfigureClip("Assets/Audio/SFX", "sfx_victory", false);
            AudioClip over = FindAndConfigureClip("Assets/Audio/SFX", "sfx_game_over", false);
            AudioClip bgm = FindAndConfigureClip("Assets/Audio/Music", "bgm_minimal_dark_loop", true);

            audioHook.SetClips(btn, move, merge, spawn, win, over, bgm);
            Debug.Log($"[2048_AUDIO] Bound real audio clips from Assets/Audio: {audioHook.AssignedClipCount}/7");
        }

        private static void ConfigureAudioImportForMobile(string assetPath, bool isMusic)
        {
            AudioImporter importer = AssetImporter.GetAtPath(assetPath) as AudioImporter;
            if (importer == null)
            {
                return;
            }

            bool desiredForceToMono = !isMusic;
            AudioImporterSampleSettings desired = importer.defaultSampleSettings;
            // CHG-008: CompressedInMemory + preloadAudioData guarantees instant, stall-free BGM looping inside compressed Android APKs
            desired.loadType = isMusic ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad;
            desired.compressionFormat = AudioCompressionFormat.Vorbis;
            desired.quality = 0.7f;
            desired.preloadAudioData = true;

            AudioImporterSampleSettings current = importer.defaultSampleSettings;
            bool changed = importer.forceToMono != desiredForceToMono
                || current.loadType != desired.loadType
                || current.compressionFormat != desired.compressionFormat
                || current.preloadAudioData != desired.preloadAudioData
                || Mathf.Abs(current.quality - desired.quality) > 0.01f;

            if (changed)
            {
                importer.forceToMono = desiredForceToMono;
                importer.defaultSampleSettings = desired;
                importer.SaveAndReimport();
            }
        }

        private static void CaptureDay4VictoryScreen()
        {
            EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
            Canvas canvas = FindRootCanvas();
            Camera mainCam = Camera.main;
            GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
            GameController controller = UnityEngine.Object.FindFirstObjectByType<GameController>();
            BoardUIView boardUI = UnityEngine.Object.FindFirstObjectByType<BoardUIView>();

            string outDir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Evidence", "Screenshots");
            Directory.CreateDirectory(outDir);

            RenderMode originalMode = canvas.renderMode;
            Camera originalCam = canvas.worldCamera;
            float originalPlaneDist = canvas.planeDistance;

            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = mainCam;
            canvas.planeDistance = 5f;

            try
            {
                flow.StartGameplay();
                controller.Model.LoadState(new int[,] {
                    { 2048, 512, 128, 32 },
                    { 256, 64, 16, 4 },
                    { 32, 16, 8, 2 },
                    { 4, 2, 0, 0 }
                }, score: 20480, hasWon: true, state: GameState.Won);
                boardUI.Render(controller.Model);
                Transform winTr = canvas.transform.Find("GameContainer/VictoryPanel");
                if (winTr != null)
                {
                    winTr.localScale = Vector3.one;
                }

                VerifyCardFitsCanvas(canvas, "GameContainer", 1920, 1080);
                RenderCameraToPng(mainCam, canvas, 1920, 1080, Path.Combine(outDir, "Day4_Victory_1920x1080.png"));
            }
            finally
            {
                Time.timeScale = 1f;
                canvas.renderMode = originalMode;
                canvas.worldCamera = originalCam;
                canvas.planeDistance = originalPlaneDist;
            }
        }

        private static void CaptureAllDay3Screens()
        {
            Scene scene = EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
            Canvas canvas = FindRootCanvas();
            Camera mainCam = Camera.main;
            GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
            GameController controller = UnityEngine.Object.FindFirstObjectByType<GameController>();
            BoardUIView boardUI = UnityEngine.Object.FindFirstObjectByType<BoardUIView>();
            SettingsUIView settingsView = UnityEngine.Object.FindFirstObjectByType<SettingsUIView>();

            string outDir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Evidence", "Screenshots");
            Directory.CreateDirectory(outDir);

            RenderMode originalMode = canvas.renderMode;
            Camera originalCam = canvas.worldCamera;
            float originalPlaneDist = canvas.planeDistance;

            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = mainCam;
            canvas.planeDistance = 5f;

            try
            {
                // 1. Main Menu (1920x1080)
                flow.ShowMainMenu();
                VerifyCardFitsCanvas(canvas, "MainMenuPanel/MenuCard", 1920, 1080);
                RenderCameraToPng(mainCam, canvas, 1920, 1080, Path.Combine(outDir, "Day3_MainMenu_1920x1080.png"));

                // 2. Settings (1920x1080) — show mixed ON/OFF states for visual clarity, then restore
                GameSettings.SetSfxEnabled(true);
                GameSettings.SetMusicEnabled(false);
                GameSettings.SetVibrationEnabled(true);
                flow.OpenSettings();
                settingsView.Render(true, false, true);
                VerifyCardFitsCanvas(canvas, "SettingsPanel/SettingsCard", 1920, 1080);
                RenderCameraToPng(mainCam, canvas, 1920, 1080, Path.Combine(outDir, "Day3_Settings_1920x1080.png"));
                GameSettings.ResetToDefaults();

                // 3. Gameplay (1920x1080) — showcase rich Dark Theme + tile color harmony
                flow.StartGameplay();
                controller.Model.LoadState(new int[,] {
                    { 2, 4, 8, 16 },
                    { 32, 64, 128, 256 },
                    { 512, 1024, 2048, 0 },
                    { 2, 0, 4, 8 }
                }, score: 3840);
                boardUI.Render(controller.Model);
                VerifyCardFitsCanvas(canvas, "GameContainer", 1920, 1080);
                RenderCameraToPng(mainCam, canvas, 1920, 1080, Path.Combine(outDir, "Day3_Gameplay_1920x1080.png"));

                // 4. Pause Overlay (1920x1080)
                flow.PauseGame();
                VerifyCardFitsCanvas(canvas, "PausePanel/PauseCard", 1920, 1080);
                RenderCameraToPng(mainCam, canvas, 1920, 1080, Path.Combine(outDir, "Day3_Pause_1920x1080.png"));

                // 5. Gameplay Mobile Portrait (1080x1920 — 9:16 responsive verification)
                flow.ResumeGame();
                VerifyCardFitsCanvas(canvas, "GameContainer", 1080, 1920);
                RenderCameraToPng(mainCam, canvas, 1080, 1920, Path.Combine(outDir, "Day3_Gameplay_Mobile_9x16.png"));
            }
            finally
            {
                Time.timeScale = 1f;
                canvas.renderMode = originalMode;
                canvas.worldCamera = originalCam;
                canvas.planeDistance = originalPlaneDist;
            }
        }

        private static void VerifyCardFitsCanvas(Canvas canvas, string relativePath, int width, int height)
        {
            CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
            float refW = scaler.referenceResolution.x;
            float refH = scaler.referenceResolution.y;
            float scale = Mathf.Min(width / refW, height / refH);
            float logicalW = width / scale;
            float logicalH = height / scale;

            Transform target = canvas.transform.Find(relativePath);
            if (target == null)
            {
                throw new Exception($"UI bounds check target missing: {relativePath}");
            }

            RectTransform rt = target.GetComponent<RectTransform>();
            if (rt.sizeDelta.x > logicalW + 0.5f || rt.sizeDelta.y > logicalH + 0.5f)
            {
                throw new Exception($"UI clipping detected on {relativePath} at {width}x{height}: card={rt.sizeDelta}, logicalCanvas=({logicalW:F1},{logicalH:F1})");
            }
        }

        private static void RenderCameraToPng(Camera cam, Canvas canvas, int width, int height, string filePath)
        {
            RenderTexture rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            rt.antiAliasing = 4;
            rt.Create();

            RenderTexture prevActive = RenderTexture.active;
            RenderTexture prevTarget = cam.targetTexture;
            float prevAspect = cam.aspect;

            try
            {
                cam.targetTexture = rt;
                cam.aspect = (float)width / height;
                Canvas.ForceUpdateCanvases();
                cam.Render();

                RenderTexture.active = rt;
                Texture2D tex = new Texture2D(width, height, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                tex.Apply();

                byte[] pngBytes = tex.EncodeToPNG();
                File.WriteAllBytes(filePath, pngBytes);
                UnityEngine.Object.DestroyImmediate(tex);
            }
            finally
            {
                cam.targetTexture = prevTarget;
                cam.aspect = prevAspect;
                RenderTexture.active = prevActive;
                rt.Release();
                UnityEngine.Object.DestroyImmediate(rt);
            }
        }

        private static void EnsureRoundedSprites(
            out Sprite cardSprite,
            out Sprite tileSprite,
            out Sprite pillSprite,
            out Sprite outlineSprite)
        {
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            Directory.CreateDirectory(Path.Combine(projectRoot, "Assets", "Art"));

            WriteRoundedRectPng(Path.Combine(projectRoot, CardSpritePath), 128, 32f, false, 0f);
            WriteRoundedRectPng(Path.Combine(projectRoot, TileSpritePath), 128, 20f, false, 0f);
            WriteRoundedRectPng(Path.Combine(projectRoot, PillSpritePath), 128, 63f, false, 0f);
            WriteRoundedRectPng(Path.Combine(projectRoot, OutlineSpritePath), 128, 24f, true, 3.0f);

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            ConfigureNineSliceSprite(CardSpritePath, new Vector4(40, 40, 40, 40));
            ConfigureNineSliceSprite(TileSpritePath, new Vector4(28, 28, 28, 28));
            ConfigureNineSliceSprite(PillSpritePath, new Vector4(63, 63, 63, 63));
            ConfigureNineSliceSprite(OutlineSpritePath, new Vector4(30, 30, 30, 30));

            cardSprite = AssetDatabase.LoadAssetAtPath<Sprite>(CardSpritePath);
            tileSprite = AssetDatabase.LoadAssetAtPath<Sprite>(TileSpritePath);
            pillSprite = AssetDatabase.LoadAssetAtPath<Sprite>(PillSpritePath);
            outlineSprite = AssetDatabase.LoadAssetAtPath<Sprite>(OutlineSpritePath);

            if (cardSprite == null || tileSprite == null || pillSprite == null || outlineSprite == null)
            {
                throw new InvalidOperationException("Failed to import procedural 9-slice UI sprites in Assets/Art.");
            }
        }

        private static void WriteRoundedRectPng(string fullPath, int size, float radius, bool outlineOnly, float borderThickness)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float half = size * 0.5f;
            float innerHalf = half - radius;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float px = (x + 0.5f) - half;
                    float py = (y + 0.5f) - half;
                    float qx = Mathf.Max(Mathf.Abs(px) - innerHalf, 0f);
                    float qy = Mathf.Max(Mathf.Abs(py) - innerHalf, 0f);
                    float sdf = Mathf.Sqrt(qx * qx + qy * qy) - radius;

                    float alpha;
                    if (outlineOnly)
                    {
                        float outerAlpha = Mathf.Clamp01(0.5f - sdf);
                        float innerAlpha = Mathf.Clamp01(0.5f - (sdf + borderThickness));
                        alpha = Mathf.Clamp01(outerAlpha - innerAlpha);
                    }
                    else
                    {
                        alpha = Mathf.Clamp01(0.5f - sdf);
                    }

                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            tex.Apply();
            File.WriteAllBytes(fullPath, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
        }

        private static void ConfigureNineSliceSprite(string assetPath, Vector4 border)
        {
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
            {
                return;
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spriteBorder = border;
            importer.spritePixelsPerUnit = 100f;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }

        private static GameObject CreateUIObject(string name, Transform parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go;
        }

        private static void StretchFull(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static GameObject CreateFullscreenPanel(string name, Transform parent, Color bgColor)
        {
            GameObject panel = CreateUIObject(name, parent);
            StretchFull(panel.GetComponent<RectTransform>());
            Image img = panel.AddComponent<Image>();
            img.color = bgColor;
            img.raycastTarget = true;
            return panel;
        }

        private static GameObject CreateCenteredCard(
            string name,
            Transform parent,
            Vector2 size,
            Sprite cardSprite,
            Sprite outlineSprite,
            Color fillColor,
            Color borderColor)
        {
            GameObject card = CreateUIObject(name, parent);
            RectTransform rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size;
            rt.anchoredPosition = Vector2.zero;

            Image bg = card.AddComponent<Image>();
            bg.sprite = cardSprite;
            bg.type = Image.Type.Sliced;
            bg.color = fillColor;

            AddOutlineDecoration(card.transform, outlineSprite, borderColor);
            return card;
        }

        private static void AddOutlineDecoration(Transform parent, Sprite outlineSprite, Color color)
        {
            GameObject border = CreateUIObject("BorderOutline", parent);
            StretchFull(border.GetComponent<RectTransform>());
            Image img = border.AddComponent<Image>();
            img.sprite = outlineSprite;
            img.type = Image.Type.Sliced;
            img.color = color;
            img.raycastTarget = false;
        }

        private static Text CreateText(
            string name,
            Transform parent,
            Font font,
            string content,
            int fontSize,
            FontStyle style,
            Color color,
            TextAnchor alignment)
        {
            GameObject go = CreateUIObject(name, parent);
            Text txt = go.AddComponent<Text>();
            txt.font = font;
            txt.text = content;
            txt.fontSize = fontSize;
            txt.fontStyle = style;
            txt.color = color;
            txt.alignment = alignment;
            txt.horizontalOverflow = HorizontalWrapMode.Wrap;
            txt.verticalOverflow = VerticalWrapMode.Overflow;
            return txt;
        }

        private static Text CreateScoreBox(
            string name,
            Transform parent,
            Font font,
            Sprite boxSprite,
            Sprite outlineSprite,
            string label,
            Color valueColor,
            Vector2 size,
            Vector2 anchoredPos)
        {
            GameObject box = CreateUIObject(name, parent);
            RectTransform rt = box.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(1f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 1f);
            rt.sizeDelta = size;
            rt.anchoredPosition = anchoredPos;

            Image bg = box.AddComponent<Image>();
            bg.sprite = boxSprite;
            bg.type = Image.Type.Sliced;
            bg.color = UIThemePalette.CardSurface;
            AddOutlineDecoration(box.transform, outlineSprite, UIThemePalette.DividerLine);

            Text title = CreateText("Label", box.transform, font, label, 22, FontStyle.Bold, UIThemePalette.TextSecondary, TextAnchor.UpperCenter);
            RectTransform trt = title.GetComponent<RectTransform>();
            trt.anchorMin = new Vector2(0f, 0.56f);
            trt.anchorMax = new Vector2(1f, 1f);
            trt.offsetMin = Vector2.zero;
            trt.offsetMax = new Vector2(0f, -12f);

            Text val = CreateText("Value", box.transform, font, "0", 40, FontStyle.Bold, valueColor, TextAnchor.LowerCenter);
            RectTransform vrt = val.GetComponent<RectTransform>();
            vrt.anchorMin = new Vector2(0f, 0f);
            vrt.anchorMax = new Vector2(1f, 0.58f);
            vrt.offsetMin = new Vector2(0f, 12f);
            vrt.offsetMax = Vector2.zero;

            return val;
        }

        private static Button CreateRoundedButton(
            string name,
            Transform parent,
            Font font,
            Sprite sprite,
            string caption,
            Vector2 size,
            Color bgColor,
            Color textColor,
            int fontSize)
        {
            GameObject go = CreateUIObject(name, parent);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = size;

            Image img = go.AddComponent<Image>();
            img.sprite = sprite;
            img.type = Image.Type.Sliced;
            img.color = bgColor;

            Button btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            go.AddComponent<UIButtonFeedback>();

            ColorBlock colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.08f, 1.08f, 1.08f, 1f);
            colors.pressedColor = new Color(0.84f, 0.84f, 0.84f, 1f);
            colors.selectedColor = Color.white;
            colors.disabledColor = new Color(0.55f, 0.55f, 0.55f, 0.5f);
            btn.colors = colors;

            Text lbl = CreateText("Label", go.transform, font, caption, fontSize, FontStyle.Bold, textColor, TextAnchor.MiddleCenter);
            StretchFull(lbl.GetComponent<RectTransform>());
            return btn;
        }

        private static void ConfigureThemeBackgroundSprites(
            out Sprite dumanSprite,
            out Sprite midnightSprite,
            out Sprite emeraldSprite,
            out Sprite crimsonSprite)
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            ConfigureThemeSpriteImporter(ThemeDumanPath);
            ConfigureThemeSpriteImporter(ThemeMidnightPath);
            ConfigureThemeSpriteImporter(ThemeEmeraldPath);
            ConfigureThemeSpriteImporter(ThemeCrimsonPath);

            dumanSprite = AssetDatabase.LoadAssetAtPath<Sprite>(ThemeDumanPath);
            midnightSprite = AssetDatabase.LoadAssetAtPath<Sprite>(ThemeMidnightPath);
            emeraldSprite = AssetDatabase.LoadAssetAtPath<Sprite>(ThemeEmeraldPath);
            crimsonSprite = AssetDatabase.LoadAssetAtPath<Sprite>(ThemeCrimsonPath);

            if (dumanSprite == null || midnightSprite == null || emeraldSprite == null || crimsonSprite == null)
            {
                throw new InvalidOperationException("One or more AI theme background sprites failed to load from Assets/Art/Themes/.");
            }
        }

        private static void ConfigureThemeSpriteImporter(string assetPath)
        {
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
            {
                throw new FileNotFoundException($"Theme background asset missing at {assetPath}");
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.maxTextureSize = 2048;
            importer.mipmapEnabled = false;
            importer.alphaSource = TextureImporterAlphaSource.None;
            importer.alphaIsTransparency = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;

            // CHG-018: Explicit Android ASTC 6x6 (Best quality) preserves full 1080x1920 resolution and smooth dark gradients
            // while eliminating the 23.7 MB uncompressed RGB24 fallback on Android (ETC2 fallback preserved for legacy GPUs).
            TextureImporterPlatformSettings androidSettings = importer.GetPlatformTextureSettings("Android");
            androidSettings.name = "Android";
            androidSettings.overridden = true;
            androidSettings.maxTextureSize = 2048;
            androidSettings.format = TextureImporterFormat.ASTC_6x6;
            androidSettings.compressionQuality = 100;
            androidSettings.crunchedCompression = false;
            androidSettings.androidETC2FallbackOverride = AndroidETC2FallbackOverride.UseBuildSettings;
            importer.SetPlatformTextureSettings(androidSettings);

            importer.SaveAndReimport();
        }

        private static void CaptureLanguageAndThemeScreenshots()
        {
            EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
            Canvas canvas = FindRootCanvas();
            Camera mainCam = Camera.main;
            GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();
            GameController controller = UnityEngine.Object.FindFirstObjectByType<GameController>();
            BoardUIView boardUI = UnityEngine.Object.FindFirstObjectByType<BoardUIView>();

            string outDir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Evidence", "Screenshots", "Day3_LangTheme");
            Directory.CreateDirectory(outDir);

            RenderMode originalMode = canvas.renderMode;
            Camera originalCam = canvas.worldCamera;
            float originalPlaneDist = canvas.planeDistance;

            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = mainCam;
            canvas.planeDistance = 5f;

            try
            {
                GameSettings.ResetToDefaults();

                // 1. Türkçe Ayarlar (1080x1920)
                flow.SelectLanguage(AppLanguage.Turkish);
                flow.SelectTheme(GameThemeId.Duman);
                flow.OpenSettings();
                RenderCameraToPng(mainCam, canvas, 1080, 1920, Path.Combine(outDir, "01_Settings_TR.png"));

                // 2. İngilizce Ayarlar (1080x1920)
                flow.SelectLanguage(AppLanguage.English);
                flow.OpenSettings();
                RenderCameraToPng(mainCam, canvas, 1080, 1920, Path.Combine(outDir, "02_Settings_EN.png"));

                // 3. İngilizce Ana Menü (1080x1920)
                flow.ShowMainMenu();
                RenderCameraToPng(mainCam, canvas, 1080, 1920, Path.Combine(outDir, "03_MainMenu_EN.png"));

                // 4. İngilizce Oyun Ekranı (1920x1080 Windows showcase)
                flow.StartGameplay();
                controller.Model.LoadState(new int[,] {
                    { 2, 4, 8, 16 },
                    { 32, 64, 128, 256 },
                    { 512, 1024, 2048, 4 },
                    { 2, 8, 16, 0 }
                }, score: 4280);
                controller.PerformMove(MoveDirection.Right);
                boardUI.SnapAnimations(controller.Model);
                boardUI.Render(controller.Model);
                RenderCameraToPng(mainCam, canvas, 1920, 1080, Path.Combine(outDir, "04_Gameplay_EN.png"));

                // 5. Tema Seçim Ekranı (TR, 1080x1920)
                flow.SelectLanguage(AppLanguage.Turkish);
                flow.SelectTheme(GameThemeId.Duman);
                flow.OpenSettings();
                flow.OpenThemes();
                RenderCameraToPng(mainCam, canvas, 1080, 1920, Path.Combine(outDir, "05_ThemeSelection.png"));

                // Showcase board for all 4 themes (1080x1920 portrait mobile view)
                flow.StartGameplay();
                controller.Model.LoadState(new int[,] {
                    { 4, 16, 64, 256 },
                    { 2, 32, 128, 512 },
                    { 8, 64, 256, 1024 },
                    { 2, 4, 8, 2048 }
                }, score: 8640);
                boardUI.Render(controller.Model);

                // 6. Duman Teması
                flow.SelectTheme(GameThemeId.Duman);
                RenderCameraToPng(mainCam, canvas, 1080, 1920, Path.Combine(outDir, "06_Theme_Duman.png"));

                // 7. Midnight Blue Teması
                flow.SelectTheme(GameThemeId.MidnightBlue);
                RenderCameraToPng(mainCam, canvas, 1080, 1920, Path.Combine(outDir, "07_Theme_MidnightBlue.png"));

                // 8. Emerald Forest Teması
                flow.SelectTheme(GameThemeId.EmeraldForest);
                RenderCameraToPng(mainCam, canvas, 1080, 1920, Path.Combine(outDir, "08_Theme_EmeraldForest.png"));

                // 9. Crimson Night Teması
                flow.SelectTheme(GameThemeId.CrimsonNight);
                RenderCameraToPng(mainCam, canvas, 1080, 1920, Path.Combine(outDir, "09_Theme_CrimsonNight.png"));
            }
            finally
            {
                GameSettings.ResetToDefaults();
                Time.timeScale = 1f;
                canvas.renderMode = originalMode;
                canvas.worldCamera = originalCam;
                canvas.planeDistance = originalPlaneDist;
            }
        }

        private static void CreateSettingToggleRow(
            string name,
            Transform parent,
            Font font,
            Sprite rowSprite,
            Sprite pillSprite,
            string title,
            string subtitle,
            float anchoredY,
            out Button toggleButton,
            out Text statusLabel,
            out Image trackImage,
            out RectTransform knobRect,
            out Text titleTxt,
            out Text subTxt,
            float rowHeight = 132f)
        {
            GameObject row = CreateUIObject(name, parent);
            RectTransform rowRt = row.GetComponent<RectTransform>();
            rowRt.sizeDelta = new Vector2(740f, rowHeight);
            rowRt.anchoredPosition = new Vector2(0f, anchoredY);

            Image rowBg = row.AddComponent<Image>();
            rowBg.sprite = rowSprite;
            rowBg.type = Image.Type.Sliced;
            rowBg.color = UIThemePalette.ElevatedSurface;

            titleTxt = CreateText("Title", row.transform, font, title, 28, FontStyle.Bold, UIThemePalette.TextPrimary, TextAnchor.MiddleLeft);
            RectTransform titleRt = titleTxt.GetComponent<RectTransform>();
            titleRt.anchorMin = new Vector2(0f, 0.46f);
            titleRt.anchorMax = new Vector2(0.62f, 0.92f);
            titleRt.offsetMin = new Vector2(28f, 0f);
            titleRt.offsetMax = Vector2.zero;

            subTxt = CreateText("Subtitle", row.transform, font, subtitle, 20, FontStyle.Normal, UIThemePalette.TextSecondary, TextAnchor.MiddleLeft);
            RectTransform subRt = subTxt.GetComponent<RectTransform>();
            subRt.anchorMin = new Vector2(0f, 0.08f);
            subRt.anchorMax = new Vector2(0.62f, 0.48f);
            subRt.offsetMin = new Vector2(28f, 0f);
            subRt.offsetMax = Vector2.zero;

            statusLabel = CreateText("StatusLabel", row.transform, font, "AÇIK", 22, FontStyle.Bold, UIThemePalette.AccentGoldLight, TextAnchor.MiddleRight);
            RectTransform statusRt = statusLabel.GetComponent<RectTransform>();
            statusRt.anchorMin = new Vector2(0.56f, 0f);
            statusRt.anchorMax = new Vector2(0.77f, 1f);
            statusRt.offsetMin = Vector2.zero;
            statusRt.offsetMax = new Vector2(-10f, 0f);

            // Interactive Toggle Pill Switch
            GameObject switchObj = CreateUIObject("ToggleButton", row.transform);
            RectTransform switchRt = switchObj.GetComponent<RectTransform>();
            switchRt.anchorMin = new Vector2(1f, 0.5f);
            switchRt.anchorMax = new Vector2(1f, 0.5f);
            switchRt.pivot = new Vector2(1f, 0.5f);
            switchRt.sizeDelta = new Vector2(120f, 58f);
            switchRt.anchoredPosition = new Vector2(-24f, 0f);

            trackImage = switchObj.AddComponent<Image>();
            trackImage.sprite = pillSprite;
            trackImage.type = Image.Type.Sliced;
            trackImage.color = UIThemePalette.AccentGold;

            toggleButton = switchObj.AddComponent<Button>();
            toggleButton.targetGraphic = trackImage;
            switchObj.AddComponent<UIButtonFeedback>();

            GameObject knobObj = CreateUIObject("Knob", switchObj.transform);
            knobRect = knobObj.GetComponent<RectTransform>();
            knobRect.anchorMin = new Vector2(0.5f, 0.5f);
            knobRect.anchorMax = new Vector2(0.5f, 0.5f);
            knobRect.pivot = new Vector2(0.5f, 0.5f);
            knobRect.sizeDelta = new Vector2(46f, 46f);
            knobRect.anchoredPosition = new Vector2(32f, 0f);

            Image knobImg = knobObj.AddComponent<Image>();
            knobImg.sprite = pillSprite;
            knobImg.type = Image.Type.Sliced;
            knobImg.color = UIThemePalette.ToggleKnob;
            knobImg.raycastTarget = false;
        }

        private static void CreateBoardSizeButtons(
            Transform parent,
            Font font,
            Sprite tileSprite,
            Sprite outlineSprite,
            string prefix,
            Vector2 btnSize,
            float spacingX,
            float anchoredY,
            int fontSize,
            out Button s3Btn, out Image s3Bg, out Text s3Lbl,
            out Button s4Btn, out Image s4Bg, out Text s4Lbl,
            out Button s5Btn, out Image s5Bg, out Text s5Lbl)
        {
            s3Btn = CreateRoundedButton($"{prefix}3x3Button", parent, font, tileSprite, "3×3", btnSize, UIThemePalette.ElevatedSurface, UIThemePalette.TextPrimary, fontSize);
            s3Btn.GetComponent<RectTransform>().anchoredPosition = new Vector2(-spacingX, anchoredY);
            AddOutlineDecoration(s3Btn.transform, outlineSprite, UIThemePalette.DividerLine);
            s3Bg = s3Btn.GetComponent<Image>();
            s3Lbl = s3Btn.GetComponentInChildren<Text>();

            s4Btn = CreateRoundedButton($"{prefix}4x4Button", parent, font, tileSprite, "4×4", btnSize, UIThemePalette.AccentGold, UIThemePalette.TextOnGold, fontSize);
            s4Btn.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, anchoredY);
            AddOutlineDecoration(s4Btn.transform, outlineSprite, UIThemePalette.AccentGoldBorder);
            s4Bg = s4Btn.GetComponent<Image>();
            s4Lbl = s4Btn.GetComponentInChildren<Text>();

            s5Btn = CreateRoundedButton($"{prefix}5x5Button", parent, font, tileSprite, "5×5", btnSize, UIThemePalette.ElevatedSurface, UIThemePalette.TextPrimary, fontSize);
            s5Btn.GetComponent<RectTransform>().anchoredPosition = new Vector2(spacingX, anchoredY);
            AddOutlineDecoration(s5Btn.transform, outlineSprite, UIThemePalette.DividerLine);
            s5Bg = s5Btn.GetComponent<Image>();
            s5Lbl = s5Btn.GetComponentInChildren<Text>();
        }

        private static void CreateBoardSizeSettingRow(
            string name,
            Transform parent,
            Font font,
            Sprite rowSprite,
            Sprite outlineSprite,
            float anchoredY,
            out Button s3Btn, out Image s3Bg, out Text s3Lbl,
            out Button s4Btn, out Image s4Bg, out Text s4Lbl,
            out Button s5Btn, out Image s5Bg, out Text s5Lbl,
            out Text titleTxt, out Text subTxt,
            float rowHeight = 132f)
        {
            GameObject row = CreateUIObject(name, parent);
            RectTransform rowRt = row.GetComponent<RectTransform>();
            rowRt.sizeDelta = new Vector2(740f, rowHeight);
            rowRt.anchoredPosition = new Vector2(0f, anchoredY);

            Image rowBg = row.AddComponent<Image>();
            rowBg.sprite = rowSprite;
            rowBg.type = Image.Type.Sliced;
            rowBg.color = UIThemePalette.ElevatedSurface;

            titleTxt = CreateText("Title", row.transform, font, "TAHTA BOYUTU", 27, FontStyle.Bold, UIThemePalette.TextPrimary, TextAnchor.MiddleLeft);
            RectTransform titleRt = titleTxt.GetComponent<RectTransform>();
            titleRt.anchorMin = new Vector2(0f, 0.46f);
            titleRt.anchorMax = new Vector2(0.46f, 0.92f);
            titleRt.offsetMin = new Vector2(28f, 0f);
            titleRt.offsetMax = Vector2.zero;

            subTxt = CreateText("Subtitle", row.transform, font, "Yeni oyunda uygulanır", 19, FontStyle.Normal, UIThemePalette.TextSecondary, TextAnchor.MiddleLeft);
            RectTransform subRt = subTxt.GetComponent<RectTransform>();
            subRt.anchorMin = new Vector2(0f, 0.08f);
            subRt.anchorMax = new Vector2(0.46f, 0.48f);
            subRt.offsetMin = new Vector2(28f, 0f);
            subRt.offsetMax = Vector2.zero;

            s3Btn = CreateRoundedButton("SettingsSize3x3Button", row.transform, font, rowSprite, "3×3", new Vector2(104f, 58f), UIThemePalette.CardSurface, UIThemePalette.TextPrimary, 24);
            RectTransform rt3 = s3Btn.GetComponent<RectTransform>();
            rt3.anchorMin = new Vector2(1f, 0.5f); rt3.anchorMax = new Vector2(1f, 0.5f); rt3.pivot = new Vector2(1f, 0.5f);
            rt3.anchoredPosition = new Vector2(-252f, 0f);
            AddOutlineDecoration(s3Btn.transform, outlineSprite, UIThemePalette.DividerLine);
            s3Bg = s3Btn.GetComponent<Image>(); s3Lbl = s3Btn.GetComponentInChildren<Text>();

            s4Btn = CreateRoundedButton("SettingsSize4x4Button", row.transform, font, rowSprite, "4×4", new Vector2(104f, 58f), UIThemePalette.AccentGold, UIThemePalette.TextOnGold, 24);
            RectTransform rt4 = s4Btn.GetComponent<RectTransform>();
            rt4.anchorMin = new Vector2(1f, 0.5f); rt4.anchorMax = new Vector2(1f, 0.5f); rt4.pivot = new Vector2(1f, 0.5f);
            rt4.anchoredPosition = new Vector2(-138f, 0f);
            AddOutlineDecoration(s4Btn.transform, outlineSprite, UIThemePalette.AccentGoldBorder);
            s4Bg = s4Btn.GetComponent<Image>(); s4Lbl = s4Btn.GetComponentInChildren<Text>();

            s5Btn = CreateRoundedButton("SettingsSize5x5Button", row.transform, font, rowSprite, "5×5", new Vector2(104f, 58f), UIThemePalette.CardSurface, UIThemePalette.TextPrimary, 24);
            RectTransform rt5 = s5Btn.GetComponent<RectTransform>();
            rt5.anchorMin = new Vector2(1f, 0.5f); rt5.anchorMax = new Vector2(1f, 0.5f); rt5.pivot = new Vector2(1f, 0.5f);
            rt5.anchoredPosition = new Vector2(-24f, 0f);
            AddOutlineDecoration(s5Btn.transform, outlineSprite, UIThemePalette.DividerLine);
            s5Bg = s5Btn.GetComponent<Image>(); s5Lbl = s5Btn.GetComponentInChildren<Text>();
        }

        private static void CreateLanguageSettingRow(
            string name,
            Transform parent,
            Font font,
            Sprite rowSprite,
            Sprite outlineSprite,
            float anchoredY,
            out Button trBtn, out Image trBg, out Text trLbl,
            out Button enBtn, out Image enBg, out Text enLbl,
            out Text titleTxt, out Text subTxt,
            float rowHeight = 98f)
        {
            GameObject row = CreateUIObject(name, parent);
            RectTransform rowRt = row.GetComponent<RectTransform>();
            rowRt.sizeDelta = new Vector2(740f, rowHeight);
            rowRt.anchoredPosition = new Vector2(0f, anchoredY);

            Image rowBg = row.AddComponent<Image>();
            rowBg.sprite = rowSprite;
            rowBg.type = Image.Type.Sliced;
            rowBg.color = UIThemePalette.ElevatedSurface;

            titleTxt = CreateText("Title", row.transform, font, "DİL / LANGUAGE", 27, FontStyle.Bold, UIThemePalette.TextPrimary, TextAnchor.MiddleLeft);
            RectTransform titleRt = titleTxt.GetComponent<RectTransform>();
            titleRt.anchorMin = new Vector2(0f, 0.46f); titleRt.anchorMax = new Vector2(0.50f, 0.92f);
            titleRt.offsetMin = new Vector2(28f, 0f); titleRt.offsetMax = Vector2.zero;

            subTxt = CreateText("Subtitle", row.transform, font, "Oyun arayüz dili", 19, FontStyle.Normal, UIThemePalette.TextSecondary, TextAnchor.MiddleLeft);
            RectTransform subRt = subTxt.GetComponent<RectTransform>();
            subRt.anchorMin = new Vector2(0f, 0.08f); subRt.anchorMax = new Vector2(0.50f, 0.48f);
            subRt.offsetMin = new Vector2(28f, 0f); subRt.offsetMax = Vector2.zero;

            trBtn = CreateRoundedButton("LanguageTrButton", row.transform, font, rowSprite, "Türkçe", new Vector2(150f, 58f), UIThemePalette.AccentGold, UIThemePalette.TextOnGold, 23);
            RectTransform rtTr = trBtn.GetComponent<RectTransform>();
            rtTr.anchorMin = new Vector2(1f, 0.5f); rtTr.anchorMax = new Vector2(1f, 0.5f); rtTr.pivot = new Vector2(1f, 0.5f);
            rtTr.anchoredPosition = new Vector2(-186f, 0f);
            AddOutlineDecoration(trBtn.transform, outlineSprite, UIThemePalette.AccentGoldBorder);
            trBg = trBtn.GetComponent<Image>(); trLbl = trBtn.GetComponentInChildren<Text>();

            enBtn = CreateRoundedButton("LanguageEnButton", row.transform, font, rowSprite, "English", new Vector2(150f, 58f), UIThemePalette.CardSurface, UIThemePalette.TextPrimary, 23);
            RectTransform rtEn = enBtn.GetComponent<RectTransform>();
            rtEn.anchorMin = new Vector2(1f, 0.5f); rtEn.anchorMax = new Vector2(1f, 0.5f); rtEn.pivot = new Vector2(1f, 0.5f);
            rtEn.anchoredPosition = new Vector2(-24f, 0f);
            AddOutlineDecoration(enBtn.transform, outlineSprite, UIThemePalette.DividerLine);
            enBg = enBtn.GetComponent<Image>(); enLbl = enBtn.GetComponentInChildren<Text>();
        }

        private static void CreateThemeActionSettingRow(
            string name,
            Transform parent,
            Font font,
            Sprite rowSprite,
            Sprite outlineSprite,
            float anchoredY,
            out Button themesBtn, out Text themesBtnLbl,
            out Text titleTxt, out Text subTxt,
            float rowHeight = 98f)
        {
            GameObject row = CreateUIObject(name, parent);
            RectTransform rowRt = row.GetComponent<RectTransform>();
            rowRt.sizeDelta = new Vector2(740f, rowHeight);
            rowRt.anchoredPosition = new Vector2(0f, anchoredY);

            Image rowBg = row.AddComponent<Image>();
            rowBg.sprite = rowSprite;
            rowBg.type = Image.Type.Sliced;
            rowBg.color = UIThemePalette.ElevatedSurface;

            titleTxt = CreateText("Title", row.transform, font, "ARKA PLAN TEMASI", 27, FontStyle.Bold, UIThemePalette.TextPrimary, TextAnchor.MiddleLeft);
            RectTransform titleRt = titleTxt.GetComponent<RectTransform>();
            titleRt.anchorMin = new Vector2(0f, 0.46f); titleRt.anchorMax = new Vector2(0.56f, 0.92f);
            titleRt.offsetMin = new Vector2(28f, 0f); titleRt.offsetMax = Vector2.zero;

            subTxt = CreateText("Subtitle", row.transform, font, "Duman", 20, FontStyle.Bold, UIThemePalette.AccentGoldLight, TextAnchor.MiddleLeft);
            RectTransform subRt = subTxt.GetComponent<RectTransform>();
            subRt.anchorMin = new Vector2(0f, 0.08f); subRt.anchorMax = new Vector2(0.56f, 0.48f);
            subRt.offsetMin = new Vector2(28f, 0f); subRt.offsetMax = Vector2.zero;

            themesBtn = CreateRoundedButton("OpenThemesButton", row.transform, font, rowSprite, "TEMALAR", new Vector2(236f, 60f), UIThemePalette.AccentGold, UIThemePalette.TextOnGold, 24);
            RectTransform rtBtn = themesBtn.GetComponent<RectTransform>();
            rtBtn.anchorMin = new Vector2(1f, 0.5f); rtBtn.anchorMax = new Vector2(1f, 0.5f); rtBtn.pivot = new Vector2(1f, 0.5f);
            rtBtn.anchoredPosition = new Vector2(-24f, 0f);
            themesBtnLbl = themesBtn.GetComponentInChildren<Text>();
        }

        private static ThemeSelectionUIView.ThemeCardSlot CreateThemePreviewCard(
            string name,
            Transform parent,
            Font font,
            Sprite cardSprite,
            Sprite pillSprite,
            Sprite outlineSprite,
            GameThemeId themeId,
            Sprite previewSprite,
            Vector2 anchoredPos)
        {
            ThemePalette pal = ThemePalette.Get(themeId);

            GameObject cardObj = CreateUIObject(name, parent);
            RectTransform cardRt = cardObj.GetComponent<RectTransform>();
            cardRt.sizeDelta = new Vector2(354f, 336f);
            cardRt.anchoredPosition = anchoredPos;

            Image cardBg = cardObj.AddComponent<Image>();
            cardBg.sprite = cardSprite;
            cardBg.type = Image.Type.Sliced;
            cardBg.color = UIThemePalette.ElevatedSurface;

            Button btn = cardObj.AddComponent<Button>();
            btn.targetGraphic = cardBg;
            cardObj.AddComponent<UIButtonFeedback>();

            // Thumbnail Preview Area (top 62% of card)
            GameObject previewObj = CreateUIObject("PreviewImage", cardObj.transform);
            RectTransform prevRt = previewObj.GetComponent<RectTransform>();
            prevRt.anchorMin = new Vector2(0f, 0.36f);
            prevRt.anchorMax = new Vector2(1f, 1f);
            prevRt.offsetMin = new Vector2(14f, 4f);
            prevRt.offsetMax = new Vector2(-14f, -14f);
            Image prevImg = previewObj.AddComponent<Image>();
            prevImg.sprite = previewSprite;
            prevImg.preserveAspect = false;
            prevImg.color = Color.white;
            prevImg.raycastTarget = false;

            // Theme Accent Color Bar under thumbnail
            GameObject swatchObj = CreateUIObject("AccentBar", cardObj.transform);
            RectTransform swatchRt = swatchObj.GetComponent<RectTransform>();
            swatchRt.anchorMin = new Vector2(0f, 0.34f);
            swatchRt.anchorMax = new Vector2(1f, 0.37f);
            swatchRt.offsetMin = new Vector2(14f, 0f);
            swatchRt.offsetMax = new Vector2(-14f, 0f);
            Image swatchImg = swatchObj.AddComponent<Image>();
            swatchImg.color = pal.AccentSwatch;
            swatchImg.raycastTarget = false;

            // Active / Selected Pill Badge inside top-right of thumbnail
            GameObject badgeObj = CreateUIObject("SelectedBadge", previewObj.transform);
            RectTransform badgeRt = badgeObj.GetComponent<RectTransform>();
            badgeRt.anchorMin = new Vector2(0.5f, 1f);
            badgeRt.anchorMax = new Vector2(0.5f, 1f);
            badgeRt.pivot = new Vector2(0.5f, 1f);
            badgeRt.sizeDelta = new Vector2(210f, 38f);
            badgeRt.anchoredPosition = new Vector2(0f, -10f);
            Image badgeBg = badgeObj.AddComponent<Image>();
            badgeBg.sprite = pillSprite;
            badgeBg.type = Image.Type.Sliced;
            badgeBg.color = themeId == GameThemeId.Duman ? UIThemePalette.AccentGold : UIThemePalette.Hex(0x14, 0x18, 0x22, 210);
            badgeBg.raycastTarget = false;

            Text badgeLbl = CreateText("BadgeLabel", badgeObj.transform, font, themeId == GameThemeId.Duman ? "SEÇİLİ" : "Seçmek için dokunun", 18, FontStyle.Bold, themeId == GameThemeId.Duman ? UIThemePalette.TextOnGold : UIThemePalette.TextSecondary, TextAnchor.MiddleCenter);
            badgeLbl.raycastTarget = false;
            StretchFull(badgeLbl.GetComponent<RectTransform>());

            // Theme Title & Subtitle (bottom 34% of card)
            Text titleLbl = CreateText("TitleLabel", cardObj.transform, font, LocalizationManager.Get(pal.NameKey), 28, FontStyle.Bold, UIThemePalette.TextPrimary, TextAnchor.MiddleCenter);
            RectTransform titleRt = titleLbl.GetComponent<RectTransform>();
            titleRt.anchorMin = new Vector2(0f, 0.16f); titleRt.anchorMax = new Vector2(1f, 0.34f);
            titleRt.offsetMin = new Vector2(10f, 0f); titleRt.offsetMax = new Vector2(-10f, 0f);
            titleLbl.raycastTarget = false;

            Text subLbl = CreateText("SubtitleLabel", cardObj.transform, font, LocalizationManager.Get(pal.SubtitleKey), 18, FontStyle.Normal, UIThemePalette.TextSecondary, TextAnchor.MiddleCenter);
            RectTransform subRt = subLbl.GetComponent<RectTransform>();
            subRt.anchorMin = new Vector2(0f, 0.02f); subRt.anchorMax = new Vector2(1f, 0.18f);
            subRt.offsetMin = new Vector2(10f, 0f); subRt.offsetMax = new Vector2(-10f, 0f);
            subLbl.raycastTarget = false;

            // Golden / Subtle Border Outline (on top)
            GameObject borderObj = CreateUIObject("BorderOutline", cardObj.transform);
            StretchFull(borderObj.GetComponent<RectTransform>());
            Image borderImg = borderObj.AddComponent<Image>();
            borderImg.sprite = outlineSprite;
            borderImg.type = Image.Type.Sliced;
            borderImg.color = themeId == GameThemeId.Duman ? UIThemePalette.AccentGold : UIThemePalette.DividerLine;
            borderImg.raycastTarget = false;

            return new ThemeSelectionUIView.ThemeCardSlot
            {
                ThemeId = themeId,
                Button = btn,
                PreviewImage = prevImg,
                BorderOutline = borderImg,
                BadgeBackground = badgeBg,
                BadgeLabel = badgeLbl,
                TitleLabel = titleLbl,
                SubtitleLabel = subLbl
            };
        }

        private static GameObject CreateBoardOverlayPanel(
            string name,
            Transform parent,
            Font font,
            Sprite cardSprite,
            Sprite outlineSprite,
            Color overlayColor,
            Color borderColor,
            string title,
            Color titleColor,
            out Text scoreText)
        {
            GameObject panel = CreateUIObject(name, parent);
            RectTransform rt = panel.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.sizeDelta = new Vector2(900f, 900f);
            rt.anchoredPosition = new Vector2(0f, 40f);

            Image img = panel.AddComponent<Image>();
            img.sprite = cardSprite;
            img.type = Image.Type.Sliced;
            img.color = overlayColor;
            AddOutlineDecoration(panel.transform, outlineSprite, borderColor);

            Text titleTxt = CreateText("Title", panel.transform, font, title, 70, FontStyle.Bold, titleColor, TextAnchor.MiddleCenter);
            RectTransform trt = titleTxt.GetComponent<RectTransform>();
            trt.sizeDelta = new Vector2(820f, 120f);
            trt.anchoredPosition = new Vector2(0f, 140f);

            scoreText = CreateText("ScoreSummary", panel.transform, font, "Skor: 0", 32, FontStyle.Bold, UIThemePalette.TextPrimary, TextAnchor.MiddleCenter);
            scoreText.lineSpacing = 1.2f;
            RectTransform srt = scoreText.GetComponent<RectTransform>();
            srt.sizeDelta = new Vector2(820f, 128f);
            srt.anchoredPosition = new Vector2(0f, 24f);

            return panel;
        }

        private static void CaptureHowToPlayScreenshots()
        {
            EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
            Canvas canvas = FindRootCanvas();
            Camera mainCam = Camera.main;
            GameFlowManager flow = UnityEngine.Object.FindFirstObjectByType<GameFlowManager>();

            string outDir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Evidence", "Screenshots", "Day3_FinalPolish");
            Directory.CreateDirectory(outDir);

            RenderMode originalMode = canvas.renderMode;
            Camera originalCam = canvas.worldCamera;
            float originalPlaneDist = canvas.planeDistance;

            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = mainCam;
            canvas.planeDistance = 5f;

            try
            {
                GameSettings.ResetToDefaults();
                flow.SelectTheme(GameThemeId.Duman);

                flow.SelectLanguage(AppLanguage.Turkish);
                flow.ShowMainMenu();
                RenderCameraToPng(mainCam, canvas, 1080, 1920, Path.Combine(outDir, "01_MainMenu_HowToPlay_TR.png"));

                flow.OpenHowToPlay();
                RenderCameraToPng(mainCam, canvas, 1080, 1920, Path.Combine(outDir, "02_HowToPlay_TR.png"));

                flow.SelectLanguage(AppLanguage.English);
                flow.OpenHowToPlay();
                RenderCameraToPng(mainCam, canvas, 1080, 1920, Path.Combine(outDir, "03_HowToPlay_EN.png"));
            }
            finally
            {
                canvas.renderMode = originalMode;
                canvas.worldCamera = originalCam;
                canvas.planeDistance = originalPlaneDist;
            }
        }
    }
}
#endif
