# 🐦 YMH219 - Flappy Bird Benzeri Masaüstü Oyunu

![Dil](https://img.shields.io/badge/Dil-C%23-239120)
![Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4)
![Arayüz](https://img.shields.io/badge/Aray%C3%BCz-Windows%20Forms-0078D6)

**YMH 219 Nesne Tabanlı Programlama** dersi kapsamında C# ve Windows Forms ile geliştirilmiş Flappy Bird benzeri bir masaüstü oyunu. Kuş klavyeyle zıplatılır, yer çekimiyle aşağı iner ve sağdan sola gelen borulara çarpmadan ilerlemeye çalışır.

## 📸 Ekran Görüntüleri

| Başlangıç ekranı | Oyun sonu |
|:---:|:---:|
| ![Başlangıç ekranı](screenshots/baslangic.png) | ![Oyun sonu ekranı](screenshots/game-over.png) |

## ✨ Özellikler

- Kuş klavyeyle zıplar, yer çekimiyle aşağı iner.
- Ekranda iki boru çifti sağdan sola hareket eder. Ekrandan çıkan boru rastgele bir yükseklikle yeniden konumlanır.
- Boruya veya zemine çarpınca oyun durur ve **Game Over** ekranı gösterilir.
- Geçilen her boru için skor 1 artar.
- **Yeni Oyun** butonu veya **R** tuşu ile yeniden başlatılabilir.
- Her 5 puanda seviye ve hız artar.
- En yüksek skor `highscore.txt` dosyasında saklanır.

## 🎮 Kontroller

| Tuş / Buton | İşlev |
|---|---|
| `Space` veya `↑` | Oyunu başlatır ve kuşu zıplatır |
| `R` veya **Yeni Oyun** | Oyun bittikten sonra yeniden başlatır |

## 🛠 Kullanılan Teknolojiler

- C# / .NET Framework 4.7.2
- Windows Forms (Form, PictureBox, Label, Button, Timer)
- Visual Studio 2022
- Harici NuGet paketi kullanılmamıştır.

## 🚀 Kurulum ve Çalıştırma

1. Depoyu klonlayın:
   ```sh
   git clone https://github.com/Zeyneppceelik/YMH219-FlappyBird.git
   ```
2. `FlappyBird.sln` dosyasını Visual Studio 2022 ile açın.
3. **F5** ile derleyip çalıştırın.

## 🧩 Sınıf Yapısı

| Sınıf | Sorumluluğu |
|---|---|
| `Bird` | Kuşun hızı, yer çekimi (`Update`), zıplama (`Flap`) ve başlangıca dönme (`Reset`) |
| `Pipe` | Boru çiftinin hareketi (`Move`), yeniden konumlanması (`Reposition`), çarpışma (`CollidesWith`) ve geçildi kontrolü (`TryMarkPassed`) |
| `GameState` | Skor, seviye, hız, rekor ve oyun bitti durumu |
| `HighScoreStore` | Rekoru dosyadan okuma ve dosyaya yazma |
| `Form1` | Timer ile oyun döngüsü, klavye/buton olayları ve ekran güncelleme |

**Oyun döngüsü:** `Timer` her 20 ms'de kuşa yer çekimi uygular, boruları sola kaydırır, geçilen boru için skoru artırır, ekrandan çıkan boruyu yeniden konumlar ve çarpışmayı kontrol eder.

## 📝 Bilinen Sınırlamalar

- Şeffaf etiketler boruların üzerinde form arka plan rengiyle görünür.
- Ses efekti ve zorluk seçimi eklenmemiştir.
- Proje 2025 yılında tek form olarak yazılmış, 2026'da föy gereksinimlerine göre sınıflara ayrılarak yeniden düzenlenmiştir.

## 👩‍💻 Geliştirici

- **Ad Soyad:** Zeynep Çelik
- **Öğrenci No:** 240541057
