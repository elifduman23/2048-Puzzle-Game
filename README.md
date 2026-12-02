# 2048-Puzzle-Game

Unity 6 (`6000.0.63f1`, 2D Built-in Render Pipeline) ile **Android** ve **Windows/PC** platformları için geliştirilen **2048** bulmaca oyunudur (iOS hedef platform değildir). Nihai hedef yayınlanabilir kalitede, tamamlanmış ve test edilmiş bir oyundur.

## Mevcut Durum (02.12.2026)

- **Unity Projesi:** `D:\2048` kök dizininde Unity `6000.0.63f1` (2D Built-in) proje iskeleti, 10 `Assets/` klasörü ve `Assets/Scenes/MainScene.unity` hazırlandı; ilk kurulum commit'i (`84e0106`) GitHub `origin/main` dalına gönderilip doğrulandı.
- **Rapor ve AI Arşivi (Word):** Düzeltilmiş ana 1. Çalışma Günü Raporu [Project_Report/1_Gun_Calisma_Raporu.docx](Project_Report/1_Gun_Calisma_Raporu.docx) ve tam metinli AI Prompt/Çıktı Arşivi [AI_Documentation/AI_Prompt_ve_Cikti_Arsivi.docx](AI_Documentation/AI_Prompt_ve_Cikti_Arsivi.docx) konumlarında tutulmaktadır.
- **Oyun Geliştirme ve Assetler:** 2048 oyun mekanikleri, arayüz ekranları ve AI ile üretilecek görsel/ses/müzik materyalleri henüz başlamadı (`Başlanmadı`).
- **AI Yaklaşımı:** Projenin tüm aşamalarında tek bir araç kullanılmayacak; planlama, kodlama, görsel, ses ve müzik için uygun farklı AI araçları değerlendirilecektir. Kullanılan tüm araçlar, promptlar ve çıktılar `AI_Documentation/` altında izlenebilir şekilde tutulmaktadır.
- **Final Raporu:** Proje sonunda **Word (`.docx`)** formatında hazırlanacaktır (taslak: `Project_Report/Final_Report_Outline.md`).

## Proje Klasör Yapısı

- **Unity Projesi (`D:\2048` kökü)**
  - `Assets/` — `Scenes/` (`MainScene.unity`), `Scripts/` (`Core/`, `UI/`, `Input/`, `Audio/`), `Prefabs/`, `Art/`, `Audio/` (`SFX/`, `Music/`), `Animations/`
  - `Packages/` — Unity paket yapılandırması (Built-in Render Pipeline)
  - `ProjectSettings/` — Unity `6000.0.63f1` proje ve 2D ayarları
- **Proje Dokümantasyonu (`Documentation/`)**
  - [Project_Overview.md](Documentation/Project_Overview.md) — Proje özeti ve kapsamı
  - [Project_Roadmap.md](Documentation/Project_Roadmap.md) — Geliştirme fazları ve görev takibi
  - [Requirements_Checklist.md](Documentation/Requirements_Checklist.md) — Gereksinim ve platform kapsamı kontrol listesi
  - [Technical_Decisions.md](Documentation/Technical_Decisions.md) — Teknik kararlar ve bekleyen konular
- **Günlük Kayıtlar (`Daily_Logs/`)**
  - [2026-12-01_Log.md](Daily_Logs/2026-12-01_Log.md) — 01.12.2026 geliştirme kaydı
  - [2026-12-02_Log.md](Daily_Logs/2026-12-02_Log.md) — 02.12.2026 geliştirme kaydı (Unity kurulumu ve hazırlık)
  - [Daily_Log_Template.md](Daily_Logs/Daily_Log_Template.md) — Günlük kayıt şablonu
- **AI Belgelendirme (`AI_Documentation/`)**
  - [AI_Tools_Inventory.md](AI_Documentation/AI_Tools_Inventory.md) — Kullanılan AI araçları ve tercih sebepleri
  - [Prompt_Archive.md](AI_Documentation/Prompt_Archive.md) — Orijinal prompt arşivi
  - [AI_Output_Registry.md](AI_Documentation/AI_Output_Registry.md) — AI çıktıları kayıt defteri
  - [AI_Code_Change_Log.md](AI_Documentation/AI_Code_Change_Log.md) — AI kod değişiklik kayıtları
  - [Asset_Generation_Log.md](AI_Documentation/Asset_Generation_Log.md) — AI görsel, ses efekti ve müzik üretim kayıtları
  - [AI_Prompt_ve_Cikti_Arsivi.docx](AI_Documentation/AI_Prompt_ve_Cikti_Arsivi.docx) — Tam metinli AI Prompt ve Çıktı Arşivi (Word)
- **Test ve Raporlama**
  - [1_Gun_Calisma_Raporu.docx](Project_Report/1_Gun_Calisma_Raporu.docx) — Düzeltilmiş 1. Çalışma Günü ana raporu (Word; önceki sürüm yedeği: `Evidence/Intermediate_Versions/Backup_2026-12-02/`)
  - [Final_Report_Outline.md](Project_Report/Final_Report_Outline.md) — 8 bölümlü Word (`.docx`) final rapor taslağı
  - [Test_Plan.md](Test_Reports/Test_Plan.md) ve [Test_Results.md](Test_Reports/Test_Results.md) — Test senaryoları ve sonuçları
- **Kanıtlar (`Evidence/`)**
  - `Screenshots/` — Ekran görüntüleri (`Unity_Project_Setup.png` mevcut; `MainScene.unity` açık ek görüntü bekleniyor)
  - `Original_AI_Outputs/` — İlk, düzenlenmemiş AI çıktıları (henüz boş)
  - `Intermediate_Versions/` — Düzenlenmiş ara sürümler ve belge yedekleri (`Backup_2026-12-02/` mevcut)
  - `Test_Evidence/` — Test kanıtları (henüz boş)
