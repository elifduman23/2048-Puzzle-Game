# Asset Üretim Kaydı (Asset Generation Log)

Bu belge, oyunda kullanılacak tüm görsel, ses efekti, müzik ve arayüz materyallerinin yapay zekâ ile üretim sürecini kaydeder (`REQ-006`, `REQ-007`, `REQ-017`, `REQ-018`).

> **Önemli Kural (`REQ-007`):** Projede elle çizilmiş veya hazır asset mağazasından (Unity Asset Store vb.) indirilmiş hiçbir materyal kullanılmayacaktır. Her asset mutlaka bir AI aracına, prompt kaydına ve orijinal çıktı kanıtına bağlanmalıdır.

> **Durum:** `Devam Ediyor` — 06.12.2026 (6. Gün) itibarıyla Google Gemini ile kullanıcı tarafından üretilen `2048: Duman` marka logosu (`AST-001`, `AST-002`) Unity projesine entegre edilmiş, Android ikon türevleri hazırlanmış ve 5. günde üretilen ElevenLabs 6 SFX + 1 BGM (`AST-005`, `AST-006`) korunmuştur.

---

## Planlanan Asset Kategorileri ve Kayıt Tablosu

| Asset ID | Asset Adı / Amacı | Tür (Görsel / SFX / Müzik / UI) | Kullanılan AI Aracı (`TOOL-XXX`) | Prompt ID (`PRM-XXX`) | Orijinal Çıktı (`OUT-XXX`) | Son İşlem / Düzenleme (Varsa) | Durum | İlgili Gereksinim ID | Kanıt Dosyası |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `AST-001` | `2048: Duman` Marka Logosu (Splash & Ana Menü — `2048×2048` PNG, değiştirilmeden) | Görsel / UI | `TOOL-002` (Google Gemini — kullanıcı üretimi) | `PRM-017` | `OUT-064` (`Gemini_2048_Duman_Logo.png`) | Orijinal görsel değiştirilmeden `Sprite (2D and UI)` (`maxSize=1024`, `preserveAspect=true`) olarak Splash ve Ana Menüye entegre edildi | `Entegre Edildi (T34 GEÇTİ)` | `REQ-006`, `REQ-007`, `REQ-009`, `REQ-010` | `Evidence/Original_AI_Outputs/Gemini_2048_Duman_Logo.png`, `Assets/Art/Branding/2048_Duman_Logo.png` |
| `AST-002` | Android Uygulama İkonu Türevleri (`AppIcon_512`, `Adaptive_Foreground_432`, `Adaptive_Background_432`) | Görsel / İkon | `TOOL-002` (Google Gemini logosundan 1:1 ölçekli türev) | `PRM-017` | `OUT-064` | Tasarım değiştirilmeden 1:1 ölçeklendi ve Android Adaptive/Legacy/Round slotlarına bağlandı *(Not: Foreground opak arka planlıdır; şeffaf foreground istenirse sonradan kolayca değiştirilebilir)* | `Altyapı Hazır (T34 GEÇTİ)` | `REQ-006`, `REQ-007`, `SCOPE-001` | `Assets/Art/Icons/`, `ProjectSettings/ProjectSettings.asset` |
| `AST-003` | Buton ve İkon Seti (Oynat, Ayarlar, Duraklat, Ses, Müzik, Titreşim vb.) | Görsel / UI | `Karar Bekliyor` | - | - | - | `Başlanmadı` | `REQ-006`, `REQ-007`, `REQ-011`, `REQ-016` | `Evidence/Original_AI_Outputs/` |
| `AST-004` | 2048 Oyun Tahtası ve Sayı Karoları Görselleri | Görsel | `Karar Bekliyor` | - | - | - | `Başlanmadı` | `REQ-006`, `REQ-007`, `REQ-019`, `REQ-020` | `Evidence/Original_AI_Outputs/` |
| `AST-005` | 6 SFX (`sfx_button_click`, `sfx_tile_move`, `sfx_tile_merge`, `sfx_tile_spawn`, `sfx_victory`, `sfx_game_over` — `.wav`, 48kHz, `0.49s`–`1.36s`) | SFX | `TOOL-003` (ElevenLabs `elevenlabs.io`) | `PRM-014` | `OUT-061` (6 ham `.opus` + CloudConvert `.wav`) | CloudConvert ile OPUS→WAV; Unity import: Mono, `DecompressOnLoad`, Vorbis `0.7`; `AudioFeedbackHook` + `SfxAudioSource` bağlandı | `Entegre Edildi (T33 GEÇTİ)` | `REQ-006`, `REQ-007`, `REQ-017` | `Evidence/Screenshots/Day5_ElevenLabs_Assets.png`, `Evidence/Original_AI_Outputs/*.opus`, `Assets/Audio/SFX/*.wav` |
| `AST-006` | Arka Plan Müziği (`bgm_minimal_dark_loop.wav` — 48kHz Stereo, `30.00s`, `5.49 MB`) | Müzik | `TOOL-004` (ElevenLabs `elevenlabs.io`) | `PRM-014` | `OUT-061` (1 ham `.opus` + CloudConvert `.wav`) | CloudConvert ile OPUS→WAV; Unity import: Stereo, `Streaming`, Vorbis `0.7`; `AudioFeedbackHook` + `MusicAudioSource` (loop, Pause `%40` ducking) bağlandı | `Entegre Edildi (T33 GEÇTİ)` | `REQ-006`, `REQ-007`, `REQ-018` | `Evidence/Screenshots/Day5_ElevenLabs_Assets.png`, `Evidence/Original_AI_Outputs/*.opus`, `Assets/Audio/Music/bgm_minimal_dark_loop.wav` |

---

## Asset Üretim Not Şablonu

```markdown
### AST-XXX: [Asset Adı]
- **Tarih:** YYYY-MM-DD
- **AI Aracı:** `TOOL-XXX`
- **Prompt ID:** `PRM-XXX`
- **Orijinal Çıktı Kanıtı:** `Evidence/Original_AI_Outputs/[dosya]`
- **Unity İçe Aktarma / Optimizasyon Notu:** [Kırpma, boyutlandırma, format dönüştürme vb. yapıldıysa yazılır ve ara sürüm kaydedilir.]
- **Ara Sürüm Kanıtı (Varsa):** `Evidence/Intermediate_Versions/[dosya]`
- **Uygunluk Onayı (`REQ-007` & `REQ-008`):** [ ] Elle çizim/Asset Store yok — [ ] Öğrenci tarafından doğrulandı
```
