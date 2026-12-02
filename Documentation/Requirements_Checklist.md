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
| `REQ-005` | AI çıktılarında ve kodlarında yapılan tüm düzenlemeler kanıtlarıyla belgelenmeli ve saklanmalı. | Zorunlu | `Başlanmadı` | `AI_Documentation/AI_Code_Change_Log.md`, `Evidence/Intermediate_Versions/` | Eski/yeni farklar ve değişiklik nedenleri yazılmalı. |
| `REQ-006` | Proje parçaları mümkün olduğunca AI ile üretilmeli. | Zorunlu | `Başlanmadı` | `AI_Documentation/Asset_Generation_Log.md`, `AI_Documentation/AI_Output_Registry.md` | Kod, görsel, ses ve müzik üretim kayıtları. |
| `REQ-007` | Elle çizilmiş veya hazır asset mağazasından indirilmiş materyal kullanılmamalı. | Zorunlu | `Başlanmadı` | `AI_Documentation/Asset_Generation_Log.md`, `Evidence/Original_AI_Outputs/` | Her asset'in AI üretim kaynağı kanıtlanmalı. |
| `REQ-008` | AI çıktılarının doğruluğundan geliştirici sorumludur (kontrol ve doğrulama yapılmalı). | Zorunlu | `Devam Ediyor` | `AI_Documentation/AI_Code_Change_Log.md`, `Test_Reports/Test_Results.md` | Her AI çıktısı test edilip onaylanmalı. Dokümantasyon ve Unity kurulumu kontrol edildi; kod/asset doğrulaması henüz başlamadı. |

---

## 2. Oyun, Arayüz, Ses ve Motor Gereksinimleri

| ID | Gereksinim Açıklaması | Zorunluluk | Durum | Kanıt Dosyası / Klasörü | Notlar |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `REQ-009` | Splash ekranı bulunmalı. | Zorunlu | `Başlanmadı` | `Evidence/Screenshots/Splash_Screen.png`, `Test_Reports/Test_Results.md` | Açılış ekranı ve Ana Menüye geçiş doğrulanmalı. |
| `REQ-010` | Ana menü bulunmalı. | Zorunlu | `Başlanmadı` | `Evidence/Screenshots/Main_Menu.png`, `Test_Reports/Test_Results.md` | Oyuna başlama ve diğer ekranlara erişim bulunmalı. |
| `REQ-011` | Ayarlar ekranı bulunmalı (ses / müzik / titreşim ayarları). | Zorunlu | `Başlanmadı` | `Evidence/Screenshots/Settings_Menu.png`, `Test_Reports/Test_Results.md` | Ses, müzik ve titreşim kontrolleri çalışır olmalı. |
| `REQ-012` | Pause (Duraklatma) ekranı bulunmalı. | Zorunlu | `Başlanmadı` | `Evidence/Screenshots/Pause_Menu.png`, `Test_Reports/Test_Results.md` | Oyun duraklatma ve devam etme/menüye dönme doğrulanmalı. |
| `REQ-013` | Game Over ve Victory ekranları bulunmalı. | Zorunlu | `Başlanmadı` | `Evidence/Screenshots/GameOver_Screen.png`, `Evidence/Screenshots/Victory_Screen.png`, `Test_Reports/Test_Results.md` | Kaybetme ve 2048'e ulaşma durumları ayrı doğrulanmalı. |
| `REQ-014` | High Score (En Yüksek Skor) sistemi bulunmalı. | Zorunlu | `Başlanmadı` | `Evidence/Screenshots/HighScore_Evidence.png`, `Test_Reports/Test_Results.md` | Skorun kalıcı olarak saklandığı test edilmeli. |
| `REQ-015` | Gerekliyse kayıt / isim sistemi bulunmalı. | Koşullu (`Karar Bekliyor`) | `Başlanmadı` | `Documentation/Technical_Decisions.md`, (uygulanırsa) `Evidence/Screenshots/Profile_Save_System.png` | İhtiyaç durumuna göre karar verilecek (`TD-007`). |
| `REQ-016` | Çalışan butonlar bulunmalı. | Zorunlu | `Başlanmadı` | `Evidence/Test_Evidence/`, `Test_Reports/Test_Results.md` | Tüm menü ve oyun içi butonların işlevi test edilmeli. |
| `REQ-017` | Ses efektleri bulunmalı. | Zorunlu | `Başlanmadı` | `AI_Documentation/Asset_Generation_Log.md`, `Evidence/Original_AI_Outputs/`, `Test_Reports/Test_Results.md` | AI ile üretilmeli; ses ayarı ile kontrol edilmeli. |
| `REQ-018` | Müzik bulunmalı. | Zorunlu | `Başlanmadı` | `AI_Documentation/Asset_Generation_Log.md`, `Evidence/Original_AI_Outputs/`, `Test_Reports/Test_Results.md` | AI ile üretilmeli; müzik ayarı ile kontrol edilmeli. |
| `REQ-019` | Temel animasyon ve görsel geri bildirim bulunmalı. | Zorunlu | `Başlanmadı` | `Evidence/Screenshots/Animations_Feedback.png`, `Evidence/Test_Evidence/`, `Test_Reports/Test_Results.md` | Karo hareketi/birleşmesi, buton tepkisi vb. |
| `REQ-020` | 2048 bulmaca oyunu Unity ile geliştirilmeli. | Zorunlu | `Devam Ediyor` | `ProjectSettings/ProjectVersion.txt`, `Assets/Scenes/MainScene.unity`, `Evidence/Screenshots/Unity_Project_Setup.png`, `Test_Reports/Test_Results.md` | Unity `6000.0.63f1` 2D Built-in projesi `D:\2048` kökünde oluşturuldu ve ilk commit (`84e0106`) GitHub'a gönderildi. Not: `Unity_Project_Setup.png` Hierarchy'de `Untitled` gösteriyor; `MainScene.unity` açık yeni ekran görüntüsü alınmalı. 2048 oyun mekanikleri henüz başlamadı. |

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
| `SCOPE-001` | Oyunun Android platformu için geliştirilmesi ve test edilmesi. | Proje Kapsamı Kararı | `Başlanmadı` | `Evidence/Screenshots/Gameplay_Mobile.png`, `Test_Reports/Test_Results.md` | Android Build Support, SDK, NDK ve OpenJDK hazır (`TD-003`). |
| `SCOPE-002` | Oyunun Windows (PC) platformu için geliştirilmesi ve test edilmesi. | Proje Kapsamı Kararı | `Başlanmadı` | `Evidence/Screenshots/Gameplay_PC.png`, `Test_Reports/Test_Results.md` | Windows Build Support hazır (`TD-003`). |
