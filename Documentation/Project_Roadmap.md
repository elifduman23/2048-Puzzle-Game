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
| `TASK-005` | Android ve Windows/PC ekran çözünürlüğü/ölçekleme temel yapılandırmasının kurulması | `SCOPE-001`, `SCOPE-002` | `Başlanmadı` | `Documentation/Technical_Decisions.md`, `Evidence/Screenshots/Canvas_Setup.png` |

---

## Faz 2: AI ile Asset Üretimi (Görsel, Ses Efekti, Müzik)

| Görev ID | Görev Açıklaması | İlgili Gereksinim ID | Durum | Planlanan Kanıt Dosyası |
| :--- | :--- | :--- | :--- | :--- |
| `TASK-006` | Oyun tahtası, karolar (tiles), butonlar ve menü görsellerinin AI ile üretilmesi (elle çizim veya Asset Store olmadan) | `REQ-003`, `REQ-004`, `REQ-006`, `REQ-007` | `Başlanmadı` | `AI_Documentation/Prompt_Archive.md`, `AI_Documentation/Asset_Generation_Log.md`, `Evidence/Original_AI_Outputs/` |
| `TASK-007` | Ses efektlerinin (birleştirme, hareket, buton tıklama, kazanma/kaybetme vb.) AI ile üretilmesi | `REQ-003`, `REQ-004`, `REQ-006`, `REQ-007`, `REQ-017` | `Başlanmadı` | `AI_Documentation/Prompt_Archive.md`, `AI_Documentation/Asset_Generation_Log.md`, `Evidence/Original_AI_Outputs/` |
| `TASK-008` | Arka plan müziğinin AI ile üretilmesi | `REQ-003`, `REQ-004`, `REQ-006`, `REQ-007`, `REQ-018` | `Başlanmadı` | `AI_Documentation/Prompt_Archive.md`, `AI_Documentation/Asset_Generation_Log.md`, `Evidence/Original_AI_Outputs/` |

---

## Faz 3: Temel 2048 Oyun Mekanikleri (AI Destekli Kodlama)

| Görev ID | Görev Açıklaması | İlgili Gereksinim ID | Durum | Planlanan Kanıt Dosyası |
| :--- | :--- | :--- | :--- | :--- |
| `TASK-009` | 2048 ızgara (grid), sayı üretme, kaydırma ve birleştirme mantığının AI ile geliştirilmesi ve doğrulanması | `REQ-003`, `REQ-004`, `REQ-005`, `REQ-006`, `REQ-008`, `REQ-020` | `Başlanmadı` | `AI_Documentation/Prompt_Archive.md`, `AI_Documentation/AI_Output_Registry.md`, `AI_Documentation/AI_Code_Change_Log.md`, `Evidence/Original_AI_Outputs/`, `Evidence/Intermediate_Versions/` |
| `TASK-010` | Android (dokunmatik kaydırma) ve Windows/PC (klavye) giriş kontrollerinin entegre edilmesi | `SCOPE-001`, `SCOPE-002`, `REQ-005`, `REQ-008` | `Başlanmadı` | `AI_Documentation/AI_Code_Change_Log.md`, `Evidence/Test_Evidence/` |
| `TASK-011` | Skor, High Score (ve gerekliyse kayıt/isim) sistemlerinin geliştirilmesi | `REQ-014`, `REQ-015`, `REQ-008` | `Başlanmadı` | `AI_Documentation/AI_Code_Change_Log.md`, `Evidence/Screenshots/HighScore_Evidence.png` |
| `TASK-012` | Temel animasyonlar ve görsel geri bildirimlerin eklenmesi | `REQ-019`, `REQ-008` | `Başlanmadı` | `AI_Documentation/AI_Code_Change_Log.md`, `Evidence/Screenshots/Animations_Feedback.png` |

---

## Faz 4: Menüler, Arayüz ve Ses Entegrasyonu

| Görev ID | Görev Açıklaması | İlgili Gereksinim ID | Durum | Planlanan Kanıt Dosyası |
| :--- | :--- | :--- | :--- | :--- |
| `TASK-013` | Splash ekranının oluşturulması | `REQ-009`, `REQ-016` | `Başlanmadı` | `Evidence/Screenshots/Splash_Screen.png` |
| `TASK-014` | Ana Menü ekranının ve çalışan butonların oluşturulması | `REQ-010`, `REQ-016` | `Başlanmadı` | `Evidence/Screenshots/Main_Menu.png` |
| `TASK-015` | Ayarlar ekranının (ses, müzik, titreşim) oluşturulması ve işlevselliğinin bağlanması | `REQ-011`, `REQ-016`, `REQ-017`, `REQ-018` | `Başlanmadı` | `Evidence/Screenshots/Settings_Menu.png`, `Evidence/Test_Evidence/` |
| `TASK-016` | Pause (Duraklatma) ekranının oluşturulması | `REQ-012`, `REQ-016` | `Başlanmadı` | `Evidence/Screenshots/Pause_Menu.png` |
| `TASK-017` | Game Over ve Victory ekranlarının oluşturulması | `REQ-013`, `REQ-016` | `Başlanmadı` | `Evidence/Screenshots/GameOver_Screen.png`, `Evidence/Screenshots/Victory_Screen.png` |
| `TASK-018` | Ses efektleri ve müziğin oyun olaylarına bağlanması | `REQ-017`, `REQ-018`, `REQ-008` | `Başlanmadı` | `AI_Documentation/AI_Code_Change_Log.md`, `Test_Reports/Test_Results.md` |

---

## Faz 5: Test, Doğrulama ve Final Raporu

| Görev ID | Görev Açıklaması | İlgili Gereksinim ID | Durum | Planlanan Kanıt Dosyası |
| :--- | :--- | :--- | :--- | :--- |
| `TASK-019` | Unity oyun testlerinin ve Android ile Windows/PC platform testlerinin çalıştırılması | `REQ-008`, `REQ-016`, `REQ-020`, `SCOPE-001`, `SCOPE-002` | `Başlanmadı` | `Test_Reports/Test_Plan.md`, `Test_Reports/Test_Results.md`, `Evidence/Test_Evidence/` |
| `TASK-020` | Tüm gereksinim kanıtlarının, proje kapsamı kararlarının ve AI kayıtlarının eksiksizliğinin kontrol edilmesi | `REQ-001` – `REQ-021`, `SCOPE-001`, `SCOPE-002` | `Başlanmadı` | `Documentation/Requirements_Checklist.md` |
| `TASK-021` | Final raporunun belirlenen 8 bölüm sırasıyla Word (`.docx`) formatında hazırlanması | `REQ-021` | `Başlanmadı` | `Project_Report/Final_Report_Outline.md` *(son teslim `.docx`)* |

---

## Tarih Planı

- Faz tarihleri ve teslim takvimi: `Karar Bekliyor`
