# 2048: DUMAN — GÜNCEL SÜRÜM WINDOWS VE ANDROID MANUEL TEST KONTROL LİSTESİ (18 MADDE)

**Yerel Kaynak Durumu:** `main` (`2cfb645` üzerine yerel `CHG-016` Tek Hamlelik Undo + `CHG-017` Android 60–120 FPS Performans Optimizasyonu — henüz GitHub'a push edilmedi)  
**Tasarım Kuralı Notu:** `GERİ AL` (Undo) sistemi bilinçli tasarım kararı olarak 20 hamleden **her hamlede 1 kez** (`MaxUndoSteps = 1`) olacak şekilde ayarlanmıştır; bu bir hata değil beklenen davranıştır.  
**Hazırlanma / Doğrulama Tarihi:** `12.12.2026`  
**Otomatik Test Durumu:** `88/88` PASS, `0` C# hata (`Evidence/Test_Evidence/Day3_Perf_Tests_88_88.txt`)  
**Manuel Test Durumu:** **KULLANICI DOĞRULAMASI DEVAM EDİYOR / BEKLENİYOR** — Otomatik test sonuçları manuel test sonucu olarak kabul edilmez. Her maddeyi gerçek cihazda/PC'de test ettikçe `[ ] PASS` veya `[ ] FAIL` olarak işaretleyin.

---

## DOĞRULANMIŞ TEST DERLEMELERİ (`Builds/Manual_Test/`)

| Platform | Tam Dosya Yolu | Paket / Uygulama Kimliği | Derleme & İkili (Binary) Doğrulama |
| :--- | :--- | :--- | :--- |
| **Windows PC (x64)** | `D:\2048\Builds\Manual_Test\Windows\2048_Duman.exe` | `2048: Duman` | `Assembly-CSharp.dll` (`12.12.2026 18:32:12`) ve `level0` (`18:32:09`) en son C#/Sahne dosyalarından yenidir. `ConfigurePerformanceFrameRate`, `FlushBestScoreToDisk`, `LocalizationManager`, `ThemeSelectionUIView`, `MaxUndoSteps`, `SetBoardSize` sembolleri ikili dosyada doğrulandı. (`0` hata, `1` zararsız Windows `CS0414` uyarısı). |
| **Android (ARM64 APK)** | `D:\2048\Builds\Manual_Test\Android\2048_Duman_Manual_Test.apk` | **`com.elifduman.duman2048.test`** (`2048: Duman Test`) | `12.12.2026 18:34:36`, `34.03 MB` (`34,031,711` byte), `arm64-v8a` IL2CPP, `versionName=1.0`, `versionCode=1`, `targetSdkVersion=36`, imzalı (`CERT.SF`/`CERT.RSA`). `global-metadata.dat` içinde `ConfigurePerformanceFrameRate`, `FlushBestScoreToDisk`, `TriggerAndroidShortHaptic`, `LocalizationManager`, `ThemeSelectionUIView`, `MaxUndoSteps`, `SetBoardSize` doğrulandı (`0` hata, `0` uyarı). |
| **Asıl Play Store Uygulaması *(Dokunulmadı)*** | `D:\2048\Builds\Android\2048_Duman_Release.aab` | **`com.elifduman.duman2048`** (`2048: Duman`) | `07.12.2026 01:05:21`, `19.59 MiB` (`20,544,217` byte). Release keystore (`androidUseCustomKeystore: 1`) ve kapalı test sürümü korunmaktadır; test APK'sı bunun **yanına ayrı uygulama olarak** kurulur ve kendi `PlayerPrefs` verisini kullanır. |

---

## BÖLÜM 1 — WINDOWS PC MANUEL TEST KONTROL LİSTESİ (`W-01` – `W-18`)

### Windows Testini Başlatma ve Kapatma
- **Başlatma:** `D:\2048\Builds\Manual_Test\Windows\` klasörünü açın ve **`2048_Duman.exe`** dosyasına çift tıklayın. *(Aynı klasördeki `2048_Duman_Data` klasörünü ve `.dll` dosyalarını yanından ayırmayın; eski `D:\2048\Builds\Windows\` klasörünü açmayın.)*
- **Kapatma:** Ana Menü'de **`ÇIKIŞ`** (`EXIT`) butonuna tıklayın veya Ana Menü'deyken `Esc` / herhangi bir ekranda `Alt + F4` kullanın.

| ID | Test Edilecek Özellik | Nasıl Yapılacak | Beklenen Sonuç | Sonuç | Not / Hata Açıklaması |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **W-01** | Oyunun açılışı ve ana menü | `2048_Duman.exe`'yi aç; Splash (~2.4 sn veya tıkla) sonrası Ana Menü'yü incele. | `2048: Duman` logosu görünür, Ana Menü açılır (`3×3 / 4×4 / 5×5`, `OYNA`, `AYARLAR`, `ÇIKIŞ`), ilk dil Türkçe ve tema `Duman`'dır. | `[ ] PASS` `[ ] FAIL` | |
| **W-02** | Performans, FPS ve kasma durumu | Ardışık hızlı hamleler (`WASD`/Ok) ve ekran geçişleri yap. | Taş kaydırma/birleşme animasyonları pürüzsüz (60–120 FPS) akar; rekor kırarken anlık takılma (stutter) olmaz. | `[ ] PASS` `[ ] FAIL` | |
| **W-03** | `3×3`, `4×4` ve `5×5` tahta seçimi | Ana Menü'den ve Ayarlar'dan sırayla `3×3`, `4×4`, `5×5` seçip oyuna gir. | Sırasıyla `9`, `16`, `25` kare düzgün hizalı açılır; üst rozet (`DUMAN • 3×3/4×4/5×5`) güncellenir; oyun ortasında değiştirilirse aktif tahta sessizce silinmez. | `[ ] PASS` `[ ] FAIL` | |
| **W-04** | Tek hamle `GERİ AL` (Undo) | Yeni oyunda `GERİ AL`'ı kontrol et; 2 hamle yap, `GERİ AL`'a bas, tekrar basmayı dene, sonra yeni bir hamle yap. | Başlangıçta pasiftir; geçerli hamle sonrası aktifleşir; 1 kez basınca son hamleyi geri alır ve **anında pasifleşir** (üst üste 2 kez geri alınamaz); yeni geçerli hamle sonrası tekrar aktifleşir. | `[ ] PASS` `[ ] FAIL` | |
| **W-05** | Undo sonrasında yeni taş üretilmemesi | Tahtadaki taş sayısını sayıp geçerli bir hamle yap, ardından `GERİ AL`'a bas. | Geri alma sonrası tahtadaki taş sayısı ve konumları hamle öncesiyle birebir aynı olur; fazladan yeni taş çıkmaz. | `[ ] PASS` `[ ] FAIL` | |
| **W-06** | Undo sonrasında skorun geri alınması | Birleştirme yaparak `SKOR`'u artır, ardından `GERİ AL`'a bas. | Güncel `SKOR` tam olarak hamle öncesindeki değerine döner. | `[ ] PASS` `[ ] FAIL` | |
| **W-07** | `BestScore` (`EN İYİ`) değerinin düşmemesi | Mevcut `EN İYİ` rekorunu geçen bir birleştirme yap, hemen `GERİ AL`'a bas. | Güncel `SKOR` düşer ancak **`EN İYİ` (`BestScore`) kesinlikle düşmez**. | `[ ] PASS` `[ ] FAIL` | |
| **W-08** | Geçersiz hamlede yeni taş üretilmemesi | Taşları bir kenara yasla; hareketin mümkün olmadığı yöne tekrar bas. | Hiçbir taş oynamaz, yeni taş üretilmez, skor değişmez ve `GERİ AL` durumu bozulmaz. | `[ ] PASS` `[ ] FAIL` | |
| **W-09** | `Game Over` kontrolü | `3×3` modunda tahtayı doldur; boş kare veya eşit komşu varken bitmediğini gör; tam kilitlenmede ekranı ve `SON HAMLEYİ GERİ AL` butonunu dene. | Boş hücre veya yatay/dikey eşit komşu varken erken `OYUN BİTTİ` çıkmaz; tam kilitlenmede animasyon bitince açılır; `SON HAMLEYİ GERİ AL` ile 1 adım geriye dönülüp devam edilebilir. | `[ ] PASS` `[ ] FAIL` | |
| **W-10** | `2048 Victory` ve devam etme | `2048` taşına ulaşıldığında zafer ekranını kontrol et (`DEVAM ET`, `YENİ OYUN`, `ANA MENÜ`). | `TEBRİKLER! 2048` açılır; `DEVAM ET` ile oyun 2048 sonrası devam eder. *(Zaman kısıtlıysa not düşebilirsiniz.)* | `[ ] PASS` `[ ] FAIL` `[ ] N/A` | |
| **W-11** | Türkçe ve İngilizce dil seçimi | `AYARLAR` → `DİL / LANGUAGE` → **`English`** seç; Ana Menü, Ayarlar, Temalar, Oyun, Pause, Game Over ekranlarını gez; sonra `Türkçe`'ye dön. | Oyun yeniden başlatılmadan tüm ekranlar anında İngilizce olur; Türkçe'ye dönünce `ç, ğ, ı, İ, ö, ş, ü` karakterleri sorunsuz görünür. | `[ ] PASS` `[ ] FAIL` | |
| **W-12** | Uygulama kapatılıp açılınca dilin korunması | `English` seçiliyken `EXIT` ile kapat ve `2048_Duman.exe`'yi yeniden aç. | Uygulama doğrudan İngilizce başlar; Türkçe seçilip kapatılıp açılınca Türkçe korunur. | `[ ] PASS` `[ ] FAIL` | |
| **W-13** | Dört tema arasında geçiş | `AYARLAR` → `TEMALAR` (ve oyun içi `DURAKLAT` → `TEMALAR`) üzerinden `Duman`, `Midnight Blue`, `Emerald Forest`, `Crimson Night` seç. | 2×2 önizlemelerde seçili temada altın çerçeve + `SEÇİLİ` rozeti yanar; 4 tema da belirgin farklıdır, taş rakamları rahat okunur, oyun ortasında değiştirince tahta/skor sıfırlanmaz. | `[ ] PASS` `[ ] FAIL` | |
| **W-14** | Uygulama kapatılıp açılınca temanın korunması | `Duman` dışında bir tema seçip oyunu kapat ve yeniden aç. | Uygulama son seçilen tema ile açılır; dil, skor ve tahta boyutu etkilenmez. | `[ ] PASS` `[ ] FAIL` | |
| **W-15** | Ses, müzik ve titreşim | `AYARLAR`'dan Ses Efektleri ve Müzik aç/kapat; hamle/birleşme/buton seslerini ve Pause müzik kısılmasını kontrol et. | SFX ve BGM net çalar; kapatınca susar; Pause'da müzik kısılır; Windows'ta titreşim anahtarı hata vermeden ayar kaydeder. | `[ ] PASS` `[ ] FAIL` | |
| **W-16** | Pause, ana menü ve `Esc` akışı | Oyun içi `DURAKLAT` / `Esc` bas; `DEVAM ET`, `TEMALAR`, `YENİDEN BAŞLAT`, `ANA MENÜ` butonlarını dene. | Pause'da oyun durur ve hamle kilitlenir; `DEVAM ET` kaldığı yerden sürdürür; `ANA MENÜ` temizce döner. | `[ ] PASS` `[ ] FAIL` | |
| **W-17** | Ekran düzeni ve kontroller (Windows) | Pencereyi ve tüm ekranları (Ana Menü, Ayarlar, Temalar, `5×5` oyun) gözden geçir. | Hiçbir buton veya yazı taşmaz/kesilmez; Ok tuşları ve `WASD` tepkisi kesintisizdir. | `[ ] PASS` `[ ] FAIL` | |
| **W-18** | Uygulama yeniden açıldığında kayıtların korunması | Yeni `EN İYİ` skor, `5×5` boyutu, `English` dili ve `Crimson Night` temasını seç → `EXIT` ile kapat → yeniden aç. | `BestScore`, tahta boyutu, dil, tema ve ses/müzik ayarlarının tamamı eksiksiz korunur. | `[ ] PASS` `[ ] FAIL` | |

---

## BÖLÜM 2 — ANDROID FİZİKSEL TELEFON KURULUMU VE MANUEL TESTLERİ (`A-01` – `A-18`)

### Android Test APK'sını Telefona Güvenli Kurma (Play Store Sürümünü Silmeden)
- **Kurulacak dosya:** `D:\2048\Builds\Manual_Test\Android\2048_Duman_Manual_Test.apk`
- **Paket kimliği:** `com.elifduman.duman2048.test` (etiket: **`2048: Duman Test`**) — telefondaki Play Store sürümü (`com.elifduman.duman2048` / **`2048: Duman`**) silinmez, üzerine yazılmaz ve verisi etkilenmez.
- **Yöntem 1 (USB Kablo):** Telefonu USB ile bağla → **Dosya Aktarımı (MTP)** → APK'yı telefonun `Download` (İndirilenler) klasörüne kopyala → telefonda **Dosyalarım** → `2048_Duman_Manual_Test.apk` → **Yükle / Güncelle**.
  - *(USB Hata Ayıklama açıksa PowerShell komutu:)*
    ```powershell
    & "C:\Program Files\Unity\Hub\Editor\6000.0.63f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe" install -r "D:\2048\Builds\Manual_Test\Android\2048_Duman_Manual_Test.apk"
    ```
- **Yöntem 2 (Kablosuz):** APK'yı kendi Google Drive / Telegram / e-posta hesabına gönder → telefonda indir → üzerine dokunup **Yükle / Güncelle** de.
- **Bilinmeyen Kaynak İzni:** Uyarı çıkarsa yalnızca o an kullandığın tek uygulama (*Dosyalarım* veya *Google Drive*) için **"Bu kaynaktan izin ver"** anahtarını aç; test sonrası kapatabilirsin.

| ID | Test Edilecek Özellik | Nasıl Yapılacak | Beklenen Sonuç | Sonuç | Not / Hata Açıklaması |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **A-01** | Oyunun açılışı, yan yana kurulum ve ana menü | `2048: Duman Test`'i aç; uygulama çekmecesinde Play Store'daki `2048: Duman`'ın durduğunu gör; Splash ve Ana Menü'yü kontrol et. | İki uygulama yan yana durur; Splash sonrası Ana Menü temiz açılır, ilk dil Türkçe ve tema `Duman`'dır. | `[ ] PASS` `[ ] FAIL` | |
| **A-02** | Performans, FPS ve kasma durumu (`CHG-017`) | 2–3 dakika boyunca hızlı ardışık parmak kaydırmaları, birleştirmeler ve menü geçişleri yap. | Taş kaydırma animasyonları 60–120 FPS ile akıcıdır; rekor kırarken mikro takılma (stutter) ve kasma hissi yoktur. | `[ ] PASS` `[ ] FAIL` | |
| **A-03** | `3×3`, `4×4` ve `5×5` tahta seçimi | Sırayla `3×3`, `4×4` ve `5×5` seçip oyna. | Özellikle `5×5` modunda 25 kare ve rakamlar mobilde okunaklıdır; üst butonlara dokunmak rahattır. | `[ ] PASS` `[ ] FAIL` | |
| **A-04** | Tek hamle `GERİ AL` (Undo) | 2 hamle yap → `GERİ AL`'a dokun → tekrar dokunmayı dene → yeni hamle yap. | 1 kez geri alır ve **anında pasifleşir** (üst üste 2 kez basılamaz); yeni geçerli hamle yapınca tekrar aktifleşir. | `[ ] PASS` `[ ] FAIL` | |
| **A-05** | Undo sonrasında yeni taş üretilmemesi | Hamle öncesi taş sayısını gözlemle, geçerli hamle yap, `GERİ AL`'a dokun. | Tahtadaki taşlar ve konumları birebir geri gelir; fazladan yeni taş çıkmaz. | `[ ] PASS` `[ ] FAIL` | |
| **A-06** | Undo sonrasında skorun geri alınması | Birleştirme ile `SKOR`'u artır, `GERİ AL`'a dokun. | Güncel `SKOR` hamle öncesi değerine tam olarak döner. | `[ ] PASS` `[ ] FAIL` | |
| **A-07** | `BestScore` (`EN İYİ`) değerinin düşmemesi | Yeni `EN İYİ` rekoru kıran birleştirme yap, hemen `GERİ AL`'a dokun. | `SKOR` düşer, **`EN İYİ` düşmez**; test uygulamasının kendi ayrı `PlayerPrefs` alanında saklanır. | `[ ] PASS` `[ ] FAIL` | |
| **A-08** | Geçersiz hamlede yeni taş üretilmemesi | Taşları bir kenara yasla ve o yöne tekrar parmakla kaydır. | Hiçbir taş oynamaz, yeni taş üretilmez, skor değişmez. | `[ ] PASS` `[ ] FAIL` | |
| **A-09** | `Game Over` kontrolü | `3×3` modunda tahtayı doldur; tam kilitlenme öncesi bitmediğini ve kilitlenince `SON HAMLEYİ GERİ AL` ile dönüldüğünü gör. | Erken Game Over çıkmaz; son animasyon bittikten sonra `OYUN BİTTİ` açılır; `SON HAMLEYİ GERİ AL` çalışır. | `[ ] PASS` `[ ] FAIL` | |
| **A-10** | `2048 Victory` ve devam etme | `2048` taşına ulaşıldığında zafer ekranını kontrol et. | `TEBRİKLER! 2048` açılır ve `DEVAM ET` oyunu sürdürür. *(Zaman kısıtlıysa not düşebilirsiniz.)* | `[ ] PASS` `[ ] FAIL` `[ ] N/A` | |
| **A-11** | Türkçe ve İngilizce dil seçimi | `AYARLAR` → `DİL / LANGUAGE` → **`English`** seçip tüm ekranları gez; sonra `Türkçe`'ye dön. | Yeniden başlatma olmadan tüm metinler anında çevrilir; Türkçe karakterler (`ç, ğ, ı, İ, ö, ş, ü`) düzgün görünür. | `[ ] PASS` `[ ] FAIL` | |
| **A-12** | Uygulama kapatılıp açılınca dilin korunması | `English` seçiliyken uygulamayı son kullanılanlardan tamamen kapat ve yeniden aç. | Doğrudan İngilizce açılır. | `[ ] PASS` `[ ] FAIL` | |
| **A-13** | Dört tema arasında geçiş | `AYARLAR → TEMALAR` ve oyun içi `DURAKLAT → TEMALAR` üzerinden 4 Gemini temasını tek tek uygula. | 4 dikey tema net görünür, seçili kartta altın çerçeve yanar, taş okunabilirliği bozulmaz, oyun ortasında tahta sıfırlanmaz. | `[ ] PASS` `[ ] FAIL` | |
| **A-14** | Uygulama kapatılıp açılınca temanın korunması | Farklı bir tema seçip uygulamayı tamamen kapat ve yeniden aç. | Son seçilen tema ile açılır; dil ve skor etkilenmez. | `[ ] PASS` `[ ] FAIL` | |
| **A-15** | Ses, müzik ve titreşim (`18 ms` haptic) | BGM, SFX, Pause kısılması ve Ayarlar'dan Ses/Müzik/Titreşim anahtarlarını dene. | BGM ve SFX net duyulur; kapatınca susar; birleşmelerde kısa ve keskin (`18 ms`) dokunsal titreşim alınır (ağır uzun titreşim olmaz). | `[ ] PASS` `[ ] FAIL` | |
| **A-16** | Pause, ana menü ve Android geri tuşu | Oyun içinde telefonun Geri tuşu/hareketini kullan; Pause'da tekrar Geri bas; Ayarlar/Temalar ve Ana Menü'de Geri bas. | Oyun → Pause, Pause → Devam, Ayarlar/Temalar → Önceki ekran, Ana Menü → Güvenli çıkış çalışır. | `[ ] PASS` `[ ] FAIL` | |
| **A-17** | Safe Area ve mobil dokunmatik kontroller | Çentik (notch), üst durum çubuğu ve alt gezinme çubuğuna bak; 4 yönde kaydırma yap. | Hiçbir buton/yazı çentiğin veya sistem çubuğunun altında kalmaz; 4 yön kaydırma hassas ve gecikmesizdir. | `[ ] PASS` `[ ] FAIL` | |
| **A-18** | Uygulama yeniden açıldığında kayıtların korunması | Rekor kır, tahta boyutu + dil + tema + ses ayarlarını değiştir, uygulamayı tamamen kapatıp yeniden aç. | `BestScore`, tahta boyutu, dil, tema ve tüm ayarlar eksiksiz korunur (Play Store'daki asıl `2048: Duman` verisinden tamamen bağımsızdır). | `[ ] PASS` `[ ] FAIL` | |

---

## BÖLÜM 3 — TEST SONRASI ASIL UYGULAMAYA GEÇİŞ PLANI *(YALNIZCA PLAN — HENÜZ UYGULANMADI)*

Manuel Windows ve Android testlerinin tamamı **`PASS`** olduktan ve kullanıcı onay verdikten sonra uygulanacak üretim güncelleme adımları:

1. **GitHub Senkronizasyonu:** Kullanıcı onayıyla yerel değişiklikler (`CHG-016`, `CHG-017`, test kanıtları ve dokümantasyon) `main` dalına commit ve push edilir (`Keystore/`, `Builds/`, `*.docx`, `ProjectSettings.asset` hariç).
2. **Üretim Kimliği ve İmzanın Korunması:**
   - Package ID **`com.elifduman.duman2048`** ve Product Name **`2048: Duman`** olarak kalır.
   - Mevcut Release Keystore (`D:\2048\Keystore\2048_duman_release.keystore`) ve `androidUseCustomKeystore: 1` imzalama ayarları aynen kullanılır; yeni keystore oluşturulmaz.
3. **Sürüm Artırımı (`versionCode` ve `versionName`):**
   - Play Console'daki mevcut `1.0 (versionCode: 1)` sürümünün üzerine yüklenebilmesi için **`versionCode`** mutlaka artırılır (ör. **`2`**) ve **`versionName`** güncellenir (ör. **`1.1`**).
4. **Yeni Release AAB Üretimi (Test APK ile Karıştırılmadan):**
   - Yalnızca `D:\2048\Builds\Android\` altında Release imzalı yeni AAB (`2048_Duman_Release_v1.1.aab` veya `2048_Duman_Release.aab`) üretilir; `Builds/Manual_Test/` klasöründeki debug `.test` APK ile kesinlikle karıştırılmaz.
   - `aapt2` / `bundletool` ile `com.elifduman.duman2048`, `versionCode=2`, `arm64-v8a` IL2CPP ve API 36 doğrulanır.
5. **Play Console Güncellemesi:**
   - Aktif 14 günlük kapalı test süreci bozulmadan, kullanıcı kararına göre kapalı test kanalına veya 14 gün sonunda üretim (Production) kanalına yeni AAB yüklenir.
6. **Test Uygulamasının Kaldırılması:**
   - Asıl Play Store uygulaması (`com.elifduman.duman2048`) telefon üzerinden yeni sürümle güncellenip doğrulandıktan sonra, en son adım olarak yan yana kurulan **`2048: Duman Test`** (`com.elifduman.duman2048.test`) telefondan güvenle kaldırılır.
