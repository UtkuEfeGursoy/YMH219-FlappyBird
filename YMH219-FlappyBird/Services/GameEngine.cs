using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Media;
using YMH219_FlappyBird.Models;
using YMH219_FlappyBird.UI;

namespace YMH219_FlappyBird.Services;

/// <summary>
/// Oyun döngüsü, engel yönetimi, paralaks arka plan, çarpışma tespiti ve sahne çizimini yöneten motor sınıfı.
/// </summary>
public class GameEngine
{
    private readonly Random _random = new();
    private readonly List<PipePair> _pipes = new();
    private float _groundOffset;
    private float _hillOffset;
    private DateTime _gameOverAt = DateTime.MinValue;

    public Bird Bird { get; }
    public GameState State { get; }
    public bool SoundEnabled { get; set; } = true;
    public int WorldWidth { get; private set; } = 880;
    public int WorldHeight { get; private set; } = 460;
    public int GroundHeight { get; } = 56;
    public int GroundTopY => WorldHeight - GroundHeight;

    public IReadOnlyList<PipePair> Pipes => _pipes.AsReadOnly();

    public event Action? StateChanged;

    public GameEngine()
    {
        State = new GameState();
        Bird = new Bird(150, 200);
        InitializePipes();
    }

    public void UpdateViewportSize(int width, int height)
    {
        if (width > 200 && height > 200)
        {
            WorldWidth = width;
            WorldHeight = height;
        }
    }

    public void StartNewGame()
    {
        State.ResetRun();
        Bird.Reset(150, Math.Max(80, GroundTopY / 2f - 20));
        InitializePipes();
        State.Status = GameStatus.Playing;
        Bird.Jump();
        PlayBeep(SystemSounds.Asterisk);
        StateChanged?.Invoke();
    }

    public void PrepareReadyScreen()
    {
        State.ResetRun();
        Bird.Reset(150, Math.Max(80, GroundTopY / 2f - 20));
        InitializePipes();
        State.Status = GameStatus.Ready;
        StateChanged?.Invoke();
    }

    public void JumpOrStart()
    {
        if (State.Status == GameStatus.Ready)
        {
            State.Status = GameStatus.Playing;
            Bird.Jump();
            PlayBeep(SystemSounds.Asterisk);
            StateChanged?.Invoke();
            return;
        }

        if (State.Status == GameStatus.GameOver && (DateTime.UtcNow - _gameOverAt).TotalMilliseconds > 400)
        {
            StartNewGame();
            return;
        }

        if (State.Status == GameStatus.Playing)
        {
            Bird.Jump();
        }
    }

    public void TogglePause()
    {
        if (State.Status == GameStatus.Playing)
        {
            State.Status = GameStatus.Paused;
            StateChanged?.Invoke();
        }
        else if (State.Status == GameStatus.Paused)
        {
            State.Status = GameStatus.Playing;
            StateChanged?.Invoke();
        }
    }

    public void AdvanceDemoFrame(int steps = 1)
    {
        if (State.Status == GameStatus.Ready)
        {
            State.Status = GameStatus.Playing;
        }

        for (int i = 0; i < steps; i++)
        {
            if (i % 13 == 0)
            {
                Bird.Jump();
            }
            Update();
        }
    }

    public void Update()
    {
        if (State.Status != GameStatus.Playing) return;

        float speed = State.CurrentSpeed;
        Bird.Update();

        _groundOffset = (_groundOffset + speed) % 40f;
        _hillOffset = (_hillOffset + speed * 0.25f) % 240f;

        float rightmostX = _pipes.Max(p => p.X);
        foreach (PipePair pipe in _pipes)
        {
            pipe.Update(speed);

            if (!pipe.Passed && pipe.X + pipe.Width < Bird.X)
            {
                pipe.Passed = true;
                State.IncrementScore();
                PlayBeep(SystemSounds.Beep);
                StateChanged?.Invoke();
            }

            if (pipe.X + pipe.Width < -20)
            {
                float nextX = Math.Max(WorldWidth + 40, rightmostX + 275);
                pipe.Reset(nextX, GenerateRandomGapY(), State.PipeGapHeight);
                rightmostX = nextX;
            }
        }

        if (CheckCollisions())
        {
            State.Status = GameStatus.GameOver;
            _gameOverAt = DateTime.UtcNow;
            PlayBeep(SystemSounds.Hand);
            StateChanged?.Invoke();
        }
    }

    public void Render(Graphics g)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        using (LinearGradientBrush skyBrush = new(
            new Rectangle(0, 0, WorldWidth, GroundTopY),
            Color.FromArgb(14, 165, 233),
            Color.FromArgb(186, 230, 253),
            LinearGradientMode.Vertical))
        {
            g.FillRectangle(skyBrush, 0, 0, WorldWidth, GroundTopY);
        }

        DrawParallaxHills(g);
        DrawClouds(g);

        foreach (PipePair pipe in _pipes)
        {
            pipe.Draw(g, GroundTopY);
        }

