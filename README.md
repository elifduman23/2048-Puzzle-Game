<p align="center">
  <img src="Assets/Art/Store/FeatureGraphic_1024x500.png" alt="2048: Duman — Premium Number Puzzle" width="100%" />
</p>

<h1 align="center">2048: Duman</h1>

<p align="center">
  <strong>Unity 6 LTS ile Android ve Windows PC için geliştirilmiş; <code>3×3 / 4×4 / 5×5</code> tahta boyutlu, tek hamlelik <code>GERİ AL</code> özellikli, canlı Türkçe / İngilizce dil destekli, 4 Google Gemini arka plan temalı ve 60–120 FPS akıcı 2048 bulmaca oyunu</strong>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Unity-6000.0.63f1%20LTS-111827?style=for-the-badge&logo=unity" alt="Unity 6 LTS" />
  <img src="https://img.shields.io/badge/Platform-Android%20%7C%20Windows%20PC-2563EB?style=for-the-badge" alt="Platforms" />
  <img src="https://img.shields.io/badge/Tahta-3x3%20%7C%204x4%20%7C%205x5-374151?style=for-the-badge" alt="Board Sizes" />
  <img src="https://img.shields.io/badge/Dil-TR%20%7C%20EN-6366F1?style=for-the-badge" alt="TR and EN" />
  <img src="https://img.shields.io/badge/Otomatik%20Test-88%2F88%20GE%C3%87T%C4%B0-16A34A?style=for-the-badge" alt="88/88 Tests Passed" />
  <img src="https://img.shields.io/badge/Asset%20Store-0%20Haz%C4%B1r%20Asset-D4A017?style=for-the-badge" alt="Zero Asset Store" />
</p>

---

## Oyun Hakkında

**2048: Duman (`v1.1`)**, klasik 2048 bulmaca mekaniğini göz yormayan Premium Dark Theme tasarım, metalik gümüş marka kimliği, sıcak altın vurgular, dinamik `3×3 / 4×4 / 5×5` tahta seçenekleri, her hamlede 1 kez kullanılabilen `GERİ AL` (Undo) sistemi, canlı Türkçe / İngilizce dil desteği, Google Gemini ile üretilmiş 4 özgün arka plan teması, 60–120 FPS performans optimizasyonu ve ElevenLabs ile üretilmiş özgün ses/müzik atmosferiyle birleştirir. Proje boyunca **hazır Asset Store materyali kullanılmamış**, tüm geliştirme adımları tarihli olarak kanıtlarıyla belgelenmiştir.

