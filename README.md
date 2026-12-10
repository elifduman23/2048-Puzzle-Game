<p align="center">
  <img src="Assets/Art/Store/FeatureGraphic_1024x500.png" alt="2048: Duman — Premium Number Puzzle" width="100%" />
</p>

<h1 align="center">2048: Duman</h1>

<p align="center">
  <strong>Unity 6 LTS ile Android ve Windows PC için geliştirilmiş, Premium Dark Theme tasarımlı 4×4 sayı birleştirme bulmaca oyunu</strong>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Unity-6000.0.63f1%20LTS-111827?style=for-the-badge&logo=unity" alt="Unity 6 LTS" />
  <img src="https://img.shields.io/badge/Platform-Android%20%7C%20Windows%20PC-2563EB?style=for-the-badge" alt="Platforms" />
  <img src="https://img.shields.io/badge/Otomatik%20Test-51%2F51%20GE%C3%87T%C4%B0-16A34A?style=for-the-badge" alt="51/51 Tests Passed" />
  <img src="https://img.shields.io/badge/Asset%20Store-0%20Haz%C4%B1r%20Asset-D4A017?style=for-the-badge" alt="Zero Asset Store" />
</p>

---

## Oyun Hakkında

**2048: Duman**, klasik 4×4 2048 bulmaca mekaniğini göz yormayan koyu antrasit tasarım, metalik gümüş marka kimliği, sıcak altın oyun içi vurgular, akıcı taş animasyonları ve yapay zekâ ile üretilmiş özgün ses/müzik atmosferiyle birleştirir. Proje boyunca **elle çizilmiş veya hazır Asset Store materyali kullanılmamış**, tüm geliştirme adımları tarihli olarak kanıtlarıyla belgelenmiştir.

### Öne Çıkan Özellikler
- **Orijinal 2048 Kuralları (`BoardModel.cs`):** 4×4 ızgara, %90 `2` / %10 `4` üretimi, tek hamlede taş başına en fazla bir birleşme, `2048` taşına ulaşınca **Victory (`DEVAM ET` sonsuz mod + `YENİ OYUN` + `ANA MENÜ`)** ve hamle kalmayınca **Game Over (`TEKRAR OYNA` + `ANA MENÜ`)**.
- **Çift Platform Kontrolleri (`InputHandler.cs`):** Windows PC'de **Ok Tuşları / WASD** + `Esc`; Android'de yüksek DPI uyumlu, butonlarla çakışmayan **4 yönlü dokunmatik kaydırma** ve donanım geri tuşu desteği.
- **Tam Ekran Akışı (Tek Sahne — `MainScene.unity`):** `Splash (2.4s + dokunarak geçme)` → `Ana Menü (OYNA / AYARLAR / ÇIKIŞ)` → `Oyun İçi` ↔ `Duraklatma (Time.timeScale = 0/1)` ↔ `Ayarlar`.
- **Akıcı Animasyonlar & Geri Bildirim:** 16 ön-tahsisli slotla sıfır GC maliyetli kayma/birleşme/spawn animasyon havuzu (`TileAnimationController`), buton ölçek tepkisi (`UIButtonFeedback`) ve 2048 zafer rozeti efekti (`VictoryCelebrationEffect`).
- **Özgün AI Ses ve Müzik Sistemi (`AudioFeedbackHook.cs`):** **ElevenLabs** ile üretilen 6 SFX + 1 adet 30 saniyelik döngüsel arka plan müziği, Pause sırasında `%40` ses kısma (ducking), Android APK için `CompressedInMemory` önyükleme ve açılıp kapatılabilen titreşim desteği.
- **Kalıcı Kayıt & Mobil Safe Area:** `PlayerPrefs` ile en yüksek skor ve ses/müzik/titreşim tercihleri cihazda kalıcı olarak saklanır; `SafeAreaController` çentikli Android ekranlarda sıfır taşma sağlar.

---

## Ekran Görüntüleri

### Açılış (Splash) ve Ana Menü
| Premium Splash Ekranı | Windows PC Ana Menü (`ÇIKIŞ` & Kalıcı Skor) |
| :---: | :---: |
| <img src="Evidence/Screenshots/Day6_Splash.png" alt="Splash Ekranı" width="440" /> | <img src="Evidence/Screenshots/Day7/Day7_Windows_MainMenu_Quit.png" alt="Windows Ana Menü" width="440" /> |

