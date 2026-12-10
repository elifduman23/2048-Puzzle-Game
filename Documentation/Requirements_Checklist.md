# Gereksinim Kontrol Listesi (Requirements Checklist)

Bu tablo, **2048-Puzzle-Game** projesinin tüm temel gereksinimlerini ve hedef platform kapsamını benzersiz ID'ler, durumlar ve kanıt yollarıyla takip eder.

**Durum Değerleri:**
- `Başlanmadı`
- `Devam Ediyor`
- `Karar Bekliyor`
- `Tamamlandı` (Yalnızca ilgili kanıt dosyası oluşturulduktan ve doğrulandıktan sonra işaretlenebilir)

---

## 1. Süreç, AI Kullanımı ve Belgelendirme Gereksinimleri

| ID | Gereksinim Açıklaması | Zorunluluk | Durum | Kanıt Dosyası / Klasörü | Notlar |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `REQ-001` | Her geliştirme adımı tarihli kaydedilmeli. | Zorunlu | `Tamamlandı` | `Daily_Logs/`, `Project_Report/1_Gun`–`7_Gun_Calisma_Raporu.docx` | 1–7. gün tüm adımlar tarihli kayıt ve raporlarla belgelendi. |
| `REQ-002` | Kullanılan tüm AI araçları belgelenmeli (tercih sebepleriyle birlikte). | Zorunlu | `Tamamlandı` | `AI_Documentation/AI_Tools_Inventory.md` | Antigravity, Gemini 4 Neon, Claude Opus 5.5, ChatGPT, Google Gemini (Logo + Feature Graphic), ElevenLabs (6 SFX + 1 BGM) gerekçeleriyle kayıtlı (`TOOL-001`–`TOOL-009`). |
| `REQ-003` | Kullanılan tüm AI promptları belgelenmeli ve saklanmalı. | Zorunlu | `Tamamlandı` | `AI_Documentation/Prompt_Archive.md`, `AI_Documentation/AI_Prompt_ve_Cikti_Arsivi.docx` | `PRM-001`–`PRM-019` eksiksiz kayıtlı; 3 harici ön talep açıkça işaretlendi. |
| `REQ-004` | Tüm AI çıktıları (orijinal çıktılar dahil) belgelenmeli ve saklanmalı. | Zorunlu | `Tamamlandı` | `AI_Documentation/AI_Output_Registry.md`, `Evidence/Original_AI_Outputs/` | `OUT-001`–`OUT-075` kayıtlı; 7 ham ElevenLabs `.opus`, `Gemini_2048_Duman_Logo.png` ve `Gemini_FeatureGraphic_Original.png` saklı. |
| `REQ-005` | AI çıktılarında ve kodlarında yapılan tüm düzenlemeler kanıtlarıyla belgelenmeli ve saklanmalı. | Zorunlu | `Tamamlandı` | `AI_Documentation/AI_Code_Change_Log.md`, `Evidence/Intermediate_Versions/` | `CHG-001`–`CHG-012` (gerçek Windows + Android düzeltmeleri ve 7. gün final Undo/boyut/Game Over iyileştirmeleri dahil) kanıtlarıyla kayıtlı. |
| `REQ-006` | Proje parçaları mümkün olduğunca AI ile üretilmeli. | Zorunlu | `Tamamlandı` | `AI_Documentation/Asset_Generation_Log.md`, `AI_Documentation/AI_Output_Registry.md` | Kod, UI, Gemini logo & Feature Graphic ve ElevenLabs 6 SFX + 1 BGM AI ile üretildi. |
| `REQ-007` | Elle çizilmiş veya hazır asset mağazasından indirilmiş materyal kullanılmamalı. | Zorunlu | `Tamamlandı` | `AI_Documentation/Asset_Generation_Log.md`, `Evidence/Original_AI_Outputs/` | Sıfır Unity Asset Store / elle çizim; tüm assetler AI kaynaklı. |
| `REQ-008` | AI çıktılarının doğruluğundan geliştirici sorumludur (kontrol ve doğrulama yapılmalı). | Zorunlu | `Tamamlandı` *(7. gün final özellikleri için manuel test `MANUEL_TEST_REHBERI.md` ile kullanıcıda)* | `AI_Documentation/AI_Code_Change_Log.md`, `Evidence/Test_Evidence/Day7_Automated_Tests_74_74.txt`, `Project_Report/Final_Project_Report.docx` | `74/74` Unity otomatik testi (`T01`–`T74`, `0` hata/uyarı) geçti; önceki sürüm PC + Android'de doğrulandı; yeni `GERİ AL`, `3×3/4×4/5×5` ve erken Game Over düzeltmesi için manuel kullanıcı doğrulaması bekleniyor. |

