# Teknik Kararlar (Technical Decisions)

Bu belge, **2048-Puzzle-Game** projesinde alınacak teknik kararları, gerekçelerini, alternatiflerini ve ilgili kanıtlarını takip eder. Henüz kesinleştirilmemiş tüm kararlar `Karar Bekliyor` olarak işaretlenmiştir.

---

## Karar Özeti Tablosu

| Karar ID | Konu | Durum | Seçilen Yaklaşım | İlgili Gereksinim | Tarih | Kanıt Dosyası |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TD-001` | Unity Sürümü | `Onaylandı` | Unity 6 LTS (`6000.0.63f1`) | `REQ-020` | `2026-12-02` | `ProjectSettings/ProjectVersion.txt`, `Daily_Logs/2026-12-02_Log.md` |
| `TD-002` | Render Pipeline (Built-in / URP 2D) | `Onaylandı` | 2D Built-in Render Pipeline (`m_CustomRenderPipeline: {fileID: 0}`, `m_DefaultBehaviorMode: 1`) | `REQ-020` | `2026-12-02` | `ProjectSettings/GraphicsSettings.asset`, `ProjectSettings/EditorSettings.asset`, `Daily_Logs/2026-12-02_Log.md` |
| `TD-003` | Hedef Platformlar (Android ve Windows/PC) | `Onaylandı` *(Sürüm/çözünürlük detayları `Karar Bekliyor`)* | Android (`SCOPE-001`) ve Windows/PC (`SCOPE-002`) hedef platformlar olarak seçildi (iOS kapsam dışıdır). Unity 6000.0.63f1 üzerinde Windows Build Support, Android Build Support, Android SDK (34/35/36), NDK ve OpenJDK 17.0.9 kurulu olduğu doğrulandı. | `SCOPE-001`, `SCOPE-002` | `2026-12-02` | `Daily_Logs/2026-12-02_Log.md` |
| `TD-004` | Oyun Alanı Mimarisi (UI Canvas vs 2D Sprite) | `Onaylandı` | Unity UI Canvas (`com.unity.ugui 2.0.0`, `CanvasScaler` `960×1340` `Expand`, `GridLayoutGroup` 4×4, ayrı `SlideLayer` havuzu) — saf C# `BoardModel` arayüzden ayrıldı | `REQ-019`, `REQ-020` | `2026-12-05` | `Assets/Scripts/UI/BoardUIView.cs`, `TileAnimationController.cs` |
| `TD-005` | Giriş (Input) ve Kontrol Yaklaşımı | `Onaylandı` | Legacy Unity Input Manager (`activeInputHandler: 0`) — Windows Ok Tuşları + WASD ve Android tek-kaydırma dokunmatik kontrol (`InputHandler.cs`, menü/pause kilidi) | `REQ-016`, `REQ-020`, `SCOPE-001`, `SCOPE-002` | `2026-12-05` | `Assets/Scripts/Input/InputHandler.cs` |
| `TD-006` | Veri Saklama Yöntemi (High Score ve Ayarlar) | `Onaylandı` | `PlayerPrefs` (`Puzzle2048_BestScore`, `Puzzle2048_SfxEnabled`, `Puzzle2048_MusicEnabled`, `Puzzle2048_VibrationEnabled`) | `REQ-011`, `REQ-014` | `2026-12-05` | `GameController.cs`, `GameSettings.cs` |
| `TD-007` | Kayıt / İsim Sistemi Gerekliliği | `Karar Bekliyor` | Oyun tasarım ihtiyacına göre belirlenecek | `REQ-015` | - | `Documentation/Technical_Decisions.md` |
| `TD-008` | Titreşim (Haptic/Vibration) Yönetimi | `Onaylandı` *(Fiziksel Android testi bekliyor)* | `GameSettings.VibrationEnabled` kontrolü ile yalnızca `#if UNITY_ANDROID && !UNITY_EDITOR` altında `Handheld.Vibrate()`; Windows/Editor'da güvenli no-op | `REQ-011`, `SCOPE-001`, `SCOPE-002` | `2026-12-05` | `Assets/Scripts/Audio/AudioFeedbackHook.cs` |
| `TD-009` | Kullanılacak AI Araçları Seti | `Devam Ediyor` | Kod/Unity/test/raporlama: Antigravity (`TOOL-001`, `TOOL-005`–`TOOL-009`). SFX (`TOOL-003`): ElevenLabs Free (ticari olmayan) / Stable Audio Open (Community). BGM (`TOOL-004`): Stable Audio / Suno / MusicGen (kullanıcı üretimi bekleniyor). | `REQ-002`, `REQ-006` | `2026-12-05` | `AI_Documentation/AI_Tools_Inventory.md` |
| `TD-010` | Versiyon Kontrol ve Commit Düzeni | `Onaylandı` | GitHub `2048-Puzzle-Game` (`main`), günlük temiz commitler; `.gitignore` ile `Library/`, `Temp/`, `Logs/`, `UserSettings/` ve yerel `*.docx` raporları dışarıda tutulur | `REQ-001`, `REQ-005` | `2026-12-05` | `.gitignore`, Git commit geçmişi (`35772fa`) |
| `TD-011` | Ses Kanalı (`AudioMixer` vs Çift `AudioSource`) ve Animasyon Havuzu | `Onaylandı` | 2 kanallı mobil puzzle için ek DSP maliyeti olmadan `SfxAudioSource` + `MusicAudioSource` (`AudioFeedbackHook.cs`, `0.85`/`0.35` denge, Pause `%40` ducking, `0.06s` merge anti-stacking); animasyonlar için 16'lı ön-ayrılmış `SlideLayer` havuzu ve boşta `enabled=false` | `REQ-017`, `REQ-018`, `REQ-019` | `2026-12-05` | `AudioFeedbackHook.cs`, `TileAnimationController.cs` |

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
