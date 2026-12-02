# AI Kod Değişiklik Kaydı (AI Code Change Log)

Bu belge, yapay zekâ tarafından üretilen kodlarda öğrenci tarafından yapılan her türlü düzeltme, iyileştirme, hata giderme ve uyarlama işlemini kanıtlarıyla birlikte takip eder (`REQ-005`, `REQ-008`).

> **Durum:** `Başlanmadı` — Bu aşamada hiçbir oyun kodu yazılmamıştır.

---

## Kod Değişiklik Özet Tablosu

| Değişiklik ID | Tarih | Hedef Kod Dosyası | İlgili Çıktı ID (`OUT-XXX`) | Değişiklik Türü (Hata Düzeltme / Uyarlama / İyileştirme) | Kısa Açıklama | Ara Sürüm Kanıtı (`Intermediate_Versions`) | Durum |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `CHG-001` | - | - | - | *(İlk AI kodu düzenlendiğinde doldurulacak)* | - | `Evidence/Intermediate_Versions/` | `Başlanmadı` |

---

## Detaylı Kod Değişikliği Kayıt Şablonu

AI tarafından üretilen bir kod dosyası üzerinde düzenleme yapıldığında aşağıdaki şablon doldurulmalıdır:

```markdown
### CHG-XXX: [Dosya Adı / Konu]
- **Tarih:** YYYY-MM-DD
- **İlgili Gereksinim ID:** `REQ-XXX`
- **Kaynak Prompt ID:** `PRM-XXX`
- **Orijinal AI Çıktısı:** `OUT-XXX` (`Evidence/Original_AI_Outputs/[dosya]`)
- **Ara Sürüm / Düzenlenmiş Kanıt:** `Evidence/Intermediate_Versions/[dosya]`
- **Tespit Edilen Sorun veya İhtiyaç:** [AI kodundaki hata, eksik veya Unity uyumsuzluğu]
- **Yapılan Değişiklik Özeti:** [Öğrencinin yaptığı düzeltme adımları]
- **Öğrenci Doğrulama Sonucu (`REQ-008`):** [Derleme ve test sonucu; ilgili `Test_Reports/Test_Results.md` ID'si]
```
