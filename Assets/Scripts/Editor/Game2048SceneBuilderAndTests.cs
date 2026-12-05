#if UNITY_EDITOR
using System;
using Puzzle2048.Core;
using Puzzle2048.Input;
using Puzzle2048.UI;
using UnityEditor;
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

        public static void BuildAndSaveMainScene()
        {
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
            mainCam.backgroundColor = HexColor(0xFA, 0xF8, 0xEF);

            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            // EventSystem (Legacy Input Manager activeInputHandler == 0)
            GameObject eventSystemObj = new GameObject("EventSystem");
            eventSystemObj.AddComponent<EventSystem>();
            eventSystemObj.AddComponent<StandaloneInputModule>();

            // Root Canvas (responsive for both Windows 16:9 and Android 9:16)
            GameObject canvasObj = new GameObject("GameCanvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(960f, 1340f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

            canvasObj.AddComponent<GraphicRaycaster>();

            // Fullscreen Background
            GameObject bgObj = CreateUIObject("Background", canvasObj.transform);
            StretchFull(bgObj.GetComponent<RectTransform>());
            Image bgImg = bgObj.AddComponent<Image>();
            bgImg.color = HexColor(0xFA, 0xF8, 0xEF);

            // Centered Play Container (fixed clean square-friendly width so both PC and Android look great)
            GameObject containerObj = CreateUIObject("GameContainer", canvasObj.transform);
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
            headerRect.sizeDelta = new Vector2(0f, 260f);
            headerRect.anchoredPosition = new Vector2(0f, -20f);

            // Title "2048"
            Text titleText = CreateText("TitleText", headerObj.transform, uiFont, "2048", 96, FontStyle.Bold, HexColor(0x77, 0x6E, 0x65), TextAnchor.MiddleLeft);
            RectTransform titleRect = titleText.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0f, 0.45f);
            titleRect.anchorMax = new Vector2(0.45f, 1f);
            titleRect.offsetMin = new Vector2(10f, 0f);
            titleRect.offsetMax = Vector2.zero;

            // Score Box
            Text scoreValueText = CreateScoreBox("ScoreBox", headerObj.transform, uiFont, "SKOR", new Vector2(210f, 120f), new Vector2(-235f, -15f));
            // Best Score Box
            Text bestScoreValueText = CreateScoreBox("BestScoreBox", headerObj.transform, uiFont, "EN İYİ", new Vector2(210f, 120f), new Vector2(-10f, -15f));

            // Controls hint
            Text hintText = CreateText("ControlsHint", headerObj.transform, uiFont, "Yön tuşları / WASD veya kaydırarak oyna", 28, FontStyle.Normal, HexColor(0x77, 0x6E, 0x65), TextAnchor.MiddleLeft);
            RectTransform hintRect = hintText.GetComponent<RectTransform>();
            hintRect.anchorMin = new Vector2(0f, 0f);
            hintRect.anchorMax = new Vector2(0.68f, 0.38f);
            hintRect.offsetMin = new Vector2(10f, 0f);
            hintRect.offsetMax = Vector2.zero;

            // Top Restart Button
            Button restartBtn = CreateButton("RestartButton", headerObj.transform, uiFont, "YENİ OYUN", new Vector2(240f, 76f), HexColor(0x8F, 0x7A, 0x66), Color.white, 30);
            RectTransform restartRect = restartBtn.GetComponent<RectTransform>();
            restartRect.anchorMin = new Vector2(1f, 0f);
            restartRect.anchorMax = new Vector2(1f, 0f);
            restartRect.pivot = new Vector2(1f, 0f);
            restartRect.anchoredPosition = new Vector2(-10f, 12f);

            // 4x4 Board Panel (900x900 square)
            GameObject boardObj = CreateUIObject("BoardPanel", containerObj.transform);
            RectTransform boardRect = boardObj.GetComponent<RectTransform>();
            boardRect.anchorMin = new Vector2(0.5f, 0f);
            boardRect.anchorMax = new Vector2(0.5f, 0f);
            boardRect.pivot = new Vector2(0.5f, 0f);
            boardRect.sizeDelta = new Vector2(900f, 900f);
            boardRect.anchoredPosition = new Vector2(0f, 40f);

            Image boardImg = boardObj.AddComponent<Image>();
            boardImg.color = HexColor(0xBB, 0xAD, 0xA0);

            GridLayoutGroup grid = boardObj.AddComponent<GridLayoutGroup>();
            grid.padding = new RectOffset(24, 24, 24, 24);
            grid.spacing = new Vector2(20f, 20f);
            grid.cellSize = new Vector2(198f, 198f);
            grid.startCorner = GridLayoutGroup.Corner.UpperLeft;
            grid.startAxis = GridLayoutGroup.Axis.Horizontal;
            grid.childAlignment = TextAnchor.MiddleCenter;
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = BoardModel.GridSize;

            TileCellView[] cellViews = new TileCellView[BoardModel.GridSize * BoardModel.GridSize];
            for (int i = 0; i < cellViews.Length; i++)
            {
                int row = i / BoardModel.GridSize;
                int col = i % BoardModel.GridSize;

                GameObject cellObj = CreateUIObject($"Cell_{row}_{col}", boardObj.transform);
                Image cellBg = cellObj.AddComponent<Image>();
                cellBg.color = TileVisualStyle.GetBackgroundColor(0);

                Text cellLabel = CreateText("ValueText", cellObj.transform, uiFont, string.Empty, 68, FontStyle.Bold, TileVisualStyle.GetTextColor(2), TextAnchor.MiddleCenter);
                StretchFull(cellLabel.GetComponent<RectTransform>());

                TileCellView cellView = cellObj.AddComponent<TileCellView>();
                cellView.SetReferences(cellBg, cellLabel);
                cellViews[i] = cellView;
            }

            // Game Over Overlay Panel (sibling of BoardPanel under GameContainer so GridLayoutGroup never resizes it)
            GameObject gameOverPanel = CreateBoardOverlayPanel(
                "GameOverPanel",
                containerObj.transform,
                uiFont,
                new Color(0.93f, 0.89f, 0.85f, 0.94f),
                "OYUN BİTTİ",
                HexColor(0x77, 0x6E, 0x65),
                out Text gameOverScoreText);

            Button goRestartBtn = CreateButton("GameOverRestartButton", gameOverPanel.transform, uiFont, "TEKRAR OYNA", new Vector2(320f, 90f), HexColor(0x8F, 0x7A, 0x66), Color.white, 34);
            goRestartBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -120f);
            gameOverPanel.SetActive(false);

            // Victory Overlay Panel (sibling of BoardPanel under GameContainer)
            GameObject victoryPanel = CreateBoardOverlayPanel(
                "VictoryPanel",
                containerObj.transform,
                uiFont,
                new Color(0.93f, 0.76f, 0.18f, 0.94f),
                "TEBRİKLER! 2048",
                Color.white,
                out Text victoryScoreText);

            Button winContinueBtn = CreateButton("VictoryContinueButton", victoryPanel.transform, uiFont, "DEVAM ET", new Vector2(280f, 86f), HexColor(0x8F, 0x7A, 0x66), Color.white, 32);
            winContinueBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(-155f, -120f);

            Button winRestartBtn = CreateButton("VictoryRestartButton", victoryPanel.transform, uiFont, "YENİ OYUN", new Vector2(280f, 86f), HexColor(0x77, 0x6E, 0x65), Color.white, 32);
            winRestartBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(155f, -120f);
            victoryPanel.SetActive(false);

            // Wire BoardUIView on GameCanvas
            BoardUIView boardUIView = canvasObj.AddComponent<BoardUIView>();
            boardUIView.SetReferences(
                cellViews,
                scoreValueText,
                bestScoreValueText,
                restartBtn,
                gameOverPanel,
                gameOverScoreText,
                goRestartBtn,
                victoryPanel,
                victoryScoreText,
                winContinueBtn,
                winRestartBtn);

            // GameSystem GameObject (Controller + Input)
            GameObject systemObj = new GameObject("GameSystem");
            InputHandler inputHandler = systemObj.AddComponent<InputHandler>();
            GameController controller = systemObj.AddComponent<GameController>();
            controller.SetReferences(inputHandler, boardUIView);

            EditorUtility.SetDirty(canvasObj);
            EditorUtility.SetDirty(systemObj);
            EditorSceneManager.MarkSceneDirty(scene);
            bool saved = EditorSceneManager.SaveScene(scene, MainScenePath);
            if (!saved)
            {
                throw new InvalidOperationException($"Failed to save scene at {MainScenePath}");
            }

            // Ensure MainScene is in Build Settings
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(MainScenePath, true)
            };

            Debug.Log($"[2048_SETUP] MainScene built and saved cleanly at {MainScenePath}");
        }

        public static void RunAllAutomatedTests()
        {
            int passed = 0;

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

            // TEST 3: Movement in all 4 directions (Left, Right, Up, Down)
            {
                // Left
                BoardModel mLeft = new BoardModel(0, new System.Random(1));
                mLeft.LoadState(new int[,] {
                    { 0, 0, 2, 0 },
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 }
                });
                MoveResult rLeft = mLeft.TryMove(MoveDirection.Left);
                AssertTrue(rLeft.Moved, "Left move should succeed");
                AssertEqual(2, mLeft.GetTile(0, 0), "Tile should slide to (0,0) on Left");

                // Right
                BoardModel mRight = new BoardModel(0, new System.Random(1));
                mRight.LoadState(new int[,] {
                    { 2, 0, 0, 0 },
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 }
                });
                MoveResult rRight = mRight.TryMove(MoveDirection.Right);
                AssertTrue(rRight.Moved, "Right move should succeed");
                AssertEqual(2, mRight.GetTile(0, 3), "Tile should slide to (0,3) on Right");

                // Up
                BoardModel mUp = new BoardModel(0, new System.Random(1));
                mUp.LoadState(new int[,] {
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 },
                    { 0, 4, 0, 0 }
                });
                MoveResult rUp = mUp.TryMove(MoveDirection.Up);
                AssertTrue(rUp.Moved, "Up move should succeed");
                AssertEqual(4, mUp.GetTile(0, 1), "Tile should slide to (0,1) on Up");

                // Down
                BoardModel mDown = new BoardModel(0, new System.Random(1));
                mDown.LoadState(new int[,] {
                    { 0, 0, 8, 0 },
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 }
                });
                MoveResult rDown = mDown.TryMove(MoveDirection.Down);
                AssertTrue(rDown.Moved, "Down move should succeed");
                AssertEqual(8, mDown.GetTile(3, 2), "Tile should slide to (3,2) on Down");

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
                AssertEqual(4, model.GetTile(0, 0), "2+2 should merge into 4");
                AssertEqual(8, model.GetTile(1, 0), "4+4 should merge into 8");
                AssertEqual(16, model.GetTile(2, 0), "8+8 should merge into 16");
                AssertEqual(28, res.ScoreGained, "Score gained should equal 4+8+16=28");
                AssertEqual(28, model.Score, "Total score should be 28");
                AssertEqual(28, model.BestScore, "BestScore should update to 28");
                Debug.Log("[2048_TEST] PASS T04: Tile merging & score calculation");
                passed++;
            }

            // TEST 5: No double merge in a single move ([2,2,4,0] -> [4,4,0,0] and [2,2,2,2] -> [4,4,0,0])
            {
                BoardModel model = new BoardModel(0, new System.Random(9));
                model.LoadState(new int[,] {
                    { 2, 2, 4, 0 },
                    { 2, 2, 2, 2 },
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 }
                });
                MoveResult res = model.TryMove(MoveDirection.Left);
                AssertTrue(res.Moved, "Single-merge test move should succeed");
                // Row 0: [4, 4, 0, 0] (not [8, 0, 0, 0])
                AssertEqual(4, model.GetTile(0, 0), "Row 0 col 0 must be 4");
                AssertEqual(4, model.GetTile(0, 1), "Row 0 col 1 must be 4 (no double merge)");
                // Row 1: [4, 4, 0, 0] (not [8, 0, 0, 0])
                AssertEqual(4, model.GetTile(1, 0), "Row 1 col 0 must be 4");
                AssertEqual(4, model.GetTile(1, 1), "Row 1 col 1 must be 4 (two independent merges)");
                AssertEqual(12, res.ScoreGained, "Score gained must be 4 + 4 + 4 = 12");
                Debug.Log("[2048_TEST] PASS T05: Single merge per tile per move rule verified");
                passed++;
            }

            // TEST 6: Valid move spawns exactly 1 new tile
            {
                BoardModel model = new BoardModel(0, new System.Random(11));
                model.LoadState(new int[,] {
                    { 0, 2, 0, 0 },
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 }
                });
                MoveResult res = model.TryMove(MoveDirection.Left);
                AssertTrue(res.Moved && res.SpawnedTile, "Valid move must spawn a tile");
                AssertEqual(2, model.CountNonEmptyTiles(), "Board should have original tile + 1 spawned tile");
                Debug.Log("[2048_TEST] PASS T06: Valid move spawns 1 new tile");
                passed++;
            }

            // TEST 7: Invalid / no-op move spawns ZERO tiles
            {
                BoardModel model = new BoardModel(0, new System.Random(13));
                model.LoadState(new int[,] {
                    { 4, 2, 0, 0 },
                    { 8, 0, 0, 0 },
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 }
                });
                int beforeCount = model.CountNonEmptyTiles();
                MoveResult res = model.TryMove(MoveDirection.Left);
                AssertTrue(!res.Moved && !res.SpawnedTile, "No-op move must return Moved=false and SpawnedTile=false");
                AssertEqual(beforeCount, model.CountNonEmptyTiles(), "Tile count must not change on invalid move");
                Debug.Log("[2048_TEST] PASS T07: Invalid move spawns 0 tiles");
                passed++;
            }

            // TEST 8: Game Over detection (full board without merges vs full board with 1 merge)
            {
                BoardModel model = new BoardModel(0, new System.Random(21));
                // Full board except (3,3)=0; moving right fills (3,3)? Let's set a 1-move-to-gameover scenario:
                // Actually test HasValidMoves directly AND via TryMove!
                model.LoadState(new int[,] {
                    { 2, 4, 8, 16 },
                    { 32, 64, 128, 256 },
                    { 512, 2, 4, 8 },
                    { 16, 32, 64, 64 }
                });
                AssertTrue(model.HasValidMoves(), "Full board with adjacent 64-64 still has a valid move");

                // Now check board with NO valid moves
                model.LoadState(new int[,] {
                    { 2, 4, 2, 4 },
                    { 4, 2, 4, 2 },
                    { 2, 4, 2, 4 },
                    { 4, 2, 4, 2 }
                });
                AssertTrue(!model.HasValidMoves(), "Checkerboard full board must report no valid moves");

                // Trigger GameOver organically through TryMove (only 1 empty slot gets filled creating deadlocked board)
                // Use seeded Random where NextDouble() < 0.9 spawns 2 at (0,0)
                BoardModel mDeadlock = new BoardModel(0, new System.Random(0));
                mDeadlock.LoadState(new int[,] {
                    { 0, 8, 16, 32 },
                    { 64, 128, 256, 512 },
                    { 16, 32, 64, 128 },
                    { 8, 16, 32, 64 }
                });
                // Move Left shifts row 0 -> [8, 16, 32, 0], spawns 2 or 4 at (0,3) -> surrounded by 32 and 512 -> deadlocked!
                MoveResult deadRes = mDeadlock.TryMove(MoveDirection.Left);
                AssertTrue(deadRes.Moved, "Final move before deadlock should succeed");
                AssertTrue(deadRes.IsGameOver && mDeadlock.State == GameState.GameOver, "Deadlocked board must enter GameOver state");
                Debug.Log("[2048_TEST] PASS T08: Game Over detection verified");
                passed++;
            }

            // TEST 9: 2048 Victory detection + ContinueAfterWin behavior
            {
                BoardModel model = new BoardModel(0, new System.Random(5));
                model.LoadState(new int[,] {
                    { 1024, 1024, 0, 0 },
                    { 2, 0, 0, 0 },
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 }
                });
                MoveResult winRes = model.TryMove(MoveDirection.Left);
                AssertTrue(winRes.Moved && winRes.WonThisMove, "1024+1024 must trigger Victory");
                AssertEqual(2048, model.GetTile(0, 0), "Merged tile must be 2048");
                AssertTrue(model.HasWon && model.State == GameState.Won, "State must be Won");

                // While in Won state, moves are blocked until player clicks Continue
                MoveResult blocked = model.TryMove(MoveDirection.Right);
                AssertTrue(!blocked.Moved, "Moves must be paused while Victory overlay is shown");

                // ContinueAfterWin resumes gameplay without re-triggering victory
                model.ContinueAfterWin();
                AssertTrue(model.State == GameState.Playing, "ContinueAfterWin must resume Playing state");
                MoveResult afterWin = model.TryMove(MoveDirection.Right);
                AssertTrue(afterWin.Moved && !afterWin.WonThisMove, "Move after Continue must work without re-triggering Victory");
                Debug.Log("[2048_TEST] PASS T09: 2048 Victory & ContinueAfterWin verified");
                passed++;
            }

            // TEST 10: Swipe detection (4 directions + threshold + single-swipe rule)
            {
                AssertTrue(InputHandler.EvaluateSwipe(new Vector2(10f, 10f), 60f) == null, "Short tap must not trigger move");
                AssertTrue(InputHandler.EvaluateSwipe(new Vector2(100f, 15f), 60f) == MoveDirection.Right, "Positive X swipe -> Right");
                AssertTrue(InputHandler.EvaluateSwipe(new Vector2(-100f, 20f), 60f) == MoveDirection.Left, "Negative X swipe -> Left");
                AssertTrue(InputHandler.EvaluateSwipe(new Vector2(10f, 120f), 60f) == MoveDirection.Up, "Positive Y swipe -> Up");
                AssertTrue(InputHandler.EvaluateSwipe(new Vector2(-10f, -120f), 60f) == MoveDirection.Down, "Negative Y swipe -> Down");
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
                Canvas canvas = UnityEngine.Object.FindFirstObjectByType<Canvas>();
                EventSystem eventSystem = UnityEngine.Object.FindFirstObjectByType<EventSystem>();

                AssertTrue(controller != null, "GameController must exist in MainScene");
                AssertTrue(input != null, "InputHandler must exist in MainScene");
                AssertTrue(uiView != null, "BoardUIView must exist in MainScene");
                AssertTrue(canvas != null, "Canvas must exist in MainScene");
                AssertTrue(eventSystem != null, "EventSystem must exist in MainScene");
                AssertTrue(uiView.HasValidReferences(), "All 16 TileCellViews, Score texts, Buttons and Overlays must be wired");
                Debug.Log("[2048_TEST] PASS T11: MainScene integrity & UI wiring verified");
                passed++;
            }

            // TEST 12: Controller + UI Render integration pass
            {
                GameController controller = UnityEngine.Object.FindFirstObjectByType<GameController>();
                controller.StartNewGame();
                AssertEqual(2, controller.Model.CountNonEmptyTiles(), "Controller StartNewGame must initialize 2 tiles");
                // Try all 4 directions until at least one moves
                bool anyMoved = false;
                foreach (MoveDirection dir in new[] { MoveDirection.Left, MoveDirection.Right, MoveDirection.Up, MoveDirection.Down })
                {
                    if (controller.PerformMove(dir).Moved)
                    {
                        anyMoved = true;
                        break;
                    }
                }
                AssertTrue(anyMoved, "At least one direction must produce a valid move on a fresh board");
                Debug.Log("[2048_TEST] PASS T12: GameController + BoardUIView runtime integration verified");
                passed++;
            }

            // TEST 13: [4,4,4,4] -> [8,8,0,0], non-merge adds 0 score, BestScore preserved on Reset
            {
                BoardModel model = new BoardModel(0, new System.Random(99));
                model.LoadState(new int[,] {
                    { 4, 4, 4, 4 },
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 },
                    { 0, 0, 0, 0 }
                });
                MoveResult r1 = model.TryMove(MoveDirection.Left);
                AssertTrue(r1.Moved, "[4,4,4,4] Left move must succeed");
                AssertEqual(8, model.GetTile(0, 0), "[4,4,4,4] -> col 0 must be 8");
                AssertEqual(8, model.GetTile(0, 1), "[4,4,4,4] -> col 1 must be 8");
                AssertEqual(16, r1.ScoreGained, "Score gained must be 8 + 8 = 16");

                // Move Down (non-merge) -> score must remain 16
                MoveResult r2 = model.TryMove(MoveDirection.Down);
                AssertTrue(r2.Moved, "Non-merge Down move must succeed");
                AssertEqual(0, r2.ScoreGained, "Non-merge move must add 0 score");
                AssertEqual(16, model.Score, "Score must remain 16 after non-merge move");

                // Reset -> Score becomes 0, BestScore remains 16
                model.Reset();
                AssertEqual(0, model.Score, "Reset must zero Score");
                AssertEqual(16, model.BestScore, "Reset must preserve BestScore");
                Debug.Log("[2048_TEST] PASS T13: [4,4,4,4]->[8,8,0,0], non-merge 0 score & BestScore reset persistence");
                passed++;
            }

            // TEST 14: UI Layout Regression Guard (HATA-01 Expand scaler & HATA-02 Overlays outside GridLayoutGroup)
            {
                CanvasScaler scaler = UnityEngine.Object.FindFirstObjectByType<CanvasScaler>();
                AssertTrue(scaler != null, "CanvasScaler must exist");
                AssertTrue(scaler.screenMatchMode == CanvasScaler.ScreenMatchMode.Expand, "CanvasScaler must use Expand mode to prevent PC 16:9 vertical clipping");
                AssertTrue(scaler.referenceResolution.x >= 920f && scaler.referenceResolution.y >= 1280f, "Reference resolution must fit 920x1280 GameContainer");

                GameObject containerObj = GameObject.Find("GameContainer");
                AssertTrue(containerObj != null, "GameContainer must exist");
                Transform goTr = containerObj.transform.Find("GameOverPanel");
                Transform winTr = containerObj.transform.Find("VictoryPanel");
                AssertTrue(goTr != null, "GameOverPanel must be direct child of GameContainer (not BoardPanel)");
                AssertTrue(winTr != null, "VictoryPanel must be direct child of GameContainer (not BoardPanel)");
                GameObject goPanel = goTr.gameObject;
                GameObject winPanel = winTr.gameObject;
                AssertTrue(goPanel.transform.parent.GetComponent<GridLayoutGroup>() == null, "GameOverPanel parent must not have GridLayoutGroup");
                AssertTrue(winPanel.transform.parent.GetComponent<GridLayoutGroup>() == null, "VictoryPanel parent must not have GridLayoutGroup");
                AssertTrue(goPanel.GetComponent<RectTransform>().sizeDelta == new Vector2(900f, 900f), "GameOverPanel must be 900x900");
                AssertTrue(winPanel.GetComponent<RectTransform>().sizeDelta == new Vector2(900f, 900f), "VictoryPanel must be 900x900");
                AssertTrue(!goPanel.activeSelf && !winPanel.activeSelf, "Both overlays must start hidden");
                Debug.Log("[2048_TEST] PASS T14: UI layout & overlay regression checks (HATA-01 & HATA-02 fixed)");
                passed++;
            }

            Debug.Log($"[2048_TEST_SUMMARY] PASSED={passed}/14");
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

        private static Text CreateScoreBox(string name, Transform parent, Font font, string label, Vector2 size, Vector2 anchoredPos)
        {
            GameObject box = CreateUIObject(name, parent);
            RectTransform rt = box.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(1f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 1f);
            rt.sizeDelta = size;
            rt.anchoredPosition = anchoredPos;

            Image bg = box.AddComponent<Image>();
            bg.color = HexColor(0xBB, 0xAD, 0xA0);

            Text title = CreateText("Label", box.transform, font, label, 24, FontStyle.Bold, HexColor(0xEE, 0xE4, 0xDA), TextAnchor.UpperCenter);
            RectTransform trt = title.GetComponent<RectTransform>();
            trt.anchorMin = new Vector2(0f, 0.55f);
            trt.anchorMax = new Vector2(1f, 1f);
            trt.offsetMin = Vector2.zero;
            trt.offsetMax = new Vector2(0f, -10f);

            Text val = CreateText("Value", box.transform, font, "0", 42, FontStyle.Bold, Color.white, TextAnchor.LowerCenter);
            RectTransform vrt = val.GetComponent<RectTransform>();
            vrt.anchorMin = new Vector2(0f, 0f);
            vrt.anchorMax = new Vector2(1f, 0.6f);
            vrt.offsetMin = new Vector2(0f, 10f);
            vrt.offsetMax = Vector2.zero;

            return val;
        }

        private static Button CreateButton(string name, Transform parent, Font font, string caption, Vector2 size, Color bgColor, Color textColor, int fontSize)
        {
            GameObject go = CreateUIObject(name, parent);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = size;

            Image img = go.AddComponent<Image>();
            img.color = bgColor;

            Button btn = go.AddComponent<Button>();
            btn.targetGraphic = img;

            Text lbl = CreateText("Label", go.transform, font, caption, fontSize, FontStyle.Bold, textColor, TextAnchor.MiddleCenter);
            StretchFull(lbl.GetComponent<RectTransform>());
            return btn;
        }

        private static GameObject CreateBoardOverlayPanel(
            string name,
            Transform parent,
            Font font,
            Color overlayColor,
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
            img.color = overlayColor;

            Text titleTxt = CreateText("Title", panel.transform, font, title, 72, FontStyle.Bold, titleColor, TextAnchor.MiddleCenter);
            RectTransform trt = titleTxt.GetComponent<RectTransform>();
            trt.sizeDelta = new Vector2(820f, 120f);
            trt.anchoredPosition = new Vector2(0f, 130f);

            scoreText = CreateText("ScoreSummary", panel.transform, font, "Skor: 0", 42, FontStyle.Bold, titleColor, TextAnchor.MiddleCenter);
            RectTransform srt = scoreText.GetComponent<RectTransform>();
            srt.sizeDelta = new Vector2(820f, 120f);
            srt.anchoredPosition = new Vector2(0f, 15f);

            return panel;
        }

        private static Color HexColor(byte r, byte g, byte b)
        {
            return new Color32(r, g, b, 255);
        }
    }
}
#endif
