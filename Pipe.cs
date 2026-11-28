using System;
using System.Drawing;
using System.Windows.Forms;

namespace FluppyBird
{
    /// <summary>
    /// Bir engel çifti (üst boru + alt boru). Kendi PictureBox'larını oluşturur,
    /// sağdan sola hareket eder ve ekrandan çıkınca yeniden konumlandırılır.
    /// </summary>
    public class Pipe
    {
        public const int Width = 80;
        private const int MinPipeHeight = 60;

        private readonly PictureBox _top;
        private readonly PictureBox _bottom;
        private readonly int _gap;
        private readonly int _groundTop;
        private readonly Random _random;

        /// <summary>Borunun sol kenarının X konumu.</summary>
        public int X { get; private set; }

        /// <summary>Kuş bu boruyu geçti mi? (Aynı boru için iki kez puan verilmesini engeller.)</summary>
        public bool Passed { get; private set; }

        /// <summary>Boru tamamen ekranın solundan çıktı mı?</summary>
        public bool IsOffScreen => X + Width < 0;

        public int Right => X + Width;

        public Pipe(Control parent, int startX, int gap, int groundTop, Random random)
        {
            if (parent == null) throw new ArgumentNullException(nameof(parent));

            _gap = gap;
            _groundTop = groundTop;
            _random = random ?? throw new ArgumentNullException(nameof(random));

            _top = CreatePipeBox();
            _bottom = CreatePipeBox();
            parent.Controls.Add(_top);
            parent.Controls.Add(_bottom);

            Reposition(startX);
        }

        private static PictureBox CreatePipeBox()
        {
            return new PictureBox
            {
                BackColor = Color.DarkOliveGreen,
                BorderStyle = BorderStyle.FixedSingle,
                Width = Width
            };
        }

        /// <summary>Boruyu verilen hız kadar sola kaydırır.</summary>
        public void Move(int speed)
        {
            X -= speed;
            _top.Left = X;
            _bottom.Left = X;
        }

        /// <summary>Boruyu yeni bir X konumuna alır ve boşluğun yüksekliğini rastgele belirler.</summary>
        public void Reposition(int newX)
        {
            X = newX;
            Passed = false;

            int maxTopHeight = _groundTop - _gap - MinPipeHeight;
            int topHeight = _random.Next(MinPipeHeight, maxTopHeight);

            _top.SetBounds(X, 0, Width, topHeight);
            _bottom.SetBounds(X, topHeight + _gap, Width, _groundTop - (topHeight + _gap));
        }

        /// <summary>Verilen dikdörtgen üst veya alt boruya çarpıyor mu?</summary>
        public bool CollidesWith(Rectangle bounds)
        {
            return bounds.IntersectsWith(_top.Bounds) || bounds.IntersectsWith(_bottom.Bounds);
        }

        /// <summary>
        /// Kuş borunun sağ kenarını geçtiyse boruyu "geçildi" olarak işaretler ve true döner.
        /// Her boru için yalnızca bir kez true döner.
        /// </summary>
        public bool TryMarkPassed(int birdLeft)
        {
            if (!Passed && Right < birdLeft)
            {
                Passed = true;
                return true;
            }
            return false;
        }

        /// <summary>Boruları diğer kontrollerin (kuş, skor yazısı) arkasına gönderir.</summary>
        public void SendToBack()
        {
            _top.SendToBack();
            _bottom.SendToBack();
        }
    }
}
