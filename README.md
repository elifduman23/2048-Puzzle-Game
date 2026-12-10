<p align="center">
  <img src="Assets/Art/Store/FeatureGraphic_1024x500.png" alt="2048: Duman — Premium Number Puzzle" width="100%" />
</p>

<h1 align="center">2048: Duman</h1>

<p align="center">
  <strong>Unity 6 LTS ile Android ve Windows PC için geliştirilmiş, Premium Dark Theme tasarımlı, <code>3×3 / 4×4 / 5×5</code> destekli ve <code>GERİ AL</code> özellikli 2048 sayı birleştirme bulmaca oyunu</strong>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Unity-6000.0.63f1%20LTS-111827?style=for-the-badge&logo=unity" alt="Unity 6 LTS" />
  <img src="https://img.shields.io/badge/Platform-Android%20%7C%20Windows%20PC-2563EB?style=for-the-badge" alt="Platforms" />
  <img src="https://img.shields.io/badge/Tahta-3x3%20%7C%204x4%20%7C%205x5-374151?style=for-the-badge" alt="Board Sizes" />
  <img src="https://img.shields.io/badge/Otomatik%20Test-74%2F74%20GE%C3%87T%C4%B0-16A34A?style=for-the-badge" alt="74/74 Tests Passed" />
  <img src="https://img.shields.io/badge/Asset%20Store-0%20Haz%C4%B1r%20Asset-D4A017?style=for-the-badge" alt="Zero Asset Store" />
</p>

---

## Oyun Hakkında

**2048: Duman**, klasik 2048 bulmaca mekaniğini göz yormayan koyu antrasit tasarım, metalik gümüş marka kimliği, sıcak altın oyun içi vurgular, dinamik `3×3 / 4×4 / 5×5` tahta seçenekleri, 20 hamlelik `GERİ AL` (Undo) sistemi, akıcı taş animasyonları ve yapay zekâ ile üretilmiş özgün ses/müzik atmosferiyle birleştirir. Proje boyunca **elle çizilmiş veya hazır Asset Store materyali kullanılmamış**, tüm geliştirme adımları tarihli olarak kanıtlarıyla belgelenmiştir.

### Öne Çıkan Özellikler
- **Dinamik Tahta Boyutu (`3×3`, `4×4`, `5×5` — `CHG-011`):** Hem **Ana Menü** hem **Ayarlar** üzerinden tek dokunuşla seçilebilir; aktif oyun ortasında mevcut tahtayı sessizce silmez, yeni oyun başlangıcında uygulanır ve `PlayerPrefs` (`Puzzle2048_BoardSize`) ile hatırlanır.
- **20 Hamlelik `GERİ AL` (Undo) Sistemi (`CHG-010`):** Oyun üst başlığında `GERİ AL`, Oyun Bitti ekranında `SON HAMLEYİ GERİ AL` butonu bulunur. Yeni taş üretmeden tahta ve mevcut skoru geri alır; **kazanılmış `EN İYİ` (`BestScore`) rekorunu asla düşürmez**, geçersiz hamleleri geçmişe eklemez.
- **Orijinal 2048 Kuralları & Kesin Game Over Kontrolü (`BoardModel.cs` — `CHG-012`):** `%90` `2` / `%10` `4` taş üretimi, tek hamlede taş başına en fazla bir birleşme, `2048` taşına ulaşınca **Victory (`DEVAM ET` sonsuz mod + `YENİ OYUN` + `ANA MENÜ`)**. Game Over yalnızca **hem sıfır boş hücre hem sıfır eşit komşu (Sol/Sağ/Üst/Alt)** olduğunda ve tüm kayma/birleşme/spawn animasyonları bittikten sonra açılır.
- **Çift Platform Kontrolleri (`InputHandler.cs`):** Windows PC'de **Ok Tuşları / WASD** + `Esc`; Android'de yüksek DPI uyumlu, butonlarla çakışmayan **4 yönlü dokunmatik kaydırma** ve donanım geri tuşu desteği.
- **Tam Ekran Akışı (Tek Sahne — `MainScene.unity`):** `Splash (2.4s + dokunarak geçme)` → `Ana Menü (TAHTA BOYUTU / OYNA / AYARLAR / ÇIKIŞ)` → `Oyun İçi` ↔ `Duraklatma (Time.timeScale = 0/1)` ↔ `Ayarlar`.
- **Akıcı Animasyonlar & Geri Bildirim:** `25` ön-tahsisli hücre ve hayalet slotuyla sıfır GC maliyetli kayma/birleşme/spawn havuzu (`TileAnimationController`), buton ölçek tepkisi (`UIButtonFeedback`) ve 2048 zafer rozeti efekti (`VictoryCelebrationEffect`).
- **Özgün AI Ses ve Müzik Sistemi (`AudioFeedbackHook.cs`):** **ElevenLabs** ile üretilen `6` SFX + `1` adet `30.0s` döngüsel arka plan müziği, Pause sırasında `%40` ses kısma (ducking), Android APK için `CompressedInMemory` önyükleme ve açılıp kapatılabilen titreşim desteği.
- **Kalıcı Kayıt & Mobil Safe Area:** `PlayerPrefs` ile `EN İYİ` skor, ses/müzik/titreşim ve tahta boyutu tercihleri kalıcı saklanır; `SafeAreaController` çentikli Android ekranlarda sıfır taşma sağlar.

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

