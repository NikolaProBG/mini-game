using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace MiniJumpGame
{
    public enum PlatformType
    {
        Normal,
        Moving,
        Deadly
    }

    public class Platform
    {
        public RectangleF Rect;
        public PlatformType Type;
        public float Speed;
        public int Direction;

        public Platform(float x, float y, float width, float height, PlatformType type)
        {
            Rect = new RectangleF(x, y, width, height);
            Type = type;
            Speed = 0f;
            Direction = 1;
        }
    }

    public class GameForm : Form
    {
        private System.Windows.Forms.Timer gameTimer = new System.Windows.Forms.Timer();

        private float playerX = 190;
        private float playerY = 500;
        private float playerVX = 0;
        private float playerVY = -12;

        private int score = 0;
        private int bestScore = 0;
        private bool isGameOver = false;

        private Panel gameOverPanel = new Panel();
        private Button replayButton = new Button();
        private Label gameOverLabel = new Label();
        private Label scoreLabel = new Label();
        private Label bestScoreLabel = new Label();

        private const float Gravity = 0.6f;
        private const float MoveSpeed = 8f;
        private const float JumpForce = -17f;

        private bool moveLeft = false;
        private bool moveRight = false;

        private int playerSize = 40;
        private List<Platform> platforms = new List<Platform>();
        private Random random = new Random();

        public GameForm()
        {
            Text = "Mini Jump Game";
            ClientSize = new Size(430, 760);
            DoubleBuffered = true;
            BackColor = Color.FromArgb(226, 245, 202);
            StartPosition = FormStartPosition.CenterScreen;
            KeyPreview = true;

            KeyDown += GameForm_KeyDown;
            KeyUp += GameForm_KeyUp;
            Paint += GameForm_Paint;
            Resize += GameForm_Resize;

            CreatePlatforms();
            SetupGameOverMenu();

            gameTimer.Interval = 16;
            gameTimer.Tick += GameLoop;
            gameTimer.Start();
        }

        private void SetupGameOverMenu()
        {
            gameOverPanel.Size = ClientSize;
            gameOverPanel.Location = new Point(0, 0);
            gameOverPanel.BackColor = Color.FromArgb(170, 0, 0, 0);
            gameOverPanel.Visible = false;

            gameOverLabel.Text = "GAME OVER";
            gameOverLabel.Font = new Font("Arial", 22, FontStyle.Bold);
            gameOverLabel.AutoSize = true;
            gameOverLabel.ForeColor = Color.White;
            gameOverLabel.BackColor = Color.Transparent;

            scoreLabel.Text = "Score: 0";
            scoreLabel.Font = new Font("Arial", 14, FontStyle.Bold);
            scoreLabel.AutoSize = true;
            scoreLabel.ForeColor = Color.White;
            scoreLabel.BackColor = Color.Transparent;

            bestScoreLabel.Text = "Best Score: 0";
            bestScoreLabel.Font = new Font("Arial", 14, FontStyle.Bold);
            bestScoreLabel.AutoSize = true;
            bestScoreLabel.ForeColor = Color.White;
            bestScoreLabel.BackColor = Color.Transparent;

            replayButton.Text = "Replay";
            replayButton.Size = new Size(130, 45);
            replayButton.Font = new Font("Arial", 12, FontStyle.Bold);
            replayButton.BackColor = Color.White;
            replayButton.ForeColor = Color.Black;
            replayButton.FlatStyle = FlatStyle.Flat;
            replayButton.Click += ReplayButton_Click;

            gameOverPanel.Controls.Add(gameOverLabel);
            gameOverPanel.Controls.Add(scoreLabel);
            gameOverPanel.Controls.Add(bestScoreLabel);
            gameOverPanel.Controls.Add(replayButton);

            Controls.Add(gameOverPanel);
            gameOverPanel.BringToFront();

            CenterGameOverMenu();
        }

        private void CenterGameOverMenu()
        {
            gameOverPanel.Size = ClientSize;

            gameOverLabel.Location = new Point((gameOverPanel.Width - gameOverLabel.Width) / 2, 250);
            scoreLabel.Location = new Point((gameOverPanel.Width - scoreLabel.Width) / 2, 310);
            bestScoreLabel.Location = new Point((gameOverPanel.Width - bestScoreLabel.Width) / 2, 340);
            replayButton.Location = new Point((gameOverPanel.Width - replayButton.Width) / 2, 395);
        }

        private void CreatePlatforms()
        {
            platforms.Clear();

            platforms.Add(new Platform(160, 650, 90, 16, PlatformType.Normal));
            platforms.Add(new Platform(10, 580, 90, 16, PlatformType.Normal));
            platforms.Add(new Platform(280, 500, 90, 16, PlatformType.Moving) { Speed = 2.2f, Direction = 1 });
            platforms.Add(new Platform(150, 430, 90, 16, PlatformType.Normal));
            platforms.Add(new Platform(260, 350, 90, 16, PlatformType.Deadly));
            platforms.Add(new Platform(70, 280, 90, 16, PlatformType.Moving) { Speed = 1.8f, Direction = -1 });
            platforms.Add(new Platform(290, 200, 90, 16, PlatformType.Normal));
            platforms.Add(new Platform(120, 120, 90, 16, PlatformType.Deadly));
            platforms.Add(new Platform(220, 50, 90, 16, PlatformType.Normal));
        }

        private void UpdateMovingPlatforms()
        {
            foreach (var p in platforms)
            {
                if (p.Type == PlatformType.Moving)
                {
                    float newX = p.Rect.X + p.Speed * p.Direction;

                    if (newX < 0)
                    {
                        newX = 0;
                        p.Direction = 1;
                    }
                    else if (newX + p.Rect.Width > ClientSize.Width)
                    {
                        newX = ClientSize.Width - p.Rect.Width;
                        p.Direction = -1;
                    }

                    p.Rect = new RectangleF(newX, p.Rect.Y, p.Rect.Width, p.Rect.Height);
                }
            }
        }

        private void GameLoop(object sender, EventArgs e)
        {
            if (isGameOver)
                return;

            if (moveLeft) playerVX = -MoveSpeed;
            else if (moveRight) playerVX = MoveSpeed;
            else playerVX = 0;

            playerX += playerVX;
            playerVY += Gravity;
            playerY += playerVY;

            if (playerX < -playerSize) playerX = ClientSize.Width;
            if (playerX > ClientSize.Width) playerX = -playerSize;

            UpdateMovingPlatforms();

            RectangleF playerRect = new RectangleF(playerX, playerY, playerSize, playerSize);

            if (playerVY > 0)
            {
                foreach (var p in platforms)
                {
                    RectangleF r = p.Rect;

                    bool horizontallyOverlapping =
                        playerRect.Right > r.Left + 8 &&
                        playerRect.Left < r.Right - 8;

                    bool touchingTop =
                        playerRect.Bottom >= r.Top &&
                        playerRect.Bottom <= r.Top + 18;

                    bool wasAbovePlatform =
                        (playerRect.Bottom - playerVY) <= r.Top + 2;

                    if (horizontallyOverlapping && touchingTop && wasAbovePlatform)
                    {
                        if (p.Type == PlatformType.Deadly)
                        {
                            GameOver();
                            return;
                        }

                        playerY = r.Top - playerSize;
                        playerVY = JumpForce;

                        if (p.Type == PlatformType.Moving)
                        {
                            playerX += p.Speed * p.Direction;
                        }

                        break;
                    }
                }
            }

            ScrollWorld();

            if (playerY > ClientSize.Height + 100)
            {
                GameOver();
            }

            Invalidate();
        }

        private void ScrollWorld()
        {
            if (playerY < 250)
            {
                float offset = 250 - playerY;
                playerY = 250;

                score += Math.Max(1, (int)(offset / 5));

                for (int i = 0; i < platforms.Count; i++)
                {
                    Platform p = platforms[i];
                    p.Rect = new RectangleF(p.Rect.X, p.Rect.Y + offset, p.Rect.Width, p.Rect.Height);
                }

                for (int i = 0; i < platforms.Count; i++)
                {
                    if (platforms[i].Rect.Y > ClientSize.Height)
                    {
                        float newY = -20;
                        float newX = random.Next(20, ClientSize.Width - 110);

                        int roll = random.Next(100);
                        PlatformType newType;

                        if (roll < 60)
                            newType = PlatformType.Normal;
                        else if (roll < 82)
                            newType = PlatformType.Moving;
                        else
                            newType = PlatformType.Deadly;

                        Platform newPlatform = new Platform(newX, newY, 90, 16, newType);

                        if (newType == PlatformType.Moving)
                        {
                            newPlatform.Speed = (float)(1.5 + random.NextDouble() * 2.0);
                            newPlatform.Direction = random.Next(2) == 0 ? -1 : 1;
                        }

                        platforms[i] = newPlatform;
                    }
                }
            }
        }

        private void GameOver()
        {
            isGameOver = true;
            gameTimer.Stop();

            if (score > bestScore)
                bestScore = score;

            scoreLabel.Text = "Score: " + score;
            bestScoreLabel.Text = "Best Score: " + bestScore;

            CenterGameOverMenu();
            gameOverPanel.Visible = true;
            gameOverPanel.BringToFront();
            replayButton.Focus();
        }

        private void RestartGame()
        {
            score = 0;
            isGameOver = false;

            moveLeft = false;
            moveRight = false;

            playerX = 190;
            playerY = 500;
            playerVX = 0;
            playerVY = JumpForce;

            CreatePlatforms();

            gameOverPanel.Visible = false;

            gameTimer.Start();
            Invalidate();
        }

        private void ReplayButton_Click(object sender, EventArgs e)
        {
            RestartGame();
        }

        private void GameForm_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            DrawPlatforms(g);
            DrawPlayer(g);

            using Font scoreFont = new Font("Arial", 16, FontStyle.Bold);
            using SolidBrush scoreBrush = new SolidBrush(Color.Black);
            using Font smallFont = new Font("Arial", 10, FontStyle.Bold);

            g.DrawString("Score: " + score, scoreFont, scoreBrush, 10, 10);
            g.DrawString("Green = safe   Blue = moving   Red = deadly", smallFont, Brushes.Black, 10, 35);
        }

        private void DrawPlayer(Graphics g)
        {
            using SolidBrush brush = new SolidBrush(Color.FromArgb(60, 45, 35));
            g.FillEllipse(brush, playerX, playerY, playerSize, playerSize);
        }

        private void DrawPlatforms(Graphics g)
        {
            foreach (var p in platforms)
            {
                using SolidBrush brush =
                    p.Type == PlatformType.Deadly
                    ? new SolidBrush(Color.FromArgb(220, 70, 70))
                    : p.Type == PlatformType.Moving
                    ? new SolidBrush(Color.FromArgb(90, 170, 220))
                    : new SolidBrush(Color.FromArgb(160, 190, 90));

                using Pen pen =
                    p.Type == PlatformType.Deadly
                    ? new Pen(Color.DarkRed, 2)
                    : p.Type == PlatformType.Moving
                    ? new Pen(Color.FromArgb(20, 90, 140), 2)
                    : new Pen(Color.FromArgb(40, 60, 20), 2);

                g.FillRectangle(brush, p.Rect.X, p.Rect.Y, p.Rect.Width, p.Rect.Height);
                g.DrawRectangle(pen, p.Rect.X, p.Rect.Y, p.Rect.Width, p.Rect.Height);
            }
        }

        private void GameForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.A) moveLeft = true;
            if (e.KeyCode == Keys.Right || e.KeyCode == Keys.D) moveRight = true;

            if (isGameOver && e.KeyCode == Keys.Enter)
                RestartGame();
        }

        private void GameForm_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.A) moveLeft = false;
            if (e.KeyCode == Keys.Right || e.KeyCode == Keys.D) moveRight = false;
        }

        private void GameForm_Resize(object sender, EventArgs e)
        {
            CenterGameOverMenu();
            Invalidate();
        }
    }
}