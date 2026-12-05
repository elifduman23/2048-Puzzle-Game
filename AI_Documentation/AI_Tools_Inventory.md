# Yapay Zekâ Araçları Envanteri (AI Tools Inventory)

Bu belge, **2048-Puzzle-Game** projesinde kullanılan tüm yapay zekâ araçlarını, hangi amaçla seçildiklerini ve tercih sebeplerini kayıt altına alır (`REQ-002`, `REQ-006`).

> **Durum:** `Devam Ediyor` — 02.12.2026 itibarıyla planlama, dokümantasyon ve kurulumda kullanılan araçlar (`TOOL-005` – `TOOL-009`) kaydedilmiştir. Projenin tüm aşamalarında tek bir AI aracına bağlı kalınmayacak; kodlama, görsel, ses efekti ve müzik üretimi için uygun farklı AI araçları değerlendirilecektir (`TOOL-001` – `TOOL-004` henüz kullanılmamıştır — `Karar Bekliyor`).

> **Düzeltme Notu (01.12.2026, PROMPT 005):** `TOOL-006` daha önce "Claude (Antigravity ortamında)" olarak kaydedilmişti. Antigravity konuşma kayıtlarındaki model seçimi incelendiğinde PROMPT 001 – PROMPT 004 arasındaki tüm işlemlerin **Gemini 4 Neon (High)** modeliyle yürütüldüğü görülmüştür. Kayıt bu nedenle düzeltilmiştir. Claude modeli (Claude Opus 5.5 (High)) ilk kez PROMPT 005 ile kullanılmıştır (`TOOL-008`).

---

## AI Araçları Tablosu