### Öne Çıkan Özellikler
- **Dinamik Tahta Boyutu (`3×3`, `4×4`, `5×5` — `CHG-011`):** Hem **Ana Menü** hem **Ayarlar** üzerinden tek dokunuşla seçilebilir; aktif oyun ortasında mevcut tahtayı sessizce silmez, yeni oyun başlangıcında uygulanır ve `PlayerPrefs` (`Puzzle2048_BoardSize`) ile hatırlanır.
- **Her Hamlede 1 Kez `GERİ AL` (Undo) Sistemi (`CHG-010`, `CHG-016`):** Oyun üst başlığında `GERİ AL`, Oyun Bitti ekranında `SON HAMLEYİ GERİ AL` butonu bulunur. Her geçerli hamleden sonra 1 kez geri alma yapılabilir (üst üste iki kez geri alınamaz, yeni hamlede tekrar aktifleşir). Yeni taş üretmeden tahta ve mevcut skoru geri alır; **kazanılmış `EN İYİ` (`BestScore`) rekorunu asla düşürmez**, geçersiz hamleleri kaydetmez.
- **Canlı Türkçe / İngilizce Dil Desteği (`LocalizationManager.cs` — `CHG-013`):** 64 anahtarlı merkezi çeviri sistemi Ayarlar'dan (`DİL / LANGUAGE`) seçilir, oyun yeniden başlatılmadan tüm ekranlarda anında uygulanır ve `PlayerPrefs` (`Puzzle2048_Language`, varsayılan Türkçe) ile kalıcı saklanır.
- **4 Google Gemini Arka Plan Teması (`ThemeManager.cs` — `CHG-014`):** `Duman`, `Midnight Blue`, `Emerald Forest` ve `Crimson Night` temaları 2×2 önizlemeli `TEMALAR` ekranından (Ayarlar veya Pause içinden) aktif oyunu/skoru sıfırlamadan canlı değiştirilebilir ve `PlayerPrefs` (`Puzzle2048_Theme`) ile korunur.
- **60–120 FPS Mobil Performans & 18 ms Android Haptic (`CHG-017`):** Ekran yenileme hızına uyumlu 60–120 FPS (`vSyncCount = 0`), hamle sırasında ana thread'i bloklamayan `BestScore` kaydı (`FlushBestScoreToDisk()`), izole `SlideLayer` alt Canvas'ı, sıfır-GC hamle/dokunuş tamponları ve Android API 26+ cihazlarda kısa `18 ms` dokunsal titreşim.
- **Orijinal 2048 Kuralları & Kesin Game Over Kontrolü (`BoardModel.cs` — `CHG-012`):** `%90` `2` / `%10` `4` taş üretimi, tek hamlede taş başına en fazla bir birleşme, `2048` taşına ulaşınca **Victory (`DEVAM ET` sonsuz mod + `YENİ OYUN` + `ANA MENÜ`)**. Game Over yalnızca **hem sıfır boş hücre hem sıfır eşit komşu (Sol/Sağ/Üst/Alt)** olduğunda ve tüm kayma/birleşme/spawn animasyonları bittikten sonra açılır.
- **Çift Platform Kontrolleri & Safe Area (`InputHandler.cs`, `SafeAreaController.cs`):** Windows PC'de **Ok Tuşları / WASD** + `Esc`; Android'de DPI uyumlu, butonlarla çakışmayan **4 yönlü dokunmatik kaydırma**, donanım geri tuşu ve çentik (notch) uyumluluğu.
- **Özgün AI Ses ve Müzik Sistemi (`AudioFeedbackHook.cs`):** **ElevenLabs** ile üretilen `6` SFX + `1` adet `30.0s` döngüsel arka plan müziği, Pause sırasında `%40` ses kısma (ducking) ve Android APK için `CompressedInMemory` önyükleme.

---

## Ekran Görüntüleri

### 4 Google Gemini Arka Plan Teması (Oyun İçi)
| Duman (Varsayılan) | Midnight Blue | Emerald Forest | Crimson Night |
| :---: | :---: | :---: | :---: |
| <img src="Evidence/Screenshots/Day3_LangTheme/06_Theme_Duman.png" alt="Duman Teması" width="210" /> | <img src="Evidence/Screenshots/Day3_LangTheme/07_Theme_MidnightBlue.png" alt="Midnight Blue Teması" width="210" /> | <img src="Evidence/Screenshots/Day3_LangTheme/08_Theme_EmeraldForest.png" alt="Emerald Forest Teması" width="210" /> | <img src="Evidence/Screenshots/Day3_LangTheme/09_Theme_CrimsonNight.png" alt="Crimson Night Teması" width="210" /> |

### Dil Desteği (TR / EN) ve Tema Seçim Ekranı
| Ayarlar (Türkçe) | Settings (English) | Tema Seçim Ekranı (2×2) | English Gameplay |
| :---: | :---: | :---: | :---: |
| <img src="Evidence/Screenshots/Day3_LangTheme/01_Settings_TR.png" alt="Türkçe Ayarlar" width="210" /> | <img src="Evidence/Screenshots/Day3_LangTheme/02_Settings_EN.png" alt="İngilizce Ayarlar" width="210" /> | <img src="Evidence/Screenshots/Day3_LangTheme/05_ThemeSelection.png" alt="Tema Seçimi" width="210" /> | <img src="Evidence/Screenshots/Day3_LangTheme/04_Gameplay_EN.png" alt="İngilizce Oyun Ekranı" width="210" /> |

### Açılış (Splash), Duraklatma, 2048 Zafer ve Gerçek Android Cihaz
| Premium Splash Ekranı | 2048 Kazanma (`Victory`) | Gerçek Telefon — Ana Menü | Gerçek Telefon — Game Over |
| :---: | :---: | :---: | :---: |
| <img src="Evidence/Screenshots/Day6_Splash.png" alt="Splash Ekranı" width="240" /> | <img src="Evidence/Screenshots/Day4_Victory_1920x1080.png" alt="Victory 2048" width="240" /> | <img src="Evidence/Screenshots/Day7/Day7_Android_RealPhone_MainMenu.png" alt="Android Ana Menü" width="180" /> | <img src="Evidence/Screenshots/Day7/Day7_Android_RealPhone_GameOver.png" alt="Android Game Over" width="180" /> |