### Oyun İçi, Ayarlar, Duraklatma ve 2048 Zafer Ekranı (Windows PC)
| Oyun İçi (`1920×1080`) | Ayarlar (Ses, Müzik, Titreşim) |
| :---: | :---: |
| <img src="Evidence/Screenshots/Day7/Day7_Windows_Gameplay.png" alt="Oyun İçi" width="440" /> | <img src="Evidence/Screenshots/Day7/Day7_Windows_Settings.png" alt="Ayarlar" width="440" /> |

| Duraklatma (`DURAKLATILDI`) | 2048 Kazanma (`Victory`) |
| :---: | :---: |
| <img src="Evidence/Screenshots/Day7/Day7_Windows_Pause.png" alt="Duraklatma" width="440" /> | <img src="Evidence/Screenshots/Day4_Victory_1920x1080.png" alt="Victory 2048" width="440" /> |

### Gerçek Android Cihaz Doğrulaması (`2048_Duman_Test.apk` — IL2CPP ARM64)
| Gerçek Telefon — Ana Menü (`EN YÜKSEK SKOR: 1988`) | Gerçek Telefon — Oyun Sonu (`Skor: 1348` & `ANA MENÜ`) |
| :---: | :---: |
| <img src="Evidence/Screenshots/Day7/Day7_Android_RealPhone_MainMenu.png" alt="Android Ana Menü" width="260" /> | <img src="Evidence/Screenshots/Day7/Day7_Android_RealPhone_GameOver.png" alt="Android Game Over" width="260" /> |

---

## Kullanılan Yapay Zekâ Araçları ve Kaynak Şeffaflığı

Proje tek bir AI aracına bağlı kalınmadan çoklu AI iş akışıyla üretilmiş; tüm promptlar, ham çıktılar ve kod düzenlemeleri kanıtlarıyla arşivlenmiştir:

| AI Aracı / Kaynak | Kullanım Alanı | Kanıt Konumu |
| :--- | :--- | :--- |
| **Antigravity** (`Gemini 4 Neon` / `Claude Opus 5.5`) | 21 C# script (`6.809` satır), prosedürel 9-slice UI, `MainScene.unity`, `51/51` otomatik test, Win64 & Android derlemeleri | [AI_Code_Change_Log.md](AI_Documentation/AI_Code_Change_Log.md) (`CHG-001`–`CHG-009`) |
| **Google Gemini** | `2048: Duman` ana marka logosu (`2048×2048`) ve Google Play `1024×500` Feature Graphic | [Original_AI_Outputs/](Evidence/Original_AI_Outputs/), [Prompt_Archive.md](AI_Documentation/Prompt_Archive.md) (`PRM-017`, `PRM-018`) |
| **ElevenLabs** | 6 özgün SFX (`.opus` → `.wav`) + 1 adet `30.0s` döngüsel BGM | [Original_AI_Outputs/](Evidence/Original_AI_Outputs/), [Day5_ElevenLabs_Assets.png](Evidence/Screenshots/Day5_ElevenLabs_Assets.png), `PRM-014` |
| **ChatGPT** | Proje planlama, görev dağılımı, yapılandırılmış prompt tasarımı ve çapraz kalite denetimi | [AI_Tools_Inventory.md](AI_Documentation/AI_Tools_Inventory.md) (`TOOL-007`) |
| **Unity 6 Yerleşik Font** | `LegacyRuntime.ttf` (`Resources.GetBuiltinResource`, Asset Store / elle çizim değil) | [Asset_Generation_Log.md](AI_Documentation/Asset_Generation_Log.md) (`AST-008`) |

---

## Test ve Doğrulama Durumu

- **Otomatik Test Paketi:** Unity 6 batchmode üzerinde **`51/51` test (`T01`–`T51`)**, **`0` C# hatası**, **`0` uyarı** ve **`0` Missing Script** ile geçti → [Day7_Automated_Tests_51_51.txt](Evidence/Test_Evidence/Day7_Automated_Tests_51_51.txt)
- **Windows PC (`SCOPE-002`):** `Builds/Windows/2048_Duman.exe` gerçek PC'de tam ekran test edildi (`BestScore = 232` kalıcılığı, Ok/WASD, `ÇIKIŞ`, ses/müzik doğrulandı).
- **Android (`SCOPE-001`):** `com.elifduman.duman2048` (`IL2CPP`, `ARM64`, Min API 23 / Target API 36) gerçek Android telefonda test edildi (`Skor = 1348`, `En İyi = 1988`; gerçek cihaz testinde yakalanan dokunmatik ve BGM sorunları `CHG-008`, Game Over `ANA MENÜ` eksiği `CHG-009` ile giderildi).
- **Detaylı Test Sonuçları:** [Test_Results.md](Test_Reports/Test_Results.md)