---

## 2. Oyun, Arayüz, Ses ve Motor Gereksinimleri

| ID | Gereksinim Açıklaması | Zorunluluk | Durum | Kanıt Dosyası / Klasörü | Notlar |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `REQ-009` | Splash ekranı bulunmalı. | Zorunlu | `Tamamlandı` | `Assets/Scripts/UI/SplashUIView.cs`, `Evidence/Screenshots/Day6_Splash.png`, `Evidence/Screenshots/Day6_Mobile_Splash_Portrait.png` | `2048: Duman` Gemini logolu, 2.4s otomatik geçişli ve dokunarak geçilebilen Splash ekranı 43/43 test ve canlı Play Mode (16:9 + 1080×2400) ile doğrulandı (`T35`–`T37`). |
| `REQ-010` | Ana menü bulunmalı. | Zorunlu | `Tamamlandı` | `Assets/Scripts/UI/MainMenuUIView.cs`, `Evidence/Screenshots/Day6_MainMenu.png`, `Assets/Art/Branding/2048_Duman_Logo.png` | `2048: Duman` markası, Gemini logosu, altın `OYNA`, `AYARLAR` ve `EN YÜKSEK SKOR` otomatik test (`T34`, `T38`) ve canlı Play Mode ile doğrulandı. |
| `REQ-011` | Ayarlar ekranı bulunmalı (ses / müzik / titreşim ayarları). | Zorunlu | `Tamamlandı` | `Evidence/Screenshots/Day7/Day7_Windows_Settings.png`, `Assets/Scripts/Core/GameSettings.cs` | 3 tercih `PlayerPrefs` ile kalıcı; Windows `.exe` ve gerçek Android telefonda doğrulandı. |
| `REQ-012` | Pause (Duraklatma) ekranı bulunmalı. | Zorunlu | `Tamamlandı` | `Evidence/Screenshots/Day3_Editor_Pause.png`, `Assets/Scripts/Core/GameFlowManager.cs` | `Time.timeScale=0/1`, tuş kilidi, `DEVAM ET`/`YENİDEN BAŞLAT`/`ANA MENÜ` doğrulandı. |
| `REQ-013` | Game Over ve Victory ekranları bulunmalı. | Zorunlu | `Tamamlandı` | `Evidence/Screenshots/Day2_GameOver_Live.png`, `Day4_Victory_1920x1080.png` | Kaybetme ve 2048 kazanma + görsel kutlama efekti doğrulandı. |
| `REQ-014` | High Score (En Yüksek Skor) sistemi bulunmalı. | Zorunlu | `Tamamlandı` | `Assets/Scripts/Core/GameController.cs`, `Evidence/Screenshots/Day3_Editor_MainMenu.png` | `PlayerPrefs` (`Puzzle2048_BestScore`) kalıcı kaydı `T13` ve Play Mode'da doğrulandı. |
| `REQ-015` | Gerekliyse kayıt / isim sistemi bulunmalı. | Koşullu (`Karar Bekliyor`) | `Başlanmadı` | `Documentation/Technical_Decisions.md` | İhtiyaç durumuna göre karar verilecek (`TD-007`). |
| `REQ-016` | Çalışan butonlar bulunmalı. | Zorunlu | `Tamamlandı` | `Assets/Scripts/UI/UIButtonFeedback.cs`, `Project_Report/3_Gun_Calisma_Raporu.docx` | Tüm butonlar `OnClick` + hover/press ölçek tepkisiyle doğrulandı (`T32`). |
| `REQ-017` | Ses efektleri bulunmalı. | Zorunlu | `Tamamlandı` | `Assets/Audio/SFX/*.wav`, `Evidence/Screenshots/Day5_Unity_Audio_Folders.png`, `Project_Report/5_Gun_Calisma_Raporu.docx` | 6 gerçek ElevenLabs SFX dosyası `MainScene.unity`'ye bağlandı; `T33` ve canlı Play Mode kulakla dinleme testi geçti. |
| `REQ-018` | Müzik bulunmalı. | Zorunlu | `Tamamlandı` | `Assets/Audio/Music/bgm_minimal_dark_loop.wav`, `Evidence/Screenshots/Day5_Editor_PlayMode_Audio.png`, `Project_Report/5_Gun_Calisma_Raporu.docx` | 30.0s gerçek ElevenLabs BGM dosyası Streaming+Loop+UnPause+Pause `%40` ducking ile `T33` ve canlı Play Mode'da doğrulandı. |
| `REQ-019` | Temel animasyon ve görsel geri bildirim bulunmalı. | Zorunlu | `Tamamlandı` *(Canlı Play Mode gözlemi önerilir)* | `TileAnimationController.cs`, `UIButtonFeedback.cs`, `VictoryCelebrationEffect.cs`, `Day4_Victory_1920x1080.png` | Spawn scale-in, slide, merge punch, hızlı hamle senkronizasyonu (`T23`–`T28`, `T32`) geçti. |
| `REQ-020` | 2048 bulmaca oyunu Unity ile geliştirilmeli. | Zorunlu | `Tamamlandı` | `Assets/Scenes/MainScene.unity`, `Builds/Windows/2048_Duman.exe`, `Builds/Android/2048_Duman_Test.apk` | Unity 6 (`6000.0.63f1`) ile 2048: Duman (`3×3`/`4×4`/`5×5`, Undo, erken Game Over düzeltmesi) tamamlandı; `74/74` test + güncel Windows `.exe` + güncel Android `.apk` derlendi. |

