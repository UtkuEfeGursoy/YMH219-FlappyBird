<div align="center">

# Flappy Bird Arcade — 2D Masaüstü Oyunu

**60 FPS Fizik Motoru, Özel 2D Sprite Varlıkları ve Sahne İçi Yüzen Cam HUD**

`YMH 219 · Nesne Tabanlı Programlama · Utku Efe Gürsoy (250542005)`

[![.NET](https://img.shields.io/badge/.NET-8.0%20LTS-512BD4?style=flat-square)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-12-239120?style=flat-square)](#)
[![WinForms](https://img.shields.io/badge/UI-Windows%20Forms-0078D4?style=flat-square)](#)
[![NuGet](https://img.shields.io/badge/NuGet-Yok-64748B?style=flat-square)](#)

<br>

<img src="docs/screenshot-1.png" alt="Flappy Bird Arcade Başlangıç Sahnesi" width="820">

</div>

---

## Proje Adı ve Kısa Açıklama
**YMH219-FlappyBird**, Nesne Tabanlı Programlama (`YMH 219`) dersi kapsamında C# ve Windows Forms kullanılarak geliştirilmiş, 60 FPS `Timer` döngüsü ve klavye/fare olaylarıyla çalışan 2D masaüstü oyunudur.

---

## Sınıf ve Mimari Yapı (OOP)

| Sınıf | Konum | Sorumluluk |
| :--- | :--- | :--- |
| `Bird` | `Models/Bird.cs` | Kuşun konumu, dikey hızı, yer çekimi, zıplama ve sprite çizimi |
| `PipePair` | `Models/PipePair.cs` | Üst/alt boru sınırları, yatay hareket ve kapak oranı korunarak çizim |
| `GameState` | `Models/GameState.cs` | Skor, seviye, hız, zorluk seviyesi ve `highscore.txt` kalıcılığı |
| `SpriteAssets` | `Services/SpriteAssets.cs` | `Assets/` altındaki PNG görsellerin yüklenmesi ve `IDisposable` yönetimi |
| `GameEngine` | `Services/GameEngine.cs` | Oyun döngüsü, çarpışma tespiti, sahne çizimi ve tuval HUD etkileşimleri |
| `GameCanvas` | `Controls/GameCanvas.cs` | Titremesiz çizim için `DoubleBuffered` panel bileşeni |

```mermaid
classDiagram
    class MainForm
    class GameCanvas
    class GameEngine {
        +Update()
        +Render()
        +JumpOrStart()
        +HandleCanvasClick()
    }
    class Bird {
        +Jump()
        +Update()
        +Draw()
    }
    class PipePair {
        +Update()
        +Draw()
    }
    class GameState {
        +Score
        +HighScore
        +Level
        +ApplyDifficulty()
    }
    class SpriteAssets

    MainForm --> GameEngine
    MainForm --> GameCanvas
    GameEngine *-- Bird
    GameEngine "1" *-- "*" PipePair
    GameEngine *-- GameState
    GameEngine *-- SpriteAssets
```

---

## Kullanılan Teknoloji ve NuGet Paketleri

| Bileşen | Kullanım |
| :--- | :--- |
| **Dil ve Çatı** | C# 12 / `.NET 8.0` (`net8.0-windows`, Windows Forms) |
| **Grafik ve Döngü** | GDI+ (`DoubleBuffered` çizim, `Timer` 16ms / ~60 FPS) |
| **Özel Sprite Varlıkları (`Assets/`)** | `bg_sky.png` (960×540), `bird_sprite.png` (128×104 ARGB), `pipe_sprite.png` (105×360 ARGB), `ground_strip.png` |
| **Harici NuGet Paketi** | Yok |

---

## Kurulum ve Çalıştırma Adımları

### Visual Studio 2022+ ile Çalıştırma
1. Depoyu klonlayın: `git clone https://github.com/UtkuEfeGursoy/YMH219-FlappyBird.git`
2. `YMH219-FlappyBird.sln` dosyasını açın ve `F5` ile çalıştırın.

### .NET CLI ile Çalıştırma
```bash
cd YMH219-FlappyBird
dotnet run --project YMH219-FlappyBird/YMH219-FlappyBird.csproj
```

---

## Uygulamanın Temel Özellikleri
- **Oyun Fiziği ve Kontroller:** `Space`, `Yukarı Ok`, `W`, `Enter` tuşları veya fare sol tıklamasıyla zıplama; yer çekimi etkisi ve düşüş açısı.
- **Engel Yönetimi ve Çarpışma Kontrolü:** Sağdan sola hareket eden boru çiftleri ekran dışına çıktığında rastgele boşlukla yeniden konumlandırılır; boru veya zemin temasında oyun durur ve `Game Over` kartı açılır.
- **Skor, Zorluk ve Seviye Sistemi:** Boru geçildikçe skor artar, her 5 puanda seviye ve hız yükselir. `Kolay`, `Orta`, `Zor` modları ile `P` (Duraklat) ve `R` (Yeni Oyun) kısayolları desteklenir.
- **Kalıcı Rekor:** En yüksek skor `highscore.txt` dosyasına kaydedilir.

---

## Arayüz Düzeni ve Yapılan İyileştirmeler
- Önceki üst/alt WinForms araç çubukları kaldırılarak `GameCanvas` pencerenin tamamını kaplayacak şekilde düzenlendi; skor, rekor, seviye ve tıklanabilir kontrol kapsülleri sahne üzerine yüzen yarı saydam HUD olarak yerleştirildi.
- Kuş, boru, arka plan ve zemin için özel 2D görseller şeffaf ARGB PNG olarak hazırlanıp `SpriteAssets` ile oyuna entegre edildi.

| Bölge | Renk / Varlık | Açıklama |
| :--- | :--- | :--- |
| **Oyun Alanı (`GameCanvas`)** | `Assets/*.png` | Tam ekran kayan gökyüzü, paralaks zemin, şeffaf kuş ve kapak korumalı boru sprite'ları |
| **Yüzen Cam HUD** | `#0F172A` (Yarı Saydam) | Üst solda skor/rekor/seviye/hız, üst sağda tıklanabilir zorluk/ses/duraklat/yeni oyun kapsülleri |
| **Durum Kartları** | `#0F172A` + `#38BDF8` | Hazır, Duraklatıldı ve Madalyalı Game Over bilgi kartları |

---

## Ekran Görüntüleri

<table>
  <tr>
    <td align="center"><img src="docs/screenshot-1.png" alt="Başlangıç Sahnesi" width="420"><br><sub>Başlangıç Sahnesi ve Sahne İçi HUD Kontrolleri</sub></td>
    <td align="center"><img src="docs/screenshot-2.png" alt="Aktif Oyun Ekranı" width="420"><br><sub>Aktif Oyun Anı (Skor, Dönen Kuş ve Boru Engelleri)</sub></td>
  </tr>
</table>

---

## Bilinen Sınırlamalar / Geliştirme Notları

> [!NOTE]
> Farklı bilgisayarlarda ve Visual Studio 2022+ sürümlerinde uyumluluk sorunu yaşanmaması için uzun süreli destek (LTS) sürümü olan **`.NET 8.0`** hedeflenmiştir; `.NET 8` ve `.NET 10` dâhil daha yeni SDK'larla sorunsuz derlenip çalışır.

- Çalışma dizininde oluşan `highscore.txt` dosyası `.gitignore` ile hariç tutulmuştur.

---

## Öğrenci Bilgileri

| Bilgi | Değer |
| :--- | :--- |
| **Adı Soyadı** | Utku Efe Gürsoy |
| **Öğrenci Numarası** | `250542005` |
| **Ders** | Nesne Tabanlı Programlama (`YMH 219`) |
