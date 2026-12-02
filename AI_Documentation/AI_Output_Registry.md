# Yapay Zekâ Çıktı Kayıt Defteri (AI Output Registry)

Bu belge, yapay zekâ araçlarından elde edilen tüm çıktıları kayıt altına alır ve proje/kanıt dosyalarıyla eşleştirir (`REQ-004`, `REQ-006`, `REQ-008`).

> **Durum:** `Devam Ediyor` — Birleştirilmiş 1. Çalışma Günü (01–02.12.2026, `PRM-001` – `PRM-010`) kapsamındaki dokümantasyon, Unity proje kurulumu, düzeltilmiş ana Word raporu (`Project_Report/1_Gun_Calisma_Raporu.docx`) ve ayrı AI Prompt/Çıktı Word arşivi (`AI_Documentation/AI_Prompt_ve_Cikti_Arsivi.docx`) kaydedilmiştir (`OUT-001` – `OUT-051`). Henüz 2048 oyun kodu, görsel veya ses çıktısı üretilmemiştir.

> **Model Notu:** `TOOL-006` = Gemini 4 Neon (High) (Antigravity ortamında). Önceki kayıtlarda bu araç yanlışlıkla "Claude" olarak geçiyordu; PROMPT 005 ile düzeltildi.

---

## Çıktı Kayıt Tablosu

