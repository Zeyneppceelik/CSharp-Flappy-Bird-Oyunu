using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace FluppyBird
{
    public partial class Form1 : Form
    {
        private const int PipeCount = 2;      // Ekrandaki engel sayısı (föy: en az 2)
        private const int PipeGap = 170;      // Üst ve alt boru arasındaki boşluk
        private const int PipeSpacing = 320;  // Ardışık iki boru arasındaki yatay mesafe

        private readonly Random _random = new Random();
        private readonly List<Pipe> _pipes = new List<Pipe>();
        private readonly HighScoreStore _highScoreStore = new HighScoreStore();
        private GameState _state;
        private Bird _bird;
        private bool _waitingForStart; // Yeni oyun hazır, oyuncunun ilk tuşu bekleniyor

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            _state = new GameState(_highScoreStore.Load());
            _bird = new Bird(flappyBird);

            for (int i = 0; i < PipeCount; i++)
            {
                var pipe = new Pipe(this, 0, PipeGap, zemin.Top, _random);
                pipe.SendToBack();
                _pipes.Add(pipe);
            }

            StartNewGame();
        }

        // ---------------- Oyun döngüsü ----------------

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            _bird.Update();

            foreach (var pipe in _pipes)
            {
                pipe.Move(_state.PipeSpeed);

                // Kuş boruyu geçtiyse puan ver (her boru için bir kez)
                if (pipe.TryMarkPassed(_bird.Left))
                    _state.AddPoint();

                // Ekrandan çıkan boruyu en sağdaki borunun arkasına taşı
                if (pipe.IsOffScreen)
                    pipe.Reposition(_pipes.Max(p => p.X) + PipeSpacing);
            }

            if (HasCollision())
                EndGame();

            UpdateHud();
        }

        private bool HasCollision()
        {
            if (_bird.Bounds.IntersectsWith(zemin.Bounds) || _bird.Top < -10)
                return true;

            return _pipes.Any(p => p.CollidesWith(_bird.Bounds));
        }

        // ---------------- Kullanıcı girişi ----------------

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Up)
            {
                if (_waitingForStart)
                    BeginPlaying();

                if (!_state.IsGameOver)
                    _bird.Flap();

                // Boşluk tuşunun odaktaki butona "tıklama" olarak gitmesini engelle
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.R && _state.IsGameOver)
            {
                StartNewGame();
            }
        }

        private void btnYeniOyun_Click(object sender, EventArgs e)
        {
            StartNewGame();
        }

        // ---------------- Oyun durumu ----------------

        /// <summary>Oyunu başlangıç durumuna getirir ve oyuncunun ilk tuşunu bekler.</summary>
        private void StartNewGame()
        {
            gameTimer.Stop();
            _state.Reset();
            _bird.Reset();

            // Boruları ekranın sağından başlayarak eşit aralıklarla diz
            for (int i = 0; i < _pipes.Count; i++)
                _pipes[i].Reposition(ClientSize.Width + i * PipeSpacing);

            btnYeniOyun.Visible = false;
            ShowMessage("HAZIR MISIN?\n\nBaşlamak ve zıplamak için\nBoşluk (Space) veya Yukarı Ok");
            UpdateHud();

            ActiveControl = null; // Klavye odağını forma geri ver
            _waitingForStart = true;
        }

        /// <summary>İlk tuşa basıldığında oyun döngüsünü başlatır.</summary>
        private void BeginPlaying()
        {
            _waitingForStart = false;
            gameOverLabel.Visible = false;
            gameTimer.Start();
        }

        private void ShowMessage(string text)
        {
            gameOverLabel.Text = text;
            gameOverLabel.Visible = true;
            gameOverLabel.BringToFront();
        }

        private void EndGame()
        {
            gameTimer.Stop();
            _state.EndGame();

            string message = "GAME OVER\nSkor: " + _state.Score + "   Rekor: " + _state.HighScore;

            if (_state.IsNewRecord)
            {
                message += "\nYENİ REKOR!";
                if (!_highScoreStore.Save(_state.HighScore))
                    message += " (dosyaya kaydedilemedi)";
            }

            message += "\n\nTekrar oynamak için R tuşu\nveya Yeni Oyun butonu";

            ShowMessage(message);
            btnYeniOyun.Visible = true;
            btnYeniOyun.BringToFront();
        }

        /// <summary>Skor ve durum yazılarını GameState'e göre günceller.</summary>
        private void UpdateHud()
        {
            skorLabel.Text = "Skor: " + _state.Score;
            bilgiLabel.Text = $"Seviye: {_state.Level}  |  Hız: {_state.PipeSpeed}  |  Rekor: {_state.HighScore}";
        }
    }
}
