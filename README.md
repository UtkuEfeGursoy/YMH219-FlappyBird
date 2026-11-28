<div align="center">

# Flappy Bird Arcade — Tam Ekran Sprite Motoru (`YMH219-FlappyBird`)

**Özel üretilmiş şeffaf 2D sprite varlıkları, 60 FPS GDI+ fizik motoru ve yüzen yarı saydam cam HUD.**

[![.NET](https://img.shields.io/badge/.NET-8.0%20LTS-512BD4?style=flat-square)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-12-239120?style=flat-square)](#)
[![Engine](https://img.shields.io/badge/Render-Full--Bleed%20Sprite%20GDI%2B-0EA5E9?style=flat-square)](#tasarım-sistemi-ve-uiux-mimarisi)
[![E2E](https://img.shields.io/badge/E2E%20Doğrulama-Geçti-15803D?style=flat-square)](#bilinen-sınırlamalar--geliştirme-notları)

</div>

---

## Proje Adı ve Kısa Açıklama

**YMH219-FlappyBird**, Nesne Tabanlı Programlama (`YMH 219`) dersi kapsamında geliştirilmiş, 60 FPS oyun döngüsü (`Timer`), klavye/fare girdi yönetimi ve kalıcı skor sistemi sunan tam ekran (`full-bleed`) bir 2D arcade masaüstü oyunudur.

> [!NOTE]
> **Gerçek Oyun Sahnesi Odaklı Tasarım:** Tüm klasik WinForms üst/alt kontrol şeritleri kaldırılarak sahne %100 tam ekran yapıldı; özel çizilen gökyüzü, zemin, boru ve kuş sprite'ları üzerine yalnızca yarı saydam cam HUD kapsülleri yerleştirildi.

---

## Kullanılan Teknoloji ve NuGet Paketleri

| Katman | Teknoloji / Bileşen | Rolü |
| :--- | :--- | :--- |
| **Hedef Çatı** | `.NET 8.0 (LTS)` (`net8.0-windows`) | Geniş Visual Studio 2022+ ve çoklu bilgisayar uyumluluğu |
| **Dil & Oyun Motoru** | C# 12 + Windows Forms + `GameCanvas` (`DoubleBuffered`) | Titremesiz 60 FPS çizim ve `KeyPreview` girdi yakalama |
| **Özel Sprite Varlıkları** | `SpriteAssets` (`Assets/*.png`) | `bg_sky.png` (960×540), `bird_sprite.png` (128×104 ARGB), `pipe_sprite.png` (105×360 ARGB), `ground_strip.png` |
| **Harici NuGet Paketi** | Yok | Saf .NET 8 GDI+ ve `System.Media` ses geri bildirimi |

---

## Kurulum ve Çalıştırma Adımları

### 1. Visual Studio 2022+ ile Çalıştırma
```bash
git clone https://github.com/UtkuEfeGursoy/YMH219-FlappyBird.git
```
1. Klonlanan klasörde `YMH219-FlappyBird.sln` dosyasını açın.
2. **`F5`** ile başlatın; zıplamak için **`Space`**, **`Yukarı Ok`**, **`W`**, **`Enter`** veya **sol fare tıklaması** kullanın.

### 2. .NET CLI ile Çalıştırma
```bash
cd YMH219-FlappyBird
dotnet run --project YMH219-FlappyBird/YMH219-FlappyBird.csproj
```

---

## Uygulamanın Temel Özellikleri

- **Özel 2D Sprite Render Motoru (`SpriteAssets`):** Dikey hızına göre açı alan `bird_sprite.png`, kapak oranı bozulmadan üst/alt yöne çizilen `pipe_sprite.png` engelleri ve paralaks kayan gökyüzü/zemin dokuları.
- **Etkileşimli Yüzen Cam HUD:** Üst solda `SKOR`, `REKOR`, `SEVİYE`, `HIZ` metrik kapsülü; üst sağda sahne üzerinden doğrudan fareyle tıklanabilen `Zorluk`, `Ses`, `Duraklat (P)` ve `Yeni Oyun (R)` cam butonları.
- **Dinamik Zorluk & İvmeli Seviye Sistemi:** `Kolay`, `Orta`, `Zor` modları; her 5 skorda artan seviye ve engel hızı.
- **Kalıcı En Yüksek Skor & Madalya Kartı:** En yüksek skor `highscore.txt` dosyasında tutulur; `GameOver` anında Başlangıç/Bronz/Gümüş/Altın madalya özeti gösterilir.

---

## Tasarım Sistemi ve UI/UX Mimarisi

| Tasarım Boyutu | Uygulanan Karar |
| :--- | :--- |
| **Yerleşim Geometrisi** | Sıfır WinForms aracı/üst barı; `GameCanvas` (`Dock = Fill`) pencere alanının %100'ünü kaplar |
| **Yüzen Cam HUD** | Yarı saydam koyu kapsüller (`rgba(15, 23, 42, 0.69)`), keskin kontrast tipografi (`#FACC15`, `#34D399`, `#38BDF8`) |
| **Kapak Oranı Koruması** | `PipePair.DrawPipeSprite` üst/alt boru kapak uçlarını (%16 dilim) uzatmadan gövdeden ayrı ölçekler |
| **Nesne Tabanlı Yapı** | `Bird`, `PipePair`, `GameState`, `GameEngine`, `SpriteAssets` ile ayrık sorumluluklar |

---

## Son Güncelleme — Neler Değişti (v3.0)?

- **Özel Oyun Görselleri Entegre Edildi:** Geometrik şekiller yerine şeffaf ARGB PNG sprite varlıkları (`Assets/`) ve `SpriteAssets` ömür yönetimi eklendi.
- **Tüm Araç Çubukları Kaldırıldı:** Üst ve alt formlar silinerek tam ekran arcade görünüm ve sahne içi tıklanabilir cam buton hit-test sistemi oluşturuldu.
- **Uçtan Uca (E2E) Doğrulama:** Sprite şeffaflık kanalı (`Alpha = 0` kenarlar), HUD buton tıklamaları ve çarpışma -> `GameOver` döngüsü doğrulandı.

---

## Ekran Görüntüleri

### 1. Tam Ekran Başlangıç Sahnesi, Özel Sprite Varlıkları ve Yüzen Cam HUD
![Başlangıç Sahnesi](docs/screenshot-1.png)

### 2. Aktif Uçuş Anı (`Skor: 3`), Dönen Kuş Sprite'ı ve Kapak Korumalı Borular
![Aktif Oyun Ekranı](docs/screenshot-2.png)

---

## Bilinen Sınırlamalar / Geliştirme Notları

- **Neden `.NET 8.0 (LTS)` Seçildi?** Farklı bilgisayarlarda ve Visual Studio 2022+ kurulumlarında uyumluluk sorunu yaşanmaması için uzun süreli destek (LTS) sürümü olan `.NET 8.0` hedeflenmiştir; `.NET 8` ve `.NET 10` dâhil güncel SDK'larla sorunsuz derlenir.
- En yüksek skorun tutulduğu `highscore.txt` dosyası çalışma zamanında oluştuğu için `.gitignore` ile hariç tutulmuştur.

---

## Öğrenci Bilgileri

| Alan | Bilgi |
| :--- | :--- |
| **Adı Soyadı** | Utku Efe Gürsoy |
| **Öğrenci Numarası** | `250542005` |
| **Ders** | Nesne Tabanlı Programlama (`YMH 219`) |
