# YMH219-FlappyBird — Flappy Bird Benzeri Masaüstü Oyunu

## Proje Adı ve Kısa Açıklama
**YMH219-FlappyBird**, Nesne Tabanlı Programlama (`YMH 219`) dersi kapsamında C# ve Windows Forms kullanılarak geliştirilmiş, 60 FPS `Timer` döngüsü ve klavye/fare olaylarıyla çalışan 2D masaüstü oyunudur.

## Sınıf ve Mimari Yapı (OOP)
| Sınıf | Konum | Sorumluluk |
| :--- | :--- | :--- |
| `Bird` | `Models/Bird.cs` | Kuşun konumu, dikey hızı, yer çekimi, zıplama ve sprite çizimi |
| `PipePair` | `Models/PipePair.cs` | Üst/alt boru sınırları, yatay hareket ve kapak oranı korunarak çizim |
| `GameState` | `Models/GameState.cs` | Skor, seviye, hız, zorluk seviyesi ve `highscore.txt` kalıcılığı |
| `SpriteAssets` | `Services/SpriteAssets.cs` | `Assets/` altındaki PNG görsellerin yüklenmesi ve `IDisposable` yönetimi |
| `GameEngine` | `Services/GameEngine.cs` | Oyun döngüsü, çarpışma tespiti, sahne çizimi ve tuval HUD etkileşimleri |
| `GameCanvas` | `Controls/GameCanvas.cs` | Titremesiz çizim için `DoubleBuffered` panel bileşeni |

## Kullanılan Teknoloji ve NuGet Paketleri
- **Dil ve Çatı:** C# 12 / `.NET 8.0` (`net8.0-windows`, Windows Forms)
- **Grafik:** GDI+ (`DoubleBuffered` çizim ve `Assets/` altında özel hazırlanmış PNG sprite görselleri)
- **Harici NuGet Paketi:** Yok

## Kurulum ve Çalıştırma Adımları
### Visual Studio 2022+ ile Çalıştırma
1. Depoyu klonlayın: `git clone https://github.com/UtkuEfeGursoy/YMH219-FlappyBird.git`
2. `YMH219-FlappyBird.sln` dosyasını açın ve `F5` ile çalıştırın.

### .NET CLI ile Çalıştırma
```bash
cd YMH219-FlappyBird
dotnet run --project YMH219-FlappyBird/YMH219-FlappyBird.csproj
```

## Uygulamanın Temel Özellikleri
- **Oyun Fiziği ve Kontroller:** `Space`, `Yukarı Ok`, `W`, `Enter` tuşları veya fare sol tıklamasıyla zıplama; yer çekimi etkisi ve düşüş açısı.
- **Engel Yönetimi ve Çarpışma Kontrolü:** Sağdan sola hareket eden en az 3 boru çifti ekran dışına çıktığında rastgele boşluk yüksekliğiyle yeniden konumlandırılır; boru veya zemin temasında oyun durur ve `Game Over` özeti gösterilir.
- **Skor, Zorluk ve Seviye Sistemi:** Boru geçildikçe skor artar, her 5 puanda seviye ve hız yükselir. `Kolay`, `Orta`, `Zor` modları ile `P` (Duraklat) ve `R` (Yeni Oyun) kısayolları desteklenir.
- **Kalıcı Rekor:** En yüksek skor `highscore.txt` dosyasına kaydedilir.

## Arayüz Düzeni ve Yapılan İyileştirmeler
- Önceki sürümdeki üst/alt WinForms araç çubukları kaldırılarak `GameCanvas` pencerenin tamamını kaplayacak şekilde düzenlendi; skor, rekor, seviye ve tıklanabilir `Zorluk`, `Ses`, `Duraklat`, `Yeni Oyun` kontrolleri sahne üzerinde yüzen yarı saydam paneller olarak çizildi.
- Kuş, boru, arka plan ve zemin için özel 2D görseller (`bg_sky.png`, `bird_sprite.png`, `pipe_sprite.png`, `ground_strip.png`) şeffaf PNG olarak hazırlanıp `SpriteAssets` ile oyuna eklendi.
- Çarpışma, skor artışı, HUD tıklamaları ve sprite şeffaflığı test edilerek doğrulandı.

## Ekran Görüntüleri

### Başlangıç Sahnesi ve Sahne İçi HUD Kontrolleri
![Başlangıç Ekranı](docs/screenshot-1.png)

### Aktif Oyun Anı (Skor, Dönen Kuş ve Boru Engelleri)
![Aktif Oyun Ekranı](docs/screenshot-2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Farklı bilgisayarlarda ve Visual Studio 2022+ sürümlerinde uyumluluk sorunu yaşanmaması için uzun süreli destek (LTS) sürümü olan `.NET 8.0` hedeflenmiştir; `.NET 8` ve `.NET 10` dâhil daha yeni SDK'larla sorunsuz derlenip çalışır.
- Çalışma dizininde oluşan `highscore.txt` dosyası `.gitignore` ile hariç tutulmuştur.

## Öğrenci Bilgileri
- **Adı Soyadı:** Utku Efe Gürsoy
- **Öğrenci Numarası:** 250542005
- **Ders:** Nesne Tabanlı Programlama (`YMH 219`)
