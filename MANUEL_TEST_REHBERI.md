# 2048: DUMAN — MANUEL TEST REHBERİ (WINDOWS PC & ANDROID)

**Proje:** 2048: Duman (`D:\2048`)  
**Sürüm Kapsamı:** 7. Gün Final İyileştirmeleri (`GERİ AL / Undo`, `3×3 / 4×4 / 5×5` Tahta Boyutu Seçimi, Erken `Game Over` Düzeltmesi)  
**Otomatik Test Ön Koşulu:** `74/74` otomatik test (`T01`–`T74`) Unity 6 batchmode üzerinde `0` hata / `0` uyarı ile geçti.  
**Manuel Test Durumu:** Henüz kullanıcı tarafından çalıştırılmadı — aşağıdaki her adımı uygulayıp `[ ]` kutucuklarını doldurun.

---

## BÖLÜM 1 — WINDOWS PC MANUEL TESTLERİ (`Builds/Windows/2048_Duman.exe`)

### Başlangıç
1. `D:\2048\Builds\Windows\2048_Duman.exe` dosyasına çift tıklayın.
2. Açılışta **Splash** ekranının (`2048: Duman` logosu + gümüş parıltı) göründüğünü ve ~2,4 sn sonunda (veya tıklama/`Space`/`Enter` ile) **Ana Menü** ekranına geçtiğini doğrulayın.
3. **Ekran görüntüsü:** `Evidence/Screenshots/Day7/Day7_Final_Win_MainMenu_Sizes.png` (Ana Menü'deki `3×3` / `4×4` / `5×5` seçicisinin görünür olduğu hâl).

---

### W-01: Ana Menü'den Tahta Boyutu Seçimi (`3×3`, `4×4`, `5×5`)
- **Ekran:** Ana Menü (`MenuCard`)
- **Ne yapacaksınız:**
  1. `TAHTA BOYUTU` başlığı altındaki `3×3` butonuna tıklayın → `3×3` butonunun altın renge döndüğünü, `4×4` ve `5×5` butonlarının koyu griye döndüğünü doğrulayın.
  2. `OYNA` butonuna tıklayın.
  3. Oyun tahtasında tam **9 hücre (3×3)** ve **2 başlangıç taşı (2 veya 4)** olduğunu, sol üst alt etiketin `DUMAN • 3×3` yazdığını doğrulayın.
  4. Ok tuşları (`← ↑ → ↓`) ve `WASD` ile 4 yönde hamle yapın; kayma, birleşme ve yeni taş oluşumunun çalıştığını doğrulayın.
  5. **Ekran görüntüsü:** `Evidence/Screenshots/Day7/Day7_Final_Win_3x3.png`
  6. `|| DURAKLAT` → `ANA MENÜ` yolundan Ana Menü'ye dönün.
  7. `4×4` seçip `OYNA` deyin → **16 hücre (4×4)** ve `DUMAN • 4×4` doğrulayın.
  8. Ana Menü'ye dönüp `5×5` seçin ve `OYNA` deyin → **25 hücre (5×5)**, `DUMAN • 5×5` ve taş rakamlarının hücreden taşmadan okunaklı olduğunu doğrulayın.
  9. **Ekran görüntüsü:** `Evidence/Screenshots/Day7/Day7_Final_Win_5x5.png`
- **Beklenen sonuç:** 3 boyut da düzgün ölçeklenir, yazılar taşmaz, her boyutta 4 yön + birleşme + skor çalışır.
- **Durum:** `[ ] Başarılı` / `[ ] Hatalı`

---

### W-02: Ayarlar'dan Tahta Boyutu Değiştirme ve Aktif Oyunu Korumama/Silmeme Kontrolü
- **Ekran:** Ana Menü → `AYARLAR`
- **Ne yapacaksınız:**
  1. `AYARLAR` butonuna tıklayın.
  2. `TAHTA BOYUTU` satırında `3×3`, `4×4`, `5×5` butonlarının görünür ve aktif seçimin altın renkli olduğunu doğrulayın.
  3. `5×5` seçip `GERİ DÖN` butonuna basın → Ana Menü'de `5×5`'in seçili olduğunu doğrulayın.
  4. Uygulamayı `ÇIKIŞ` ile kapatıp `2048_Duman.exe`'yi tekrar açın → seçimin `5×5` olarak hatırlandığını doğrulayın (`PlayerPrefs` kalıcılığı).
  5. **Ekran görüntüsü:** `Evidence/Screenshots/Day7/Day7_Final_Win_Settings_Sizes.png`
- **Beklenen sonuç:** Seçim hem Ana Menü hem Ayarlar arasında senkronize olur ve kapatıp açınca korunur.
- **Durum:** `[ ] Başarılı` / `[ ] Hatalı`

---

### W-03: `GERİ AL` (Undo) Sistemi ve `EN İYİ` (BestScore) Korunması
- **Ekran:** Oyun Ekranı (`4×4` veya `3×3`)
- **Ne yapacaksınız:**
  1. Yeni oyun başlatın (`YENİ OYUN`).
  2. **İlk hamleden önce:** Üst başlıktaki `GERİ AL` butonunun **pasif (soluk / tıklanamaz)** olduğunu doğrulayın.
  3. Birleştirme içermeyen bir geçersiz yöne (tüm taşların zaten dayalı olduğu duvara) basın → yeni taş oluşmamalı ve `GERİ AL` hâlâ **pasif** kalmalıdır.
  4. Geçerli bir hamle yapın → `GERİ AL` butonunun **aktif** hâle geldiğini görün.
  5. Skor artıran en az 3–4 geçerli hamle yapın; yeni bir `EN İYİ` skor elde ettiğiniz anı gözlemleyin (ör. `SKOR: 24`, `EN İYİ: 24`).
  6. `GERİ AL` butonuna 1 kez tıklayın:
     - Taşların tam olarak bir önceki konumuna döndüğünü,
     - Yeni taş **üretilmediğini**,
     - `SKOR` değerinin bir önceki hamlenin değerine düştüğünü,
     - Ancak `EN İYİ` (BestScore) değerinin **DÜŞMEDİĞİNİ** doğrulayın.
  7. Art arda tüm geçmiş bitene kadar `GERİ AL` butonuna basın → geçmiş bitince butonun tekrar **pasif** olduğunu doğrulayın.
  8. Tekrar 2 hamle yapın, 1 kez `GERİ AL` yapın, ardından farklı bir yöne yeni hamle yapın → yeni hamlenin sorunsuz çalıştığını doğrulayın.
  9. **Ekran görüntüsü:** `Evidence/Screenshots/Day7/Day7_Final_Win_Undo.png`
- **Beklenen sonuç:** Art arda 20 hamleye kadar geri alınabilir, yeni taş üretilmez, `SKOR` geri gider, `EN İYİ` asla düşmez.
- **Durum:** `[ ] Başarılı` / `[ ] Hatalı`

---

### W-04: Erken `OYUN BİTTİ` (Game Over) Hatası ve `SON HAMLEYİ GERİ AL` Testi
- **Ekran:** Oyun Ekranı (`3×3` modunda çok hızlı test edebilirsiniz!)
- **Ne yapacaksınız:**
  1. Ana Menü'den `3×3` seçip `OYNA` deyin.
  2. Tahtayı neredeyse tamamen dolduracak şekilde oynayın (8 hücre dolu, 1 hücre boş veya 9 hücre dolu ama en az 1 yatay/dikey eşit komşu varken).
  3. **Kontrol 1:** Tahtada 1 bile boş hücre varken `OYUN BİTTİ` ekranının **KESİNLİKLE ÇIKMADIĞINI** doğrulayın.
  4. **Kontrol 2:** Tüm hücreler dolduğunda ama yatay veya dikey komşu eşit iki taş (ör. yan yana iki `4` veya alt alta iki `8`) varken `OYUN BİTTİ` ekranının **ÇIKMADIĞINI** ve o birleştirmenin yapılabildiğini doğrulayın.
  5. **Kontrol 3:** Son boş hücre dolup hiçbir yatay/dikey eşit komşu kalmadığında:
     - Önce son taşın kayma ve yeni taşın ortaya çıkma animasyonunun **tamamlandığını**,
     - Animasyon biter bitmez tahtanın dolu ve kilitli hâli arkasında net görünecek şekilde `OYUN BİTTİ` ekranının açıldığını doğrulayın.
  6. **Kontrol 4:** `OYUN BİTTİ` ekranındaki **`SON HAMLEYİ GERİ AL`** butonuna tıklayın → `OYUN BİTTİ` ekranının kapandığını, bir önceki hamleye dönüldüğünü ve oyuna devam edilebildiğini doğrulayın!
  7. **Ekran görüntüsü:** `Evidence/Screenshots/Day7/Day7_Final_Win_GameOver_Undo.png`
- **Beklenen sonuç:** Boş hücre veya eşit komşu varken Game Over çıkmaz; animasyon bitmeden panel açılmaz; Game Over'dan `SON HAMLEYİ GERİ AL` ile oyuna dönülebilir.
- **Durum:** `[ ] Başarılı` / `[ ] Hatalı`

---

## BÖLÜM 2 — ANDROID FİZİKSEL TELEFON MANUEL TESTLERİ (`Builds/Android/2048_Duman_Test.apk`)

### Kurulum Ön Hazırlığı
1. Telefonu USB ile bilgisayara bağlayın (USB Hata Ayıklama açık).
2. PowerShell'de yeni derlenen test APK'sını yükleyin:
   ```powershell
   & "C:\Program Files\Unity\Hub\Editor\6000.0.63f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe" install -r "D:\2048\Builds\Android\2048_Duman_Test.apk"
   ```
   *(Not: Eğer telefonda daha önce Google Play Kapalı Test sürümü kuruluysa imza farklılığı nedeniyle önce onu kaldırıp test APK'sını kurmanız gerekir; ardından test bitince tekrar Play Store'dan yükleyebilirsiniz.)*

---

### A-01: Açılış, Safe Area ve Ana Menü Boyut Seçici (Dikey Ekran)
- **Ekran:** Splash → Ana Menü
- **Ne yapacaksınız:**
  1. Telefonda **2048: Duman** simgesine dokunun.
  2. Splash ekranının çentik (notch) ve alt gezinme çubuğuna taşmadığını görün.
  3. Ana Menü'de `3×3`, `4×4`, `5×5` butonlarının ekrana düzgün sığdığını, yazıların kesilmediğini ve parmakla rahat dokunulabildiğini doğrulayın.
  4. **Ekran görüntüsü:** `Evidence/Screenshots/Day7/Day7_Final_Android_MainMenu.png`
- **Durum:** `[ ] Başarılı` / `[ ] Hatalı`

---

### A-02: Dokunmatik Kaydırma + `3×3`, `4×4`, `5×5` Mobil Görünüm
- **Ekran:** Oyun Ekranı
- **Ne yapacaksınız:**
  1. Sırayla `3×3`, `4×4` ve `5×5` seçip `OYNA`'ya dokunun.
  2. Her boyutta 4 yönde parmakla kaydırın (yukarı, aşağı, sola, sağa).
  3. Özellikle **`5×5`** modunda tüm 25 hücrenin, üstteki `GERİ AL` / `YENİ OYUN` / `|| DURAKLAT` butonlarının ve 3–4 basamaklı taş sayılarının (128, 256, 512, 1024, 2048) okunaklı ve taşmasız olduğunu kontrol edin.
  4. Arka plan müziğinin (`BGM`) ve kaydırma/birleşme efektlerinin (`SFX`) duyulduğunu doğrulayın.
  5. **Ekran görüntüleri:**
     - `Evidence/Screenshots/Day7/Day7_Final_Android_3x3.png`
     - `Evidence/Screenshots/Day7/Day7_Final_Android_5x5.png`
- **Durum:** `[ ] Başarılı` / `[ ] Hatalı`

---

### A-03: Mobil `GERİ AL` (Undo) ve `EN İYİ` Skor Testi
- **Ekran:** Oyun Ekranı
- **Ne yapacaksınız:**
  1. Oyun başında `GERİ AL` butonunun pasif olduğunu kontrol edin.
  2. 4–5 kaydırma yapın (birleşme olsun ve skor artsın).
  3. `GERİ AL` butonuna parmakla dokunun → taşların ve skorun geri döndüğünü, yeni taş çıkmadığını, `EN İYİ` skorun düşmediğini doğrulayın.
  4. Birden fazla kez art arda `GERİ AL` dokunun.
  5. **Ekran görüntüsü:** `Evidence/Screenshots/Day7/Day7_Final_Android_Undo.png`
- **Durum:** `[ ] Başarılı` / `[ ] Hatalı`

---

### A-04: Mobil Erken `Game Over` Kontrolü, `SON HAMLEYİ GERİ AL` ve Telefon Geri Tuşu
- **Ekran:** `3×3` Oyun Ekranı → `OYUN BİTTİ`
- **Ne yapacaksınız:**
  1. `3×3` modunda tahtayı doldurun; boş hücre veya eşit komşu varken `OYUN BİTTİ` çıkmadığını gözlemleyin.
  2. Gerçek kilitlenme anında animasyon tamamlandıktan sonra `OYUN BİTTİ` ekranının geldiğini doğrulayın.
  3. `SON HAMLEYİ GERİ AL` butonuna dokunup oyuna devam edebildiğinizi test edin.
  4. Oyun sırasında telefonun **Geri** tuşuna (veya geri kaydırma hareketine) basın → Pause açıldığını ve müziğin %40'a kısıldığını doğrulayın; tekrar geri basınca oyuna döndüğünü doğrulayın.
  5. **Ekran görüntüsü:** `Evidence/Screenshots/Day7/Day7_Final_Android_GameOver.png`
- **Durum:** `[ ] Başarılı` / `[ ] Hatalı`

---

## BÖLÜM 3 — HATA GÖRÜRSENİZ NE KAYDETMELİSİNİZ?

Herhangi bir adımda beklenmeyen davranış görürseniz aşağıdaki bilgileri not edin:
1. **Test kodu ve platform:** (Örn. `A-04 / Android` veya `W-03 / Windows`)
2. **Aktif tahta boyutu:** (`3×3`, `4×4` veya `5×5`)
3. **Adım adım ne yaptığınız:** (Son 2–3 hamle ve bastığınız buton)
4. **Ekranda gördüğünüz sonuç vs. beklenen sonuç**
5. **Anlık ekran görüntüsü** (özellikle Game Over görünüyorsa arka plandaki tüm taşların göründüğü an)
6. **Android için isteğe bağlı log:**
   ```powershell
   & "C:\Program Files\Unity\Hub\Editor\6000.0.63f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe" logcat -d -s Unity
   ```