---

## Kullanılan Yapay Zekâ Araçları ve Kaynak Şeffaflığı

Proje çoklu AI iş akışıyla üretilmiş; tüm promptlar (`PRM-001`–`PRM-028`), ham çıktılar (`OUT-001`–`OUT-079`) ve kod düzenlemeleri (`CHG-001`–`CHG-017`) kanıtlarıyla arşivlenmiştir:

| AI Aracı / Kaynak | Kullanım Alanı | Kanıt Konumu |
| :--- | :--- | :--- |
| **Antigravity** (`Gemini 4 Neon` / `Claude Opus 5.5`) | 27 C# script, dinamik `3×3/4×4/5×5`, tek hamle Undo, TR/EN Localization, 4 Tema mimarisi, 60–120 FPS & 18 ms haptic optimizasyonu, `MainScene.unity`, `88/88` otomatik test, Win64 & Android derlemeleri | [AI_Code_Change_Log.md](AI_Documentation/AI_Code_Change_Log.md) (`CHG-001`–`CHG-017`) |
| **Google Gemini** | `2048: Duman` marka logosu (`2048×2048`), Google Play `1024×500` Feature Graphic ve 4 özgün 9:16 tema arka plan görseli (`1530×2720` → `1080×1920`) | [Original_AI_Outputs/](Evidence/Original_AI_Outputs/), [Prompt_Archive.md](AI_Documentation/Prompt_Archive.md) (`PRM-017`, `PRM-018`, `PRM-021`–`PRM-024`) |
| **ElevenLabs** | 6 özgün SFX (`.opus` → `.wav`) + 1 adet `30.0s` döngüsel BGM | [Original_AI_Outputs/](Evidence/Original_AI_Outputs/), [Day5_ElevenLabs_Assets.png](Evidence/Screenshots/Day5_ElevenLabs_Assets.png), `PRM-014` |
| **ChatGPT** | Proje planlama, görev dağılımı, yapılandırılmış prompt tasarımı ve çapraz kalite denetimi | [AI_Tools_Inventory.md](AI_Documentation/AI_Tools_Inventory.md) (`TOOL-007`) |
| **Unity 6 Yerleşik Font** | `LegacyRuntime.ttf` (`Resources.GetBuiltinResource`, Türkçe/İngilizce glif uyumlu, Asset Store dışı) | [Asset_Generation_Log.md](AI_Documentation/Asset_Generation_Log.md) (`AST-008`) |

---

## Test ve Doğrulama Durumu

- **Otomatik Test Paketi:** Unity 6 batchmode üzerinde **`88/88` test (`T01`–`T88`)**, **`0` C# hatası**, **`0` uyarı** ve **`0` Missing Script** ile geçti → [Day3_Perf_Tests_88_88.txt](Evidence/Test_Evidence/Day3_Perf_Tests_88_88.txt)
  - `T01`–`T51`: Temel 2048 mekanikleri, menüler, animasyonlar, 7/7 ses/müzik, Splash, Safe Area, çoklu çözünürlük, Android/Windows hazırlığı.
  - `T52`–`T59`: Her hamlede 1 kez `GERİ AL` (Undo), ardışık ikinci geri almaya izin vermeme, tahta & skor geri alma, `BestScore` koruması, geçersiz hamle dışlama.
  - `T60`–`T67`: `3×3`, `4×4`, `5×5` dinamik ızgara, 4 yön kaydırma, birleştirme, spawn, Undo ve oyun ortasında silmeme koruması.
  - `T68`–`T74`: Boş hücre/komşu kontrolü, gerçek deadlock Game Over, Game Over sonrası Undo ve animasyon bitmeden erken Game Over engeli.
  - `T75`–`T86`: TR/EN 64 anahtar eşliği, anlık dil değişimi, 4 Google Gemini teması, kalıcılık, bağımsızlık ve 9 gerçek Unity ekran görüntüsü.
  - `T87`–`T88`: 60–120 FPS + `vSyncCount=0`, izole `SlideLayer` alt Canvas, bloklamayan `BestScore` kaydı + `FlushBestScoreToDisk` ve haptic bekleme süresi.
