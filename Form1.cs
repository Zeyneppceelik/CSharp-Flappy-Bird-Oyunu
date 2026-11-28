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
        private readonly GameState _state = new GameState();
        private readonly List<Pipe> _pipes = new List<Pipe>();
        private Bird _bird;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            _bird = new Bird(flappyBird);

            for (int i = 0; i < PipeCount; i++)
            {
                var pipe = new Pipe(this, 0, PipeGap, zemin.Top, _random);
                pipe.SendToBack();
                _pipes.Add(pipe);
            }

            StartNewGame();
        }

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

            skorLabel.Text = "Skor: " + _state.Score;
        }

        private bool HasCollision()
        {
            if (_bird.Bounds.IntersectsWith(zemin.Bounds) || _bird.Top < -10)
                return true;

            return _pipes.Any(p => p.CollidesWith(_bird.Bounds));
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space && !_state.IsGameOver)
            {
                _bird.Flap();
            }
            else if (e.KeyCode == Keys.R && _state.IsGameOver)
            {
                StartNewGame();
            }
        }

        private void EndGame()
        {
            gameTimer.Stop();
            _state.EndGame();
            skorLabel.Text = "Skor: " + _state.Score + " - Oyun Bitti! Yeniden başlamak için 'R' tuşuna basın.";
        }

        private void StartNewGame()
        {
            _state.Reset();
            _bird.Reset();

            // Boruları ekranın sağından başlayarak eşit aralıklarla diz
            for (int i = 0; i < _pipes.Count; i++)
                _pipes[i].Reposition(ClientSize.Width + i * PipeSpacing);

            skorLabel.Text = "Skor: 0";
            gameTimer.Start();
        }
    }
}
