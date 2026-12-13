# Proje Yol Haritası (Project Roadmap)

Bu belge, **2048-Puzzle-Game** projesinin geliştirme aşamalarını, ilgili gereksinim ID'lerini, başlangıç durumlarını ve her adım için tutulacak kanıt dosyalarını listeler.

> **Kural:** Yapılmayan hiçbir iş tamamlanmış olarak işaretlenmez.
>
> **Kapsam Notu:** `REQ-*` ID'leri temel proje gereksinimlerini, `SCOPE-*` ID'leri ise hedef platform kararlarını (`SCOPE-001` Android, `SCOPE-002` Windows/PC; iOS kapsam dışıdır) gösterir.

---

## Faz 0: Planlama ve Teknik Kararlar

| Görev ID | Görev Açıklaması | İlgili Gereksinim ID | Durum | Planlanan Kanıt Dosyası |
| :--- | :--- | :--- | :--- | :--- |
| `TASK-001` | Unity sürümü, hedef platformlar (Android ve Windows/PC), giriş (input) ve kayıt sistemi kararlarının verilmesi | `REQ-015`, `REQ-020`, `SCOPE-001`, `SCOPE-002` | `Devam Ediyor` (`TD-001`, `TD-002`, `TD-003` onaylandı; `TD-005` kısmi; `TD-004`, `TD-006`–`TD-010` `Karar Bekliyor`) | `Documentation/Technical_Decisions.md`, `Daily_Logs/2026-12-02_Log.md` |
| `TASK-002` | Kullanılacak AI araçlarının seçilmesi ve envantere eklenmesi | `REQ-002`, `REQ-006` | `Devam Ediyor` (Dokümantasyon/planlama araçları kayıtlı; kod/görsel/ses/müzik araçları `Karar Bekliyor`) | `AI_Documentation/AI_Tools_Inventory.md` |
| `TASK-003` | İlk günlük geliştirme kaydının tarihli olarak oluşturulması | `REQ-001` | `Tamamlandı` (01.12.2026) | `Daily_Logs/2026-12-01_Log.md` |

---

## Faz 1: Unity Proje Kurulumu