- **Windows PC (`SCOPE-002`):** `Builds/Windows/2048_Duman.exe` (`v1.1`, `0` hata, `0` uyarı) güncel olarak derlendi ve kullanıcı tarafından test edildi.
- **Android (`SCOPE-001`):** `com.elifduman.duman2048` (`v1.1`, `versionCode: 2`, `IL2CPP`, `ARM64`, Min API 23 / Target API 36) Release imzalı AAB (`Builds/Android/2048_Duman_Release.aab`) ve güncel test APK (`Builds/Android/2048_Duman_Test_v2.apk`) `0` hata / `0` uyarı ile üretildi; Google Play Kapalı Test kanalına `1.1 (2)` güncellemesi gönderildi.
- **Detaylı Test Kayıtları:** [Test_Plan.md](Test_Reports/Test_Plan.md) · [Test_Results.md](Test_Reports/Test_Results.md) · [Windows_Android_Manual_Test_Checklist.md](Evidence/Manual_Test/Windows_Android_Manual_Test_Checklist.md)

---

## Kontroller

| Platform | Hareket | Geri Al (Undo) | Duraklat / Geri | Çıkış |
| :--- | :--- | :--- | :--- | :--- |
| **Windows PC** | `Ok Tuşları` veya `W A S D` | `GERİ AL` (her hamlede 1 kez) | `Esc` veya `DURAKLAT` | Ana Menü → `ÇIKIŞ` |
| **Android** | 4 yöne parmak kaydırma (Swipe) | `GERİ AL` (her hamlede 1 kez) | `DURAKLAT` veya Geri Tuşu | Ana Menü → `ÇIKIŞ` / Geri Tuşu |

---

## Proje Dosya Şeması

