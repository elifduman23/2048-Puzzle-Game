# 2048: Duman (`2048-Puzzle-Game`)

Unity 6 LTS (`6000.0.63f1`, 2D Built-in Render Pipeline) ile **Android** ve **Windows/PC** platformları için geliştirilen, Premium Dark Theme tasarımına sahip **2048: Duman** bulmaca oyunudur (iOS hedef platform değildir).

## Mevcut Durum (7. Gün Final Teslimi Tamamlandı — 06.12.2026)

- **Marka, Logo ve Play Store Görselleri:** Oyun adı `2048: Duman` (`com.elifduman.duman2048`) olarak yapılandırıldı. Google Gemini ile kullanıcı tarafından üretilen logo ([2048_Duman_Logo.png](Assets/Art/Branding/2048_Duman_Logo.png)) ve Google Play Feature Graphic ([FeatureGraphic_1024x500.png](Assets/Art/Store/FeatureGraphic_1024x500.png), `1024×500`) + Store Icon ([PlayStore_Icon_512x512.png](Assets/Art/Store/PlayStore_Icon_512x512.png), `512×512`) ile Android Legacy/Round/Adaptive ikonları (`Assets/Art/Icons/`) tamamlandı.
- **Oyun Mekaniği ve Kontroller:** 4×4 2048 çekirdek motoru (`BoardModel`, `GameController`, `InputHandler`), Windows yön tuşları/WASD + DPI uyumlu Android dokunmatik kaydırma (`CHG-008`), `PlayerPrefs` ile kalıcı en yüksek skor (`BestScore`), Victory (`2048`) ve Game Over (`ANA MENÜ` + `TEKRAR OYNA` — `CHG-009`) tamamlandı.
- **Ekranlar ve Mobil Uyumluluk:** Premium Splash (`SplashUIView`), Ana Menü (`OYNA`, `AYARLAR`, `ÇIKIŞ` — `CHG-007`), Ayarlar (`SettingsUIView`), Duraklatma (`PauseUIView` — `Time.timeScale = 0/1`) ve çentik uyumlu `SafeAreaController` tamamlandı.
- **Animasyon ve Ses Sistemi:** 16 slotlu taş animasyon havuzu (`TileAnimationController`), `UIButtonFeedback`, `VictoryCelebrationEffect` ve **ElevenLabs** ile üretilen 6 gerçek SFX + 1 gerçek 30 sn döngüsel BGM (`CompressedInMemory` + `preloadAudioData` Android optimizasyonu — `CHG-008`) aktif ve doğrulanmıştır.
- **Derlemeler (Build — Lokal `Builds/`, `.gitignore` ile hariç):**
  - **Windows x64:** `Builds/Windows/2048_Duman.exe` — gerçek PC'de tam ekran test edildi (`5` SS, `BestScore = 232` kalıcılığı, `ÇIKIŞ` doğrulandı).
  - **Android IL2CPP ARM64:** `Builds/Android/2048_Duman_Test.apk` (`19.7 MB`, API 23→36) — gerçek Android telefonda test edildi (`2` SS, `Skor = 1348`, `En İyi = 1988`, dokunmatik 4 yön, müzik/SFX, Safe Area, Game Over `ANA MENÜ` doğrulandı). *(Google Play `2048_Duman_Release.aab` imzası kullanıcının özel Release Keystore oluşturması için hazır altyapıdadır.)*
- **Test ve Raporlar:** Unity 6 batchmode **51/51 otomatik test (`T01`–`T51`, `0` hata, `0` uyarı)** geçti. Lokal Word raporları: `1_Gun`–`7_Gun_Calisma_Raporu.docx`, 25 başlıklı `Final_Project_Report.docx` (`Project_Report/`) ve `AI_Prompt_ve_Cikti_Arsivi.docx` (`PRM-001`–`PRM-018`).

## Proje Klasör Yapısı

