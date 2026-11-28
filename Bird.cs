using System;
using System.Drawing;
using System.Windows.Forms;

namespace FluppyBird
{
    /// <summary>
    /// Oyuncunun kontrol ettiği kuş. Ekrandaki PictureBox'ı sarar;
    /// yer çekimi, zıplama ve başlangıç konumuna dönme mantığını içerir.
    /// </summary>
    public class Bird
    {
        private readonly PictureBox _sprite;
        private readonly Point _startPosition;

        /// <summary>Her karede hıza eklenen yer çekimi değeri.</summary>
        public int Gravity { get; } = 1;

        /// <summary>Zıplama anında verilen dikey hız (negatif = yukarı).</summary>
        public int JumpStrength { get; } = -11;

        /// <summary>Kuşun ulaşabileceği en yüksek düşüş hızı.</summary>
        public int MaxFallSpeed { get; } = 14;

        /// <summary>Kuşun anlık dikey hızı.</summary>
        public int Velocity { get; private set; }

        public Rectangle Bounds => _sprite.Bounds;
        public int Top => _sprite.Top;
        public int Left => _sprite.Left;

        public Bird(PictureBox sprite)
        {
            _sprite = sprite ?? throw new ArgumentNullException(nameof(sprite));
            _startPosition = sprite.Location;
        }

        /// <summary>Kuşu yukarı doğru zıplatır.</summary>
        public void Flap()
        {
            Velocity = JumpStrength;
        }

        /// <summary>Yer çekimini uygular ve kuşu yeni konumuna taşır (her timer tikinde çağrılır).</summary>
        public void Update()
        {
            Velocity = Math.Min(Velocity + Gravity, MaxFallSpeed);
            _sprite.Top += Velocity;
        }

        /// <summary>Kuşu başlangıç konumuna ve sıfır hıza döndürür.</summary>
        public void Reset()
        {
            _sprite.Location = _startPosition;
            Velocity = 0;
        }
    }
}
