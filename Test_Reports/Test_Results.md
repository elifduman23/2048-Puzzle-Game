# Test Sonuçları (Test Results)

Bu belge, `Test_Reports/Test_Plan.md` içinde tanımlanan test senaryolarının yürütülme sonuçlarını, tarihlerini, tespit edilen hataları ve kanıt dosyalarını kaydeder (`REQ-008`).

> **Genel Durum:** `Tamamlandı (06.12.2026 — 7. Gün Final Doğrulaması)` — Unity 6 batchmode üzerinde **51/51 otomatik test (`T01`–`T51`, `0` C# hatası, `0` uyarı, `0` Missing Script)** geçmiştir (`Logs/day7_chg009_tests.log`). Gerçek Windows PC (`2048_Duman.exe`) ve gerçek Android telefon (`2048_Duman_Test.apk`) testleri tamamlanmıştır. *Açık not:* Fiziksel Android telefonda `1988` skora kadar oynanmış olup `2048` taşına ulaşarak Victory ekranı telefon üzerinde manuel olarak doğrulanmamıştır (Victory ekranı Unity Editor ve otomatik testlerle `T09`, `T32`, `T51` doğrulanmıştır). `Evidence/Test_Evidence/` klasörü boştur; tüm görsel kanıtlar `Evidence/Screenshots/` (`Day7/` dahil) ve derleme/test günlükleri yerel `Logs/` klasöründe tutulmaktadır.

---

## Test Özet İstatistikleri

| Metrik | Değer |
| :--- | :--- |
| Otomatik Unity 6 Test Paketi (`T01` – `T51`) | **51 / 51 Başarılı** (`0` hata, `0` uyarı — `Logs/day7_chg009_tests.log`) |
| Toplam Planlanan Senaryo (`TST-001` – `TST-013`) | 13 |
| Çalıştırılan Senaryo | 12 |
| Başarılı | 12 *(Not: `TST-008` Victory Unity Editor + otomatik testte doğrulandı; gerçek Android telefonda 2048 taşına ulaşılmadı)* |
| Başarısız | 0 *(Tespit edilen hatalar `CHG-001`–`CHG-009` ile düzeltilip tekrar doğrulandı)* |
| Başlanmadı | 0 |
| Kapsam Dışı / Karar Bekliyor (Koşullu) | 1 (`TST-010` / `REQ-015` — `TD-007`; otomatik `PlayerPrefs` skor/ayar kaydı mevcut, ek isim sistemi uygulanmadı) |

---

## Test Yürütme Tablosu

| Test ID | İlgili Gereksinim ID | Test Tarihi | Platform / Sürüm | Sonuç (`Başlanmadı` / `Başarılı` / `Başarısız` / `Kapsam Dışı`) | Tespit Edilen Hata / Not | Kanıt Dosyası |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TST-001` | `REQ-009` | `2026-12-06` | Unity 6, Windows `.exe`, Android `.apk` | `Başarılı` | 2.4s otomatik geçiş + dokunarak/tuşla geçme, `T35`–`T37` geçti | `Evidence/Screenshots/Day3_Brand_Splash.png`, `Evidence/Screenshots/Day3_Brand_Mobile_Splash_Portrait.png` |
| `TST-002` | `REQ-010`, `REQ-016` | `2026-12-06` | Unity 6, Windows `.exe`, Android `.apk` | `Başarılı` | Windows tam ekranda çıkış eksikliği yakalandı → `CHG-007` ile `ÇIKIŞ` eklendi (`T34`, `T38`, `T49`) | `Evidence/Screenshots/Day3_Brand_MainMenu.png`, `Evidence/Screenshots/Day3_Builds/Day3_Windows_MainMenu_Quit.png`, `Day3_Android_RealPhone_MainMenu.png` |
| `TST-003` | `REQ-011`, `REQ-016` | `2026-12-06` | Unity 6, Windows `.exe`, Android `.apk` | `Başarılı` | Ses, müzik, titreşim tercihleri `PlayerPrefs` ile kalıcı (`T17`, `T29`–`T31`) | `Evidence/Screenshots/Day3_Builds/Day3_Windows_Settings.png`, `Evidence/Screenshots/Day2_Editor_Settings.png` |
| `TST-004` | `REQ-012`, `REQ-016` | `2026-12-06` | Unity 6, Windows `.exe`, Android `.apk` | `Başarılı` | `Time.timeScale=0/1`, müzik `%40` ducking, `DEVAM ET`/`YENİDEN BAŞLAT`/`ANA MENÜ` doğrulandı (`T18`–`T22`, `T39`) | `Evidence/Screenshots/Day3_Brand_Pause.png`, `Evidence/Screenshots/Day3_Builds/Day3_Windows_Pause.png` |
| `TST-005` | `REQ-020`, `SCOPE-002` | `2026-12-06` | Windows x64 (`2048_Duman.exe`) | `Başarılı` | 1920×1080 tam ekran, Ok/WASD kontrolleri, skor `232`, `CHG-002` & `CHG-007` sonrası hatasız | `Evidence/Screenshots/Day3_Builds/Day3_Windows_Gameplay.png`, `Day3_Windows_MainMenu_Quit.png` |
| `TST-006` | `REQ-020`, `SCOPE-001` | `2026-12-06` | Fiziksel Android Telefon (`2048_Duman_Test.apk`) | `Başarılı` | İlk APK'da dokunmatik kaydırma ve BGM başlamama hatası yakalandı → `CHG-008` ile düzeltildi (`T50`), telefonda `1988` en yüksek skora ulaşıldı | `Evidence/Screenshots/Day3_Builds/Day3_Android_RealPhone_MainMenu.png`, `Day3_Android_RealPhone_GameOver.png` |
| `TST-007` | `REQ-013`, `REQ-016` | `2026-12-06` | Unity 6, Windows `.exe`, Android `.apk` | `Başarılı` | Telefonda Game Over ekranında `ANA MENÜ` eksikliği yakalandı → `CHG-009` ile eklendi (`T51`), telefonda `Skor: 1348` ile doğrulandı | `Evidence/Screenshots/Day3_Builds/Day3_Android_RealPhone_GameOver.png`, `Evidence/Screenshots/Day2_GameOver_Live.png` |
| `TST-008` | `REQ-013`, `REQ-016` | `2026-12-06` | Unity 6 Editor & Otomatik Test (`T09`, `T32`, `T51`) | `Başarılı` *(PC/Editor & Otomatik)* | `DEVAM ET`, `YENİ OYUN` ve `CHG-009` `ANA MENÜ` doğrulandı. *Not:* Fiziksel Android telefonda `2048` taşına ulaşarak Victory ekranı manuel doğrulanmadı. | `Evidence/Screenshots/Day2_Anim_Victory_1920x1080.png`, `Evidence/Screenshots/Day2_Anim_Editor_Victory.png` |
| `TST-009` | `REQ-014` | `2026-12-06` | Windows `.exe` (`232`) & Android `.apk` (`1988`) | `Başarılı` | Uygulama kapatılıp açıldığında `PlayerPrefs` (`Puzzle2048_BestScore`) korunduğu her iki platformda doğrulandı (`T13`, `T38`) | `Evidence/Screenshots/Day3_Builds/Day3_Windows_MainMenu_Quit.png`, `Day3_Android_RealPhone_MainMenu.png` |
| `TST-010` | `REQ-015` | `2026-12-06` | Tüm Platformlar | `Kapsam Dışı` *(Koşullu — `TD-007`)* | `REQ-015` "gerekliyse kayıt/isim sistemi" koşulludur; 2048 için otomatik `PlayerPrefs` skor/ayar kaydı kullanıldı, ayrı oyuncu isim girişi eklenmedi. | `Documentation/Technical_Decisions.md` (`TD-006`, `TD-007`) |
| `TST-011` | `REQ-017`, `REQ-018` | `2026-12-06` | Unity 6, Windows `.exe`, Android `.apk` | `Başarılı` | ElevenLabs 6 SFX + 1 BGM (`30.0s`) bağlandı; Android BGM `CHG-008` (`CompressedInMemory` + `preloadAudioData=true`) sonrası gerçek telefonda doğrulandı (`T33`, `T50`) | `Evidence/Screenshots/Day3_Audio_ElevenLabs_Assets.png`, `Evidence/Screenshots/Day3_Audio_Unity_Folders.png` |
| `TST-012` | `REQ-019` | `2026-12-06` | Unity 6, Windows `.exe`, Android `.apk` | `Başarılı` | Spawn, slide, merge punch (`TileAnimationController` 16 slot), buton ve kazanma efektleri doğrulandı (`T23`–`T28`, `T32`, `CHG-003`) | `Evidence/Screenshots/Day2_Anim_Editor_Inspector.png`, `Evidence/Screenshots/Day2_Anim_Victory_1920x1080.png` |
| `TST-013` | `REQ-007`, `REQ-008` | `2026-12-06` | Tüm Proje | `Başarılı` | Sıfır Asset Store / elle çizim; tüm görsel/ses/kod kanıtları (`OUT-001`–`OUT-072`, `CHG-001`–`CHG-009`, `PRM-001`–`PRM-018`) doğrulandı | `AI_Documentation/Asset_Generation_Log.md`, `Project_Report/Final_Project_Report.docx` |

---

## Hata Kayıt Şablonu (Başarısız Testler İçin)

```markdown
### BUG-XXX: [Kısa Hata Başlığı]
- **Tarih:** YYYY-MM-DD
- **İlgili Test ID:** `TST-XXX`
- **İlgili Gereksinim ID:** `REQ-XXX`
- **Hata Açıklaması:** [Ne oldu? Beklenen neydi?]
- **Çözüm / Kod Değişikliği ID:** `CHG-XXX` (`AI_Documentation/AI_Code_Change_Log.md`)
- **Tekrar Test Sonucu:** `Başlanmadı` / `Başarılı`
- **Kanıt Dosyası:** `Evidence/Test_Evidence/[dosya]`
```