- **Unity Projesi (`D:\2048` kökü)**
  - `Assets/Scenes/` — `MainScene.unity` (Splash, Ana Menü, Oyun, Ayarlar, Pause tek sahne mimarisi)
  - `Assets/Scripts/` — `Core/` (`BoardModel`, `GameController`, `GameFlowManager`, `GameSettings`), `UI/` (`BoardUIView`, `TileCellView`, `TileAnimationController`, `SplashUIView`, `MainMenuUIView`, `SettingsUIView`, `PauseUIView`, `SafeAreaController`, `UIThemePalette`, `UIButtonFeedback`, `VictoryCelebrationEffect`), `Input/` (`InputHandler`), `Audio/` (`AudioFeedbackHook`), `Editor/` (`Game2048SceneBuilderAndTests`)
  - `Assets/Art/` — `Branding/` (`2048_Duman_Logo.png`), `Icons/` (512px + 432px Adaptive Foreground/Background), prosedürel 9-slice UI sprite'ları
  - `Assets/Audio/` — `SFX/` (6 gerçek ElevenLabs `.wav`), `Music/` (`bgm_minimal_dark_loop.wav`)
  - `Packages/` ve `ProjectSettings/` — Unity `6000.0.63f1` paket, 2D ve Android/Windows ayarları
- **Proje Dokümantasyonu (`Documentation/`)**
  - [Project_Overview.md](Documentation/Project_Overview.md) — Proje özeti ve kapsamı
  - [Project_Roadmap.md](Documentation/Project_Roadmap.md) — Geliştirme fazları ve görev takibi
  - [Requirements_Checklist.md](Documentation/Requirements_Checklist.md) — Gereksinim ve platform kapsamı kontrol listesi
  - [Technical_Decisions.md](Documentation/Technical_Decisions.md) — Teknik kararlar ve bekleyen konular
- **Günlük Kayıtlar (`Daily_Logs/`)**
  - [2026-12-01_Log.md](Daily_Logs/2026-12-01_Log.md), [2026-12-02_Log.md](Daily_Logs/2026-12-02_Log.md) ve [Daily_Log_Template.md](Daily_Logs/Daily_Log_Template.md)
- **AI Belgelendirme (`AI_Documentation/`)**
  - [AI_Tools_Inventory.md](AI_Documentation/AI_Tools_Inventory.md) — Kullanılan AI araçları (Antigravity, Google Gemini, ElevenLabs)
  - [Prompt_Archive.md](AI_Documentation/Prompt_Archive.md) — Orijinal prompt arşivi (`PRM-001`–`PRM-017`)
  - [AI_Output_Registry.md](AI_Documentation/AI_Output_Registry.md) — AI çıktıları kayıt defteri (`OUT-001`–`OUT-066`)
  - [AI_Code_Change_Log.md](AI_Documentation/AI_Code_Change_Log.md) — AI kod değişiklik kayıtları (`CHG-001`–`CHG-006`)
  - [Asset_Generation_Log.md](AI_Documentation/Asset_Generation_Log.md) — AI logo, ikon, SFX ve BGM üretim kayıtları
- **Test ve Raporlama**
  - [Final_Report_Outline.md](Project_Report/Final_Report_Outline.md) — 8 bölümlü Word (`.docx`) final rapor taslağı
  - [Test_Plan.md](Test_Reports/Test_Plan.md) ve [Test_Results.md](Test_Reports/Test_Results.md) — Test senaryoları ve sonuçları
- **Kanıtlar (`Evidence/`)**
  - `Screenshots/` — 1.–6. gün Unity Editor ve Play Mode ekran görüntüleri (`Day6_*.png` dahil)
  - `Original_AI_Outputs/` — Düzenlenmemiş ham AI çıktıları (7 ElevenLabs `.opus` + `Gemini_2048_Duman_Logo.png`)
  - `Intermediate_Versions/` — Yerel ara yedekler (`.gitignore` ile hariç tutulur)