```text
2048-Puzzle-Game/
├── Assets/
│   ├── Art/
│   │   ├── Branding/
│   │   │   └── 2048_Duman_Logo.png              # Google Gemini ana marka logosu (2048×2048)
│   │   ├── Icons/
│   │   │   ├── AppIcon_2048_Duman_512.png       # Legacy/Round uygulama ikonu (512×512)
│   │   │   ├── Adaptive_Foreground_432.png      # Android Adaptive Icon ön katman
│   │   │   └── Adaptive_Background_432.png      # Android Adaptive Icon arka katman
│   │   ├── Store/
│   │   │   ├── FeatureGraphic_1024x500.png      # Google Play tanıtım görseli (1024×500)
│   │   │   └── PlayStore_Icon_512x512.png       # Google Play mağaza simgesi (512×512)
│   │   ├── Themes/                              # Google Gemini 4 özgün 9:16 tema arka planı (1080×1920)
│   │   │   ├── Theme_Duman_Bg.png
│   │   │   ├── Theme_MidnightBlue_Bg.png
│   │   │   ├── Theme_EmeraldForest_Bg.png
│   │   │   └── Theme_CrimsonNight_Bg.png
│   │   └── UI_Rounded*.png                      # 4 adet prosedürel 9-slice UI sprite
│   ├── Audio/
│   │   ├── Music/
│   │   │   └── bgm_minimal_dark_loop.wav        # ElevenLabs 30s arka plan müziği (CompressedInMemory)
│   │   └── SFX/                                 # ElevenLabs 6 adet ses efekti (.wav)
│   │       ├── sfx_button_click.wav
│   │       ├── sfx_tile_move.wav
│   │       ├── sfx_tile_merge.wav
│   │       ├── sfx_tile_spawn.wav
│   │       ├── sfx_victory.wav
│   │       └── sfx_game_over.wav
│   ├── Scenes/
│   │   └── MainScene.unity                      # Tek sahneli 6 ekran mimarisi (Splash→Menü→Oyun→Pause→Ayarlar→Temalar)
│   └── Scripts/
│       ├── Core/
│       │   ├── AppLanguage.cs                   # Dil enum tanımı (Turkish, English)
│       │   ├── BoardModel.cs                    # Saf C# dinamik 3×3/4×4/5×5 mantığı, 1-hamle Undo, 4-komşu Game Over
│       │   ├── GameController.cs                # Model–Input–UI–Audio koordinatörü, bloklamayan BestScore + FlushBestScoreToDisk
│       │   ├── GameFlowManager.cs               # Ekran geçişleri, 60–120 FPS yapılandırması, Esc/Geri tuşu, Time.timeScale
│       │   ├── GameSettings.cs                  # PlayerPrefs (Ses, Müzik, Titreşim, Tahta Boyutu, Dil, Tema)
│       │   ├── GameThemeId.cs                   # Tema enum tanımı (Duman, MidnightBlue, EmeraldForest, CrimsonNight)
│       │   ├── LocalizationManager.cs           # 64 anahtarlı merkezi canlı TR/EN çeviri motoru
│       │   ├── MoveDirection.cs                 # 4 yön enum tanımı
│       │   └── MoveResult.cs                    # Hamle sonucu ve TileTransition animasyon verisi
│       ├── UI/
│       │   ├── BoardUIView.cs                   # Dinamik GridLayoutGroup, GERİ AL, animasyon sonrası overlay açılışı
│       │   ├── TileCellView.cs                  # Hücre rengi, değer ve boyuta duyarlı yazı ölçekleme
│       │   ├── TileAnimationController.cs       # İzole alt-Canvas'lı 25 slotlu sıfır-GC kayma/birleşme/spawn havuzu
│       │   ├── ThemeDefinition.cs               # Tema görsel/vurgu tanımı
│       │   ├── ThemeManager.cs                  # Canlı oyun içi tema uygulama ve arka plan yöneticisi
│       │   ├── ThemeSelectionUIView.cs          # 2×2 önizlemeli altın vurgulu tema seçim ekranı
│       │   ├── SplashUIView.cs                  # 2.4s animasyonlu, dokunarak geçilebilen Splash ekranı
│       │   ├── MainMenuUIView.cs                # Ana Menü, 3×3/4×4/5×5 seçici, OYNA / AYARLAR / ÇIKIŞ
│       │   ├── SettingsUIView.cs                # Ses, Müzik, Titreşim, Tahta Boyutu, Dil ve Temalar ekranı
│       │   ├── PauseUIView.cs                   # Duraklatma ekranı (DEVAM ET / TEMALAR / YENİDEN BAŞLAT / ANA MENÜ)
│       │   ├── SafeAreaController.cs            # Çentik (notch) ve alt gezinme çubuğu uyumluluğu
│       │   ├── UIThemePalette.cs                # Premium Dark Theme gümüş + sıcak altın renk paleti
│       │   ├── TileVisualStyle.cs               # 2–2048+ taş renk ve tipografi haritası
│       │   ├── UIButtonFeedback.cs              # Hover/basma buton ölçek tepkisi
│       │   └── VictoryCelebrationEffect.cs      # 2048 zafer rozeti ve hale efekti
│       ├── Input/
│       │   └── InputHandler.cs                  # PC Ok/WASD + Android sıfır-GC etkileşimli-UI korumalı dokunmatik kaydırma
│       ├── Audio/
│       │   └── AudioFeedbackHook.cs             # 6 SFX + 1 BGM, %40 Pause ducking ve 18 ms kısa Android haptic
│       └── Editor/
│           └── Game2048SceneBuilderAndTests.cs  # Sahne kurucu, 88 otomatik test (T01–T88) ve Win64/Android derleyicisi
├── AI_Documentation/
│   ├── AI_Tools_Inventory.md                    # Kullanılan tüm AI araçları ve tercih sebepleri (TOOL-001–009)
│   ├── Prompt_Archive.md                        # Tam prompt arşivi (PRM-001–PRM-028)
│   ├── AI_Output_Registry.md                    # Çıktı envanteri (OUT-001–OUT-079)
│   ├── AI_Code_Change_Log.md                    # AI kod düzeltmeleri ve kullanıcı geri bildirimleri (CHG-001–017)
│   └── Asset_Generation_Log.md                  # Görsel, ses, müzik ve font kaynak kayıtları (AST-001–012)
├── Documentation/
│   ├── Project_Overview.md                      # Proje özeti ve mimari kapsam
│   ├── Project_Roadmap.md                       # Faz ve görev yol haritası (TASK-001–021)
│   ├── Requirements_Checklist.md                # Zorunlu gereksinimler takip tablosu (REQ-001–021, SCOPE-001–002)
│   └── Technical_Decisions.md                   # Teknik kararlar günlüğü (TD-001–010)
├── Daily_Logs/
│   ├── 2026-12-01_Log.md                        # Tarihli günlük geliştirme kayıtları
│   ├── 2026-12-02_Log.md
│   ├── 2026-12-05_Log.md
│   └── 2026-12-06_Log.md
├── Evidence/
│   ├── Original_AI_Outputs/                     # 13 ham AI çıktısı (7 ElevenLabs .opus + 6 Gemini .png)
│   ├── Screenshots/                             # 46 adet geliştirme, Unity Editor, Windows, Android ve Tema/Dil ekran görüntüsü
│   │   ├── Day3_LangTheme/                      # 9 adet TR/EN dil ve 4 Gemini tema ekran görüntüsü
│   │   └── Day7/                                # Gerçek Windows .exe ve gerçek Android telefon ekran görüntüleri
│   ├── Test_Evidence/
│   │   ├── Day7_Automated_Tests_51_51.txt       # 51/51 otomatik test kanıtı
│   │   ├── Day7_Automated_Tests_74_74.txt       # 74/74 otomatik test kanıtı
│   │   ├── Day3_LangTheme_Tests_86_86.txt       # 86/86 otomatik test kanıtı
│   │   └── Day3_Perf_Tests_88_88.txt            # Güncel 88/88 otomatik test kanıtı
│   ├── Manual_Test/
│   │   └── Windows_Android_Manual_Test_Checklist.md  # 18 maddelik Windows & Android kontrol listesi + geçiş planı
│   └── Intermediate_Versions/                   # Ara sürüm/yedek klasörü (yerel Backup_* .gitignore ile korunur)
├── Test_Reports/
│   ├── Test_Plan.md                             # Test senaryo planı
│   └── Test_Results.md                          # Test yürütme sonuçları
├── Packages/ & ProjectSettings/                 # Unity 6 paket listesi ve proje ayarları
├── README.md                                    # Proje vitrini ve dokümantasyon rehberi
└── .gitignore                                   # Unity önbellekleri, derlemeler, Word raporları ve Keystore koruması
```

