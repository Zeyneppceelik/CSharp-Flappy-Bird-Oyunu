using System;
using System.Windows.Forms;

namespace FluppyBird
{
    public partial class Form1 : Form
    {
        private const int PipeGap = 180;

        private readonly Random _random = new Random();
        private readonly GameState _state = new GameState();
        private Bird _bird;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            _bird = new Bird(flappyBird);
            StartNewGame();
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            _bird.Update();

            boruAlt.Left -= _state.PipeSpeed;
            boruUst.Left -= _state.PipeSpeed;

            if (boruAlt.Right < 0)
            {
                _state.AddPoint();
                PlacePipe(ClientSize.Width);
            }

            if (_bird.Bounds.IntersectsWith(boruAlt.Bounds) ||
                _bird.Bounds.IntersectsWith(boruUst.Bounds) ||
                _bird.Bounds.IntersectsWith(zemin.Bounds) ||
                _bird.Top < -10)
            {
                EndGame();
            }

            skorLabel.Text = "Skor: " + _state.Score;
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

        private void PlacePipe(int x)
        {
            boruUst.Left = x;
            boruAlt.Left = x;

            boruUst.Top = 0;
            boruUst.Height = _random.Next(80, 300);
            boruAlt.Top = boruUst.Height + PipeGap;
            boruAlt.Height = zemin.Top - boruAlt.Top;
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
            PlacePipe(ClientSize.Width);
            skorLabel.Text = "Skor: 0";
            gameTimer.Start();
        }
    }
}
