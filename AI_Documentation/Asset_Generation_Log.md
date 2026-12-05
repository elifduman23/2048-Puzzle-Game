# Asset Üretim Kaydı (Asset Generation Log)

Bu belge, oyunda kullanılacak tüm görsel, ses efekti, müzik ve arayüz materyallerinin yapay zekâ ile üretim sürecini kaydeder (`REQ-006`, `REQ-007`, `REQ-017`, `REQ-018`).

> **Önemli Kural (`REQ-007`):** Projede elle çizilmiş veya hazır asset mağazasından (Unity Asset Store vb.) indirilmiş hiçbir materyal kullanılmayacaktır. Her asset mutlaka bir AI aracına, prompt kaydına ve orijinal çıktı kanıtına bağlanmalıdır.

> **Durum:** `Devam Ediyor` — 05.12.2026 (5. Gün) itibarıyla 6 adet SFX (`AST-005`) ve 1 adet arka plan müziği (`AST-006`) ElevenLabs (`elevenlabs.io`) ile özgün olarak üretilmiş, ham `.opus` çıktıları `Evidence/Original_AI_Outputs/` altına arşivlenmiş, CloudConvert ile `.wav` formatına çevrilip Unity `MainScene.unity` içine bağlanmıştır (`7/7`, `T33` GEÇTİ). Harici görsel assetler (`AST-001`–`AST-004`) henüz başlanmamıştır.

---

## Planlanan Asset Kategorileri ve Kayıt Tablosu

| Asset ID | Asset Adı / Amacı | Tür (Görsel / SFX / Müzik / UI) | Kullanılan AI Aracı (`TOOL-XXX`) | Prompt ID (`PRM-XXX`) | Orijinal Çıktı (`OUT-XXX`) | Son İşlem / Düzenleme (Varsa) | Durum | İlgili Gereksinim ID | Kanıt Dosyası |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `AST-001` | Splash Ekranı Görseli / Logosu | Görsel / UI | `Karar Bekliyor` | - | - | - | `Başlanmadı` | `REQ-006`, `REQ-007`, `REQ-009` | `Evidence/Original_AI_Outputs/` |
| `AST-002` | Ana Menü ve Menü Arka Planları | Görsel / UI | `Karar Bekliyor` | - | - | - | `Başlanmadı` | `REQ-006`, `REQ-007`, `REQ-010` | `Evidence/Original_AI_Outputs/` |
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
