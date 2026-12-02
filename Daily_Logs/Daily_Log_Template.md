# Günlük Geliştirme Kaydı Şablonu (Daily Log Template)

> **Kullanım Kuralı (`REQ-001`):** Her geliştirme günü için bu şablon kopyalanarak `Daily_Logs/YYYY-MM-DD_Log.md` adıyla yeni bir dosya oluşturulmalıdır. Yapılmayan işlemler tamamlandı olarak yazılmamalıdır.

---

## Günlük Bilgileri

| Alan | Değer |
| :--- | :--- |
| **Tarih** | `YYYY-MM-DD` |
| **Kayıt ID** | `LOG-XXX` |
| **Çalışan / Öğrenci** | Elif Duman |
| **İlgili Faz / Görev ID** | `TASK-XXX` |
| **İlgili Gereksinim ID'leri** | `REQ-XXX` |
| **Günün Durumu** | `Başlanmadı` / `Devam Ediyor` / `Tamamlandı` |

---

## 1. Günün Hedefi
- [Bugün hangi geliştirme adımının yapılacağı kısa ve net biçimde yazılır.]

---

## 2. Yapılan İşlemler (Adım Adım)
1. **[Saat / Sıra]:** [Yapılan işlem]
   - **İlgili Dosya:** `[dosya/yolu]`
   - **Kanıt Dosyası:** `[Evidence/... veya AI_Documentation/...]`
2. **[Saat / Sıra]:** [Yapılan işlem]
   - **İlgili Dosya:** `[dosya/yolu]`
   - **Kanıt Dosyası:** `[Evidence/... veya AI_Documentation/...]`

---

## 3. Kullanılan Yapay Zekâ Araçları ve Kayıtlar
- **Kullanılan AI Aracı ID (`AI_Tools_Inventory.md`):** `TOOL-XXX`
- **Prompt ID (`Prompt_Archive.md`):** `PRM-XXX`
- **Orijinal Çıktı ID (`AI_Output_Registry.md`):** `OUT-XXX`
- **Kod Değişikliği ID (`AI_Code_Change_Log.md`):** `CHG-XXX`
- **Asset Üretim ID (`Asset_Generation_Log.md`):** `AST-XXX`

---

## 4. Öğrenci Doğrulaması ve Test Kontrolleri (`REQ-008`)
- [ ] AI çıktıları öğrenci tarafından satır satır / görsel / işitsel olarak incelendi.
- [ ] Çalışırlık kontrol edildi ve hatalar düzeltildi.
- **Doğrulama Kanıtı:** `[Evidence/Test_Evidence/... veya Test_Reports/Test_Results.md]`

---

## 5. Karşılaşılan Sorunlar ve Çözümler
| Sorun | Uygulanan Çözüm | Durum | Kanıt Dosyası |
| :--- | :--- | :--- | :--- |
| [Sorun açıklaması] | [Çözüm açıklaması] | `Devam Ediyor` / `Çözüldü` | `[Evidence/...]` |

---

## 6. Karar Bekleyen Konular / Sonraki Adım
- **Karar Bekleyen:** [Varsa `TD-XXX` referansı]
- **Bir Sonraki Gün Planı:** [Sıradaki `TASK-XXX`]
