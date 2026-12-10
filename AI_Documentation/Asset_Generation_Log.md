# Asset Üretim Kaydı (Asset Generation Log)

Bu belge, oyunda kullanılacak tüm görsel, ses efekti, müzik ve arayüz materyallerinin yapay zekâ ile üretim sürecini kaydeder (`REQ-006`, `REQ-007`, `REQ-017`, `REQ-018`).

> **Önemli Kural (`REQ-007`):** Projede elle çizilmiş veya hazır asset mağazasından (Unity Asset Store vb.) indirilmiş hiçbir materyal kullanılmayacaktır. Her asset mutlaka bir AI aracına, prompt kaydına ve orijinal çıktı kanıtına bağlanmalıdır.

> **Durum:** `Tamamlandı (7. Gün — 06.12.2026)` — `2048: Duman` marka logosu (`AST-001`), Android ikonları (`AST-002`), Google Play Store Feature Graphic & Icon (`AST-007`), prosedürel 9-slice koyu tema UI sprite'ları (`AST-003`/`AST-004`) ve ElevenLabs 6 SFX + 1 BGM (`AST-005`, `AST-006`) eksiksiz entegre edilip gerçek Windows + Android cihazlarda doğrulandı.

---

## Planlanan Asset Kategorileri ve Kayıt Tablosu

