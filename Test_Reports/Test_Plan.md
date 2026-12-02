# Test Planı (Test Plan)

Bu belge, **2048-Puzzle-Game** projesinde tüm temel gereksinimlerin, hedef platformların ve AI ile üretilen bileşenlerin doğruluğunu test etmek için uygulanacak test senaryolarını tanımlar (`REQ-008`, `REQ-016`, `REQ-020`).

> **Genel Test Durumu:** `Başlanmadı` — Bu aşamada henüz oyun kodu veya Unity sahnesi bulunmadığı için testler çalıştırılmamıştır.

---

## 1. Test Kapsamı ve Ortamları
- **Windows/PC Test Ortamı (`SCOPE-002`):** `Karar Bekliyor` (Windows sürümü ve çözünürlük belirlenecek)
- **Android Test Ortamı (`SCOPE-001`):** `Karar Bekliyor` (Android cihaz veya emülatör belirlenecek)
- **Not:** Oyun Unity 6 (`6000.0.63f1`, 2D Built-in) ile geliştirilmektedir (`REQ-020`); testler Android (`SCOPE-001`) ve Windows/PC (`SCOPE-002`) üzerinde yürütülecektir (iOS kapsam dışıdır).
- **Doğrulama Sorumlusu:** Öğrenci (`REQ-008`)

---

## 2. Test Senaryoları Listesi

| Test ID | İlgili Gereksinim ID | Test Konusu | Test Adımları | Beklenen Sonuç | Platform | Durum | Planlanan Kanıt Dosyası |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TST-001` | `REQ-009` | Splash Ekranı | Oyunu başlat. | Splash ekranı açılır ve belirlenen süre/etkileşim sonunda Ana Menüye geçer. | Android & Windows/PC | `Başlanmadı` | `Evidence/Screenshots/Splash_Screen.png` |
| `TST-002` | `REQ-010`, `REQ-016` | Ana Menü ve Butonlar | Ana Menüdeki tüm butonlara sırayla tıkla. | Her buton doğru ekranı/işlevi hatasız açar. | Android & Windows/PC | `Başlanmadı` | `Evidence/Screenshots/Main_Menu.png`, `Evidence/Test_Evidence/` |
| `TST-003` | `REQ-011`, `REQ-016` | Ayarlar (Ses / Müzik / Titreşim) | Ses, müzik ve titreşim ayarlarını değiştir, sahne değiştir ve oyunu yeniden başlat. | Ses efektleri ve müzik anlık açılıp kapanır/seviyesi değişir; Android'de titreşim ayarı çalışır; ayarlar korunur. | Android & Windows/PC | `Başlanmadı` | `Evidence/Screenshots/Settings_Menu.png`, `Evidence/Test_Evidence/` |
| `TST-004` | `REQ-012`, `REQ-016` | Pause (Duraklatma) Ekranı | Oyun sırasında Pause butonuna bas; Devam Et, Yeniden Başlat ve Ana Menü seçeneklerini dene. | Oyun duraklatılır, girişler kilitlenir ve butonlar beklenen şekilde çalışır. | Android & Windows/PC | `Başlanmadı` | `Evidence/Screenshots/Pause_Menu.png` |
| `TST-005` | `REQ-020`, `SCOPE-002` | 2048 Temel Oynanış (Windows/PC) | Klavye/fare kontrolleriyle 4 yöne kaydırma ve birleştirme yap. | Aynı sayılar doğru kuralla birleşir, her geçerli hamlede yeni karo üretilir, skor artar. | Windows/PC | `Başlanmadı` | `Evidence/Screenshots/Gameplay_PC.png`, `Evidence/Test_Evidence/` |
| `TST-006` | `REQ-020`, `SCOPE-001` | 2048 Temel Oynanış (Android) | Dokunmatik kaydırma (swipe) ile 4 yöne hamle yap. | Dokunmatik girişler gecikmesiz ve doğru yönde algılanır, arayüz ekrana sığar. | Android | `Başlanmadı` | `Evidence/Screenshots/Gameplay_Mobile.png`, `Evidence/Test_Evidence/` |
| `TST-007` | `REQ-013`, `REQ-016` | Game Over Ekranı | Geçerli hamle kalmayacak şekilde tahtayı doldur. | Game Over ekranı açılır, skor gösterilir, tekrar oyna/menü butonları çalışır. | Android & Windows/PC | `Başlanmadı` | `Evidence/Screenshots/GameOver_Screen.png` |
| `TST-008` | `REQ-013`, `REQ-016` | Victory Ekranı | 2048 karosuna ulaş (veya test senaryosuyla doğrula). | Victory ekranı açılır ve butonlar doğru çalışır. | Android & Windows/PC | `Başlanmadı` | `Evidence/Screenshots/Victory_Screen.png` |
| `TST-009` | `REQ-014` | High Score Sistemi | Mevcut en yüksek skoru geç, oyunu kapat ve yeniden aç. | Yeni High Score kaydedilir ve yeniden açılışta korunur. | Android & Windows/PC | `Başlanmadı` | `Evidence/Screenshots/HighScore_Evidence.png`, `Evidence/Test_Evidence/` |
| `TST-010` | `REQ-015` | Kayıt / İsim Sistemi (Koşullu) | Yalnızca `TD-007` kararı "gerekli" çıkarsa uygulanır (`Karar Bekliyor`). | Oyuncu adı/kaydı doğru kaydedilir ve yüklenir (gerekli değilse `Kapsam Dışı` işaretlenir). | Android & Windows/PC | `Başlanmadı` | `Documentation/Technical_Decisions.md`, `Evidence/Test_Evidence/` |
| `TST-011` | `REQ-017`, `REQ-018` | Ses Efektleri ve Müzik | Menüde ve oyun içi olaylarda ses ve müziği kontrol et. | AI ile üretilen ses efektleri ve müzik hatasız çalar; üst üste bozulma olmaz. | Android & Windows/PC | `Başlanmadı` | `AI_Documentation/Asset_Generation_Log.md`, `Evidence/Test_Evidence/` |
| `TST-012` | `REQ-019` | Temel Animasyon ve Görsel Geri Bildirim | Karo hareketi, birleşme, yeni karo çıkışı ve buton basma durumlarını gözlemle. | Temel animasyonlar ve görsel geri bildirimler akıcı ve anlaşılır çalışır. | Android & Windows/PC | `Başlanmadı` | `Evidence/Screenshots/Animations_Feedback.png`, `Evidence/Test_Evidence/` |
| `TST-013` | `REQ-007`, `REQ-008` | Asset Kaynağı ve AI Doğrulama Denetimi | Projedeki tüm görsel, ses ve kod dosyalarını AI kayıtlarıyla karşılaştır. | Elle çizilmiş veya Asset Store materyali yoktur; her AI çıktısı kayıtlı ve öğrenci onaylıdır. | Dokümantasyon | `Başlanmadı` | `AI_Documentation/Asset_Generation_Log.md`, `AI_Documentation/AI_Output_Registry.md` |
