using System;

namespace FluppyBird
{
    /// <summary>
    /// Oyunun skor, hız, seviye ve bitiş durumunu tek bir yerde tutar.
    /// Form bu sınıfı okuyarak ekranı günceller.
    /// </summary>
    public class GameState
    {
        /// <summary>Oyun başındaki boru hızı (piksel / tik).</summary>
        public const int StartSpeed = 6;

        /// <summary>Kaç puanda bir seviye (ve hız) artacağı.</summary>
        public const int PointsPerLevel = 5;

        /// <summary>Borunun ulaşabileceği en yüksek hız.</summary>
        public const int MaxSpeed = 14;

        public int Score { get; private set; }
        public int PipeSpeed { get; private set; }
        public int Level { get; private set; }
        public bool IsGameOver { get; private set; }

        /// <summary>Şimdiye kadarki en yüksek skor (dosyadan yüklenir).</summary>
        public int HighScore { get; private set; }

        /// <summary>Bu oyunda rekor kırıldı mı?</summary>
        public bool IsNewRecord { get; private set; }

        public GameState(int highScore = 0)
        {
            HighScore = Math.Max(0, highScore);
            Reset();
        }

        /// <summary>Yeni oyun için tüm değerleri başlangıca döndürür.</summary>
        public void Reset()
        {
            Score = 0;
            PipeSpeed = StartSpeed;
            Level = 1;
            IsGameOver = false;
            IsNewRecord = false;
        }

        /// <summary>Skoru bir artırır; her PointsPerLevel puanda seviye ve hız artar.</summary>
        public void AddPoint()
        {
            if (IsGameOver)
                return;

            Score++;

            if (Score > HighScore)
            {
                HighScore = Score;
                IsNewRecord = true;
            }

            if (Score % PointsPerLevel == 0 && PipeSpeed < MaxSpeed)
            {
                Level++;
                PipeSpeed++;
            }
        }

        /// <summary>Oyunu bitmiş olarak işaretler.</summary>
        public void EndGame()
        {
            IsGameOver = true;
        }
    }
}