| Görev ID | Görev Açıklaması | İlgili Gereksinim ID | Durum | Planlanan Kanıt Dosyası |
| :--- | :--- | :--- | :--- | :--- |
| `TASK-004` | Unity projesinin oluşturulması ve GitHub deposu ile senkronize edilmesi | `REQ-020` | `Tamamlandı` (02.12.2026 — Unity `6000.0.63f1` 2D Built-in kurulumu, 10 `Assets/` klasörü, `MainScene.unity` ve ilk commit `84e0106` GitHub `origin/main` dalına gönderilip doğrulandı. *Not:* Mevcut `Unity_Project_Setup.png` Hierarchy'de `Untitled` gösterdiği için `MainScene.unity` açık yeni ekran görüntüsü alınması önerilir.) | `ProjectSettings/ProjectVersion.txt`, `Assets/Scenes/MainScene.unity`, `Evidence/Screenshots/Unity_Project_Setup.png`, `Project_Report/1_Gun_Calisma_Raporu.docx`, `Daily_Logs/2026-12-02_Log.md` |
| `TASK-005` | Android ve Windows/PC ekran çözünürlüğü/ölçekleme temel yapılandırmasının kurulması | `SCOPE-001`, `SCOPE-002` | `Tamamlandı` (`Expand 960×1340`, 1920×1080 & 1080×1920 doğrulandı) | `Documentation/Technical_Decisions.md`, `Evidence/Screenshots/Day2_Gameplay_Mobile_9x16.png` |

---

## Faz 2: AI ile Asset Üretimi (Görsel, Ses Efekti, Müzik)

| Görev ID | Görev Açıklaması | İlgili Gereksinim ID | Durum | Planlanan Kanıt Dosyası |
| :--- | :--- | :--- | :--- | :--- |
| `TASK-006` | Oyun tahtası, karolar (tiles), butonlar ve menü görsellerinin AI ile üretilmesi (elle çizim veya Asset Store olmadan) | `REQ-003`, `REQ-004`, `REQ-006`, `REQ-007` | `Tamamlandı` (Google Gemini `2048: Duman` logosu + Android ikonları + prosedürel 9-slice UI) | `AI_Documentation/Asset_Generation_Log.md`, `Evidence/Original_AI_Outputs/Gemini_2048_Duman_Logo.png` |
| `TASK-007` | Ses efektlerinin (birleştirme, hareket, buton tıklama, kazanma/kaybetme vb.) AI ile üretilmesi | `REQ-003`, `REQ-004`, `REQ-006`, `REQ-007`, `REQ-017` | `Tamamlandı` (5. Gün — ElevenLabs 6 SFX) | `AI_Documentation/Asset_Generation_Log.md`, `Evidence/Original_AI_Outputs/` |
| `TASK-008` | Arka plan müziğinin AI ile üretilmesi | `REQ-003`, `REQ-004`, `REQ-006`, `REQ-007`, `REQ-018` | `Tamamlandı` (5. Gün — ElevenLabs 30s BGM) | `AI_Documentation/Asset_Generation_Log.md`, `Evidence/Original_AI_Outputs/` |

---

## Faz 3: Temel 2048 Oyun Mekanikleri (AI Destekli Kodlama)

| Görev ID | Görev Açıklaması | İlgili Gereksinim ID | Durum | Planlanan Kanıt Dosyası |
| :--- | :--- | :--- | :--- | :--- |
| `TASK-009` | 2048 ızgara (grid), sayı üretme, kaydırma ve birleştirme mantığının AI ile geliştirilmesi ve doğrulanması | `REQ-003`, `REQ-004`, `REQ-005`, `REQ-006`, `REQ-008`, `REQ-020` | `Tamamlandı` (2. Gün `T01`–`T14` + 7. Gün Final: `3×3`/`4×4`/`5×5`, 20 hamle Undo `CHG-010`/`011` ve erken Game Over düzeltmesi `CHG-012`, `T52`–`T74`) | `Assets/Scripts/Core/BoardModel.cs`, `Project_Report/7_Gun_Calisma_Raporu.docx` |
| `TASK-010` | Android (dokunmatik kaydırma) ve Windows/PC (klavye) giriş kontrollerinin entegre edilmesi | `SCOPE-001`, `SCOPE-002`, `REQ-005`, `REQ-008` | `Tamamlandı` (7. Gün — `CHG-008` sonrası gerçek Android cihaz + Windows `.exe` doğrulandı) | `Assets/Scripts/Input/InputHandler.cs`, `Evidence/Screenshots/Day3_Builds/` |
| `TASK-011` | Skor, High Score (ve gerekliyse kayıt/isim) sistemlerinin geliştirilmesi | `REQ-014`, `REQ-015`, `REQ-008` | `Tamamlandı` (`PlayerPrefs` BestScore; `REQ-015` koşullu) | `Assets/Scripts/Core/GameController.cs` |
| `TASK-012` | Temel animasyonlar ve görsel geri bildirimlerin eklenmesi | `REQ-019`, `REQ-008` | `Tamamlandı` (4. Gün, `T23`–`T28`, `T32`) | `TileAnimationController.cs`, `UIButtonFeedback.cs`, `VictoryCelebrationEffect.cs` |

---

## Faz 4: Menüler, Arayüz ve Ses Entegrasyonu

| Görev ID | Görev Açıklaması | İlgili Gereksinim ID | Durum | Planlanan Kanıt Dosyası |
| :--- | :--- | :--- | :--- | :--- |
| `TASK-013` | Splash ekranının oluşturulması | `REQ-009`, `REQ-016` | `Tamamlandı` (6–7. Gün — `SplashUIView` + Unity Editor, PC `.exe` ve Android `.apk` doğrulandı) | `Assets/Scripts/UI/SplashUIView.cs`, `Evidence/Screenshots/Day3_Brand_Splash.png` |
| `TASK-014` | Ana Menü ekranının ve çalışan butonların oluşturulması | `REQ-010`, `REQ-016` | `Tamamlandı` (3. Gün & 6. Gün `2048: Duman` marka güncellemesi) | `Assets/Scripts/UI/MainMenuUIView.cs`, `Project_Report/6_Gun_Calisma_Raporu.docx` |
| `TASK-015` | Ayarlar ekranının (ses, müzik, titreşim) oluşturulması ve işlevselliğinin bağlanması | `REQ-011`, `REQ-016`, `REQ-017`, `REQ-018` | `Tamamlandı` (3–4. Gün; gerçek ses klipleri eklendiğinde doğrulanacak) | `Evidence/Screenshots/Day2_Editor_Settings.png` |
| `TASK-016` | Pause (Duraklatma) ekranının oluşturulması | `REQ-012`, `REQ-016` | `Tamamlandı` (3. Gün) | `Evidence/Screenshots/Day2_Editor_Pause.png` |
| `TASK-017` | Game Over ve Victory ekranlarının oluşturulması | `REQ-013`, `REQ-016` | `Tamamlandı` (2–4. Gün) | `Evidence/Screenshots/Day2_GameOver_Live.png`, `Day2_Anim_Victory_1920x1080.png` |
| `TASK-018` | Ses efektleri ve müziğin oyun olaylarına bağlanması | `REQ-017`, `REQ-018`, `REQ-008` | `Tamamlandı` (5. Gün — 7/7 gerçek ElevenLabs klibi, `T33` & canlı Play Mode geçti) | `Assets/Scripts/Audio/AudioFeedbackHook.cs`, `Project_Report/5_Gun_Calisma_Raporu.docx` |

---

## Faz 5: Test, Doğrulama ve Final Raporu

| Görev ID | Görev Açıklaması | İlgili Gereksinim ID | Durum | Planlanan Kanıt Dosyası |
| :--- | :--- | :--- | :--- | :--- |
| `TASK-019` | Unity oyun testlerinin ve Android ile Windows/PC platform testlerinin çalıştırılması | `REQ-008`, `REQ-016`, `REQ-020`, `SCOPE-001`, `SCOPE-002` | `Tamamlandı` *(3. Gün Final: `86/86` otomatik test geçti; 9 Dil & Tema ekran görüntüsü alındı; güncel Windows `.exe` & Android `.apk` derlendi; yeni özelliklerin fiziksel cihaz manuel testi kullanıcıda)* | `Builds/Windows/2048_Duman.exe`, `Builds/Android/2048_Duman_Test.apk`, `Evidence/Test_Evidence/Day3_LangTheme_Tests_86_86.txt`, `Evidence/Screenshots/Day3_LangTheme/` |
| `TASK-020` | Tüm gereksinim kanıtlarının, proje kapsamı kararlarının ve AI kayıtlarının eksiksizliğinin kontrol edilmesi | `REQ-001` – `REQ-021`, `SCOPE-001`, `SCOPE-002` | `Tamamlandı` (3. Gün Final — `12.12.2026`) | `Documentation/Requirements_Checklist.md`, `AI_Documentation/` |
| `TASK-021` | Final raporunun belirlenen 8 bölüm sırasıyla Word (`.docx`) formatında hazırlanması | `REQ-021` | `Tamamlandı` (3. Gün Final — mevcut `3_Gun_Calisma_Raporu.docx` ve `Final_Project_Report.docx` içine Dil & Tema bölümü eklendi) | `Project_Report/Final_Project_Report.docx`, `Project_Report/3_Gun_Calisma_Raporu.docx` |

---

## Tarih Planı

- Faz tarihleri ve teslim takvimi: `Karar Bekliyor`