| Asset ID | Asset Adı / Amacı | Tür (Görsel / SFX / Müzik / UI) | Kullanılan AI Aracı (`TOOL-XXX`) | Prompt ID (`PRM-XXX`) | Orijinal Çıktı (`OUT-XXX`) | Son İşlem / Düzenleme (Varsa) | Durum | İlgili Gereksinim ID | Kanıt Dosyası |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `AST-001` | `2048: Duman` Marka Logosu (Splash & Ana Menü — `2048×2048` PNG, değiştirilmeden) | Görsel / UI | `TOOL-002` (Google Gemini — kullanıcı üretimi) | `PRM-017` (tam orijinal prompt kayıtlı) | `OUT-064` (`Gemini_2048_Duman_Logo.png`) | Orijinal görsel değiştirilmeden `Sprite (2D and UI)` (`maxSize=1024`, `preserveAspect=true`) olarak Splash ve Ana Menüye entegre edildi | `Entegre Edildi (T34 & Tam Prompt Kanıtlı)` | `REQ-006`, `REQ-007`, `REQ-009`, `REQ-010` | `Evidence/Original_AI_Outputs/Gemini_2048_Duman_Logo.png`, `Assets/Art/Branding/2048_Duman_Logo.png` |
| `AST-002` | Android Uygulama İkonu Türevleri (`AppIcon_512`, `Adaptive_Foreground_432`, `Adaptive_Background_432`) | Görsel / İkon | `TOOL-002` (Google Gemini logosundan 1:1 ölçekli türev) | `PRM-017` | `OUT-064` | Tasarım değiştirilmeden 1:1 ölçeklendi ve Android Adaptive/Legacy/Round slotlarına bağlandı *(Not: Foreground opak arka planlıdır; şeffaf foreground istenirse sonradan kolayca değiştirilebilir)* | `Altyapı Hazır (T34 GEÇTİ)` | `REQ-006`, `REQ-007`, `SCOPE-001` | `Assets/Art/Icons/`, `ProjectSettings/ProjectSettings.asset` |
| `AST-003` | Prosedürel 9-Slice Yuvarlatılmış UI Buton/Kart/Çerçeve Sprite Seti (`UI_RoundedCard_32`, `UI_RoundedTile_20`, `UI_RoundedPill_64`, `UI_RoundedOutline_32`) | Görsel / UI | `TOOL-001` (Antigravity — C# prosedürel üretim; Asset Store / elle çizim yok) | `PRM-012` | `OUT-054` | Unity 9-slice (`SpriteBorder`) ile çözünürlükten bağımsız keskin koyu tema buton, kart ve kenarlık olarak entegre edildi | `Entegre Edildi (T45 GEÇTİ)` | `REQ-006`, `REQ-007`, `REQ-011`, `REQ-016` | `Assets/Art/UI_Rounded*.png` |
| `AST-004` | 2048 Oyun Tahtası ve Sayı Karoları Renk/Stil Sistemi (`TileVisualStyle.cs` + `UIThemePalette.cs`) | Görsel / UI | `TOOL-001` (Antigravity — Premium Dark Theme renk/tipografi sistemi) | `PRM-011`, `PRM-012` | `OUT-052`, `OUT-054` | 2'den 2048+'a kadar kontrastı yüksek altın vurgulu karo paleti ve yumuşak kayma/birleşme animasyonlarıyla doğrulandı | `Entegre Edildi (T43 GEÇTİ)` | `REQ-006`, `REQ-007`, `REQ-019`, `REQ-020` | `Assets/Scripts/UI/TileVisualStyle.cs`, `Evidence/Screenshots/Day7/Day7_Windows_Gameplay.png` |
| `AST-005` | 6 SFX (`sfx_button_click`, `sfx_tile_move`, `sfx_tile_merge`, `sfx_tile_spawn`, `sfx_victory`, `sfx_game_over` — `.wav`, 48kHz, `0.49s`–`1.36s`) | SFX | `TOOL-003` (ElevenLabs `elevenlabs.io`) | `PRM-014` | `OUT-061` (6 ham `.opus` + CloudConvert `.wav`) | CloudConvert ile OPUS→WAV; Unity import: Mono, `DecompressOnLoad`, Vorbis `0.7`; `AudioFeedbackHook` + `SfxAudioSource` bağlandı | `Entegre Edildi (T33 & Gerçek Cihaz GEÇTİ)` | `REQ-006`, `REQ-007`, `REQ-017` | `Evidence/Screenshots/Day5_ElevenLabs_Assets.png`, `Evidence/Original_AI_Outputs/*.opus`, `Assets/Audio/SFX/*.wav` |
| `AST-006` | Arka Plan Müziği (`bgm_minimal_dark_loop.wav` — 48kHz Stereo, `30.00s`, `5.49 MB`) | Müzik | `TOOL-004` (ElevenLabs `elevenlabs.io`) | `PRM-014` | `OUT-061` (1 ham `.opus` + CloudConvert `.wav`) | CloudConvert ile OPUS→WAV; 7. gün `CHG-008` ile Android APK kararlılığı için Stereo, `CompressedInMemory`, `preloadAudioData=true`, Vorbis `0.7` ve `0.55` ses seviyesi uygulandı | `Entegre Edildi (T50 & Gerçek Android GEÇTİ)` | `REQ-006`, `REQ-007`, `REQ-018` | `Evidence/Original_AI_Outputs/*.opus`, `Assets/Audio/Music/bgm_minimal_dark_loop.wav` |
| `AST-007` | Google Play Store Feature Graphic (`1024×500` PNG) & Store Listing İkonu (`512×512` PNG) | Görsel / Mağaza | `TOOL-002` (Google Gemini — kullanıcı üretimi) | `PRM-018` | `OUT-067` (`Gemini_FeatureGraphic_Original.png`, `2912×1440`) | Oranı bozulmadan merkez kırpma + Lanczos ölçekleme ile Google Play `1024×500` (`556 KB`) ve `512×512` (`287 KB`) hazırlandı | `Hazır (Google Play Şartlarına Uygun)` | `REQ-006`, `REQ-007`, `SCOPE-001` | `Evidence/Original_AI_Outputs/Gemini_FeatureGraphic_Original.png`, `Assets/Art/Store/FeatureGraphic_1024x500.png`, `Assets/Art/Store/PlayStore_Icon_512x512.png` |
| `AST-008` | UI Yazı Tipi (`LegacyRuntime.ttf` — Unity 6 Motor Yerleşik Fontu) | Font (Motor Yerleşik) | Unity 6 Engine (`Resources.GetBuiltinResource`) — harici Asset Store / elle çizim değil | Uygulanamaz | Motor yerleşik kaynak | Değiştirilmeden tüm başlık, skor, buton ve karo metinlerinde kullanıldı | `Entegre Edildi (Şeffaflık Kaydı)` | `REQ-007`, `REQ-020` | `Assets/Scripts/Editor/Game2048SceneBuilderAndTests.cs` (`L119`) |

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
