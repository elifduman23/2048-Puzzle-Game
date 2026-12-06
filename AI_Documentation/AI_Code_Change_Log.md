# AI Kod Değişiklik Kaydı (AI Code Change Log)

Bu belge, yapay zekâ tarafından üretilen kodlarda öğrenci tarafından yapılan her türlü düzeltme, iyileştirme, hata giderme ve uyarlama işlemini kanıtlarıyla birlikte takip eder (`REQ-005`, `REQ-008`).

> **Durum:** `Tamamlandı (7. Gün — 06.12.2026)` — 2.–7. günler arasındaki tüm AI kod düzeltmeleri ve kullanıcı test geri bildirimleri (`CHG-001` – `CHG-009`) kanıtlarıyla kayıt altına alındı.

---

## Kod Değişiklik Özet Tablosu

| Değişiklik ID | Tarih | Hedef Kod Dosyası | İlgili Çıktı ID (`OUT-XXX`) | Değişiklik Türü (Hata Düzeltme / Uyarlama / İyileştirme) | Kısa Açıklama | Ara Sürüm Kanıtı (`Intermediate_Versions`) | Durum |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `CHG-001` | `2026-12-03` | `Assets/Scripts/Input/InputHandler.cs`, `Assets/Scripts/Editor/Game2048SceneBuilderAndTests.cs` | `OUT-052`, `OUT-053` | Hata Düzeltme (`CS0104`) | `Puzzle2048.Core.MoveDirection` ile `UnityEngine.EventSystems.MoveDirection` ad çakışması `using MoveDirection = Puzzle2048.Core.MoveDirection;` ile çözüldü. | Unity derleme günlüğü (`Logs/day2_build_and_test2.log`, `EXIT_CODE=0`) | `Tamamlandı` |
| `CHG-002` | `2026-12-05` | `Assets/Scripts/Editor/Game2048SceneBuilderAndTests.cs`, `Assets/Scenes/MainScene.unity` | `OUT-053` | Hata Düzeltme (`HATA-01` & `HATA-02`) | PC 16:9 dikey UI taşması için `CanvasScaler` → `Expand` (`960×1340`) yapıldı; `GameOverPanel` ve `VictoryPanel` `GridLayoutGroup` etkisinden kurtarılarak `GameContainer` altında `900×900` kardeş nesneye taşındı; `T13`–`T14` regresyon testleri eklendi. | Unity test günlüğü (`Logs/day2_ui_fix_test.log`, `PASSED=14/14`, `EXIT_CODE=0`) | `Tamamlandı` |
| `CHG-003` | `2026-12-05` | `Assets/Scripts/UI/TileAnimationController.cs` | `OUT-058` | Hata Düzeltme (`T25` Faz Geçişi) | `AdvanceAnimation` içinde `Sliding → Effects` geçişinde artan `deltaTime` (`remaining = _elapsed - slideDuration`) yeni faza aktarıldı; düşük FPS'te tek kare duraksama ve `T25` zamanlama sapması giderildi. | Unity test günlüğü (`Logs/day4_build_and_test2.log`, `PASSED=32/32`, `EXIT_CODE=0`) | `Tamamlandı` |
| `CHG-004` | `2026-12-05` | `Assets/Scripts/Audio/AudioFeedbackHook.cs`, `Assets/Scripts/Editor/Game2048SceneBuilderAndTests.cs`, `Assets/Scenes/MainScene.unity` | `OUT-061`, `OUT-062` | Entegrasyon & Mobil Optimizasyon | Mevcut `AudioFeedbackHook.cs` korunarak 6 SFX + 1 BGM gerçek `.wav` dosyası `MainScene.unity` içine bağlandı (`7/7`); SFX için Mono/`DecompressOnLoad`/Vorbis `0.7`, BGM için Stereo/`Streaming`/Vorbis `0.7` import ayarları ve gerçek disk kliplerini doğrulayan `T33` eklendi. | Unity test günlüğü (`Logs/day5_audio_bind_and_test.log`, `PASSED=33/33`, `EXIT_CODE=0`) | `Tamamlandı` |
| `CHG-005` | `2026-12-05` | `Assets/Scripts/Audio/AudioFeedbackHook.cs`, `AI_Documentation/AI_Tools_Inventory.md`, `AI_Documentation/Asset_Generation_Log.md` | `OUT-062` | İyileştirme & Tutarlılık Düzeltmesi | Ayarlardan müzik kapatılıp açıldığında kaldığı yerden yumuşak devam etmesi için `UnPause()` ve `Start()` içinde `ApplySettings()` garantisi eklendi; doküman üst durum çelişkileri giderildi. | `Evidence/Intermediate_Versions/Backup_2026-12-05_Day5/`, `Logs/day5_final_verify.log` | `Tamamlandı` |
| `CHG-006` | `2026-12-06` | `SplashUIView.cs`, `SafeAreaController.cs`, `MainMenuUIView.cs`, `UIThemePalette.cs`, `GameFlowManager.cs`, `Game2048SceneBuilderAndTests.cs`, `MainScene.unity`, `ProjectSettings.asset` | `OUT-064` – `OUT-066` | 6. Gün Özellik & Marka Entegrasyonu | Oyun adı `2048: Duman` yapıldı (package ID ve `PlayerPrefs` korundu); Gemini logosu `Sprite (2D and UI)` olarak Splash ve Ana Menüye entegre edildi; Android Adaptive/Legacy/Round ikonları bağlandı; `SafeAreaController` ve 2.4s dokunarak geçilebilen `SplashUIView` eklendi; Ayarlar alt notu güncellendi; `T34`–`T43` eklendi (`43/43` GEÇTİ). | `Evidence/Intermediate_Versions/Backup_2026-12-06_Day6/`, `Logs/day6_build_and_test.log` (`PASSED=43/43`, `EXIT_CODE=0`) | `Tamamlandı` |
| `CHG-007` | `2026-12-06` | `MainMenuUIView.cs`, `GameFlowManager.cs`, `Game2048SceneBuilderAndTests.cs`, `MainScene.unity`, `ProjectSettings.asset`, `.gitignore` | `OUT-068` – `OUT-070` | Kullanıcı Testi İyileştirmesi & Build Altyapısı | Kullanıcı onayıyla Android Package Name `com.elifduman.duman2048`, IL2CPP+ARM64, API23→36 yapılandırıldı; Windows `.exe` testi sonrası kullanıcının tespit ettiği eksik üzerine Ana Menüye **`ÇIKIŞ`** (`PlayerPrefs.Save()` + `Application.Quit()`) ve Android geri tuşu çıkış desteği eklendi; `.gitignore` içine `*.keystore`, `*.jks`, `Keystore/` eklendi; `T44`–`T49` eklendi (`49/49` GEÇTİ). | `Evidence/Intermediate_Versions/Backup_2026-12-06_Day7/`, `Logs/day7_chg007_tests.log` (`PASSED=49/49`), `Evidence/Screenshots/Day7/Day7_Windows_MainMenu_Quit.png` | `Tamamlandı` |
| `CHG-008` | `2026-12-06` | `InputHandler.cs`, `AudioFeedbackHook.cs`, `Game2048SceneBuilderAndTests.cs`, `bgm_minimal_dark_loop.wav.meta` | `OUT-070` | Kritik Gerçek Android Cihaz Hata Düzeltmesi | Gerçek Android telefonda tespit edilen 2 donanım hatası çözüldü: (1) `IsPointerOverGameObject` tam ekran Canvas yüzünden tüm dokunmatik kaydırmaları engelliyordu → yalnızca etkileşimli `Selectable` (`Button`) kontrolü yapan `IsPointerOverInteractiveUI` + DPI uyumlu kaydırma eşiği yazıldı. (2) Sıkıştırılmış APK içinde `Streaming` + `preloadAudioData=0` nedeniyle BGM başlamıyordu → `CompressedInMemory` + `preloadAudioData=true`, hoparlör ses dengesi (`0.55`) ve odak dönüşü koruması eklendi; `T50` eklendi (`50/50` GEÇTİ). | `Evidence/Intermediate_Versions/Backup_2026-12-06_Day7/`, `Logs/day7_chg008_tests.log` (`PASSED=50/50`), gerçek Android cihaz doğrulaması | `Tamamlandı` |
| `CHG-009` | `2026-12-06` | `BoardUIView.cs`, `GameFlowManager.cs`, `Game2048SceneBuilderAndTests.cs`, `MainScene.unity` | `OUT-070` | Kullanıcı Testi UX Düzeltmesi | Gerçek Android cihaz testinde kullanıcının tespit ettiği eksik üzerine hem **`OYUN BİTTİ`** (Game Over) hem **`TEBRİKLER! 2048`** (Victory) ekranlarına **`ANA MENÜ`** butonu eklendi; `T51` eklendi (`51/51` GEÇTİ) ve gerçek Android telefonda doğrulandı (`Skor: 1348`, `En İyi: 1988`). | `Evidence/Intermediate_Versions/Backup_2026-12-06_Day7/`, `Logs/day7_chg009_tests.log` (`PASSED=51/51`), `Evidence/Screenshots/Day7/Day7_Android_RealPhone_GameOver.png` | `Tamamlandı` |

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