| Araç ID | Araç Adı | Kategori (Kod / Görsel / Ses / Müzik / Dokümantasyon / Planlama) | Kullanım Amacı | Tercih Sebebi | Sürüm / Model | Durum | İlgili Kanıt Dosyası |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TOOL-001` | Antigravity (Gemini 4 Neon / Claude Opus 5.5) | Kodlama / Test / Entegrasyon | Unity C# oyun mekaniği, animasyon, ses entegrasyonu, otomatik testler | Doğrudan proje klasöründe sıfır hata ile kodlama, Unity batchmode doğrulaması ve test otomasyonu | Antigravity + Gemini/Claude | `Kullanımda` (2–4. Gün) | `AI_Documentation/Prompt_Archive.md`, `AI_Documentation/AI_Code_Change_Log.md` |
| `TOOL-002` | `Karar Bekliyor` *(3. günde prosedürel C# 9-slice UI üretildi)* | Görsel Üretim | Gerekirse ileride Splash/ikon/özel kaplama görselleri | 3. günde harici asset kullanmadan prosedürel 9-slice UI üretildi; 4. günde yeni görsel aracı gerekmedi | `Karar Bekliyor` | `Beklemede` | `AI_Documentation/Asset_Generation_Log.md` |
| `TOOL-003` | ElevenLabs Sound Effects *(Ücretsiz — ticari olmayan)* / Stability AI Stable Audio Open *(Community License)* | Ses Efekti Üretimi | 6 adet özgün SFX: buton tıklama, taş hareketi, birleşme, yeni taş, kazanma, oyun sonu | Kısa, temiz ve premium koyu temaya uyumlu UI/puzzle ses efektleri üretimi; ücretsiz başlangıç ve açık lisans seçenekleri *(Kullanıcı üretimi bekleniyor)* | Web Free / Open Weights | `Önerildi — Kullanıcı Üretimi Bekliyor` | `AI_Documentation/Asset_Generation_Log.md`, `Project_Report/4_Gun_Calisma_Raporu.docx` |
| `TOOL-004` | Stability AI Stable Audio *(Web Free)* / Suno *(Free — ticari olmayan)* / Meta MusicGen *(Açık kaynak)* | Müzik Üretimi | Minimalist, sakin, döngüsel (loop) koyu tema arka plan müziği | Dikkat dağıtmayan ortam müziği üretimi; ücretsiz plan/açık kaynak erişilebilirliği ve lisans şeffaflığı *(Kullanıcı üretimi bekleniyor)* | Web Free / Open Source | `Önerildi — Kullanıcı Üretimi Bekliyor` | `AI_Documentation/Asset_Generation_Log.md`, `Project_Report/4_Gun_Calisma_Raporu.docx` |
| `TOOL-005` | Antigravity | Geliştirme Ortamı / Dokümantasyon | Proje klasör ve dosya yapısını yerel çalışma alanında doğrudan oluşturmak, düzenlemek ve yönetmek; GitHub deposunun yerel klasöre klonlanması | Dosya ve klasör işlemlerini doğrudan çalışma dizini üzerinde düzenli ve takip edilebilir biçimde yürütebilmesi | Belirtilmedi | `Kullanımda` | `Daily_Logs/2026-12-01_Log.md`, `AI_Documentation/AI_Output_Registry.md` |
| `TOOL-006` | Gemini 4 Neon (High) — Antigravity ortamında | Dokümantasyon / Raporlama | `PRM-001` – `PRM-004`, `PRM-008` – `PRM-010`: dokümantasyon yönetimi, düzeltilmiş ana Word raporu (`Project_Report/1_Gun_Calisma_Raporu.docx`) ve AI Prompt/Çıktı Word arşivi (`AI_Documentation/AI_Prompt_ve_Cikti_Arsivi.docx`) | Antigravity ortamında seçili model olarak yapılandırılmış doküman yönetimi, Word rapor/arşiv üretimi ve tutarlılık kontrolü için kullanılması | Gemini 4 Neon (High) | `Kullanımda` (PROMPT 001 – 004, PROMPT 008 – 010) | `AI_Documentation/Prompt_Archive.md`, `Project_Report/1_Gun_Calisma_Raporu.docx`, `AI_Documentation/AI_Prompt_ve_Cikti_Arsivi.docx`, `Daily_Logs/2026-12-02_Log.md` |
| `TOOL-007` | ChatGPT | Planlama / Prompt Hazırlama / Çıktı Kontrolü | Proje planlama, görev dağılımı, yapılandırılmış prompt hazırlama ve üretilen çıktıların proje gereksinimlerine göre kontrol edilmesi | Gereksinim analizi, net prompt yazımı ve çıktılardaki tutarsızlıkların ikinci göz olarak denetlenmesi | Belirtilmedi | `Kullanımda` | `Daily_Logs/2026-12-01_Log.md`, `Daily_Logs/2026-12-02_Log.md` (Kaynak: kullanıcı beyanı) |
| `TOOL-008` | Claude Opus 5.5 (High) — Antigravity ortamında | Dokümantasyon | `PRM-005` (PROMPT 005) ile dokümantasyon tutarlılık düzeltmelerinin yapılması | Antigravity ortamında kullanıcı tarafından seçilen model olması | Claude Opus 5.5 (High) | `Kullanıldı` (PROMPT 005) | `AI_Documentation/Prompt_Archive.md`, `AI_Documentation/AI_Output_Registry.md`, `Daily_Logs/2026-12-01_Log.md` |
| `TOOL-009` | Gemini 4 Neon (Medium) — Antigravity ortamında | Dokümantasyon / Kurulum | `PRM-006` (PROMPT 006) ile dokümantasyon tamamlama; `PRM-007` (PROMPT 007) ile Unity `6000.0.63f1` projesinin `D:\2048` kökünde oluşturulması, klasör yapısı ve teknik kararların kaydı | Antigravity ortamında kullanıcı tarafından seçilen model olması | Gemini 4 Neon (Medium) | `Kullanıldı` (PROMPT 006 – PROMPT 007) | `AI_Documentation/Prompt_Archive.md`, `AI_Documentation/AI_Output_Registry.md`, `Daily_Logs/2026-12-01_Log.md`, `Daily_Logs/2026-12-02_Log.md` |

---

## Yeni Araç Ekleme Kuralları
1. Projede kullanılan her yeni AI aracı kullanıma başlandığı gün bu tabloya benzersiz `TOOL-XXX` ID'si ile eklenmelidir.
2. Her aracın neden seçildiği (ücretsiz/erişilebilirlik, çıktı kalitesi, Unity uyumu vb.) açıkça yazılmalıdır; bu bilgi Final Raporu'nun **2. Bölümü** için doğrudan kaynak oluşturur (`REQ-021`).
3. Hazır asset mağazası veya elle çizilmiş materyal kaynakları kesinlikle kullanılmayacaktır (`REQ-007`).
4. Antigravity içinde kullanılan model, konuşma sırasında değiştirilirse (ör. Gemini → Claude) hangi prompttan itibaren değiştiği ayrıca kaydedilmelidir.
