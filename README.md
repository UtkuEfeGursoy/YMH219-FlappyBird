# YMH 219 — Flappy Bird Benzeri Masaüstü Oyunu

## Proje Adı ve Kısa Açıklama
**YMH219-FlappyBird**, Nesne Tabanlı Programlama (YMH 219) dersi kapsamında C# ve Windows Forms kullanılarak geliştirilmiş, zamanlayıcı (`Timer`) ve klavye/fare olaylarıyla yönetilen bir 2D masaüstü oyunudur. Oyuncu kuş, engeller (`PipePair`), oyun durumu (`GameState`) ve oyun motoru (`GameEngine`) ayrı sınıflar hâlinde modellenmiştir.

## Kullanılan Teknoloji ve NuGet Paketleri
- **Dil ve Çatı:** C# 12 / .NET 8 (`net8.0-windows`)
- **Arayüz ve Grafik:** Windows Forms, GDI+ (`System.Drawing`, çift tamponlu `GameCanvas` kontrolü)
- **Harici NuGet Paketi:** Yok (yalnızca .NET 8 standart kütüphaneleri kullanılmıştır)

## Kurulum ve Çalıştırma Adımları
### Visual Studio ile Çalıştırma
1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone https://github.com/UtkuEfeGursoy/YMH219-FlappyBird.git
   ```
2. `YMH219-FlappyBird.sln` çözüm dosyasını Visual Studio 2022+ ile açın.
3. `F5` veya **Start** butonuna basarak oyunu başlatın.

### .NET CLI ile Çalıştırma
```bash
cd YMH219-FlappyBird
dotnet run --project YMH219-FlappyBird/YMH219-FlappyBird.csproj
```

## Uygulamanın Temel Özellikleri
- **Fizik ve Kontroller:** `Space`, `Yukarı Ok`, `W` tuşları veya sol fare tıklamasıyla zıplama; yer çekimi ivmesiyle düşüş.
- **Dinamik Engeller:** Sağdan sola hareket eden en az 3 boru çifti; ekran dışına çıkan borular rastgele boşluk yüksekliğiyle yeniden konumlandırılır.
- **Çarpışma Kontrolü ve Game Over:** Borulara veya zemine çarpıldığında oyun durur ve **Game Over** ekranı gösterilir.
- **Skor, Seviye ve Yeni Oyun:** Geçilen her boru skoru artırır; `R` tuşu veya **Yeni Oyun** butonuyla oyun sıfırlanır.
- **Ek Geliştirmeler:**
  - En yüksek skoru yerel `highscore.txt` dosyasında kalıcı saklama
  - Her 5 puanda seviye atlama ve oyun hızının kademeli artması
  - Üç farklı zorluk seviyesi (`Kolay`, `Orta`, `Zor`)
  - Duraklat / Devam Et (`P`) ve açılıp kapanabilir sistem ses efektleri

## Ekran Görüntüleri

### Başlangıç (Hazır) Ekranı
![Başlangıç Ekranı](docs/screenshot-1.png)

### Oyun İçi / Durum Görünümü
![Oyun İçi Görünüm](docs/screenshot-2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- En yüksek skor çalışma dizinindeki `highscore.txt` dosyasına kaydedilir (`.gitignore` ile hariç tutulmuştur).
- Ses efektleri Windows sistem sesleri (`SystemSounds`) üzerinden çalınır; üst menüdeki **Ses** kutucuğu ile kapatılabilir.

## Öğrenci Bilgileri
- **Adı Soyadı:** Utku Efe Gürsoy
- **Öğrenci Numarası:** 250542005
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