Proje tek bir AI aracına bağlı kalınmadan çoklu AI iş akışıyla üretilmiş; tüm promptlar (`PRM-001`–`PRM-019`), ham çıktılar (`OUT-001`–`OUT-075`) ve kod düzenlemeleri (`CHG-001`–`CHG-012`) kanıtlarıyla arşivlenmiştir:

| AI Aracı / Kaynak | Kullanım Alanı | Kanıt Konumu |
| :--- | :--- | :--- |
| **Antigravity** (`Gemini 4 Neon` / `Claude Opus 5.5`) | 21 C# script, dinamik `3×3/4×4/5×5` + 20 adım Undo + Game Over fix, prosedürel 9-slice UI, `MainScene.unity`, `74/74` otomatik test, Win64 & Android derlemeleri | [AI_Code_Change_Log.md](AI_Documentation/AI_Code_Change_Log.md) (`CHG-001`–`CHG-012`) |
| **Google Gemini** | `2048: Duman` ana marka logosu (`2048×2048`) ve Google Play `1024×500` Feature Graphic | [Original_AI_Outputs/](Evidence/Original_AI_Outputs/), [Prompt_Archive.md](AI_Documentation/Prompt_Archive.md) (`PRM-017`, `PRM-018`) |
| **ElevenLabs** | 6 özgün SFX (`.opus` → `.wav`) + 1 adet `30.0s` döngüsel BGM | [Original_AI_Outputs/](Evidence/Original_AI_Outputs/), [Day5_ElevenLabs_Assets.png](Evidence/Screenshots/Day5_ElevenLabs_Assets.png), `PRM-014` |
| **ChatGPT** | Proje planlama, görev dağılımı, yapılandırılmış prompt tasarımı ve çapraz kalite denetimi | [AI_Tools_Inventory.md](AI_Documentation/AI_Tools_Inventory.md) (`TOOL-007`) |
| **Unity 6 Yerleşik Font** | `LegacyRuntime.ttf` (`Resources.GetBuiltinResource`, Asset Store / elle çizim değil) | [Asset_Generation_Log.md](AI_Documentation/Asset_Generation_Log.md) (`AST-008`) |

---

## Test ve Doğrulama Durumu

- **Otomatik Test Paketi:** Unity 6 batchmode üzerinde **`74/74` test (`T01`–`T74`)**, **`0` C# hatası**, **`0` uyarı** ve **`0` Missing Script** ile geçti → [Day7_Automated_Tests_74_74.txt](Evidence/Test_Evidence/Day7_Automated_Tests_74_74.txt)
  - `T01`–`T51`: Temel 2048 mekanikleri, menüler, animasyonlar, 7/7 ses/müzik, Splash, Safe Area, çoklu çözünürlük, Android/Windows hazırlığı.
  - `T52`–`T59`: `GERİ AL` (Undo) pasif/aktif durumu, tahta & skor geri alma, `BestScore` koruması, 20 adımlık geçmiş, geçersiz hamle dışlama.
  - `T60`–`T67`: `3×3`, `4×4`, `5×5` dinamik ızgara, 4 yön kaydırma, birleştirme, spawn, Undo ve oyun ortasında silmeme koruması.
  - `T68`–`T74`: Boş hücre/komşu kontrolü, gerçek deadlock Game Over, Game Over sonrası Undo ve animasyon bitmeden erken Game Over engeli.
