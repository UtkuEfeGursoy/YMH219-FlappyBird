# YMH 219 — Flappy Bird Arcade (Masaüstü Oyunu)

## Proje Adı ve Kısa Açıklama
**YMH219-FlappyBird**, Nesne Tabanlı Programlama (YMH 219) dersi kapsamında C# ve Windows Forms kullanılarak geliştirilmiş, 60 FPS zamanlayıcı (`Timer`) ve klavye/fare olaylarıyla yönetilen bir 2D masaüstü oyunudur. **v2.0 Studio Pro** güncellemesiyle paralaks arka plan, madalya sistemli Game Over kartı ve Studio HUD metrik paneli eklenmiştir.

## Kullanılan Teknoloji ve NuGet Paketleri
- **Dil ve Çatı:** C# 12 / .NET 8 (`net8.0-windows`)
- **Arayüz ve Grafik:** Windows Forms, GDI+ (`GameCanvas` DoubleBuffered tuval, `StudioControls` özel GDI+ HUD bileşenleri)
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
- **Fizik ve Kontroller:** `Space`, `Yukarı Ok`, `W`, `Enter` tuşları veya sol fare tıklamasıyla zıplama ve yer çekimi simülasyonu.
- **Dinamik Engeller ve Paralaks Sahne:** Sağdan sola hareket eden 3 boru çifti, paralaks tepe katmanları ve kayan zemin dokusu.
- **Çarpışma Kontrolü ve Madalya Kartı:** Boru/zemin çarpışmasında oyun durur; skora göre `Başlangıç Rozeti`, `Bronz`, `Gümüş` veya `Altın Madalya` gösteren Game Over kartı açılır.
- **Kalıcı En Yüksek Skor & Seviye:** En yüksek skor `highscore.txt` dosyasında saklanır; her 5 puanda seviye ve hız artar.

## Tasarım Mimarisi ve Metrikleri (Studio Pro UI)
- **Izgara ve Boşluk Sistemi:** `18px` dış boşluk, `12px` HUD kart aralığı, `70px` koyu gradient başlık ve `68px` 4'lü KPI şeridi (`Skor`, `En Yüksek`, `Seviye`, `Hız`).
- **Renk Paleti:** Midnight Slate (`#0F172A`), Canvas (`#F1F5F9`), Gökyüzü Gradyanı (`#0EA5E9` -> `#BAE6FD`), Zümrüt (`#059669`), Kehribar (`#D97706`), Menekşe (`#7C3AED`).

## Değişiklik Geçmişi / Neler Değişti (v2.0)
- **Oynanış Düzeltmeleri:** `Yeni Oyun` butonuyla başlangıçta kuşun hemen düşmesi yerine ilk zıplama (`Bird.Jump()`) tetiklenecek şekilde düzeltildi; `GameOver` sonrası 400ms bekleme süresiyle `Space`/`Enter` üzerinden hızlı yeniden başlatma eklendi.
- **Görsel & HUD Yenilemesi:** `StudioHeaderBar`, 4'lü `StudioStatTile` KPI paneli, `StudioFooterBar`, paralaks arka plan tepeleri ve madalyalı Game Over kartı eklendi.

## Ekran Görüntüleri

### Studio HUD ve Başlangıç Sahnesi
![Başlangıç Sahnesi](docs/screenshot-1.png)

### Game Over ve Madalya Özeti Ekranı
![Game Over Ekranı](docs/screenshot-2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- En yüksek skor çalışma dizinindeki `highscore.txt` dosyasında tutulur (`.gitignore` ile hariç tutulmuştur).

## Öğrenci Bilgileri
- **Adı Soyadı:** Utku Efe Gürsoy
- **Öğrenci Numarası:** 250542005
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