| Çıktı ID | Tarih | Araç ID | Prompt ID | Çıktı Türü (Kod / Görsel / SFX / Müzik / Dokümantasyon) | Oluşturulan / Kanıt Dosyası | Öğrenci Doğrulama Durumu (`REQ-008`) | Kullanım Durumu (Kabul / Düzenlendi / Reddedildi) | İlgili Gereksinim ID |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `OUT-001` | `2026-12-01` | `TOOL-005`, `TOOL-006` | `PRM-001` | Dokümantasyon | `Documentation/Project_Overview.md` | Kontrol Edildi (PROMPT 004) | Düzenlendi (PROMPT 005) | `REQ-001` – `REQ-020` |
| `OUT-002` | `2026-12-01` | `TOOL-005`, `TOOL-006` | `PRM-001` | Dokümantasyon | `Documentation/Project_Roadmap.md` | Kontrol Edildi | Düzenlendi (`OUT-016`, PROMPT 005) | `REQ-001` – `REQ-021` |
| `OUT-003` | `2026-12-01` | `TOOL-005`, `TOOL-006` | `PRM-001` | Dokümantasyon | `Documentation/Requirements_Checklist.md` | Kontrol Edildi | Düzenlendi (`OUT-015`, PROMPT 005) | `REQ-001` – `REQ-021` |
| `OUT-004` | `2026-12-01` | `TOOL-005`, `TOOL-006` | `PRM-001` | Dokümantasyon | `Documentation/Technical_Decisions.md` | Kontrol Edildi (PROMPT 004) | Düzenlendi (PROMPT 005) | `REQ-015`, `REQ-020` |
| `OUT-005` | `2026-12-01` | `TOOL-005`, `TOOL-006` | `PRM-001` | Dokümantasyon | `Daily_Logs/Daily_Log_Template.md` | Kontrol Devam Ediyor | Kabul (İlk Sürüm) | `REQ-001` |
| `OUT-006` | `2026-12-01` | `TOOL-005`, `TOOL-006` | `PRM-001` | Dokümantasyon | `AI_Documentation/AI_Tools_Inventory.md` | Kontrol Edildi (PROMPT 004) | Düzenlendi (`OUT-018`, PROMPT 005) | `REQ-002`, `REQ-006` |
| `OUT-007` | `2026-12-01` | `TOOL-005`, `TOOL-006` | `PRM-001` | Dokümantasyon | `AI_Documentation/Prompt_Archive.md` | Kontrol Edildi (PROMPT 004) | Düzenlendi (`OUT-019`, PROMPT 005) | `REQ-003` |
| `OUT-008` | `2026-12-01` | `TOOL-005`, `TOOL-006` | `PRM-001` | Dokümantasyon | `AI_Documentation/AI_Output_Registry.md` | Kontrol Edildi (PROMPT 004) | Düzenlendi (`OUT-020`, PROMPT 005) | `REQ-004` |
| `OUT-009` | `2026-12-01` | `TOOL-005`, `TOOL-006` | `PRM-001` | Dokümantasyon | `AI_Documentation/AI_Code_Change_Log.md` | Kontrol Devam Ediyor | Kabul (İlk Sürüm) | `REQ-005`, `REQ-008` |
| `OUT-010` | `2026-12-01` | `TOOL-005`, `TOOL-006` | `PRM-001` | Dokümantasyon | `AI_Documentation/Asset_Generation_Log.md` | Kontrol Devam Ediyor | Kabul (İlk Sürüm) | `REQ-006`, `REQ-007`, `REQ-017`, `REQ-018` |
| `OUT-011` | `2026-12-01` | `TOOL-005`, `TOOL-006` | `PRM-001` | Dokümantasyon | `Project_Report/Final_Report_Outline.md` | Kontrol Edildi (PROMPT 004) | Düzenlendi (PROMPT 005) | `REQ-021` |
| `OUT-012` | `2026-12-01` | `TOOL-005`, `TOOL-006` | `PRM-001` | Dokümantasyon | `Test_Reports/Test_Plan.md` | Kontrol Edildi (PROMPT 004) | Düzenlendi (PROMPT 005) | `REQ-008`, `REQ-016` |
| `OUT-013` | `2026-12-01` | `TOOL-005`, `TOOL-006` | `PRM-001` | Dokümantasyon | `Test_Reports/Test_Results.md` | Kontrol Edildi (PROMPT 004) | Düzenlendi (PROMPT 005) | `REQ-008` |
| `OUT-014` | `2026-12-01` | `TOOL-005`, `TOOL-006` | `PRM-001` | Dokümantasyon / Klasör Yapısı | `README.md`, `Evidence/Screenshots/.gitkeep`, `Evidence/Original_AI_Outputs/.gitkeep`, `Evidence/Intermediate_Versions/.gitkeep`, `Evidence/Test_Evidence/.gitkeep` | Kontrol Edildi (PROMPT 004) | Düzenlendi (`README.md`, PROMPT 005) | `REQ-003`, `REQ-004`, `REQ-005` |
| `OUT-015` | `2026-12-01` | `TOOL-005`, `TOOL-006` | `PRM-002` | Dokümantasyon (Revizyon) | `Documentation/Requirements_Checklist.md` (`REQ-020` düzeltmesi, `SCOPE-001` ve `SCOPE-002` eklenmesi) | Kontrol Edildi | Kabul | `REQ-020`, `SCOPE-001`, `SCOPE-002` |
| `OUT-016` | `2026-12-01` | `TOOL-005`, `TOOL-006` | `PRM-002` | Dokümantasyon (Revizyon) | `Documentation/Project_Roadmap.md` (Android/PC görevlerinin proje hedefi olduğunun belirtilmesi) | Kontrol Edildi | Kabul | `REQ-020`, `SCOPE-001`, `SCOPE-002` |
| `OUT-017` | `2026-12-01` | `TOOL-005`, `TOOL-006` | `PRM-003` | Dokümantasyon (Kayıt) | `Daily_Logs/2026-12-01_Log.md` (yeni dosya oluşturuldu) | Kontrol Edildi (PROMPT 004) | Düzenlendi (PROMPT 005) | `REQ-001` |
| `OUT-018` | `2026-12-01` | `TOOL-005`, `TOOL-006` | `PRM-003` | Dokümantasyon (Kayıt) | `AI_Documentation/AI_Tools_Inventory.md` (`TOOL-005`, `TOOL-006`, `TOOL-007` eklendi) | Kontrol Edildi (PROMPT 004) | Düzenlendi (PROMPT 005 — `TOOL-006` model adı düzeltildi, `TOOL-008` eklendi) | `REQ-002` |
| `OUT-019` | `2026-12-01` | `TOOL-005`, `TOOL-006` | `PRM-003` | Dokümantasyon (Kayıt) | `AI_Documentation/Prompt_Archive.md` (`PRM-001` ve `PRM-002` tam metinleri eklendi) | Kontrol Edildi (PROMPT 004) | Düzenlendi (PROMPT 005 — `PRM-003` eklendi, etiketler düzeltildi) | `REQ-003` |
| `OUT-020` | `2026-12-01` | `TOOL-005`, `TOOL-006` | `PRM-003` | Dokümantasyon (Kayıt) | `AI_Documentation/AI_Output_Registry.md` (`OUT-001` – `OUT-016` eklendi) | Kontrol Edildi (PROMPT 004) | Düzenlendi (`OUT-022`, `OUT-027`) | `REQ-004` |
| `OUT-021` | `2026-12-01` | `TOOL-005`, `TOOL-006` | `PRM-004` | Dokümantasyon (Kontrol Raporu) | Salt okunur kontrol raporu (sohbet çıktısı; proje dosyalarında değişiklik yapılmadı) | Kontrol Edildi | Kabul (`PRM-005` ile uygulandı) | `REQ-001` – `REQ-004`, `REQ-008`, `REQ-020` |
| `OUT-022` | `2026-12-01` | `TOOL-005`, `TOOL-008` | `PRM-005` | Dokümantasyon (Tutarlılık Düzeltmesi) | 12 dokümantasyon dosyasında tutarlılık güncellemesi (`Prompt_Archive.md`, `AI_Output_Registry.md`, `AI_Tools_Inventory.md`, `2026-12-01_Log.md`, `Requirements_Checklist.md`, `Project_Roadmap.md`, `Project_Overview.md`, `Technical_Decisions.md`, `Test_Plan.md`, `Test_Results.md`, `Final_Report_Outline.md`, `README.md`) | Kontrol Edildi (PROMPT 006) | Kabul (Kalan 3 madde `PRM-006` ile tamamlandı) | `REQ-001` – `REQ-004`, `REQ-008`, `REQ-020`, `SCOPE-001`, `SCOPE-002` |
| `OUT-023` | `2026-12-01` | `TOOL-005`, `TOOL-009` | `PRM-006` | Dokümantasyon (Kayıt) | `AI_Documentation/Prompt_Archive.md` (`PRM-004`, `PRM-005`, `PRM-006` tam metinleri eklendi) | Öğrenci Onayı Bekliyor | Kabul (İlk Kayıt) | `REQ-003` |
| `OUT-024` | `2026-12-01` | `TOOL-005`, `TOOL-009` | `PRM-006` | Dokümantasyon (Güncelleme) | `README.md` (Unity, Android ve Windows/PC platform açıklaması netleştirildi; iOS hariç tutuldu) | Öğrenci Onayı Bekliyor | Kabul (İlk Kayıt) | `REQ-020`, `SCOPE-001`, `SCOPE-002` |
| `OUT-025` | `2026-12-01` | `TOOL-005`, `TOOL-009` | `PRM-006` | Dokümantasyon (Güncelleme) | `Documentation/Technical_Decisions.md` (`TD-009` maddesine kullanılan dokümantasyon/planlama araçları işlendi; karar durumu `Karar Bekliyor` korundu) | Öğrenci Onayı Bekliyor | Kabul (İlk Kayıt) | `REQ-002`, `REQ-006` |
| `OUT-026` | `2026-12-01` | `TOOL-005`, `TOOL-009` | `PRM-006` | Dokümantasyon (Kayıt) | `AI_Documentation/AI_Tools_Inventory.md` (`TOOL-009` Gemini 4 Neon (Medium) eklendi; `TOOL-008` durumu güncellendi) | Öğrenci Onayı Bekliyor | Kabul (İlk Kayıt) | `REQ-002` |
| `OUT-027` | `2026-12-01` | `TOOL-005`, `TOOL-009` | `PRM-006` | Dokümantasyon (Kayıt) | `AI_Documentation/AI_Output_Registry.md` (`OUT-021` – `OUT-029` kayıtları eklendi) | Öğrenci Onayı Bekliyor | Kabul (İlk Kayıt) | `REQ-004` |
| `OUT-028` | `2026-12-01` | `TOOL-005`, `TOOL-009` | `PRM-006` | Dokümantasyon (Kayıt) | `Daily_Logs/2026-12-01_Log.md` (Adım 8 / `PRM-006` ve güncel araç/prompt/çıktı referansları eklendi) | Öğrenci Onayı Bekliyor | Kabul (İlk Kayıt) | `REQ-001` |
| `OUT-029` | `2026-12-01` | `TOOL-005`, `TOOL-009` | `PRM-006` | Dokümantasyon (Tutarlılık) | `Documentation/Requirements_Checklist.md` (`REQ-002`, `REQ-003`, `REQ-004` notlarındaki ID aralıkları `TOOL-009`, `PRM-006`, `OUT-029` ile eşitlendi; durumlar `Devam Ediyor` korundu) | Öğrenci Onayı Bekliyor | Kabul (İlk Kayıt) | `REQ-002`, `REQ-003`, `REQ-004` |
| `OUT-030` | `2026-12-02` | `TOOL-005`, `TOOL-009` | `PRM-007` | Unity Proje İskeleti | `D:\2048` kök dizininde Unity `6000.0.63f1` 2D Built-in kurulumu (`Assets/`, `Packages/`, `ProjectSettings/`, `EditorSettings.asset` 2D modu, 10 `Assets/` alt klasörü) | Doğrulandı (`Editor.log` + `.meta` üretimi) | Kabul | `REQ-020` |
| `OUT-031` | `2026-12-02` | `TOOL-005`, `TOOL-009` | `PRM-007` | Unity Sahnesi | `Assets/Scenes/MainScene.unity` (2D ortografik kamera içeren başlangıç sahnesi; oyun kodu yok) | Doğrulandı (Unity Editor tarafından yüklendi) | Kabul | `REQ-020` |
| `OUT-032` | `2026-12-02` | `TOOL-005`, `TOOL-009` | `PRM-007` | Dokümantasyon | `Documentation/Technical_Decisions.md` (`TD-001`, `TD-002`, `TD-003` onaylandı; `TD-005` kısmi onay ve karar detayları eklendi) | Öğrenci Onayı Bekliyor | Kabul (İlk Kayıt) | `REQ-020`, `SCOPE-001`, `SCOPE-002` |
| `OUT-033` | `2026-12-02` | `TOOL-005`, `TOOL-009` | `PRM-007` | Dokümantasyon | `Documentation/Project_Roadmap.md` (`TASK-001`, `TASK-004` → `Devam Ediyor`) | Öğrenci Onayı Bekliyor | Kabul (İlk Kayıt) | `REQ-020` |
| `OUT-034` | `2026-12-02` | `TOOL-005`, `TOOL-009` | `PRM-007` | Dokümantasyon | `Documentation/Requirements_Checklist.md` (`REQ-020` → `Devam Ediyor`; `REQ-001`–`REQ-004` not güncellemesi) | Öğrenci Onayı Bekliyor | Kabul (İlk Kayıt) | `REQ-001` – `REQ-004`, `REQ-020` |
| `OUT-035` | `2026-12-02` | `TOOL-005`, `TOOL-009` | `PRM-007` | Dokümantasyon (Günlük) | `Daily_Logs/2026-12-02_Log.md` (yeni günlük kaydı `LOG-002`) | Öğrenci Onayı Bekliyor | Kabul (İlk Kayıt) | `REQ-001` |
| `OUT-036` | `2026-12-02` | `TOOL-005`, `TOOL-009` | `PRM-007` | Dokümantasyon (AI Kaydı) | `AI_Documentation/AI_Tools_Inventory.md`, `AI_Documentation/Prompt_Archive.md`, `AI_Documentation/AI_Output_Registry.md` (`PRM-007`, `OUT-030`–`OUT-037`) | Öğrenci Onayı Bekliyor | Kabul (İlk Kayıt) | `REQ-002`, `REQ-003`, `REQ-004` |
| `OUT-037` | `2026-12-02` | `TOOL-005`, `TOOL-009` | `PRM-007` | Dokümantasyon | `README.md` (güncel durum ve `2026-12-02_Log.md` bağlantısı) | Kontrol Edildi | Düzenlendi (`OUT-039`) | `REQ-001`, `REQ-020` |
| `OUT-038` | `2026-12-02` | `TOOL-005`, `TOOL-006` | `PRM-008` | Kanıt Doğrulaması | `Evidence/Screenshots/Unity_Project_Setup.png` (kullanıcı tarafından alınan `113.7 KB` ekran görüntüsü görsel olarak doğrulandı) | Doğrulandı | Kabul | `REQ-020` |
| `OUT-039` | `2026-12-02` | `TOOL-005`, `TOOL-006` | `PRM-008` | Dokümantasyon | `README.md` (sade, profesyonel ve güncel proje özeti + klasör yapısı) | Geliştirici Onayı Bekliyor | Kabul (Güncel) | `REQ-020`, `SCOPE-001`, `SCOPE-002` |
| `OUT-040` | `2026-12-02` | `TOOL-005`, `TOOL-006` | `PRM-008` | Dokümantasyon | `Documentation/Project_Overview.md`, `Requirements_Checklist.md`, `Project_Roadmap.md`, `Technical_Decisions.md` (profesyonel dil, Unity `6000.0.63f1` ve `Unity_Project_Setup.png` hizalaması, çoklu AI stratejisi) | Geliştirici Onayı Bekliyor | Kabul (Güncel) | `REQ-001` – `REQ-021`, `SCOPE-001`, `SCOPE-002` |
| `OUT-041` | `2026-12-02` | `TOOL-005`, `TOOL-006` | `PRM-008` | Dokümantasyon | `Project_Report/Final_Report_Outline.md` (Word `.docx` notu, 8 bölüm korunarak dil temizliği) ve `Test_Reports/Test_Plan.md` | Geliştirici Onayı Bekliyor | Kabul (Güncel) | `REQ-008`, `REQ-021` |
| `OUT-042` | `2026-12-02` | `TOOL-005`, `TOOL-006` | `PRM-008` | Dokümantasyon (AI Kaydı) | `AI_Documentation/AI_Tools_Inventory.md`, `Prompt_Archive.md` (`PRM-008`), `AI_Output_Registry.md` (`OUT-038` – `OUT-043`) | Geliştirici Onayı Bekliyor | Kabul (Güncel) | `REQ-002`, `REQ-003`, `REQ-004` |
| `OUT-043` | `2026-12-02` | `TOOL-005`, `TOOL-006` | `PRM-008` | Dokümantasyon (Günlük) | `Daily_Logs/2026-12-02_Log.md` (Adım 7 / `PRM-008`, `Unity_Project_Setup.png` doğrulaması ve ilk commit hazırlığı) | Kontrol Edildi | Düzenlendi (`OUT-046`) | `REQ-001` |
| `OUT-044` | `2026-12-02` | `TOOL-005`, `TOOL-006` | `PRM-009` | Word Raporu (`.docx`) | `Project_Report/1_Gun_Calisma_Raporu.docx` (Birleştirilmiş 1. Çalışma Günü raporu + gömülü `Unity_Project_Setup.png`) | Geliştirici Onayı Bekliyor | Kabul (İlk Sürüm) | `REQ-001`, `REQ-020` |
| `OUT-045` | `2026-12-02` | `TOOL-005`, `TOOL-006` | `PRM-009` | Dokümantasyon (AI Kaydı) | `AI_Documentation/Prompt_Archive.md` (`PRM-009`), `AI_Tools_Inventory.md` (`TOOL-006`), `AI_Output_Registry.md` (`OUT-044` – `OUT-047`) | Geliştirici Onayı Bekliyor | Kabul (Güncel) | `REQ-002`, `REQ-003`, `REQ-004` |
| `OUT-046` | `2026-12-02` | `TOOL-005`, `TOOL-006` | `PRM-009` | Dokümantasyon (Günlük) | `Daily_Logs/2026-12-02_Log.md` (Birleştirilmiş 1. Çalışma Günü kapanışı — Adım 8 / `PRM-009` ve yerel commit kaydı) | Geliştirici Onayı Bekliyor | Kabul (Güncel) | `REQ-001` |
| `OUT-047` | `2026-12-02` | `TOOL-005`, `TOOL-006` | `PRM-009` | Dokümantasyon (Tutarlılık) | `Documentation/Requirements_Checklist.md`, `Documentation/Project_Roadmap.md`, `README.md` (`1_Gun_Calisma_Raporu.docx`, `PRM-009`, `OUT-047` ve yerel commit notu) | Kontrol Edildi | Düzenlendi (`OUT-051`) | `REQ-001` – `REQ-004`, `REQ-020` |
| `OUT-048` | `2026-12-02` | `TOOL-005`, `TOOL-006` | `PRM-010` | Yedekleme | `Evidence/Intermediate_Versions/Backup_2026-12-02/` (orijinal `1_Gun_Calisma_Raporu.docx` ve 8 Markdown dosyasının düzenleme öncesi yedekleri) | Doğrulandı | Kabul | `REQ-005` |
| `OUT-049` | `2026-12-02` | `TOOL-005`, `TOOL-006` | `PRM-010` | Word Raporu (`.docx`) | `Project_Report/1_Gun_Calisma_Raporu.docx` (düzeltilmiş ana rapor: doğrulanmış GitHub push `84e0106`, `MainScene` ekran görüntüsü doğruluk notu, ayrı prompt arşivi yönlendirmesi) | Doğrulandı (tekrar açılarak kontrol edildi) | Kabul (Güncel Ana Rapor) | `REQ-001`, `REQ-020` |
| `OUT-050` | `2026-12-02` | `TOOL-005`, `TOOL-006` | `PRM-010` | Word Arşivi (`.docx`) | `AI_Documentation/AI_Prompt_ve_Cikti_Arsivi.docx` (`PRM-001` – `PRM-010` değiştirilmemiş tam metinleri + 3 eksik ön talep kaydı + indeks tablosu) | Doğrulandı (tekrar açılarak kontrol edildi) | Kabul (Güncel Arşiv) | `REQ-003`, `REQ-004` |
| `OUT-051` | `2026-12-02` | `TOOL-005`, `TOOL-006` | `PRM-010` | Dokümantasyon (Tutarlılık) | `README.md`, `AI_Documentation/Prompt_Archive.md`, `AI_Tools_Inventory.md`, `AI_Output_Registry.md`, `Daily_Logs/2026-12-02_Log.md`, `Documentation/Project_Roadmap.md`, `Requirements_Checklist.md` | Geliştirici Onayı Bekliyor | Kabul (Güncel) | `REQ-001` – `REQ-004`, `REQ-020` |

