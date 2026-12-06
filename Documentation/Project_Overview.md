# Proje Genel Bakışı (Project Overview)

## 1. Temel Proje Bilgileri

| Alan | Bilgi |
| :--- | :--- |
| **Proje Adı** | **2048: Duman** (`2048-Puzzle-Game`) |
| **GitHub Deposu** | `2048-Puzzle-Game` (`https://github.com/elifduman23/2048-Puzzle-Game.git`) |
| **Oyun Motoru** | Unity 6 LTS (`6000.0.63f1`) — 2D Built-in Render Pipeline (`REQ-020`, `TD-001`, `TD-002`) |
| **Hedef Platformlar** | Android (`SCOPE-001`, `com.elifduman.duman2048`) ve Windows/PC (`SCOPE-002`) — iOS hedef platform değildir (`TD-003`) |
| **Proje Türü** | Sayı Birleştirme / Bulmaca Oyunu |
| **Proje Durumu** | `Tamamlandı (06.12.2026 — 7. Gün Final Teslimi)` — `51/51` otomatik test, Windows `.exe`, gerçek Android `.apk` doğrulaması, Google Gemini logo/Store görselleri, ElevenLabs 6 SFX + 1 BGM ve `Project_Report/Final_Project_Report.docx` tamamlandı. *(Google Play `.aab` için kullanıcı keystore imzası opsiyonel açık adımdır.)* |
| **Geliştirici** | Elif Duman |

---

## 2. Proje Amacı ve Kalite Hedefi

Bu proje, Unity 6 (`6000.0.63f1`, 2D Built-in Render Pipeline) kullanılarak **Android** ve **Windows/PC** platformları için yayınlanabilir kalitede, tamamlanmış ve test edilmiş bir **2048 bulmaca oyunu** geliştirilmesini amaçlamaktadır.

Geliştirme süreci ilkeleri:
- Her geliştirme adımı tarihli kayıtlara geçirilir (`REQ-001`).
- Projede tek bir yapay zekâ aracına bağlı kalınmaz; planlama, kodlama, görsel, ses ve müzik için uygun farklı AI araçları değerlendirilir ve tüm araçlar, promptlar, ham çıktılar ve düzenlemeler belgelenir (`REQ-002` – `REQ-005`).
- Proje bileşenleri mümkün olduğunca AI araçlarıyla üretilir; elle çizilmiş veya hazır asset mağazasından indirilmiş materyal kullanılmaz (`REQ-006`, `REQ-007`).
- Tüm AI çıktılarının doğruluğu, çalışırlığı ve kalitesi geliştirici tarafından test edilip doğrulanır (`REQ-008`).
- Final proje raporu **Word (`.docx`)** formatında `Project_Report/Final_Project_Report.docx` konumunda hazırlanmıştır (`REQ-021`).

---

## 3. Temel Oyun ve Arayüz Kapsamı

Tüm zorunlu özellikler 06.12.2026 itibarıyla uygulanmış ve doğrulanmıştır; detaylı gereksinim takibi `Documentation/Requirements_Checklist.md` dosyasındadır:

- **Ekranlar ve Menüler:** Splash (`REQ-009`), Ana Menü (`REQ-010`, `OYNA`/`AYARLAR`/`ÇIKIŞ`), Ayarlar — ses / müzik / titreşim (`REQ-011`), Pause (`REQ-012`), Game Over ve Victory (`REQ-013`, `ANA MENÜ` dönüşü dahil).
- **Sistemler:** High Score (`REQ-014` — `PlayerPrefs` kalıcılığı PC ve Android'de doğrulandı), gerekliyse kayıt / isim sistemi (`REQ-015` — koşullu/`Karar Bekliyor`, otomatik `PlayerPrefs` kaydı kullanıldı, ek isim ekranı eklenmedi).
- **Etkileşim ve Geri Bildirim:** Çalışan butonlar (`REQ-016`), ElevenLabs 6 SFX (`REQ-017`), ElevenLabs 30s BGM (`REQ-018`), animasyonlar ve görsel geri bildirim (`REQ-019`), mobil `SafeAreaController`.
- **Motor ve Platformlar:** Unity 6 (`REQ-020`), Android (`SCOPE-001` — `Builds/Android/2048_Duman_Test.apk` gerçek telefonda doğrulandı; telefonda `2048` taşına ulaşarak Victory manuel doğrulanmadı) ve Windows/PC (`SCOPE-002` — `Builds/Windows/2048_Duman.exe` gerçek PC'de doğrulandı).

---

## 4. Proje Klasör Yapısı (`D:\2048`)

```text
D:\2048\
├── README.md
├── .gitignore
├── Assets/                  # Unity 6 (2D Built-in) proje içerikleri
│   ├── Animations/
│   ├── Art/ (Branding/, Icons/, Store/, UI_Rounded*.png)
│   ├── Audio/ (Music/bgm_minimal_dark_loop.wav, SFX/ 6 adet .wav)
│   ├── Prefabs/
│   ├── Scenes/ (MainScene.unity)
│   └── Scripts/ (Audio/, Core/, Editor/, Input/, UI/)
├── Builds/                  # Yerel derlemeler (.gitignore): Windows/2048_Duman.exe, Android/2048_Duman_Test.apk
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
│   ├── 2026-12-02_Log.md
│   └── 2026-12-05_Log.md    # Not: 2026-12-06_Log.md dosyası bulunmamaktadır; 6. ve 7. gün kayıtları Word raporlarındadır.
├── AI_Documentation/
│   ├── AI_Tools_Inventory.md
│   ├── Prompt_Archive.md
│   ├── AI_Output_Registry.md
│   ├── AI_Code_Change_Log.md
│   ├── Asset_Generation_Log.md
│   └── AI_Prompt_ve_Cikti_Arsivi.docx (yerel)
├── Project_Report/
│   ├── Final_Report_Outline.md
│   ├── 1_Gun_Calisma_Raporu.docx – 7_Gun_Calisma_Raporu.docx (yerel)
│   └── Final_Project_Report.docx (yerel — 25 alt başlık)
├── Test_Reports/
│   ├── Test_Plan.md
│   └── Test_Results.md
└── Evidence/
    ├── Screenshots/ (30 kök SS + Day7/ altında 7 gerçek PC/Android SS)
    ├── Original_AI_Outputs/ (7 ElevenLabs .opus + Gemini Logo + Gemini Feature Graphic)
    ├── Intermediate_Versions/ (4 yerel yedek klasörü — .gitignore)
    └── Test_Evidence/ (boş — loglar yerel Logs/, ekran görüntüleri Screenshots/ altındadır)
```

### Kanıt Klasörlerinin Kullanım Amacı

| Klasör | Kullanım Amacı | 06.12.2026 İtibarıyla Gerçek Durum |
| :--- | :--- | :--- |
| `Evidence/Screenshots/` | Oyun ekranları, Unity Editor ve gerçek cihaz ekran görüntüleri | 30 kök ekran görüntüsü + `Day7/` altında 7 gerçek Windows `.exe` / Android telefon kanıtı (toplam 37) |
| `Evidence/Original_AI_Outputs/` | AI araçlarının ürettiği ilk, düzenlenmemiş çıktılar (`REQ-004`) | 9 ham dosya mevcut (7 ElevenLabs `.opus`, `Gemini_2048_Duman_Logo.png`, `Gemini_FeatureGraphic_Original.png`) |
| `Evidence/Intermediate_Versions/` | AI çıktılarının geliştirici tarafından düzenlenmiş ara sürümleri / yedekler (`REQ-005`) | 4 yerel yedek klasörü (`Backup_2026-12-02`, `Backup_2026-12-05_Day5`, `Backup_2026-12-06_Day6`, `Backup_2026-12-06_Day7` — `.gitignore` ile yerel) |
| `Evidence/Test_Evidence/` | Test çalıştırma kanıtları (`REQ-008`) | Boş (yalnızca `.gitkeep`); otomatik test çıktıları yerel `Logs/day7_*.log` ve görseller `Evidence/Screenshots/` altındadır |

---

## 5. Karar Bekleyen / Açık Konular

Detaylı takip `Documentation/Technical_Decisions.md` dosyasındadır (`TD-001`–`TD-006` ve `TD-008`–`TD-011` onaylanıp uygulanmıştır):
- Kayıt / isim sistemi gerekliliği (`TD-007` / `REQ-015` — koşulludur; otomatik `PlayerPrefs` skor/ayar kaydı yeterli görüldüğünden ayrı isim ekranı eklenmemiştir).
- Google Play mağaza yayını için kullanıcı şifreli Release Keystore oluşturma ve `Builds/Android/2048_Duman_Release.aab` imzalama (yalnızca mağaza yayını hedeflendiğinde gereklidir).
