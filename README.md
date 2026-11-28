# 🐦 YMH219 - Flappy Bird Benzeri Masaüstü Oyunu

![Dil](https://img.shields.io/badge/Dil-C%23-239120)
![Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4)
![Arayüz](https://img.shields.io/badge/Aray%C3%BCz-Windows%20Forms-0078D6)
![IDE](https://img.shields.io/badge/IDE-Visual%20Studio%202022-5C2D91)

Bu proje, **YMH 219 Nesne Tabanlı Programlama** dersi kapsamında C# ve Windows Forms ile geliştirilmiş Flappy Bird benzeri bir masaüstü oyunudur. Oyuncu kuşu klavye ile zıplatır. Kuş yer çekimi ile aşağı iner ve sağdan sola hareket eden borulara çarpmadan ilerlemeye çalışır.

Projenin amacı şunları uygulamalı olarak göstermektir:
- `Timer` ile bir **oyun döngüsü** kurmak
- **Klavye ve buton olaylarını** işlemek
- Görsel bileşenleri çalışma zamanında hareket ettirmek
- **Çarpışma kontrolü** yapmak
- Oyun durumunu **nesne tabanlı bir yapı** ile yönetmek

---

## 📑 İçindekiler

1. [Ekran Görüntüleri](#-ekran-görüntüleri)
2. [Temel Özellikler](#-temel-özellikler)
3. [Kontroller](#-kontroller)
4. [Kullanılan Teknolojiler](#-kullanılan-teknolojiler)
5. [Kurulum ve Çalıştırma](#-kurulum-ve-çalıştırma)
6. [Proje Yapısı](#-proje-yapısı)
7. [Sınıf Tasarımı](#-sınıf-tasarımı)
8. [Oyun Nasıl Çalışıyor?](#-oyun-nasıl-çalışıyor)
9. [Kullanılan Nesne Tabanlı Programlama Kavramları](#-kullanılan-nesne-tabanlı-programlama-kavramları)
10. [Hata Yönetimi](#-hata-yönetimi)
11. [Oyun Ayarları](#-oyun-ayarları)
12. [Geliştirme Süreci](#-geliştirme-süreci)
13. [Bilinen Sınırlamalar ve Geliştirme Notları](#-bilinen-sınırlamalar-ve-geliştirme-notları)
14. [Geliştirici](#-geliştirici)

---

## 📸 Ekran Görüntüleri

| Başlangıç ekranı | Oyun sonu |
|:---:|:---:|
| ![Başlangıç ekranı](screenshots/baslangic.png) | ![Oyun sonu ekranı](screenshots/game-over.png) |
| Oyun, oyuncu ilk tuşa basana kadar bekler. | Skor, seviye/hız artışı ve dosyadan yüklenen rekor görünüyor. |

---

## ✨ Temel Özellikler

**Föyde istenen zorunlu özellikler**

- ✅ Kuş klavye ile yukarı zıplar, yer çekimi etkisiyle aşağı iner.
- ✅ Ekranda **iki boru çifti** sağdan sola hareket eder. Ekrandan çıkan boru, en sağdaki borunun arkasına taşınır ve boşluk yüksekliği rastgele belirlenir.
- ✅ Kuş boruya, zemine veya ekranın üst sınırına çarptığında oyun durur ve **Game Over** ekranı gösterilir.
- ✅ Her geçilen boru için skor 1 artar. Aynı boru için iki kez puan verilmez.
- ✅ **Yeni Oyun** butonu ve **R** tuşu ile oyun yeniden başlatılabilir.
- ✅ Skor, hız, seviye ve oyun durumu `GameState` sınıfının özellikleri ile yönetilir.

**İsteğe bağlı geliştirmeler**

- ✅ **En yüksek skor** `highscore.txt` dosyasında saklanır, oyun kapatılıp açıldığında korunur.
- ✅ Her 5 puanda **seviye** ve boru **hızı** artar (en fazla 14).
- ✅ Oyun açıldığında ve her yeni oyunda bir **"Hazır mısın?" bekleme ekranı** gösterilir. Böylece kuş, oyuncu hazır olmadan düşmez.
- ✅ Rekor kırıldığında Game Over ekranında **"YENİ REKOR!"** yazar.
- ✅ Skor, seviye, hız ve rekor bilgileri ekranın sol üstünde sürekli gösterilir.

---

## 🎮 Kontroller

| Tuş / Buton | İşlev |
|---|---|
| `Space` veya `↑` | Oyunu başlatır ve kuşu zıplatır |
| `R` | Oyun bittikten sonra yeniden başlatır |
| **Yeni Oyun** butonu | Oyun bittikten sonra yeniden başlatır |

---

## 🛠 Kullanılan Teknolojiler

| Teknoloji | Kullanım amacı |
|---|---|
| C# | Programlama dili |
| .NET Framework 4.7.2 | Çalışma ortamı |
| Windows Forms | Arayüz (Form, PictureBox, Label, Button, Timer) |
| System.IO | Rekorun dosyaya yazılması ve okunması |
| Visual Studio 2022 | Geliştirme ortamı |

> Harici bir NuGet paketi kullanılmamıştır. Proje yalnızca .NET Framework'ün kendi kütüphaneleri ile çalışır.

---

## 🚀 Kurulum ve Çalıştırma

**Gereksinimler**
- Windows 10 veya 11
- Visual Studio 2022 (".NET masaüstü geliştirme" iş yükü ile birlikte .NET Framework 4.7.2 gelir)

**Adımlar**

1. Depoyu klonlayın:
   ```sh
   git clone https://github.com/Zeyneppceelik/YMH219-FlappyBird.git
   ```
2. `FlappyBird.sln` dosyasını Visual Studio 2022 ile açın.
3. **Derle → Çözümü Derle** (`Ctrl+Shift+B`) seçin.
4. **F5** ile oyunu başlatın.

> Derlenmiş oyun `bin\Debug\FluppyBird.exe` konumunda oluşur. Bu dosyaya çift tıklayarak oyunu Visual Studio olmadan da açabilirsiniz.

---

## 📁 Proje Yapısı

```
YMH219-FlappyBird/
├── Bird.cs              # Kuş: yer çekimi, zıplama, başlangıca dönme
├── Pipe.cs              # Boru çifti: hareket, yeniden konumlama, çarpışma, geçildi kontrolü
├── GameState.cs         # Skor, seviye, hız, rekor, oyun bitti durumu
├── HighScoreStore.cs    # Rekoru highscore.txt dosyasına yazma / okuma
├── Form1.cs             # Oyun döngüsü (Timer), klavye ve buton olayları, ekran güncelleme
├── Form1.Designer.cs    # Form tasarımı (kuş, zemin, etiketler, Yeni Oyun butonu)
├── Program.cs           # Uygulamanın giriş noktası
├── Resources/           # Kuş görseli
├── screenshots/         # README ekran görüntüleri
├── .gitignore           # bin/, obj/, .vs/ gibi derleme klasörlerini dışarıda bırakır
└── FlappyBird.sln       # Visual Studio çözüm dosyası
```

---

## 🧩 Sınıf Tasarımı

Oyun mantığı tek bir formda toplanmak yerine her biri tek bir sorumluluğa sahip sınıflara ayrılmıştır.

```mermaid
classDiagram
    class Form1 {
        -GameState _state
        -Bird _bird
        -List~Pipe~ _pipes
        -HighScoreStore _highScoreStore
        -gameTimer_Tick()
        -Form1_KeyDown()
        -StartNewGame()
        -EndGame()
        -UpdateHud()
    }
    class Bird {
        +int Velocity
        +int Gravity
        +int JumpStrength
        +Rectangle Bounds
        +Flap()
        +Update()
        +Reset()
    }
    class Pipe {
        +int X
        +bool Passed
        +bool IsOffScreen
        +Move(speed)
        +Reposition(newX)
        +CollidesWith(bounds) bool
        +TryMarkPassed(birdLeft) bool
    }
    class GameState {
        +int Score
        +int Level
        +int PipeSpeed
        +int HighScore
        +bool IsGameOver
        +bool IsNewRecord
        +Reset()
        +AddPoint()
        +EndGame()
    }
    class HighScoreStore {
        +Load() int
        +Save(highScore) bool
    }
    Form1 --> Bird
    Form1 --> "2" Pipe
    Form1 --> GameState
    Form1 --> HighScoreStore
```

| Sınıf | Sorumluluğu |
|---|---|
| `Bird` | Kuşun dikey hızını tutar. Her karede yer çekimini uygular (`Update`), zıplatır (`Flap`) ve başlangıç konumuna döndürür (`Reset`). |
| `Pipe` | Üst ve alt boruyu kendi oluşturur. Sola kayar (`Move`), ekrandan çıkınca yeni konuma ve rastgele boşluğa taşınır (`Reposition`), çarpışmayı kontrol eder (`CollidesWith`) ve kuşun boruyu geçip geçmediğini bildirir (`TryMarkPassed`). |
| `GameState` | Skor, seviye, boru hızı, rekor ve oyun bitti bilgisini tutar. Puan ekleme ve hız artırma kuralları burada bulunur (`AddPoint`). |
| `HighScoreStore` | Rekoru `highscore.txt` dosyasından okur ve dosyaya yazar. Dosya işlemlerini oyun mantığından ayırır. |
| `Form1` | Sınıfları bir araya getirir: Timer ile oyun döngüsünü çalıştırır, klavye ve buton olaylarını işler, ekrandaki yazıları günceller. |

---

## ⚙ Oyun Nasıl Çalışıyor?

### Oyun döngüsü
`gameTimer` her **20 ms**'de bir (saniyede yaklaşık 50 kez) `gameTimer_Tick` metodunu çalıştırır. Her tikte şunlar olur:

```mermaid
flowchart TD
    A[Timer tiki] --> B[Kuşa yer çekimi uygula<br/>Bird.Update]
    B --> C[Her boruyu sola kaydır<br/>Pipe.Move]
    C --> D{Kuş boruyu<br/>geçti mi?}
    D -- Evet --> E[Skoru artır<br/>GameState.AddPoint]
    D -- Hayır --> F
    E --> F{Boru ekrandan<br/>çıktı mı?}
    F -- Evet --> G[En sağdaki borunun arkasına taşı<br/>Pipe.Reposition]
    F -- Hayır --> H
    G --> H{Çarpışma var mı?}
    H -- Evet --> I[Oyunu bitir<br/>Game Over ekranı]
    H -- Hayır --> J[Skor / seviye yazılarını güncelle]
```

### Yer çekimi ve zıplama
- Kuşun bir dikey hızı (`Velocity`) vardır. Her tikte bu hıza `Gravity = 1` eklenir ve kuş bu hız kadar aşağı kayar. Hız en fazla `MaxFallSpeed = 14` olabilir.
- `Space` tuşuna basıldığında hız `JumpStrength = -11` yapılır. Negatif hız kuşu yukarı taşır, yer çekimi bu hızı her tikte azaltır. Böylece doğal bir zıplama eğrisi oluşur.

### Skor
- Her boru bir `Passed` bayrağı tutar.
- Kuşun sol kenarı borunun sağ kenarını geçtiğinde `TryMarkPassed` metodu **yalnızca bir kez** `true` döner ve skor 1 artar.
- Boru yeniden konumlandığında bayrak sıfırlanır.

### Seviye ve hız
- `GameState.AddPoint` metodu skor her 5'in katına ulaştığında seviyeyi ve boru hızını 1 artırır.
- Başlangıç hızı 6, en yüksek hız 14'tür.

### Çarpışma
- Kuşun ve boruların dikdörtgen sınırları `Rectangle.IntersectsWith` ile karşılaştırılır.
- Kuş zemine değdiğinde veya ekranın üst sınırını aştığında da oyun biter.

---

## 🎓 Kullanılan Nesne Tabanlı Programlama Kavramları

| Kavram | Projede nerede? |
|---|---|
| **Sınıf ve nesne** | `Bird`, `Pipe`, `GameState`, `HighScoreStore` sınıfları ve bunlardan oluşturulan nesneler |
| **Kapsülleme** | `Score`, `Velocity`, `X` gibi özellikler `private set` ile korunur. Değerler yalnızca `AddPoint`, `Flap`, `Move` gibi metotlarla değişir. |
| **Yapıcı metot (constructor)** | `Pipe` kendi PictureBox'larını yapıcıda oluşturur. `GameState`, dosyadan okunan rekorla başlatılır. |
| **Constructor zincirleme** | `HighScoreStore()` varsayılan dosya yolunu `this(...)` ile diğer yapıcıya aktarır. |
| **Sabitler (`const`)** | `StartSpeed`, `PointsPerLevel`, `PipeGap`, `PipeSpacing` gibi oyun ayarları |
| **Hesaplanan özellikler** | `Pipe.IsOffScreen`, `Pipe.Right`, `Bird.Bounds` |
| **Koleksiyonlar ve LINQ** | Borular `List<Pipe>` içinde tutulur. `Max` ve `Any` ile en sağdaki boru bulunur ve çarpışma kontrol edilir. |
| **Olay yönetimi (event)** | `Timer.Tick`, `Form.KeyDown`, `Button.Click`, `Form.Load` |
| **Tek sorumluluk ilkesi** | Dosya işlemleri, oyun durumu, kuş ve boru mantığı ayrı sınıflardadır. |

---

## 🛡 Hata Yönetimi

| Durum | Davranış |
|---|---|
| `highscore.txt` yok (ilk açılış) | Rekor 0 kabul edilir, oyun normal başlar. |
| Rekor dosyası bozuk (sayı değil) | `int.TryParse` ile kontrol edilir, rekor 0 kabul edilir. |
| Dosya okunamıyor veya yazılamıyor (izin / disk hatası) | `IOException` ve `UnauthorizedAccessException` yakalanır. Uygulama çökmez, Game Over ekranında "dosyaya kaydedilemedi" uyarısı gösterilir. |
| Odak Yeni Oyun butonundayken `Space` tuşuna basılması | `e.SuppressKeyPress = true` ile tuşun butona tıklama olarak gitmesi engellenir. |
| Sınıflara `null` parametre verilmesi | `ArgumentNullException` fırlatılır, hata kaynağında yakalanır. |

---

## 🔧 Oyun Ayarları

Oyunun zorluğu aşağıdaki sabitler değiştirilerek kolayca ayarlanabilir:

| Sabit | Dosya | Varsayılan | Açıklama |
|---|---|---|---|
| `PipeCount` | `Form1.cs` | 2 | Ekrandaki boru çifti sayısı |
| `PipeGap` | `Form1.cs` | 170 | Üst ve alt boru arasındaki boşluk (piksel) |
| `PipeSpacing` | `Form1.cs` | 320 | İki boru arasındaki yatay mesafe (piksel) |
| `StartSpeed` | `GameState.cs` | 6 | Başlangıç boru hızı |
| `PointsPerLevel` | `GameState.cs` | 5 | Kaç puanda bir seviye atlanacağı |
| `MaxSpeed` | `GameState.cs` | 14 | En yüksek boru hızı |
| `Gravity` | `Bird.cs` | 1 | Yer çekimi |
| `JumpStrength` | `Bird.cs` | -11 | Zıplama gücü |

---

## 📈 Geliştirme Süreci

Proje ilk olarak 2025-2026 güz döneminde tüm kodun `Form1` içinde olduğu tek formluk bir oyun olarak yazıldı. 2026-2027 döneminde ders föyündeki gereksinimlere göre adım adım yeniden düzenlendi:

1. Derleme klasörleri (`bin/`, `obj/`, `.vs/`) depodan çıkarıldı, `.gitignore` eklendi.
2. `Bird` ve `GameState` sınıfları oluşturuldu, oyun durumu formdan ayrıldı.
3. `Pipe` sınıfı eklendi. Tek boru yerine iki boru çifti ve "geçilen boru başına skor" mantığı getirildi.
4. Yeni Oyun butonu, Game Over ekranı, başlangıç bekleme ekranı ve dosyada saklanan rekor eklendi.
5. README ve ekran görüntüleri hazırlandı.

Her adım ayrı bir commit olarak kaydedilmiştir. Ayrıntılar için [commit geçmişine](https://github.com/Zeyneppceelik/YMH219-FlappyBird/commits/main) bakabilirsiniz.

---

## 📝 Bilinen Sınırlamalar ve Geliştirme Notları

- Oyun nesneleri PictureBox kontrolleri ile gösterildiği için şeffaf etiketler (skor yazısı gibi) boruların üzerinde form arka plan rengiyle görünür.
- Windows Forms `Timer` tam olarak 20 ms'de çalışmayabilir. Oyun hızı bilgisayara göre çok az farklılık gösterebilir.
- Rekor yalnızca uygulamanın bulunduğu klasördeki `highscore.txt` dosyasında saklanır. Farklı klasörden çalıştırılan kopyalar ayrı rekor tutar.

**İleride eklenebilecekler**
- Zıplama ve çarpışma için ses efektleri
- Kolay / Normal / Zor zorluk seçimi
- Kuş için kanat çırpma animasyonu
- Oyunu duraklatma (`P` tuşu)

---

## 👩‍💻 Geliştirici

| | |
|---|---|
| **Ad Soyad** | Zeynep Çelik |
| **Öğrenci No** | 240541057 |
| **Ders** | YMH 219 - Nesne Tabanlı Programlama |
