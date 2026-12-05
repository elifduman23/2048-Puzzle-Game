# Asset Üretim Kaydı (Asset Generation Log)

Bu belge, oyunda kullanılacak tüm görsel, ses efekti, müzik ve arayüz materyallerinin yapay zekâ ile üretim sürecini kaydeder (`REQ-006`, `REQ-007`, `REQ-017`, `REQ-018`).

> **Önemli Kural (`REQ-007`):** Projede elle çizilmiş veya hazır asset mağazasından (Unity Asset Store vb.) indirilmiş hiçbir materyal kullanılmayacaktır. Her asset mutlaka bir AI aracına, prompt kaydına ve orijinal çıktı kanıtına bağlanmalıdır.

> **Durum:** `Başlanmadı` — Bu aşamada hiçbir görsel veya ses üretilmemiştir.

---

## Planlanan Asset Kategorileri ve Kayıt Tablosu

| Asset ID | Asset Adı / Amacı | Tür (Görsel / SFX / Müzik / UI) | Kullanılan AI Aracı (`TOOL-XXX`) | Prompt ID (`PRM-XXX`) | Orijinal Çıktı (`OUT-XXX`) | Son İşlem / Düzenleme (Varsa) | Durum | İlgili Gereksinim ID | Kanıt Dosyası |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `AST-001` | Splash Ekranı Görseli / Logosu | Görsel / UI | `Karar Bekliyor` | - | - | - | `Başlanmadı` | `REQ-006`, `REQ-007`, `REQ-009` | `Evidence/Original_AI_Outputs/` |
| `AST-002` | Ana Menü ve Menü Arka Planları | Görsel / UI | `Karar Bekliyor` | - | - | - | `Başlanmadı` | `REQ-006`, `REQ-007`, `REQ-010` | `Evidence/Original_AI_Outputs/` |
| `AST-003` | Buton ve İkon Seti (Oynat, Ayarlar, Duraklat, Ses, Müzik, Titreşim vb.) | Görsel / UI | `Karar Bekliyor` | - | - | - | `Başlanmadı` | `REQ-006`, `REQ-007`, `REQ-011`, `REQ-016` | `Evidence/Original_AI_Outputs/` |
| `AST-004` | 2048 Oyun Tahtası ve Sayı Karoları Görselleri | Görsel | `Karar Bekliyor` | - | - | - | `Başlanmadı` | `REQ-006`, `REQ-007`, `REQ-019`, `REQ-020` | `Evidence/Original_AI_Outputs/` |
| `AST-005` | Ses Efektleri (Buton, Hareket, Birleştirme, Yeni Taş, Kazanma, Kaybetme — 6 dosya) | SFX | `TOOL-003` (ElevenLabs / Stable Audio Open) | `PRM-014` | Bekleniyor (sahte dosya üretilmedi) | `AudioFeedbackHook.cs` + `SfxAudioSource` hazır; kullanıcı dosyaları sağlayınca otomatik bağlanacak | `Prompt Hazır — Kullanıcı Üretimi Bekliyor` | `REQ-006`, `REQ-007`, `REQ-017` | `Evidence/Original_AI_Outputs/`, `Assets/Audio/SFX/` |
| `AST-006` | Arka Plan Müziği (Döngüsel Minimalist Koyu Tema — 1 dosya) | Müzik | `TOOL-004` (Stable Audio / Suno / MusicGen) | `PRM-014` | Bekleniyor (sahte dosya üretilmedi) | `AudioFeedbackHook.cs` + `MusicAudioSource` (loop, Pause ducking) hazır; kullanıcı dosyayı sağlayınca otomatik bağlanacak | `Prompt Hazır — Kullanıcı Üretimi Bekliyor` | `REQ-006`, `REQ-007`, `REQ-018` | `Evidence/Original_AI_Outputs/`, `Assets/Audio/Music/` |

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
