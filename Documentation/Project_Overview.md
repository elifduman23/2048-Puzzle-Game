# Proje Genel Bakışı (Project Overview)

## 1. Temel Proje Bilgileri

| Alan | Bilgi |
| :--- | :--- |
| **Proje Adı** | 2048 Bulmaca Oyunu |
| **GitHub Deposu** | `2048-Puzzle-Game` (`https://github.com/elifduman23/2048-Puzzle-Game.git`) |
| **Oyun Motoru** | Unity 6 LTS (`6000.0.63f1`) — 2D Built-in Render Pipeline (`REQ-020`, `TD-001`, `TD-002`) |
| **Hedef Platformlar** | Android (`SCOPE-001`) ve Windows/PC (`SCOPE-002`) — iOS hedef platform değildir (`TD-003`) |
| **Proje Türü** | Sayı Birleştirme / Bulmaca Oyunu |
| **Proje Durumu** | `Devam Ediyor` — Unity 6 proje iskeleti ve dokümantasyon hazır; 2048 oyun mekanikleri ve asset üretimi `Başlanmadı` |
| **Geliştirici** | Elif Duman |

---

## 2. Proje Amacı ve Kalite Hedefi

Bu proje, Unity 6 (`6000.0.63f1`, 2D Built-in Render Pipeline) kullanılarak **Android** ve **Windows/PC** platformları için yayınlanabilir kalitede, tamamlanmış ve test edilmiş bir **2048 bulmaca oyunu** geliştirilmesini amaçlamaktadır.

Geliştirme süreci ilkeleri:
- Her geliştirme adımı tarihli kayıtlara geçirilir (`REQ-001`).
- Projede tek bir yapay zekâ aracına bağlı kalınmaz; planlama, kodlama, görsel, ses ve müzik için uygun farklı AI araçları değerlendirilir ve tüm araçlar, promptlar, ham çıktılar ve düzenlemeler belgelenir (`REQ-002` – `REQ-005`).
- Proje bileşenleri mümkün olduğunca AI araçlarıyla üretilir; elle çizilmiş veya hazır asset mağazasından indirilmiş materyal kullanılmaz (`REQ-006`, `REQ-007`).
- Tüm AI çıktılarının doğruluğu, çalışırlığı ve kalitesi geliştirici tarafından test edilip doğrulanır (`REQ-008`).
- Final proje raporu geliştirme tamamlandığında **Word (`.docx`)** formatında hazırlanacaktır (`REQ-021`).

---

## 3. Temel Oyun ve Arayüz Kapsamı

Tüm oyun özelliklerinin başlangıç durumu `Başlanmadı` olup detaylı takip `Documentation/Requirements_Checklist.md` dosyasındadır:

- **Ekranlar ve Menüler:** Splash (`REQ-009`), Ana Menü (`REQ-010`), Ayarlar — ses / müzik / titreşim (`REQ-011`), Pause (`REQ-012`), Game Over ve Victory (`REQ-013`).
- **Sistemler:** High Score (`REQ-014`), gerekliyse kayıt / isim sistemi (`REQ-015` — `Karar Bekliyor`).
- **Etkileşim ve Geri Bildirim:** Çalışan butonlar (`REQ-016`), ses efektleri (`REQ-017`), müzik (`REQ-018`), temel animasyon ve görsel geri bildirim (`REQ-019`).
- **Motor ve Platformlar:** Unity 6 (`REQ-020`), Android (`SCOPE-001`) ve Windows/PC (`SCOPE-002`) — iOS kapsam dışıdır.

---

## 4. Proje Klasör Yapısı (`D:\2048`)

```text
D:\2048\
├── README.md
├── .gitignore
├── Assets/                  # Unity 6 (2D Built-in) proje içerikleri
│   ├── Animations/
│   ├── Art/
│   ├── Audio/ (Music/, SFX/)
│   ├── Prefabs/
│   ├── Scenes/ (MainScene.unity)
│   └── Scripts/ (Audio/, Core/, Input/, UI/)
├── Packages/
├── ProjectSettings/
├── Documentation/
│   ├── Project_Overview.md
│   ├── Project_Roadmap.md
│   ├── Requirements_Checklist.md
│   └── Technical_Decisions.md
├── Daily_Logs/
│   ├── Daily_Log_Template.md
│   ├── 2026-12-01_Log.md
│   └── 2026-12-02_Log.md
├── AI_Documentation/
│   ├── AI_Tools_Inventory.md
│   ├── Prompt_Archive.md
│   ├── AI_Output_Registry.md
│   ├── AI_Code_Change_Log.md
│   └── Asset_Generation_Log.md
├── Project_Report/
│   └── Final_Report_Outline.md
├── Test_Reports/
│   ├── Test_Plan.md
│   └── Test_Results.md
└── Evidence/
    ├── Screenshots/ (Unity_Project_Setup.png)
    ├── Original_AI_Outputs/
    ├── Intermediate_Versions/
    └── Test_Evidence/
```

### Kanıt Klasörlerinin Kullanım Amacı

| Klasör | Kullanım Amacı | 02.12.2026 İtibarıyla Durum |
| :--- | :--- | :--- |
| `Evidence/Screenshots/` | Oyun ekranları ve Unity kurulum ekran görüntüleri | `Unity_Project_Setup.png` mevcut |
| `Evidence/Original_AI_Outputs/` | AI araçlarının ürettiği ilk, düzenlenmemiş çıktılar (kod, görsel, ses, müzik) (`REQ-004`) | Boş (yalnızca `.gitkeep`) |
| `Evidence/Intermediate_Versions/` | AI çıktılarının geliştirici tarafından düzenlenmiş ara sürümleri (`REQ-005`) | Boş (yalnızca `.gitkeep`) |
| `Evidence/Test_Evidence/` | Test çalıştırma kanıtları (ekran kaydı, log, ekran görüntüsü) (`REQ-008`) | Boş (yalnızca `.gitkeep`) |

---

## 5. Karar Bekleyen Konular

Detaylı takip `Documentation/Technical_Decisions.md` dosyasındadır:
- Oyun alanı mimarisi — UI Canvas / 2D Sprite (`TD-004`)
- Unity Input paketi seçimi (`TD-005`)
- Veri saklama yöntemi (`TD-006`) ve kayıt/isim sistemi gerekliliği (`TD-007`)
- Titreşim yönetimi (`TD-008`)
- Kodlama, görsel, ses ve müzik üretim AI araçları (`TD-009`)
- Branch / commit düzeni (`TD-010`)
