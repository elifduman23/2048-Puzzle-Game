# Test Sonuçları (Test Results)

Bu belge, `Test_Reports/Test_Plan.md` içinde tanımlanan test senaryolarının yürütülme sonuçlarını, tarihlerini, tespit edilen hataları ve kanıt dosyalarını kaydeder (`REQ-008`).

> **Genel Durum:** `Başlanmadı` — Henüz test çalıştırılmamıştır. Yapılmayan hiçbir test "Başarılı" olarak işaretlenmez.

---

## Test Özet İstatistikleri

| Metrik | Değer |
| :--- | :--- |
| Toplam Planlanan Test | 13 (`TST-001` – `TST-013`) |
| Çalıştırılan Test | 0 |
| Başarılı | 0 |
| Başarısız | 0 |
| Başlanmadı | 13 |
| Kapsam Dışı (Karara Bağlı) | 0 (`TST-010` — `Karar Bekliyor`) |

---

## Test Yürütme Tablosu

| Test ID | İlgili Gereksinim ID | Test Tarihi | Platform / Sürüm | Sonuç (`Başlanmadı` / `Başarılı` / `Başarısız` / `Kapsam Dışı`) | Tespit Edilen Hata / Not | Kanıt Dosyası |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TST-001` | `REQ-009` | - | - | `Başlanmadı` | - | `Evidence/Screenshots/Splash_Screen.png` |
| `TST-002` | `REQ-010`, `REQ-016` | - | - | `Başlanmadı` | - | `Evidence/Screenshots/Main_Menu.png` |
| `TST-003` | `REQ-011`, `REQ-016` | - | - | `Başlanmadı` | - | `Evidence/Screenshots/Settings_Menu.png` |
| `TST-004` | `REQ-012`, `REQ-016` | - | - | `Başlanmadı` | - | `Evidence/Screenshots/Pause_Menu.png` |
| `TST-005` | `REQ-020`, `SCOPE-002` | - | - | `Başlanmadı` | - | `Evidence/Screenshots/Gameplay_PC.png` |
| `TST-006` | `REQ-020`, `SCOPE-001` | - | - | `Başlanmadı` | - | `Evidence/Screenshots/Gameplay_Mobile.png` |
| `TST-007` | `REQ-013`, `REQ-016` | - | - | `Başlanmadı` | - | `Evidence/Screenshots/GameOver_Screen.png` |
| `TST-008` | `REQ-013`, `REQ-016` | - | - | `Başlanmadı` | - | `Evidence/Screenshots/Victory_Screen.png` |
| `TST-009` | `REQ-014` | - | - | `Başlanmadı` | - | `Evidence/Screenshots/HighScore_Evidence.png` |
| `TST-010` | `REQ-015` | - | - | `Başlanmadı` | `TD-007` (`Karar Bekliyor`) | `Evidence/Test_Evidence/` |
| `TST-011` | `REQ-017`, `REQ-018` | - | - | `Başlanmadı` | - | `Evidence/Test_Evidence/` |
| `TST-012` | `REQ-019` | - | - | `Başlanmadı` | - | `Evidence/Screenshots/Animations_Feedback.png` |
| `TST-013` | `REQ-007`, `REQ-008` | - | - | `Başlanmadı` | - | `AI_Documentation/Asset_Generation_Log.md` |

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