- **Windows PC (`SCOPE-002`):** `Builds/Windows/2048_Duman.exe` yeniden derlendi (`0` hata/uyarı). Önceki sürüm gerçek PC'de doğrulandı (`BestScore = 232`); yeni Undo/`3×3–5×5`/Game Over manuel testi için [MANUEL_TEST_REHBERI.md](MANUEL_TEST_REHBERI.md) hazırlandı.
- **Android (`SCOPE-001`):** `com.elifduman.duman2048` (`IL2CPP`, `ARM64`, Min API 23 / Target API 36) yeniden derlendi (`Builds/Android/2048_Duman_Test.apk`, `20.7 MB`, `0` hata/uyarı). Önceki sürüm gerçek telefonda doğrulandı (`Skor = 1348`, `En İyi = 1988`); Google Play Kapalı Test süreci yayında devam etmektedir.
- **Detaylı Test Kayıtları:** [Test_Plan.md](Test_Reports/Test_Plan.md) · [Test_Results.md](Test_Reports/Test_Results.md) · [MANUEL_TEST_REHBERI.md](MANUEL_TEST_REHBERI.md)

---

## Kontroller

| Platform | Hareket | Geri Al (Undo) | Duraklat / Geri | Çıkış |
| :--- | :--- | :--- | :--- | :--- |
| **Windows PC** | `Ok Tuşları` veya `W A S D` | `GERİ AL` butonu | `Esc` veya `DURAKLAT` | Ana Menü → `ÇIKIŞ` |
| **Android** | 4 yöne parmak kaydırma (Swipe) | `GERİ AL` butonu | `DURAKLAT` veya Geri Tuşu | Ana Menü → `ÇIKIŞ` / Geri Tuşu |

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
│   │   └── MainScene.unity                      # Tek sahneli 5 ekran mimarisi (Splash→Menü→Oyun→Pause→Ayarlar)
│   └── Scripts/
│       ├── Core/
│       │   ├── BoardModel.cs                    # Saf C# dinamik 3×3/4×4/5×5 mantığı, 20 adım Undo, 4-komşu Game Over
│       │   ├── GameController.cs                # Model–Input–UI–Audio koordinatörü ve kalıcı BestScore
│       │   ├── GameFlowManager.cs               # Ekran geçişleri, boyut tercihi, Esc/Geri tuşu, Time.timeScale
│       │   ├── GameSettings.cs                  # PlayerPrefs (Ses, Müzik, Titreşim, Tahta Boyutu)
│       │   ├── MoveDirection.cs                 # 4 yön enum tanımı
│       │   └── MoveResult.cs                    # Hamle sonucu ve TileTransition animasyon verisi
│       ├── UI/
│       │   ├── BoardUIView.cs                   # Dinamik GridLayoutGroup, GERİ AL, animasyon sonrası overlay açılışı
│       │   ├── TileCellView.cs                  # Hücre rengi, değer ve boyuta duyarlı yazı ölçekleme
│       │   ├── TileAnimationController.cs       # 25 slotlu kayma/birleşme/spawn havuzu ve OnAnimationCompleted
│       │   ├── SplashUIView.cs                  # 2.4s animasyonlu, dokunarak geçilebilen Splash ekranı
│       │   ├── MainMenuUIView.cs                # Ana Menü, 3×3/4×4/5×5 seçici, OYNA / AYARLAR / ÇIKIŞ
│       │   ├── SettingsUIView.cs                # Ses, Müzik, Titreşim ve Tahta Boyutu ayar ekranı
│       │   ├── PauseUIView.cs                   # Duraklatma ekranı (DEVAM ET / YENİDEN BAŞLAT / ANA MENÜ)
│       │   ├── SafeAreaController.cs            # Çentik (notch) ve alt gezinme çubuğu uyumluluğu
│       │   ├── UIThemePalette.cs                # Premium Dark Theme gümüş + sıcak altın renk paleti
│       │   ├── TileVisualStyle.cs               # 2–2048+ taş renk ve tipografi haritası
│       │   ├── UIButtonFeedback.cs              # Hover/basma buton ölçek tepkisi
│       │   └── VictoryCelebrationEffect.cs      # 2048 zafer rozeti ve hale efekti
│       ├── Input/
│       │   └── InputHandler.cs                  # PC Ok/WASD + Android etkileşimli-UI korumalı dokunmatik kaydırma
│       ├── Audio/
│       │   └── AudioFeedbackHook.cs             # 6 SFX + 1 BGM yönlendirme, anti-stacking ve %40 Pause ducking
│       └── Editor/
│           └── Game2048SceneBuilderAndTests.cs  # Sahne kurucu, 74 otomatik test (T01–T74) ve Win64/Android derleyicisi
├── AI_Documentation/
│   ├── AI_Tools_Inventory.md                    # Kullanılan tüm AI araçları ve tercih sebepleri (TOOL-001–009)
│   ├── Prompt_Archive.md                        # Tam prompt arşivi (PRM-001–PRM-019)
│   ├── AI_Output_Registry.md                    # Çıktı envanteri (OUT-001–OUT-075)
│   ├── AI_Code_Change_Log.md                    # AI kod düzeltmeleri ve kullanıcı geri bildirimleri (CHG-001–012)
│   └── Asset_Generation_Log.md                  # Görsel, ses, müzik ve font kaynak kayıtları (AST-001–008)
├── Documentation/
│   ├── Project_Overview.md                      # Proje özeti ve mimari kapsam
│   ├── Project_Roadmap.md                       # Faz ve görev yol haritası (TASK-001–021)
│   ├── Requirements_Checklist.md                # Zorunlu gereksinimler takip tablosu (REQ-001–021, SCOPE-001–002)
│   └── Technical_Decisions.md                   # Teknik kararlar günlüğü (TD-001–010)
├── Daily_Logs/
│   ├── 2026-12-01_Log.md                        # Tarihli günlük geliştirme kayıtları
│   ├── 2026-12-02_Log.md
│   ├── 2026-12-05_Log.md
│   ├── 2026-12-06_Log.md
│   └── Daily_Log_Template.md
├── Evidence/
│   ├── Original_AI_Outputs/                     # 9 ham AI çıktısı (7 ElevenLabs .opus + 2 Gemini .png)
│   ├── Screenshots/                             # 37 adet geliştirme, Unity Editor, Windows ve Android ekran görüntüsü
│   │   └── Day7/                                # Gerçek Windows .exe ve gerçek Android telefon ekran görüntüleri
│   ├── Test_Evidence/
│   │   ├── Day7_Automated_Tests_51_51.txt       # Önceki 51/51 otomatik test kanıtı
│   │   └── Day7_Automated_Tests_74_74.txt       # Güncel 74/74 otomatik test kanıtı
│   └── Intermediate_Versions/                   # Ara sürüm/yedek klasörü (yerel Backup_* .gitignore ile korunur)
├── Project_Report/
│   └── Final_Report_Outline.md                  # Final raporu bölüm yapısı (Word raporları yerelde tutulur)
├── Test_Reports/
│   ├── Test_Plan.md                             # Test senaryo planı
│   └── Test_Results.md                          # Test yürütme sonuçları
├── Packages/ & ProjectSettings/                 # Unity 6 paket listesi ve proje ayarları
├── MANUEL_TEST_REHBERI.md                       # Windows PC ve Android adım adım manuel test rehberi
├── README.md                                    # Proje vitrini ve dokümantasyon rehberi
└── .gitignore                                   # Unity önbellekleri, derlemeler, Word raporları ve Keystore koruması
```

### Hızlı Dokümantasyon Bağlantıları
- **Proje Yönetimi:** [Project_Overview.md](Documentation/Project_Overview.md) · [Project_Roadmap.md](Documentation/Project_Roadmap.md) · [Requirements_Checklist.md](Documentation/Requirements_Checklist.md) · [Technical_Decisions.md](Documentation/Technical_Decisions.md)
- **AI Kanıtları:** [AI_Tools_Inventory.md](AI_Documentation/AI_Tools_Inventory.md) · [Prompt_Archive.md](AI_Documentation/Prompt_Archive.md) · [AI_Output_Registry.md](AI_Documentation/AI_Output_Registry.md) · [AI_Code_Change_Log.md](AI_Documentation/AI_Code_Change_Log.md) · [Asset_Generation_Log.md](AI_Documentation/Asset_Generation_Log.md)
- **Test & Rehber:** [MANUEL_TEST_REHBERI.md](MANUEL_TEST_REHBERI.md) · [Test_Plan.md](Test_Reports/Test_Plan.md) · [Test_Results.md](Test_Reports/Test_Results.md) · [Day7_Automated_Tests_74_74.txt](Evidence/Test_Evidence/Day7_Automated_Tests_74_74.txt)

> **Yerel Teslim Dosyaları Notu (`.gitignore`):** Derlemeler (`Builds/Windows/2048_Duman.exe`, `Builds/Android/2048_Duman_Test.apk`, `2048_Duman_Release.aab`), 3 günlük birleştirilmiş Word raporları (`Project_Report/1_Gun_Calisma_Raporu.docx`, `2_Gun_Calisma_Raporu.docx`, `3_Gun_Calisma_Raporu.docx`, `Final_Project_Report.docx`), `AI_Documentation/AI_Prompt_ve_Cikti_Arsivi.docx`, yerel yedekler (`Evidence/Intermediate_Versions/Backup_*/`) ve imzalama anahtarları (`Keystore/`) bilinçli olarak `.gitignore` ile depo dışında tutulur; derlemeler ve Word raporları teslim paketinde ayrıca sunulur.
