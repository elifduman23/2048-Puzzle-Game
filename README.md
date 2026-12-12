<p align="center">
  <img src="Assets/Art/Store/FeatureGraphic_1024x500.png" alt="2048: Duman" width="100%" />
</p>

<h1 align="center">2048: Duman</h1>

<p align="center">
  Android ve Windows PC için Unity 6 LTS ile geliştirilmiş modern, karanlık temalı 2048 bulmaca oyunu.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Unity-6000.0.63f1%20LTS-111827?style=flat-square&logo=unity" alt="Unity 6 LTS" />
  <img src="https://img.shields.io/badge/Platform-Android%20%7C%20Windows-2563EB?style=flat-square" alt="Platforms" />
  <img src="https://img.shields.io/badge/Dil-T%C3%BCrk%C3%A7e%20%7C%20English-4F46E5?style=flat-square" alt="Languages" />
  <img src="https://img.shields.io/badge/S%C3%BCr%C3%BCm-v1.1-D4A017?style=flat-square" alt="Version 1.1" />
</p>

---

## Genel Bakış

**2048: Duman**, klasik 2048 sayı birleştirme mekaniğini koyu antrasit ve altın vurgulu minimalist bir arayüzle sunar. Farklı zorluk seviyeleri için üç tahta boyutu, canlı dil değişimi, dört farklı atmosfer teması ve akıcı mobil performans odağıyla tasarlanmıştır.

## Özellikler

- **Üç Tahta Boyutu:** Klasik `4×4` deneyiminin yanında daha zorlu `3×3` ve daha geniş `5×5` modları.
- **Geri Al (Undo):** Her geçerli hamlede tek seferlik geri alma desteği; en yüksek skoru düşürmeden son hamleyi geri alır.
- **Canlı Dil Desteği:** Ayarlar üzerinden yeniden başlatmaya gerek kalmadan Türkçe ve İngilizce arasında anında geçiş.
- **4 Arka Plan Teması:** *Duman*, *Midnight Blue*, *Emerald Forest* ve *Crimson Night* temaları arasında oyun ortasında bile kesintisiz geçiş.
- **Akıcı Animasyon ve Kontroller:** 60–120 FPS destekli kayma/birleşme animasyonları, Windows'ta klavye (`WASD` / Ok Tuşları) ve Android'de dokunmatik kaydırma + kısa dokunsal titreşim.
- **Özgün Ses ve Müzik:** Özel ses efektleri, döngüsel arka plan müziği ve duraklatma sırasında otomatik ses kısma.
- **Kalıcı Kayıt ve Safe Area:** En yüksek skor, dil, tema, tahta boyutu ve ses tercihleri kalıcı olarak saklanır; çentikli mobil ekranlarla uyumludur.

---

## Ekran Görüntüleri

| Duman Teması | Tema Seçimi | Midnight Blue | Emerald Forest |
| :---: | :---: | :---: | :---: |
| <img src="Evidence/Screenshots/Day3_LangTheme/06_Theme_Duman.png" alt="Duman Teması" width="210" /> | <img src="Evidence/Screenshots/Day3_LangTheme/05_ThemeSelection.png" alt="Tema Seçimi" width="210" /> | <img src="Evidence/Screenshots/Day3_LangTheme/07_Theme_MidnightBlue.png" alt="Midnight Blue" width="210" /> | <img src="Evidence/Screenshots/Day3_LangTheme/08_Theme_EmeraldForest.png" alt="Emerald Forest" width="210" /> |

---

## Kontroller

| Platform | Hareket | Duraklat / Geri |
| :--- | :--- | :--- |
| **Windows PC** | `Ok Tuşları` veya `W A S D` | `Esc` |
| **Android** | 4 yöne kaydırma (Swipe) | Geri Tuşu |

---

## Teknoloji Yığını

- **Oyun Motoru:** Unity 6 LTS (`6000.0.63f1`, 2D Built-in Render Pipeline)
- **Programlama Dili:** C# (modüler Core / UI / Input / Audio mimarisi)
- **Hedef Platformlar:** Android (`IL2CPP`, `ARM64`, API 23+) ve Windows (`x64`)
- **Üretken Araçlar:** Google Gemini (marka logosu, mağaza görselleri, tema arka planları) ve ElevenLabs (ses efektleri ve arka plan müziği)

---

## Kurulum

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/elifduman23/2048-Puzzle-Game.git
   ```
2. **Unity Hub** üzerinden projeyi **Unity 6000.0.63f1 LTS** ile açın.
3. `Assets/Scenes/MainScene.unity` sahnesini açıp **Play** ile çalıştırın.

---

## Proje Yapısı

```text
2048-Puzzle-Game/
├── Assets/
│   ├── Art/
│   │   ├── Branding/
│   │   ├── Icons/
│   │   ├── Store/
│   │   └── Themes/
│   ├── Audio/
│   │   ├── Music/
│   │   └── SFX/
│   ├── Scenes/
│   │   └── MainScene.unity
│   └── Scripts/
│       ├── Audio/
│       ├── Core/
│       ├── Editor/
│       ├── Input/
│       └── UI/
├── AI_Documentation/
├── Daily_Logs/
├── Documentation/
├── Evidence/
│   ├── Original_AI_Outputs/
│   ├── Screenshots/
│   └── Test_Evidence/
├── Packages/
├── ProjectSettings/
├── Test_Reports/
├── README.md
└── .gitignore
```

---

## Dokümantasyon

- [Proje Özeti ve Mimari](Documentation/Project_Overview.md) · [Yol Haritası](Documentation/Project_Roadmap.md) · [Teknik Kararlar](Documentation/Technical_Decisions.md)
- [AI Araç Envanteri](AI_Documentation/AI_Tools_Inventory.md) · [Prompt Arşivi](AI_Documentation/Prompt_Archive.md) · [Kod Değişiklik Kaydı](AI_Documentation/AI_Code_Change_Log.md)
- [Test Planı](Test_Reports/Test_Plan.md) · [Test Sonuçları](Test_Reports/Test_Results.md)
