# 🐦 YMH219 - Flappy Bird Benzeri Masaüstü Oyunu

![Dil](https://img.shields.io/badge/Dil-C%23-239120)
![Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4)
![Arayüz](https://img.shields.io/badge/Aray%C3%BCz-Windows%20Forms-0078D6)

## 📌 Proje Hakkında

Bu proje, **YMH 219 Nesne Tabanlı Programlama** dersi kapsamında C# ve Windows Forms ile geliştirilmiş Flappy Bird benzeri bir masaüstü oyunudur. Oyuncu kuşu klavyeyle zıplatır. Kuş yer çekimiyle aşağı iner ve sağdan sola gelen borulara çarpmadan ilerlemeye çalışır.

Projenin amacı; görsel bileşenlerin çalışma zamanında hareket ettirilmesini, çarpışma kontrolünü ve oyun durumunun nesne tabanlı bir yapı ile yönetilmesini uygulamalı olarak göstermektir.

**Kullanılan ders kavramları**
- Form kontrolleri ve olaylar (`KeyDown`, `Click`, `Load`)
- `Timer` ile oyun döngüsü ve hareket
- Sınıf / nesne kullanımı (kuş, boru, oyun durumu)
- Koşullar, sayaçlar ve çarpışma kontrolü
- Dosya işlemleri ve hata yönetimi (rekor kaydı)

## 🛠 Kullanılan Teknolojiler

| Teknoloji | Açıklama |
|---|---|
| C# | Programlama dili |
| .NET Framework 4.7.2 | Çalışma ortamı |
| Windows Forms | Arayüz: Form, PictureBox, Label, Button, Timer |
| Visual Studio 2022 | Geliştirme ortamı |
| NuGet paketleri | Kullanılmamıştır |

## 🚀 Kurulum ve Çalıştırma

1. Depoyu klonlayın:
   ```sh
   git clone https://github.com/Zeyneppceelik/YMH219-FlappyBird.git
   ```
2. `FlappyBird.sln` dosyasını Visual Studio 2022 ile açın.
3. **Derle → Çözümü Derle** (`Ctrl+Shift+B`) seçin.
4. **F5** ile oyunu başlatın.

> Derlenen oyun `bin\Debug\FluppyBird.exe` konumunda oluşur ve Visual Studio olmadan da çift tıklanarak açılabilir.

**Kontroller**

| Tuş / Buton | İşlev |
|---|---|
| `Space` veya `↑` | Oyunu başlatır ve kuşu zıplatır |
| `R` veya **Yeni Oyun** butonu | Oyun bittikten sonra yeniden başlatır |

## ✨ Temel Özellikler

- Kuş klavyeyle yukarı zıplar, yer çekimi etkisiyle aşağı iner.
- Ekranda **iki boru çifti** sağdan sola hareket eder. Ekrandan çıkan boru yeniden konumlandırılır ve boşluk yüksekliği rastgele belirlenir.
- Kuş boruya, zemine veya ekranın üst sınırına çarptığında oyun durur ve **Game Over** ekranı gösterilir.
- Geçilen her boru için skor 1 artar. Aynı boru için iki kez puan verilmez.
- **Yeni Oyun** butonu ve **R** tuşu ile oyun yeniden başlatılır.
- Oyun açıldığında, oyuncu ilk tuşa basana kadar "Hazır mısın?" ekranı gösterilir.
- Skor, seviye, hız ve rekor bilgileri ekranda sürekli gösterilir.

**İsteğe bağlı geliştirmeler**
- Her 5 puanda **seviye** ve boru **hızı** artar.
- **En yüksek skor** `highscore.txt` dosyasında saklanır, oyun kapatılıp açıldığında korunur.

### Sınıf Yapısı

| Sınıf | Sorumluluğu |
|---|---|
| `Bird` | Kuşun dikey hızı, yer çekimi (`Update`), zıplama (`Flap`) ve başlangıca dönme (`Reset`) |
| `Pipe` | Üst/alt boru çifti: hareket (`Move`), yeniden konumlama (`Reposition`), çarpışma (`CollidesWith`), geçildi kontrolü (`TryMarkPassed`) |
| `GameState` | Skor, seviye, boru hızı, rekor ve oyun bitti durumu; puan ve hız artırma kuralları (`AddPoint`) |
| `HighScoreStore` | Rekoru `highscore.txt` dosyasından okuma ve dosyaya yazma |
| `Form1` | Timer ile oyun döngüsü, klavye ve buton olayları, ekran güncelleme |

### Oyun Nasıl Çalışır?

`Timer` her 20 ms'de bir çalışır ve her tikte:
1. Kuşa yer çekimi uygulanır (`Bird.Update`).
2. Borular sola kaydırılır (`Pipe.Move`).
3. Kuş bir boruyu geçtiyse skor artırılır (`GameState.AddPoint`).
4. Ekrandan çıkan boru en sağdaki borunun arkasına taşınır (`Pipe.Reposition`).
5. Çarpışma varsa oyun bitirilir ve Game Over ekranı gösterilir.

### Hata Yönetimi

- Rekor dosyası yoksa veya bozuksa rekor 0 kabul edilir, oyun normal başlar.
- Dosya okunamaz veya yazılamazsa (`IOException`, `UnauthorizedAccessException`) uygulama çökmez, kullanıcıya uyarı gösterilir.
- Odak Yeni Oyun butonundayken `Space` tuşunun butona tıklama olarak gitmesi engellenir.

## 📸 Ekran Görüntüleri

| Başlangıç ekranı | Oyun sonu |
|:---:|:---:|
| ![Başlangıç ekranı](screenshots/baslangic.png) | ![Oyun sonu ekranı](screenshots/game-over.png) |
| Oyun, ilk tuşa basılana kadar bekler. | Skor, seviye/hız artışı ve kayıtlı rekor |

## 📝 Bilinen Sınırlamalar / Geliştirme Notları

- Oyun nesneleri PictureBox ile gösterildiği için şeffaf etiketler boruların üzerinde form arka plan rengiyle görünür.
- Windows Forms `Timer` tam 20 ms'de çalışmayabilir, oyun hızı bilgisayara göre çok az farklılık gösterebilir.
- Ses efekti ve zorluk seviyesi seçimi henüz eklenmemiştir.
- Proje 2025 yılında tüm kodu tek formda olan bir oyun olarak yazılmış, 2026'da föy gereksinimlerine göre sınıflara ayrılarak adım adım yeniden düzenlenmiştir. Değişiklikler commit geçmişinde görülebilir.

## 👩‍💻 Geliştirici

- **Ad Soyad:** Zeynep Çelik
- **Öğrenci No:** 240541057
- **Ders:** YMH 219 - Nesne Tabanlı Programlama