### Hızlı Dokümantasyon Bağlantıları
- **Proje Yönetimi:** [Project_Overview.md](Documentation/Project_Overview.md) · [Project_Roadmap.md](Documentation/Project_Roadmap.md) · [Requirements_Checklist.md](Documentation/Requirements_Checklist.md) · [Technical_Decisions.md](Documentation/Technical_Decisions.md)
- **AI Kanıtları:** [AI_Tools_Inventory.md](AI_Documentation/AI_Tools_Inventory.md) · [Prompt_Archive.md](AI_Documentation/Prompt_Archive.md) · [AI_Output_Registry.md](AI_Documentation/AI_Output_Registry.md) · [AI_Code_Change_Log.md](AI_Documentation/AI_Code_Change_Log.md) · [Asset_Generation_Log.md](AI_Documentation/Asset_Generation_Log.md)
- **Test & Kanıtlar:** [Windows_Android_Manual_Test_Checklist.md](Evidence/Manual_Test/Windows_Android_Manual_Test_Checklist.md) · [Test_Plan.md](Test_Reports/Test_Plan.md) · [Test_Results.md](Test_Reports/Test_Results.md) · [Day3_Perf_Tests_88_88.txt](Evidence/Test_Evidence/Day3_Perf_Tests_88_88.txt)

> **Yerel Teslim Dosyaları Notu (`.gitignore`):** Derlemeler (`Builds/Windows/2048_Duman.exe`, `Builds/Android/2048_Duman_Test.apk`, `2048_Duman_Test_v2.apk`, `2048_Duman_Release.aab`), 3 günlük birleştirilmiş Word raporları (`Project_Report/1_Gun_Calisma_Raporu.docx`, `2_Gun_Calisma_Raporu.docx`, `3_Gun_Calisma_Raporu.docx`, `Final_Project_Report.docx`), `AI_Documentation/AI_Prompt_ve_Cikti_Arsivi.docx`, yerel yedekler (`Evidence/Intermediate_Versions/Backup_*/`) ve imzalama anahtarları (`Keystore/`) bilinçli olarak `.gitignore` ile depo dışında tutulur; derlemeler ve Word raporları teslim paketinde ayrıca sunulur.
