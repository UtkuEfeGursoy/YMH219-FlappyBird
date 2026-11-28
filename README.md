# YMH 219 — Flappy Bird Arcade (Özel Sprite Motorlu 2D Oyun)

## Proje Adı ve Kısa Açıklama
**YMH219-FlappyBird**, Nesne Tabanlı Programlama (YMH 219) dersi kapsamında C# ve Windows Forms kullanılarak geliştirilmiş, 60 FPS zamanlayıcı (`Timer`) ve klavye/fare olaylarıyla yönetilen tam ekran (`full-bleed`) bir 2D masaüstü arcade oyunudur. **v3.0** güncellemesiyle tüm WinForms üst/alt kontrol şeritleri kaldırılmış, özel üretilen 2D oyun varlıkları (`bg_sky.png`, `bird_sprite.png`, `pipe_sprite.png`, `ground_strip.png`) şeffaf arka planlı sprite olarak sahneye entegre edilmiştir.

## Kullanılan Teknoloji ve NuGet Paketleri
- **Dil ve Çatı:** C# 12 / .NET 8 (`net8.0-windows`)
- **Arayüz ve Grafik:** Windows Forms, GDI+ (`GameCanvas` DoubleBuffered tam ekran tuval + `SpriteAssets` şeffaf PNG varlık yöneticisi)
- **Oyun Varlıkları (`Assets/`):** `bg_sky.png` (960x540), `bird_sprite.png` (128x104 ARGB), `pipe_sprite.png` (105x360 ARGB), `ground_strip.png` (512x128)
- **Harici NuGet Paketi:** Yok

## Kurulum ve Çalıştırma Adımları
### Visual Studio ile Çalıştırma
1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone https://github.com/UtkuEfeGursoy/YMH219-FlappyBird.git
   ```
2. `YMH219-FlappyBird.sln` çözüm dosyasını Visual Studio 2022+ ile açın ve `F5` ile çalıştırın.

### .NET CLI ile Çalıştırma
```bash
cd YMH219-FlappyBird
dotnet run --project YMH219-FlappyBird/YMH219-FlappyBird.csproj
```

## Uygulamanın Temel Özellikleri
- **Tam Ekran Sprite Render Motoru (`SpriteAssets`):** Kuş hızına göre eğilen döndürülmüş `bird_sprite.png`, kapak oranı bozulmadan üst/alt yöne hizalanan `pipe_sprite.png` engelleri ve kayan paralaks gökyüzü/zemin katmanları.
- **Yüzen Yarı Saydam Cam HUD & Tıklanabilir Kontrol Kapsülleri:** Üst solda `SKOR`, `REKOR`, `SEVİYE`, `HIZ` metrik kapsülü; üst sağda doğrudan sahne üzerinden fareyle tıklanabilen `Zorluk`, `Ses`, `Duraklat (P)` ve `Yeni Oyun (R)` cam butonları.
- **Fizik ve Kontroller:** `Space`, `Yukarı Ok`, `W`, `Enter` tuşları veya sol fare tıklamasıyla zıplama; yer çekimi ve ivmeli hızlanma.
- **Kalıcı En Yüksek Skor & Madalya Kartı:** En yüksek skor `highscore.txt` dosyasında saklanır; `GameOver` durumunda skora göre madalya rozetli merkez kart gösterilir.

## Tasarım Mimarisi ve Metrikleri (Full-Bleed Arcade Canvas)
- **Sıfır WinForms Panel / Sıfır Üst Bar:** `GameCanvas` (`Dock = DockStyle.Fill`) pencerenin %100 alanını kaplar; tüm HUD elemanları sahnenin üzerinde `175` alfa koyu cam (`#0F172A`) kapsüller halinde çizilir.
- **Sprite Oran Koruması:** `PipePair.DrawPipeSprite` üst/alt boru kapağının (%16 üst uç) gerilip bozulmasını önlemek için kapak ve gövdeyi ayrı dikdörtgenlerde çizer.

## Son Güncelleme — Neler Değişti (v3.0)?
- **Özel Üretilen Oyun Görselleri Entegre Edildi:** Düz geometrik çizimler yerine şeffaf ARGB PNG sprite varlıkları (`Assets/`) ve `SpriteAssets.cs` sınıfı eklendi.
- **Üst Bar ve Kontrol Şeritleri Tamamen Kaldırıldı:** Oyuncu dikkatinin sadece oyuna odaklanması için tüm WinForms araç çubukları kaldırılarak tıklanabilir tuval HUD kapsüllerine geçildi; E2E testleriyle çarpışma, skor ve sprite alfa kanalı doğrulandı.

## Ekran Görüntüleri

### Tam Ekran Başlangıç Sahnesi, Özel Sprite Varlıkları ve Yüzen Cam HUD
![Başlangıç Sahnesi](docs/screenshot-1.png)

### Aktif Uçuş Anı, Dönen Kuş Sprite'ı ve Kapak Korumalı Borular
![Aktif Oyun Ekranı](docs/screenshot-2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- En yüksek skor çalışma dizinindeki `highscore.txt` dosyasında tutulur (`.gitignore` ile hariç tutulmuştur).

## Öğrenci Bilgileri
- **Adı Soyadı:** Utku Efe Gürsoy
- **Öğrenci Numarası:** 250542005
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
