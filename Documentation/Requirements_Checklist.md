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
| `REQ-001` | Her geliştirme adımı tarihli kaydedilmeli. | Zorunlu | `Devam Ediyor` | `Daily_Logs/YYYY-MM-DD_Log.md` (Şablon: `Daily_Logs/Daily_Log_Template.md`) | Her çalışma günü için ayrı kayıt açılmalı. Mevcut kayıtlar: `2026-12-01_Log.md`, `2026-12-02_Log.md`. Proje boyunca sürer. |
| `REQ-002` | Kullanılan tüm AI araçları belgelenmeli (tercih sebepleriyle birlikte). | Zorunlu | `Devam Ediyor` | `AI_Documentation/AI_Tools_Inventory.md` | Tüm metin, kod, görsel ve ses AI araçları dahil. Dokümantasyon/planlama araçları (`TOOL-005` – `TOOL-009`) kayıtlı; kod/görsel/ses/müzik için farklı AI araçları değerlendirilecek (`Karar Bekliyor`). |
| `REQ-003` | Kullanılan tüm AI promptları belgelenmeli ve saklanmalı. | Zorunlu | `Devam Ediyor` | `AI_Documentation/Prompt_Archive.md`, `AI_Documentation/AI_Prompt_ve_Cikti_Arsivi.docx` | Promptlar değiştirilmeden orijinal haliyle arşivlenmeli. `PRM-001` – `PRM-010` hem Markdown hem Word arşivinde kayıtlı; tam metni bulunmayan 3 ön talep grubu açıkça işaretlendi. |
| `REQ-004` | Tüm AI çıktıları (orijinal çıktılar dahil) belgelenmeli ve saklanmalı. | Zorunlu | `Devam Ediyor` | `AI_Documentation/AI_Output_Registry.md`, `AI_Documentation/AI_Prompt_ve_Cikti_Arsivi.docx`, `Evidence/Original_AI_Outputs/` | Ham çıktılar düzenlenmeden saklanmalı. `OUT-001` – `OUT-051` kayıtlı; `Evidence/Original_AI_Outputs/` oyun kodu/asset aşaması için hazır (henüz boş). |
| `REQ-005` | AI çıktılarında ve kodlarında yapılan tüm düzenlemeler kanıtlarıyla belgelenmeli ve saklanmalı. | Zorunlu | `Devam Ediyor` | `AI_Documentation/AI_Code_Change_Log.md`, `Evidence/Intermediate_Versions/` | `CHG-001`, `CHG-002`, `CHG-003` kayıtlı. |
| `REQ-006` | Proje parçaları mümkün olduğunca AI ile üretilmeli. | Zorunlu | `Devam Ediyor` | `AI_Documentation/Asset_Generation_Log.md`, `AI_Documentation/AI_Output_Registry.md` | Kod/UI tamamlandı; harici AI SFX/BGM üretimi kullanıcıdan bekleniyor (`PRM-014`). |
| `REQ-007` | Elle çizilmiş veya hazır asset mağazasından indirilmiş materyal kullanılmamalı. | Zorunlu | `Devam Ediyor` | `AI_Documentation/Asset_Generation_Log.md`, `Evidence/Original_AI_Outputs/` | Asset Store kullanımı yok; harici ses dosyaları yalnızca lisanslı AI araçlarından eklenecek. |
| `REQ-008` | AI çıktılarının doğruluğundan geliştirici sorumludur (kontrol ve doğrulama yapılmalı). | Zorunlu | `Devam Ediyor` | `AI_Documentation/AI_Code_Change_Log.md`, `Project_Report/4_Gun_Calisma_Raporu.docx` | 32/32 Unity otomatik testi + canlı Play Mode kontrolleri doğrulandı. |

---

## 2. Oyun, Arayüz, Ses ve Motor Gereksinimleri

