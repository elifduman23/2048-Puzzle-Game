# Teknik Kararlar (Technical Decisions)

Bu belge, **2048-Puzzle-Game** projesinde alınacak teknik kararları, gerekçelerini, alternatiflerini ve ilgili kanıtlarını takip eder. Henüz kesinleştirilmemiş tüm kararlar `Karar Bekliyor` olarak işaretlenmiştir.

---

## Karar Özeti Tablosu

| Karar ID | Konu | Durum | Seçilen Yaklaşım | İlgili Gereksinim | Tarih | Kanıt Dosyası |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TD-001` | Unity Sürümü | `Onaylandı` | Unity 6 LTS (`6000.0.63f1`) | `REQ-020` | `2026-12-02` | `ProjectSettings/ProjectVersion.txt`, `Daily_Logs/2026-12-02_Log.md` |
| `TD-002` | Render Pipeline (Built-in / URP 2D) | `Onaylandı` | 2D Built-in Render Pipeline (`m_CustomRenderPipeline: {fileID: 0}`, `m_DefaultBehaviorMode: 1`) | `REQ-020` | `2026-12-02` | `ProjectSettings/GraphicsSettings.asset`, `ProjectSettings/EditorSettings.asset`, `Daily_Logs/2026-12-02_Log.md` |
| `TD-003` | Hedef Platformlar (Android ve Windows/PC) | `Onaylandı` | Android (`SCOPE-001`: IL2CPP, ARM64, Min API 23 / Target API 36, `com.elifduman.duman2048`) ve Windows/PC (`SCOPE-002`: Win64, 1920×1080 Fullscreen) hedef platformlar olarak derlenip gerçek cihazlarda doğrulandı (iOS kapsam dışıdır; `.aab` için kullanıcı keystore imzası opsiyoneldir). | `SCOPE-001`, `SCOPE-002` | `2026-12-06` | `Builds/Android/2048_Duman_Test.apk`, `Builds/Windows/2048_Duman.exe`, `Project_Report/7_Gun_Calisma_Raporu.docx` |
| `TD-004` | Oyun Alanı Mimarisi (UI Canvas vs 2D Sprite) | `Onaylandı` | Unity UI Canvas (`com.unity.ugui 2.0.0`, `CanvasScaler` `960×1340` `Expand`, `SafeAreaController`, `GridLayoutGroup` 4×4, ayrı `SlideLayer` havuzu) — saf C# `BoardModel` arayüzden ayrıldı | `REQ-019`, `REQ-020` | `2026-12-06` | `Assets/Scripts/UI/BoardUIView.cs`, `SafeAreaController.cs`, `TileAnimationController.cs` |
| `TD-005` | Giriş (Input) ve Kontrol Yaklaşımı | `Onaylandı` | Legacy Unity Input Manager (`activeInputHandler: 0`) — Windows Ok Tuşları + WASD ve Android tek-kaydırma dokunmatik kontrol (`InputHandler.cs`: yalnızca `Selectable` butonları filtreleyen `IsPointerOverInteractiveUI` + DPI uyumlu eşik, `CHG-008`) | `REQ-016`, `REQ-020`, `SCOPE-001`, `SCOPE-002` | `2026-12-06` | `Assets/Scripts/Input/InputHandler.cs`, `AI_Documentation/AI_Code_Change_Log.md` (`CHG-008`) |
| `TD-006` | Veri Saklama Yöntemi (High Score ve Ayarlar) | `Onaylandı` | `PlayerPrefs` (`Puzzle2048_BestScore`, `Puzzle2048_SfxEnabled`, `Puzzle2048_MusicEnabled`, `Puzzle2048_VibrationEnabled` — `ÇIKIŞ` anında `PlayerPrefs.Save()`, `CHG-007`) | `REQ-011`, `REQ-014` | `2026-12-06` | `GameController.cs`, `GameSettings.cs`, `Evidence/Screenshots/Day3_Builds/` |
| `TD-007` | Kayıt / İsim Sistemi Gerekliliği | `Karar Bekliyor` *(Koşullu — `REQ-015`)* | `REQ-015` "gerekliyse" koşulludur. Tek oyunculu 2048 bulmaca yapısında otomatik `PlayerPrefs` skor/ayar kaydı (`TD-006`) yeterli görüldüğünden ayrı oyuncu isim girişi uygulanmamıştır. | `REQ-015` | `2026-12-06` | `Documentation/Technical_Decisions.md`, `Documentation/Requirements_Checklist.md` |
| `TD-008` | Titreşim (Haptic/Vibration) Yönetimi | `Onaylandı` *(Gerçek Android Cihazda Doğrulandı)* | `GameSettings.VibrationEnabled` kontrolü ile yalnızca `#if UNITY_ANDROID && !UNITY_EDITOR` altında `Handheld.Vibrate()`; Windows/Editor'da güvenli no-op. 7. günde gerçek Android telefonda doğrulandı. | `REQ-011`, `SCOPE-001`, `SCOPE-002` | `2026-12-06` | `Assets/Scripts/Audio/AudioFeedbackHook.cs`, `Project_Report/7_Gun_Calisma_Raporu.docx` |
| `TD-009` | Kullanılacak AI Araçları Seti | `Onaylandı` | Kod/Unity/test/derleme/raporlama: Antigravity (`TOOL-001`, `TOOL-005`–`TOOL-009`). Logo & Google Play Feature Graphic (`TOOL-002`): Google Gemini. 6 SFX (`TOOL-003`) & 30s BGM (`TOOL-004`): ElevenLabs (üretildi ve projeye entegre edildi). Planlama/denetim (`TOOL-007`): ChatGPT. | `REQ-002`, `REQ-006` | `2026-12-06` | `AI_Documentation/AI_Tools_Inventory.md`, `AI_Documentation/Asset_Generation_Log.md` |
| `TD-010` | Versiyon Kontrol ve Commit Düzeni | `Onaylandı` | GitHub `2048-Puzzle-Game` (`main`, son commit `5a32f1e`), gün bazlı temiz commitler; `.gitignore` ile `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `Builds/`, `*.docx`, `*.keystore`, `*.jks`, `Keystore/` ve `Backup_*/` depo dışında tutulur. | `REQ-001`, `REQ-005` | `2026-12-06` | `.gitignore`, Git commit geçmişi (`5a32f1e`) |
| `TD-011` | Ses Kanalı (`AudioMixer` vs Çift `AudioSource`) ve Animasyon Havuzu | `Onaylandı` | `SfxAudioSource` + `MusicAudioSource` (`AudioFeedbackHook.cs`, `0.85`/`0.55` ses dengesi, Pause `%40` ducking, `0.06s` merge anti-stacking, Android APK kararlılığı için BGM `CompressedInMemory` + `preloadAudioData=true` — `CHG-008`); animasyonlar için 16'lı `SlideLayer` havuzu | `REQ-017`, `REQ-018`, `REQ-019` | `2026-12-06` | `AudioFeedbackHook.cs`, `TileAnimationController.cs`, `AI_Code_Change_Log.md` (`CHG-008`) |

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
- **Durum:** Onaylandı (06.12.2026 itibarıyla her iki platformda derlenip test edildi)
- **Tarih:** `2026-12-02` (Güncelleme: `2026-12-06`)
- **İlgili Gereksinim ID:** `SCOPE-001`, `SCOPE-002` *(Hedef platform kapsamı)*
- **Karar:** Oyun **Android** (`IL2CPP`, `ARM64`, Min API 23 / Target API 36, `com.elifduman.duman2048`) ve **Windows/PC** (`x86_64`, 1920×1080) için geliştirilmiş; **iOS** kapsam dışı bırakılmıştır.
- **Alternatifler:** Yalnızca PC veya iOS dahil çoklu platform.
- **Seçim Nedeni:** Geliştirme ortamında Windows ve Android derleme modülleri hazırdır; iOS için macOS/Xcode donanımı gerekmemektedir.
- **Etkileri / Riskler:** Hem dikey mobil ekranlara hem de PC ekranlarına uyum `CanvasScaler (Expand 960×1340)` + `SafeAreaController` ile çözülmüştür. Google Play `.aab` yüklemesi için ayrıca kullanıcı şifreli Release Keystore gerekir.
- **Kanıt Dosyası:** `Builds/Windows/2048_Duman.exe`, `Builds/Android/2048_Duman_Test.apk`, `Project_Report/7_Gun_Calisma_Raporu.docx`

### TD-005: Kontroller (Android Dokunmatik ve PC Klavye)
- **Durum:** Onaylandı (Legacy Input Manager — `activeInputHandler: 0`)
- **Tarih:** `2026-12-02` (Güncelleme: `2026-12-06`)
- **İlgili Gereksinim ID:** `REQ-016`, `REQ-020`, `SCOPE-001`, `SCOPE-002`
- **Karar:** Legacy Input Manager (`activeInputHandler: 0`) ile Android üzerinde dokunmatik kaydırma (`IsPointerOverInteractiveUI` + DPI uyumlu eşik, `CHG-008`), PC üzerinde klavye yön tuşları + WASD kontrolleri uygulanmıştır.
- **Alternatifler:** Unity yeni Input System veya yalnızca fare/gamepad.
- **Seçim Nedeni:** 2048 oynanışı için mobilde kaydırma (swipe) ve PC'de yön tuşları/WASD en doğal ve düşük gecikmeli kontrol yöntemidir.
- **Etkileri / Riskler:** Gerçek Android telefonda tam ekran Canvas yüzünden tespit edilen dokunmatik engelleme sorunu `CHG-008` ile giderilip tekrar doğrulanmıştır.
- **Kanıt Dosyası:** `Assets/Scripts/Input/InputHandler.cs`, `AI_Documentation/AI_Code_Change_Log.md` (`CHG-008`), `Project_Report/7_Gun_Calisma_Raporu.docx`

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