---

## Kontroller

| Platform | Hareket | Duraklat / Geri | Çıkış |
| :--- | :--- | :--- | :--- |
| **Windows PC** | `Ok Tuşları` veya `W A S D` | `Esc` veya `DURAKLAT` butonu | Ana Menü → `ÇIKIŞ` |
| **Android** | 4 yöne parmak kaydırma (Swipe) | `DURAKLAT` veya Telefon Geri Tuşu | Ana Menü → `ÇIKIŞ` / Geri Tuşu |

---

## Proje Klasör Yapısı ve Dokümantasyon

- **Unity Kaynakları (`Assets/`):**
  - `Assets/Scenes/MainScene.unity` — Tek sahneli 5 ekran mimarisi (`Splash`, `Ana Menü`, `Ayarlar`, `Oyun`, `Pause`)
  - `Assets/Scripts/` — `Core/` (`BoardModel`, `GameController`, `GameFlowManager`, `GameSettings`), `UI/` (`BoardUIView`, `TileCellView`, `TileAnimationController`, `SplashUIView`, `MainMenuUIView`, `SettingsUIView`, `PauseUIView`, `SafeAreaController`, `UIThemePalette`, `TileVisualStyle`, `UIButtonFeedback`, `VictoryCelebrationEffect`), `Input/` (`InputHandler`), `Audio/` (`AudioFeedbackHook`), `Editor/` (`Game2048SceneBuilderAndTests`)
  - `Assets/Art/` — `Branding/` (`2048_Duman_Logo.png`), `Icons/` (512px & 432px Adaptive), `Store/` (`FeatureGraphic_1024x500.png`, `PlayStore_Icon_512x512.png`), 4 prosedürel 9-slice UI sprite
  - `Assets/Audio/` — `SFX/` (`6` `.wav`), `Music/` (`bgm_minimal_dark_loop.wav`)
- **Proje Dokümantasyonu (`Documentation/`):**
  - [Project_Overview.md](Documentation/Project_Overview.md) · [Project_Roadmap.md](Documentation/Project_Roadmap.md) · [Requirements_Checklist.md](Documentation/Requirements_Checklist.md) · [Technical_Decisions.md](Documentation/Technical_Decisions.md)
- **AI Belgelendirme (`AI_Documentation/`):**
  - [AI_Tools_Inventory.md](AI_Documentation/AI_Tools_Inventory.md) · [Prompt_Archive.md](AI_Documentation/Prompt_Archive.md) · [AI_Output_Registry.md](AI_Documentation/AI_Output_Registry.md) · [AI_Code_Change_Log.md](AI_Documentation/AI_Code_Change_Log.md) · [Asset_Generation_Log.md](AI_Documentation/Asset_Generation_Log.md)
- **Günlük Kayıtlar & Testler:**
  - [Daily_Logs/](Daily_Logs/) (`2026-12-01`, `02`, `05`, `06`) · [Test_Plan.md](Test_Reports/Test_Plan.md) · [Test_Results.md](Test_Reports/Test_Results.md) · [Final_Report_Outline.md](Project_Report/Final_Report_Outline.md)
- **Kanıtlar (`Evidence/`):**
  - [Screenshots/](Evidence/Screenshots/) (`37` gerçek görsel) · [Original_AI_Outputs/](Evidence/Original_AI_Outputs/) (`9` ham AI çıktısı) · [Test_Evidence/](Evidence/Test_Evidence/) (`51/51` test kanıtı)

> **Yerel Teslim Dosyaları Notu (`.gitignore`):** `Builds/` (`.exe`, `.apk`, `.aab`), `Project_Report/*.docx` (`1_Gun`–`7_Gun_Calisma_Raporu.docx`, `Final_Project_Report.docx`), `AI_Documentation/AI_Prompt_ve_Cikti_Arsivi.docx`, `Evidence/Intermediate_Versions/Backup_*/` ve `Keystore/` dosyaları bilinçli olarak `.gitignore` ile depo dışında tutulur; derlemeler ve Word raporları teslim paketinde ayrıca sunulur.
