# Teknik Kararlar (Technical Decisions)

Bu belge, **2048-Puzzle-Game** projesinde alınacak teknik kararları, gerekçelerini, alternatiflerini ve ilgili kanıtlarını takip eder. Henüz kesinleştirilmemiş tüm kararlar `Karar Bekliyor` olarak işaretlenmiştir.

---

## Karar Özeti Tablosu

| Karar ID | Konu | Durum | Seçilen Yaklaşım | İlgili Gereksinim | Tarih | Kanıt Dosyası |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TD-001` | Unity Sürümü | `Onaylandı` | Unity 6 LTS (`6000.0.63f1`) | `REQ-020` | `2026-12-02` | `ProjectSettings/ProjectVersion.txt`, `Daily_Logs/2026-12-02_Log.md` |
| `TD-002` | Render Pipeline (Built-in / URP 2D) | `Onaylandı` | 2D Built-in Render Pipeline (`m_CustomRenderPipeline: {fileID: 0}`, `m_DefaultBehaviorMode: 1`) | `REQ-020` | `2026-12-02` | `ProjectSettings/GraphicsSettings.asset`, `ProjectSettings/EditorSettings.asset`, `Daily_Logs/2026-12-02_Log.md` |
| `TD-003` | Hedef Platformlar (Android ve Windows/PC) | `Onaylandı` *(Sürüm/çözünürlük detayları `Karar Bekliyor`)* | Android (`SCOPE-001`) ve Windows/PC (`SCOPE-002`) hedef platformlar olarak seçildi (iOS kapsam dışıdır). Unity 6000.0.63f1 üzerinde Windows Build Support, Android Build Support, Android SDK (34/35/36), NDK ve OpenJDK 17.0.9 kurulu olduğu doğrulandı. | `SCOPE-001`, `SCOPE-002` | `2026-12-02` | `Daily_Logs/2026-12-02_Log.md` |
| `TD-004` | Oyun Alanı Mimarisi (UI Canvas vs 2D Sprite) | `Onaylandı` | Unity UI Canvas (`com.unity.ugui 2.0.0`, `CanvasScaler` 1080×1920 Match 0.5, `GridLayoutGroup` 4×4) — saf C# `BoardModel` arayüzden ayrıldı | `REQ-019`, `REQ-020` | `2026-12-03` | `Assets/Scripts/UI/BoardUIView.cs`, `Project_Report/2_Gun_Calisma_Raporu.docx` |
| `TD-005` | Giriş (Input) ve Kontrol Yaklaşımı | `Onaylandı` | Legacy Unity Input Manager (`activeInputHandler: 0`) — Windows Ok Tuşları + WASD ve Android tek-kaydırma dokunmatik kontrol (`InputHandler.cs`) | `REQ-016`, `REQ-020`, `SCOPE-001`, `SCOPE-002` | `2026-12-03` | `Assets/Scripts/Input/InputHandler.cs`, `Project_Report/2_Gun_Calisma_Raporu.docx` |
| `TD-006` | Veri Saklama Yöntemi (High Score ve Ayarlar) | `Onaylandı` | `PlayerPrefs` (High Score `Puzzle2048_BestScore` anahtarı ile `GameController.cs` içinde uygulandı) | `REQ-011`, `REQ-014` | `2026-12-03` | `Assets/Scripts/Core/GameController.cs`, `Project_Report/2_Gun_Calisma_Raporu.docx` |
| `TD-007` | Kayıt / İsim Sistemi Gerekliliği | `Karar Bekliyor` | Oyun tasarım ihtiyacına göre belirlenecek | `REQ-015` | - | `Documentation/Technical_Decisions.md` |
| `TD-008` | Titreşim (Haptic/Vibration) Yönetimi | `Karar Bekliyor` | Windows/PC'de devre dışı / Android'de aktif yaklaşımı belirlenecek | `REQ-011`, `SCOPE-001`, `SCOPE-002` | - | `Test_Reports/Test_Results.md` |
| `TD-009` | Kullanılacak AI Araçları Seti | `Karar Bekliyor` | Projede tek bir AI aracına bağlı kalınmayacak; kodlama, görsel, ses ve müzik için uygun farklı AI araçları değerlendirilecek. Şu ana kadar dokümantasyon/planlama sürecinde fiilen kullanılanlar (`AI_Tools_Inventory.md`): Antigravity (`TOOL-005`), Gemini 4 Neon (High) (`TOOL-006`), ChatGPT (`TOOL-007`), Claude Opus 5.5 (High) (`TOOL-008`), Gemini 4 Neon (Medium) (`TOOL-009`). Kod (`TOOL-001`), görsel (`TOOL-002`), ses efekti (`TOOL-003`) ve müzik (`TOOL-004`) araçları henüz kesinleşmemiştir (`Karar Bekliyor`). | `REQ-002`, `REQ-006` | `2026-12-02` (kısmi kayıt) | `AI_Documentation/AI_Tools_Inventory.md` |
| `TD-010` | Versiyon Kontrol ve Commit Düzeni | `Karar Bekliyor` | GitHub `2048-Puzzle-Game` deposu kullanılacak; branch/commit kuralı belirlenecek | `REQ-001`, `REQ-005` | - | `Evidence/Intermediate_Versions/` |

---

## Onaylanan Karar Detayları

### TD-001: Unity Sürümü (`6000.0.63f1`)
- **Durum:** Onaylandı
- **Tarih:** `2026-12-02`
- **İlgili Gereksinim ID:** `REQ-020`
- **Karar:** Unity 6 LTS (`6000.0.63f1`) kullanılacak ve proje doğrudan `D:\2048` kök dizininde tutulacaktır.
- **Alternatifler:** Unity 2022.3 LTS veya daha eski sürümler.
- **Seçim Nedeni:** Geliştirme bilgisayarında Unity `6000.0.63f1` (LTS), Windows Build Support, Android Build Support, Android SDK & NDK Tools ve OpenJDK 17.0.9 kurulu ve doğrulanmış durumdadır.
- **Etkileri / Riskler:** Proje kökünün `D:\2048` olması nedeniyle mevcut kök `.gitignore` dosyası doğrudan `Library/`, `Temp/`, `Obj/`, `Logs/`, `UserSettings/`, `Builds/` klasörlerini korur.
- **Kanıt Dosyası:** `ProjectSettings/ProjectVersion.txt`, `Daily_Logs/2026-12-02_Log.md`

### TD-002: Render Pipeline (2D Built-in Render Pipeline)
- **Durum:** Onaylandı
- **Tarih:** `2026-12-02`
- **İlgili Gereksinim ID:** `REQ-020`
- **Karar:** 2D Built-in Render Pipeline (`m_CustomRenderPipeline: {fileID: 0}`, `m_DefaultBehaviorMode: 1`) kullanılacaktır.
- **Alternatifler:** Universal Render Pipeline (URP 2D).
- **Seçim Nedeni:** 2048 bulmaca oyunu hafif 2D arayüz ve karo görsellerinden oluştuğu için ek URP paket karmaşıklığı olmadan daha hızlı derleme, daha düşük mobil kaynak tüketimi ve daha sade proje yapısı sağlar.
- **Etkileri / Riskler:** URP'ye özgü Shader Graph 2D ışık efektleri gerekirse ileride değerlendirilir; mevcut kapsamda gerekmemektedir.
- **Kanıt Dosyası:** `ProjectSettings/GraphicsSettings.asset`, `ProjectSettings/EditorSettings.asset`, `Daily_Logs/2026-12-02_Log.md`

### TD-003: Hedef Platformlar (Android ve Windows/PC)
- **Durum:** Onaylandı *(Minimum Android API / çözünürlük detayları `Karar Bekliyor`)*
- **Tarih:** `2026-12-02`
- **İlgili Gereksinim ID:** `SCOPE-001`, `SCOPE-002` *(Hedef platform kapsamı)*
- **Karar:** Oyun **Android** ve **Windows/PC** için geliştirilecek; **iOS** kapsam dışı bırakılacaktır.
- **Alternatifler:** Yalnızca PC veya iOS dahil çoklu platform.
- **Seçim Nedeni:** Geliştirme ortamında Windows ve Android derleme modülleri hazırdır; iOS için macOS/Xcode donanımı gerekmemektedir.
- **Etkileri / Riskler:** Hem dikey mobil ekranlara hem de PC ekranlarına uyum sağlayacak UI ölçekleme (`TASK-005`) planlanmalıdır.
- **Kanıt Dosyası:** `Daily_Logs/2026-12-02_Log.md`

### TD-005: Kontroller (Android Dokunmatik ve PC Klavye)
- **Durum:** Kısmi Onay *(Unity Input paketi seçimi `Karar Bekliyor`)*
- **Tarih:** `2026-12-02`
- **İlgili Gereksinim ID:** `REQ-016`, `REQ-020`, `SCOPE-001`, `SCOPE-002`
- **Karar:** Android üzerinde dokunmatik ekran (kaydırma/dokunma), PC üzerinde klavye kontrolleri desteklenecektir.
- **Alternatifler:** Yalnızca fare/dokunmatik veya gamepad desteği.
- **Seçim Nedeni:** 2048 oynanışı için mobilde kaydırma (swipe) ve PC'de yön tuşları/WASD en doğal ve erişilebilir kontrol yöntemidir.
- **Etkileri / Riskler:** Legacy Input Manager veya yeni Unity Input System seçimi kodlama fazına (`TASK-010`) geçmeden netleştirilecektir.
- **Kanıt Dosyası:** `Daily_Logs/2026-12-02_Log.md`

---

## Karar Detay Şablonu

Bir karar kesinleştiğinde aşağıdaki şablon doldurularak bu dosyaya eklenecektir:

```markdown
### TD-XXX: [Karar Başlığı]
- **Durum:** Onaylandı / Değiştirildi
- **Tarih:** YYYY-MM-DD
- **İlgili Gereksinim ID:** REQ-XXX
- **Karar:** [Seçilen yöntem]
- **Alternatifler:** [Değerlendirilen diğer seçenekler]
- **Seçim Nedeni:** [Neden bu seçenek tercih edildi?]
- **Etkileri / Riskler:** [Varsa dikkat edilmesi gereken noktalar]
- **Kanıt Dosyası:** [İlgili günlük veya AI kayıt yolu]
```