| ID | Gereksinim Açıklaması | Zorunluluk | Durum | Kanıt Dosyası / Klasörü | Notlar |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `REQ-009` | Splash ekranı bulunmalı. | Zorunlu | `Tamamlandı` | `Assets/Scripts/UI/SplashUIView.cs`, `Evidence/Screenshots/Day6_Splash.png`, `Evidence/Screenshots/Day6_Mobile_Splash_Portrait.png` | `2048: Duman` Gemini logolu, 2.4s otomatik geçişli ve dokunarak geçilebilen Splash ekranı 43/43 test ve canlı Play Mode (16:9 + 1080×2400) ile doğrulandı (`T35`–`T37`). |
| `REQ-010` | Ana menü bulunmalı. | Zorunlu | `Tamamlandı` | `Assets/Scripts/UI/MainMenuUIView.cs`, `Evidence/Screenshots/Day6_MainMenu.png`, `Assets/Art/Branding/2048_Duman_Logo.png` | `2048: Duman` markası, Gemini logosu, altın `OYNA`, `AYARLAR` ve `EN YÜKSEK SKOR` otomatik test (`T34`, `T38`) ve canlı Play Mode ile doğrulandı. |
| `REQ-011` | Ayarlar ekranı bulunmalı (ses / müzik / titreşim ayarları). | Zorunlu | `Tamamlandı` *(Gerçek cihaz titreşim testi bekliyor)* | `Evidence/Screenshots/Day3_Editor_Settings.png`, `Assets/Scripts/Core/GameSettings.cs` | 3 tercih `PlayerPrefs` ile kalıcı; `T17`, `T29`–`T31` ve canlı Play Mode geçti. |
| `REQ-012` | Pause (Duraklatma) ekranı bulunmalı. | Zorunlu | `Tamamlandı` | `Evidence/Screenshots/Day3_Editor_Pause.png`, `Assets/Scripts/Core/GameFlowManager.cs` | `Time.timeScale=0/1`, tuş kilidi, `DEVAM ET`/`YENİDEN BAŞLAT`/`ANA MENÜ` doğrulandı. |
| `REQ-013` | Game Over ve Victory ekranları bulunmalı. | Zorunlu | `Tamamlandı` | `Evidence/Screenshots/Day2_GameOver_Live.png`, `Day4_Victory_1920x1080.png` | Kaybetme ve 2048 kazanma + görsel kutlama efekti doğrulandı. |
| `REQ-014` | High Score (En Yüksek Skor) sistemi bulunmalı. | Zorunlu | `Tamamlandı` | `Assets/Scripts/Core/GameController.cs`, `Evidence/Screenshots/Day3_Editor_MainMenu.png` | `PlayerPrefs` (`Puzzle2048_BestScore`) kalıcı kaydı `T13` ve Play Mode'da doğrulandı. |
| `REQ-015` | Gerekliyse kayıt / isim sistemi bulunmalı. | Koşullu (`Karar Bekliyor`) | `Başlanmadı` | `Documentation/Technical_Decisions.md` | İhtiyaç durumuna göre karar verilecek (`TD-007`). |
| `REQ-016` | Çalışan butonlar bulunmalı. | Zorunlu | `Tamamlandı` | `Assets/Scripts/UI/UIButtonFeedback.cs`, `Project_Report/3_Gun_Calisma_Raporu.docx` | Tüm butonlar `OnClick` + hover/press ölçek tepkisiyle doğrulandı (`T32`). |
| `REQ-017` | Ses efektleri bulunmalı. | Zorunlu | `Tamamlandı` | `Assets/Audio/SFX/*.wav`, `Evidence/Screenshots/Day5_Unity_Audio_Folders.png`, `Project_Report/5_Gun_Calisma_Raporu.docx` | 6 gerçek ElevenLabs SFX dosyası `MainScene.unity`'ye bağlandı; `T33` ve canlı Play Mode kulakla dinleme testi geçti. |
| `REQ-018` | Müzik bulunmalı. | Zorunlu | `Tamamlandı` | `Assets/Audio/Music/bgm_minimal_dark_loop.wav`, `Evidence/Screenshots/Day5_Editor_PlayMode_Audio.png`, `Project_Report/5_Gun_Calisma_Raporu.docx` | 30.0s gerçek ElevenLabs BGM dosyası Streaming+Loop+UnPause+Pause `%40` ducking ile `T33` ve canlı Play Mode'da doğrulandı. |
| `REQ-019` | Temel animasyon ve görsel geri bildirim bulunmalı. | Zorunlu | `Tamamlandı` *(Canlı Play Mode gözlemi önerilir)* | `TileAnimationController.cs`, `UIButtonFeedback.cs`, `VictoryCelebrationEffect.cs`, `Day4_Victory_1920x1080.png` | Spawn scale-in, slide, merge punch, hızlı hamle senkronizasyonu (`T23`–`T28`, `T32`) geçti. |
| `REQ-020` | 2048 bulmaca oyunu Unity ile geliştirilmeli. | Zorunlu | `Devam Ediyor` | `Assets/Scenes/MainScene.unity`, `Project_Report/4_Gun_Calisma_Raporu.docx` | 2048 mekaniği, koyu tema menüler ve animasyonlar tamam; Splash, AI ses/müzik dosyaları ve Android APK testi kaldı. |

---

## 3. Raporlama Gereksinimi

| ID | Gereksinim Açıklaması | Zorunluluk | Durum | Kanıt Dosyası / Klasörü | Notlar |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `REQ-021` | Proje final raporu belirlenen 8 bölümü eksiksiz ve sırası korunarak içermeli. | Zorunlu | `Başlanmadı` | `Project_Report/Final_Report_Outline.md` (son rapor Word `.docx` olarak hazırlanacak) | Bölüm sırası değiştirilmemeli; `.docx` raporu geliştirme sonunda üretilecek. |

---

## 4. Hedef Platform Kapsamı

Aşağıdaki maddeler projenin hedef platform kararlarını temsil eder (iOS kapsam dışıdır).

| ID | Kapsam Kararı Açıklaması | Kaynak | Durum | Kanıt Dosyası / Klasörü | Notlar |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `SCOPE-001` | Oyunun Android platformu için geliştirilmesi ve test edilmesi. | Proje Kapsamı Kararı | `Devam Ediyor` | `Evidence/Screenshots/Day3_Gameplay_Mobile_9x16.png` | 9:16 düzen ve dokunma/titreşim kodu hazır; fiziksel Android cihaz/APK testi henüz yapılmadı. |
| `SCOPE-002` | Oyunun Windows (PC) platformu için geliştirilmesi ve test edilmesi. | Proje Kapsamı Kararı | `Devam Ediyor` | `Evidence/Screenshots/Day3_Editor_Gameplay.png` | Unity Editor 1920×1080 & 16:9 Play Mode doğrulandı; Windows `.exe` final build testi sonraki günde. |
