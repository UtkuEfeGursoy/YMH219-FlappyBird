using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Media;
using YMH219_FlappyBird.Models;
using YMH219_FlappyBird.UI;

namespace YMH219_FlappyBird.Services;

/// <summary>
/// Oyun döngüsü, engel yönetimi, çarpışma tespiti ve sahne çizimini koordine eden motor sınıfı.
/// </summary>
public class GameEngine
{
    private readonly Random _random = new();
    private readonly List<PipePair> _pipes = new();
    private float _groundOffset;

    public Bird Bird { get; }
    public GameState State { get; }
    public bool SoundEnabled { get; set; } = true;
    public int WorldWidth { get; private set; } = 820;
    public int WorldHeight { get; private set; } = 480;
    public int GroundHeight { get; } = 56;
    public int GroundTopY => WorldHeight - GroundHeight;

    public IReadOnlyList<PipePair> Pipes => _pipes.AsReadOnly();

    public event Action? StateChanged;

    public GameEngine()
    {
        State = new GameState();
        Bird = new Bird(130, 200);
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
        Bird.Reset(130, Math.Max(80, GroundTopY / 2f - 20));
        InitializePipes();
        State.Status = GameStatus.Playing;
        StateChanged?.Invoke();
    }

    public void PrepareReadyScreen()
    {
        State.ResetRun();
        Bird.Reset(130, Math.Max(80, GroundTopY / 2f - 20));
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
            if (i % 14 == 0)
            {
                Bird.Jump();
            }
            Update();
        }
    }

    public void Update()
    {
        if (State.Status != GameStatus.Playing)
        {
            return;
        }

        float speed = State.CurrentSpeed;
        Bird.Update();

        _groundOffset = (_groundOffset + speed) % 40f;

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
            PlayBeep(SystemSounds.Hand);
            StateChanged?.Invoke();
        }
    }

    public void Render(Graphics g)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // Gökyüzü gradyanı
        using (LinearGradientBrush skyBrush = new(
            new Rectangle(0, 0, WorldWidth, GroundTopY),
            Color.FromArgb(56, 189, 248),
            Color.FromArgb(186, 230, 253),
            LinearGradientMode.Vertical))
        {
            g.FillRectangle(skyBrush, 0, 0, WorldWidth, GroundTopY);
        }

        // Dekoratif bulutlar
        DrawClouds(g);

        // Engeller (Borular)
        foreach (PipePair pipe in _pipes)
        {
            pipe.Draw(g, GroundTopY);
        }

        // Zemin
        DrawGround(g);

        // Kuş
        Bird.Draw(g);

        // Oyun içi büyük skor ve durum kaplaması
        DrawOverlay(g);
    }

    private void InitializePipes()
    {
        _pipes.Clear();
        float startX = Math.Max(480, WorldWidth * 0.6f);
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
        if (birdBounds.Bottom >= GroundTopY)
        {
            return true;
        }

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

    private void DrawClouds(Graphics g)
    {
        using SolidBrush cloudBrush = new(Color.FromArgb(215, 255, 255, 255));
        int[] cloudXs = { 90, 320, 580, 760 };
        int[] cloudYs = { 65, 110, 55, 130 };

        for (int i = 0; i < cloudXs.Length; i++)
        {
            int x = cloudXs[i];
            int y = cloudYs[i];
            g.FillEllipse(cloudBrush, x, y, 60, 32);
            g.FillEllipse(cloudBrush, x + 22, y - 12, 48, 36);
            g.FillEllipse(cloudBrush, x + 46, y + 2, 50, 28);
        }
    }

    private void DrawGround(Graphics g)
    {
        using SolidBrush dirtBrush = new(Color.FromArgb(217, 179, 108));
        using SolidBrush grassBrush = new(Color.FromArgb(34, 197, 94));
        using Pen grassStripePen = new(Color.FromArgb(22, 163, 74), 4f);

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
            DrawCenterCard(g, "FLAPPY BIRD", "Zıplamak için BOŞLUK veya YUKARI OK tuşuna basın", Color.FromArgb(190, 15, 23, 42));
        }
        else if (State.Status == GameStatus.Paused)
        {
            DrawCenterCard(g, "DURAKLATILDI", "Devam etmek için P tuşuna veya Duraklat butonuna basın", Color.FromArgb(195, 30, 41, 59));
        }
        else if (State.Status == GameStatus.GameOver)
        {
            DrawCenterCard(
                g,
                "OYUN BİTTİ (GAME OVER)",
                $"Skor: {State.Score}  |  En Yüksek: {State.HighScore}  •  Yeniden başlamak için R veya Yeni Oyun",
                Color.FromArgb(210, 127, 29, 29));
        }
    }

    private void DrawCenterCard(Graphics g, string title, string subtitle, Color bgColor)
    {
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        int boxW = Math.Min(540, WorldWidth - 60);
        int boxH = 116;
        int boxX = (WorldWidth - boxW) / 2;
        int boxY = (GroundTopY - boxH) / 2;

        RectangleF cardRect = new(boxX, boxY, boxW, boxH);
        using GraphicsPath cardPath = AppleTheme.CreateRoundedRect(cardRect, 18f);

        // Soft macOS frosted glass overlay
        using SolidBrush shadow = new(Color.FromArgb(45, 0, 0, 0));
        using GraphicsPath shadowPath = AppleTheme.CreateRoundedRect(new RectangleF(boxX, boxY + 4, boxW, boxH), 18f);
        g.FillPath(shadow, shadowPath);

        Color glassFill = State.Status == GameStatus.GameOver
            ? Color.FromArgb(232, 255, 245, 245)
            : Color.FromArgb(238, 255, 255, 255);
        Color titleColor = State.Status == GameStatus.GameOver
            ? AppleTheme.SystemRedHover
            : AppleTheme.TextPrimary;

        using SolidBrush bg = new(glassFill);
        using Pen border = new(Color.FromArgb(200, 229, 229, 234), 1.5f);
        g.FillPath(bg, cardPath);
        g.DrawPath(border, cardPath);

        using Font titleFont = new("Segoe UI", 18F, FontStyle.Bold);
        using Font subFont = new("Segoe UI", 10F, FontStyle.Regular);
        using SolidBrush titleBrush = new(titleColor);
        using SolidBrush subBrush = new(AppleTheme.TextSecondary);
        using StringFormat fmt = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

        g.DrawString(title, titleFont, titleBrush, new RectangleF(boxX, boxY + 14, boxW, 42), fmt);
        g.DrawString(subtitle, subFont, subBrush, new RectangleF(boxX + 16, boxY + 58, boxW - 32, 38), fmt);
    }

    private void PlayBeep(SystemSound sound)
    {
        if (SoundEnabled)
        {
            sound.Play();
        }
    }
}