---

## 3. Raporlama Gereksinimi

| ID | Gereksinim Açıklaması | Zorunluluk | Durum | Kanıt Dosyası / Klasörü | Notlar |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `REQ-021` | Proje final raporu belirlenen 8 bölümü eksiksiz ve sırası korunarak içermeli. | Zorunlu | `Tamamlandı` | `Project_Report/Final_Project_Report.docx`, `Project_Report/7_Gun_Calisma_Raporu.docx` | 8 ana bölüm ve 25 detaylı alt başlık + gerçek PC/Android/AI kanıtları ile Word (`.docx`) olarak üretildi ve ZIP/XML doğrulandı. |

---

## 4. Hedef Platform Kapsamı

Aşağıdaki maddeler projenin hedef platform kararlarını temsil eder (iOS kapsam dışıdır).

| ID | Kapsam Kararı Açıklaması | Kaynak | Durum | Kanıt Dosyası / Klasörü | Notlar |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `SCOPE-001` | Oyunun Android platformu için geliştirilmesi ve test edilmesi. | Proje Kapsamı Kararı | `Tamamlandı` *(Release `.aab` için kullanıcı keystore imzası bekliyor)* | `Builds/Android/2048_Duman_Test.apk`, `Evidence/Screenshots/Day7/Day7_Android_RealPhone_MainMenu.png`, `Day7_Android_RealPhone_GameOver.png` | IL2CPP ARM64 APK (`com.elifduman.duman2048`) gerçek Android telefonda dokunmatik kaydırma, müzik/SFX, Safe Area, `ÇIKIŞ` ve Game Over `ANA MENÜ` ile doğrulandı (`En İyi: 1988`). |
| `SCOPE-002` | Oyunun Windows (PC) platformu için geliştirilmesi ve test edilmesi. | Proje Kapsamı Kararı | `Tamamlandı` | `Builds/Windows/2048_Duman.exe`, `Evidence/Screenshots/Day7/Day7_Windows_*.png` (`5` adet) | Windows x64 `.exe` tam ekran, Ok/WASD, ses/müzik, `ÇIKIŞ` ve `BestScore=232` kalıcılığı ile doğrulandı. |
