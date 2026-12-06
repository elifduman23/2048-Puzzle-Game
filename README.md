# 2048: Duman (`2048-Puzzle-Game`)

Unity 6 LTS (`6000.0.63f1`, 2D Built-in Render Pipeline) ile **Android** ve **Windows/PC** platformları için geliştirilen, Premium Dark Theme tasarımına sahip **2048: Duman** bulmaca oyunudur (iOS hedef platform değildir).

## Mevcut Durum (6. Gün Tamamlandı — 06.12.2026)

- **Marka ve Görsel Kimlik:** Oyun adı `2048: Duman` olarak yapılandırıldı. Google Gemini ile kullanıcı tarafından üretilen logo ([2048_Duman_Logo.png](Assets/Art/Branding/2048_Duman_Logo.png)) orijinal tasarımı korunarak Splash ve Ana Menüye entegre edildi; Android Legacy/Round/Adaptive ikon altyapısı (`Assets/Art/Icons/`) kuruldu.
- **Oyun Mekaniği ve Kontroller:** 4×4 2048 çekirdek motoru (`BoardModel`, `GameController`, `InputHandler`), Windows yön tuşları/WASD + Android kaydırma (swipe) kontrolleri, `PlayerPrefs` ile kalıcı en yüksek skor (`BestScore`), Victory (`2048`) ve Game Over akışları tamamlandı.
- **Ekranlar ve Mobil Uyumluluk:** Premium Splash (`SplashUIView` — `2.4 sn` + dokunarak geçme), Ana Menü (`MainMenuUIView`), Ayarlar (`SettingsUIView`), Duraklatma (`PauseUIView` — `Time.timeScale = 0/1`) ve çentik/hareket çubuğu uyumlu `SafeAreaController` (`1920×1080`, `1080×1920`, `1080×2400`, `720×1600`) tamamlandı.
- **Animasyon ve Ses Sistemi:** 16 slotlu taş animasyon havuzu (`TileAnimationController`), buton geri bildirimi (`UIButtonFeedback`), kazanma efekti (`VictoryCelebrationEffect`) ve **ElevenLabs** ile üretilen 6 gerçek SFX + 1 gerçek 30 sn döngüsel BGM (`Assets/Audio/`) aktif ve doğrulanmıştır.
- **Test ve Doğrulama:** Unity 6 batchmode üzerinde **43/43 otomatik test (`T01`–`T43`)** `0` C# hatası ve `0` uyarı ile geçti; Unity Editor Play Mode manuel kontrolleri ekran görüntüleriyle (`Evidence/Screenshots/Day6_*.png`) doğrulandı.
- **Raporlar (Lokal Word `.docx`):** `1_Gun`–`6_Gun_Calisma_Raporu.docx` (`Project_Report/`) ve `AI_Prompt_ve_Cikti_Arsivi.docx` (`AI_Documentation/`, `PRM-001`–`PRM-017`) günceldir (`.gitignore` gereği `.docx` dosyaları yerel olarak saklanır).
- **Sıradaki Aşama (7. Gün):** Windows (`.exe`) ve Android (`.apk` / `.aab`) derlemeleri, fiziksel Android cihaz testleri (dokunma, ses, Safe Area, titreşim) ve 8 bölümlü Final Raporu ([Final_Report_Outline.md](Project_Report/Final_Report_Outline.md)).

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