---

## Kanıt Klasörlerinin Kullanım Amacı

| Klasör | Kullanım Amacı | 01.12.2026 İtibarıyla Durum |
| :--- | :--- | :--- |
| `Evidence/Original_AI_Outputs/` | AI araçlarının ürettiği **ilk, hiç düzenlenmemiş** çıktıların (C# kodu, görsel, ses efekti, müzik, gerekirse doküman taslakları) saklanacağı klasördür (`REQ-004`). | Boş (yalnızca `.gitkeep`). Henüz ham çıktı dosyası kaydedilmemiştir. |
| `Evidence/Intermediate_Versions/` | AI çıktısı ile son hâli arasındaki **ara/düzenlenmiş sürümlerin** (kod/asset revizyonları ve belge yedekleri) saklanacağı klasördür (`REQ-005`). | `Backup_2026-12-02/` altında 9 orijinal belge yedeği mevcut; oyun kodu/asset ara sürümü henüz yok. |

> **Not:** `PRM-001` – `PRM-003` dokümantasyon çıktıları doğrudan proje dosyalarına yazılmıştır; bu dosyaların ayrı ham kopyaları `Evidence/Original_AI_Outputs/` klasörüne kaydedilmemiştir. `PRM-002` öncesindeki `Requirements_Checklist.md` ve `Project_Roadmap.md` ilk sürümleri de ayrıca saklanmamıştır (henüz Git commit'i yoktur). Bu çıktıların kaydı yalnızca Antigravity konuşma geçmişinde bulunmaktadır ve proje deposuna kopyalanmamıştır.

---

## Saklama ve Adlandırma Kuralları

1. **Ham Çıktıyı Değiştirme:** Oyun kodu, görsel, ses ve müzik üretimine geçildiğinde AI aracının ürettiği ilk dosya veya kod metni hiçbir değişiklik yapılmadan `Evidence/Original_AI_Outputs/` klasörüne kaydedilmelidir.
2. **Ara Sürümler:** Ham çıktı üzerinde yapılan her anlamlı düzenleme sonrası dosyanın o anki hâli `Evidence/Intermediate_Versions/` klasörüne kaydedilmeli ve `AI_Documentation/AI_Code_Change_Log.md` veya `AI_Documentation/Asset_Generation_Log.md` ile eşleştirilmelidir.
3. **Standart Dosya Adı:** `OUT-XXX_YYYY-MM-DD_KisaAciklama.<uzanti>` (Örnek: `OUT-0XX_YYYY-MM-DD_GridManager_Raw.cs` veya `OUT-0XX_YYYY-MM-DD_Tile2_Raw.png`).
4. **Öğrenci Sorumluluğu (`REQ-008`):** Her çıktı öğrenci tarafından kontrol edilmeden projeye dahil edilmez.