        DrawGround(g);
        Bird.Draw(g);
        DrawOverlay(g);
    }

    private void InitializePipes()
    {
        _pipes.Clear();
        float startX = Math.Max(500, WorldWidth * 0.58f);
        for (int i = 0; i < 3; i++)
        {
            _pipes.Add(new PipePair(startX + i * 275, GenerateRandomGapY(), State.PipeGapHeight));
        }
    }

    private int GenerateRandomGapY()
    {
        int minGapY = 55;
        int maxGapY = Math.Max(minGapY + 20, GroundTopY - State.PipeGapHeight - 55);
        return _random.Next(minGapY, maxGapY);
    }

    private bool CheckCollisions()
    {
        RectangleF birdBounds = Bird.Bounds;
        if (birdBounds.Bottom >= GroundTopY) return true;

        foreach (PipePair pipe in _pipes)
        {
            if (birdBounds.IntersectsWith(pipe.TopBounds) ||
                birdBounds.IntersectsWith(pipe.BottomBounds(GroundTopY)))
            {
                return true;
            }
        }

        return false;
    }

    private void DrawParallaxHills(Graphics g)
    {
        using SolidBrush farHill = new(Color.FromArgb(120, 125, 211, 252));
        using SolidBrush nearHill = new(Color.FromArgb(140, 56, 189, 248));

        for (float x = -_hillOffset - 120; x < WorldWidth + 240; x += 240)
        {
            g.FillEllipse(farHill, x, GroundTopY - 82, 260, 140);
            g.FillEllipse(nearHill, x + 110, GroundTopY - 54, 210, 100);
        }
    }

    private void DrawClouds(Graphics g)
    {
        using SolidBrush cloudBrush = new(Color.FromArgb(220, 255, 255, 255));
        int[] cloudXs = { 90, 320, 580, 790 };
        int[] cloudYs = { 62, 104, 52, 120 };

        for (int i = 0; i < cloudXs.Length; i++)
        {
            int x = cloudXs[i];
            int y = cloudYs[i];
            g.FillEllipse(cloudBrush, x, y, 64, 34);
            g.FillEllipse(cloudBrush, x + 24, y - 12, 50, 38);
            g.FillEllipse(cloudBrush, x + 50, y + 2, 54, 30);
        }
    }

    private void DrawGround(Graphics g)
    {
        using SolidBrush dirtBrush = new(Color.FromArgb(217, 179, 108));
        using SolidBrush grassBrush = new(Color.FromArgb(22, 163, 74));
        using Pen grassStripePen = new(Color.FromArgb(21, 128, 61), 4f);

        g.FillRectangle(dirtBrush, 0, GroundTopY, WorldWidth, GroundHeight);
        g.FillRectangle(grassBrush, 0, GroundTopY, WorldWidth, 14);

        for (float x = -_groundOffset; x < WorldWidth + 40; x += 40)
        {
            g.DrawLine(grassStripePen, x, GroundTopY + 14, x + 18, GroundTopY + 2);
        }
    }

    private void DrawOverlay(Graphics g)
    {
        using Font scoreFont = new("Segoe UI", 28F, FontStyle.Bold);
        string scoreText = State.Score.ToString();
        SizeF scoreSize = g.MeasureString(scoreText, scoreFont);
        float sx = (WorldWidth - scoreSize.Width) / 2f;
        g.DrawString(scoreText, scoreFont, Brushes.DimGray, sx + 2, 18);
        g.DrawString(scoreText, scoreFont, Brushes.White, sx, 16);

        if (State.Status == GameStatus.Ready)
        {
            DrawCenterCard(g, "FLAPPY BIRD ARCADE", "Zıplamak için BOŞLUK, YUKARI OK veya fare tıklaması kullanın", false);
        }
        else if (State.Status == GameStatus.Paused)
        {
            DrawCenterCard(g, "OYUN DURAKLATILDI", "Devam etmek için P tuşuna veya Duraklat butonuna basın", false);
        }
        else if (State.Status == GameStatus.GameOver)
        {
            string medal = State.Score >= 15 ? "Altın Madalya"
                : State.Score >= 8 ? "Gümüş Madalya"
                : State.Score >= 3 ? "Bronz Madalya"
                : "Başlangıç Rozeti";
            DrawCenterCard(
                g,
                "OYUN BİTTİ (GAME OVER)",
                $"{medal}  •  Skor: {State.Score}  |  En Yüksek: {State.HighScore}  •  Tekrar: BOŞLUK veya R",
                true);
        }
    }

    private void DrawCenterCard(Graphics g, string title, string subtitle, bool isError)
    {
        int boxW = Math.Min(560, WorldWidth - 60);
        int boxH = 120;
        int boxX = (WorldWidth - boxW) / 2;
        int boxY = (GroundTopY - boxH) / 2;

        using GraphicsPath shadowPath = StudioTheme.CreateRoundedRect(new RectangleF(boxX + 2, boxY + 6, boxW, boxH), 16f);
        using SolidBrush shadow = new(Color.FromArgb(60, 15, 23, 42));
        g.FillPath(shadow, shadowPath);

        RectangleF cardRect = new(boxX, boxY, boxW, boxH);
        using GraphicsPath cardPath = StudioTheme.CreateRoundedRect(cardRect, 16f);
        using SolidBrush bg = new(Color.FromArgb(245, 255, 255, 255));
        using Pen border = new(isError ? StudioTheme.Rose : StudioTheme.CardBorder, 1.5f);
        g.FillPath(bg, cardPath);
        g.DrawPath(border, cardPath);

        using Font titleFont = new("Segoe UI", 17F, FontStyle.Bold);
        using Font subFont = new("Segoe UI", 9.5F, FontStyle.Regular);
        using SolidBrush titleBrush = new(isError ? StudioTheme.Rose : StudioTheme.TextPrimary);
        using SolidBrush subBrush = new(StudioTheme.TextSecondary);
        using StringFormat fmt = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

        g.DrawString(title, titleFont, titleBrush, new RectangleF(boxX, boxY + 16, boxW, 40), fmt);
        g.DrawString(subtitle, subFont, subBrush, new RectangleF(boxX + 18, boxY + 60, boxW - 36, 40), fmt);
    }

    private void PlayBeep(SystemSound sound)
    {
        if (SoundEnabled) sound.Play();
    }
}
