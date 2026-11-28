# YMH219 - Flappy Bird Benzeri Masaüstü Oyunu

Bu proje, YMH 219 Nesne Tabanlı Programlama dersi kapsamında C# ve Windows Forms ile geliştirilmiş Flappy Bird benzeri bir masaüstü oyunudur. Kuş klavye ile zıplatılır, yer çekimi ile aşağı iner ve sağdan sola hareket eden borulara çarpmadan ilerlemeye çalışır.

Projenin amacı; zamanlayıcı (Timer) ile oyun döngüsü kurmayı, klavye olaylarını işlemeyi, çarpışma kontrolünü ve oyun durumunun sınıflar ile yönetilmesini uygulamalı olarak göstermektir.

## Kullanılan Teknolojiler

- C#
- .NET Framework 4.7.2
- Windows Forms
- Visual Studio 2022
- Harici NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma

1. Depoyu klonlayın:
   ```sh
   git clone https://github.com/Zeyneppceelik/YMH219-FlappyBird.git
   ```
2. `FlappyBird.sln` dosyasını Visual Studio 2022 ile açın.
3. Üst menüden **Derle → Çözümü Derle** (Ctrl+Shift+B) seçin.
4. **F5** ile oyunu başlatın.

> .NET Framework 4.7.2 geliştirme paketi Visual Studio Installer'da ".NET masaüstü geliştirme" iş yükü ile birlikte gelir.

## Kontroller

| Tuş / Buton | İşlev |
|---|---|
| Boşluk (Space) veya Yukarı Ok | Oyunu başlatır ve kuşu zıplatır |
| R | Oyun bittikten sonra yeniden başlatır |
| Yeni Oyun butonu | Oyun bittikten sonra yeniden başlatır |

## Temel Özellikler

- Kuş klavye ile yukarı zıplar, yer çekimi etkisiyle aşağı iner.
- Ekranda **iki boru çifti** sağdan sola hareket eder; ekrandan çıkan boru en sağdaki borunun arkasına taşınır ve boşluk yüksekliği rastgele belirlenir.
- Kuş boruya, zemine veya ekranın üstüne çarptığında oyun durur ve **Game Over** ekranı gösterilir.
- Her geçilen boru için skor 1 artar (aynı boru için iki kez puan verilmez).
- Her 5 puanda **seviye** ve boru **hızı** artar.
- **En yüksek skor** `highscore.txt` dosyasında saklanır; oyun yeniden açıldığında rekor korunur.
- Oyun açıldığında ve her yeni oyunda, oyuncu ilk tuşa basana kadar bekleme ekranı gösterilir.
- Skor, seviye, hız ve rekor bilgileri ekranda sürekli gösterilir.

## Sınıf Yapısı

| Sınıf | Sorumluluğu |
|---|---|
| `Bird` | Kuşun dikey hızı, yer çekimi, zıplama (`Flap`) ve başlangıç konumuna dönme (`Reset`) |
| `Pipe` | Üst ve alt boruyu oluşturma, hareket (`Move`), yeniden konumlama (`Reposition`), çarpışma (`CollidesWith`) ve geçildi kontrolü (`TryMarkPassed`) |
| `GameState` | Skor, seviye, hız, rekor ve oyun bitti durumu |
| `HighScoreStore` | Rekoru dosyadan okuma / dosyaya yazma (hata durumunda uygulama çökmez) |
| `Form1` | Arayüz, Timer ile oyun döngüsü, klavye ve buton olayları |

## Ekran Görüntüleri

**Başlangıç ekranı**

![Başlangıç ekranı](screenshots/baslangic.png)

**Oyun sonu: skor, seviye/hız artışı ve kayıtlı rekor**

![Game Over ekranı](screenshots/game-over.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Oyun nesneleri PictureBox kontrolleri ile çizildiği için şeffaf etiketler boruların üzerinde form arka plan rengiyle görünür.
- Ses efekti ve farklı zorluk seviyeleri henüz eklenmemiştir.
- Proje ilk olarak 2025-2026 güz döneminde tek form içinde yazılmış, 2026-2027 döneminde föy gereksinimlerine göre sınıflara ayrılarak yeniden düzenlenmiştir.

## Geliştirici

- **Ad Soyad:** Zeynep Çelik
- **Öğrenci No:** 240541057
