#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;
using System.Media;
using System.Windows.Forms;
using YMH219_FlappyBird.Models;

namespace YMH219_FlappyBird.Services;

/// <summary>
/// Özel sprite varlıklarını kullanan, tam ekran sahneli ve yüzen cam HUD panelli Flappy Bird oyun motoru.
/// </summary>
public class GameEngine : IDisposable
{
    public enum HudAction
    {
        None,
        CycleDifficulty,
        ToggleSound,
        TogglePause,
        RestartGame
    }

    private readonly Random _random = new();
    private readonly List<PipePair> _pipes = new();
    private float _groundOffset;
    private float _bgOffset;
    private DateTime _gameOverAt = DateTime.MinValue;
    private Point _hoverPoint = new(-1, -1);

    private RectangleF _rectDifficulty;
    private RectangleF _rectSound;
    private RectangleF _rectPause;
    private RectangleF _rectNewGame;

    public SpriteAssets Assets { get; }
    public Bird Bird { get; }
    public GameState State { get; }
    public bool SoundEnabled { get; set; } = true;
    public int WorldWidth { get; private set; } = 1024;
    public int WorldHeight { get; private set; } = 660;
    public int GroundHeight { get; } = 74;
    public int GroundTopY => WorldHeight - GroundHeight;

    public IReadOnlyList<PipePair> Pipes => _pipes.AsReadOnly();

    public event Action? StateChanged;

    public GameEngine(string? highScorePath = null, string? assetsDirectory = null)
    {
        Assets = new SpriteAssets(assetsDirectory);
        State = new GameState(highScorePath);
        Bird = new Bird(170, 220);
        InitializePipes();
    }

    public void UpdateViewportSize(int width, int height)
    {
        if (width > 240 && height > 240)
        {
            WorldWidth = width;
            WorldHeight = height;
            UpdateHudHitboxes();
        }
    }

    public bool SetHoverPoint(Point pt)
    {
        _hoverPoint = pt;
        return HitTestHud(pt) != HudAction.None;
    }

    public HudAction HitTestHud(Point pt)
    {
        if (_rectDifficulty.Contains(pt)) return HudAction.CycleDifficulty;
        if (_rectSound.Contains(pt)) return HudAction.ToggleSound;
        if (_rectPause.Contains(pt)) return HudAction.TogglePause;
        if (_rectNewGame.Contains(pt)) return HudAction.RestartGame;
        return HudAction.None;
    }

    public void HandleCanvasClick(Point pt)
    {
        switch (HitTestHud(pt))
        {
            case HudAction.CycleDifficulty:
                CycleDifficulty();
                break;
            case HudAction.ToggleSound:
                SoundEnabled = !SoundEnabled;
                StateChanged?.Invoke();
                break;
            case HudAction.TogglePause:
                TogglePause();
                break;
            case HudAction.RestartGame:
                StartNewGame();
                break;
            default:
                JumpOrStart();
                break;
        }
    }

    public void CycleDifficulty()
    {
        Difficulty next = State.Difficulty switch
        {
            Difficulty.Kolay => Difficulty.Orta,
            Difficulty.Orta => Difficulty.Zor,
            _ => Difficulty.Kolay
        };
        State.ApplyDifficulty(next);
        if (State.Status == GameStatus.Ready)
        {
            PrepareReadyScreen();
        }
        else
        {
            StateChanged?.Invoke();
        }
    }

    public void StartNewGame()
    {
        State.ResetRun();
        Bird.Reset(170, Math.Max(90, GroundTopY / 2f - 20));
        InitializePipes();
        State.Status = GameStatus.Playing;
        Bird.Jump();
        PlayBeep(SystemSounds.Asterisk);
        StateChanged?.Invoke();
    }

    public void PrepareReadyScreen()
    {
        State.ResetRun();
        Bird.Reset(170, Math.Max(90, GroundTopY / 2f - 20));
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
            if (i % 14 == 0)
            {
                Bird.Jump();
            }
            Update();
        }
    }

    public void PrepareDemoShowcaseScene()
    {
        State.ResetRun();
        State.Status = GameStatus.Playing;
        State.IncrementScore();
        State.IncrementScore();
        State.IncrementScore();

        Bird.Reset(210, GroundTopY * 0.44f);
        Bird.Jump();

        _pipes.Clear();
        _pipes.Add(new PipePair(410, 145, State.PipeGapHeight) { Passed = false });
        _pipes.Add(new PipePair(700, 195, State.PipeGapHeight) { Passed = false });
        _pipes.Add(new PipePair(990, 125, State.PipeGapHeight) { Passed = false });
        StateChanged?.Invoke();
    }

    public void Update()
    {
        if (State.Status != GameStatus.Playing) return;

        float speed = State.CurrentSpeed;
        Bird.Update();

        _groundOffset += speed;
        _bgOffset += speed * 0.28f;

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
                float nextX = Math.Max(WorldWidth + 40, rightmostX + 290);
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
        UpdateHudHitboxes();

        DrawSkyLayer(g);

        foreach (PipePair pipe in _pipes)
        {
            pipe.Draw(g, GroundTopY, Assets.PipeBottomSprite, Assets.PipeTopSprite);
        }

        DrawGroundLayer(g);
        Bird.Draw(g, Assets.BirdSprite);
        DrawFloatingHud(g);
        DrawStateOverlay(g);
    }

    private void InitializePipes()
    {
        _pipes.Clear();
        float startX = Math.Max(520, WorldWidth * 0.56f);
        for (int i = 0; i < 4; i++)
        {
            _pipes.Add(new PipePair(startX + i * 290, GenerateRandomGapY(), State.PipeGapHeight));
        }
    }

    private int GenerateRandomGapY()
    {
        int minGapY = 82;
        int maxGapY = Math.Max(minGapY + 24, GroundTopY - State.PipeGapHeight - 62);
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

    private void DrawSkyLayer(Graphics g)
    {
        if (Assets.BackgroundSky is not null)
        {
            float tileW = Math.Max(WorldWidth, (float)GroundTopY * Assets.BackgroundSky.Width / Assets.BackgroundSky.Height);
            float offset = _bgOffset % tileW;
            g.InterpolationMode = InterpolationMode.Bilinear;
            for (float x = -offset; x < WorldWidth; x += tileW - 1f)
            {
                g.DrawImage(Assets.BackgroundSky, x, 0, tileW, GroundTopY + 2);
            }
            return;
        }

        using LinearGradientBrush skyBrush = new(
            new Rectangle(0, 0, WorldWidth, GroundTopY),
            Color.FromArgb(14, 165, 233),
            Color.FromArgb(186, 230, 253),
            LinearGradientMode.Vertical);
        g.FillRectangle(skyBrush, 0, 0, WorldWidth, GroundTopY);
    }

    private void DrawGroundLayer(Graphics g)
    {
        if (Assets.GroundStrip is not null)
        {
            float tileW = (float)GroundHeight * Assets.GroundStrip.Width / Math.Max(1, Assets.GroundStrip.Height);
            tileW = Math.Max(180f, tileW);
            float offset = _groundOffset % tileW;
            g.InterpolationMode = InterpolationMode.Bilinear;
            for (float x = -offset; x < WorldWidth; x += tileW - 1f)
            {
                g.DrawImage(Assets.GroundStrip, x, GroundTopY, tileW, GroundHeight);
            }
            return;
        }

        using SolidBrush dirtBrush = new(Color.FromArgb(217, 179, 108));
        using SolidBrush grassBrush = new(Color.FromArgb(22, 163, 74));
        g.FillRectangle(dirtBrush, 0, GroundTopY, WorldWidth, GroundHeight);
        g.FillRectangle(grassBrush, 0, GroundTopY, WorldWidth, 16);
    }

    private void UpdateHudHitboxes()
    {
        float y = 16f;
        float h = 36f;
        float gap = 8f;
        float right = WorldWidth - 18f;

        _rectNewGame = new RectangleF(right - 120f, y, 120f, h);
        _rectPause = new RectangleF(_rectNewGame.Left - gap - 114f, y, 114f, h);
        _rectSound = new RectangleF(_rectPause.Left - gap - 94f, y, 94f, h);
        _rectDifficulty = new RectangleF(_rectSound.Left - gap - 118f, y, 118f, h);
    }

    private void DrawFloatingHud(Graphics g)
    {
        // Top-left frosted dark-glass telemetry capsule
        RectangleF leftCapsule = new(18f, 16f, 356f, 44f);
        using GraphicsPath capPath = SpriteAssets.CreateRoundedRect(leftCapsule, 22f);
        using SolidBrush glassBg = new(Color.FromArgb(175, 15, 23, 42));
        using Pen glassBorder = new(Color.FromArgb(110, 255, 255, 255), 1.2f);
        g.FillPath(glassBg, capPath);
        g.DrawPath(glassBorder, capPath);

        DrawHudMetric(g, "SKOR", State.Score.ToString(), 32f, 22f, Color.FromArgb(250, 204, 21));
        DrawHudMetric(g, "REKOR", State.HighScore.ToString(), 112f, 22f, Color.FromArgb(52, 211, 153));
        DrawHudMetric(g, "SEVİYE", State.Level.ToString(), 198f, 22f, Color.FromArgb(56, 189, 248));
        DrawHudMetric(g, "HIZ", $"{State.CurrentSpeed:F1}x", 282f, 22f, Color.FromArgb(196, 181, 253));

        // Center large arcade score during active play
        if (State.Status is GameStatus.Playing or GameStatus.Paused)
        {
            using Font bigFont = new("Segoe UI", 34F, FontStyle.Bold);
            string scoreStr = State.Score.ToString();
            SizeF sz = g.MeasureString(scoreStr, bigFont);
            float sx = (WorldWidth - sz.Width) / 2f;
            using SolidBrush shadow = new(Color.FromArgb(115, 15, 23, 42));
            g.DrawString(scoreStr, bigFont, shadow, sx + 2f, 18f);
            g.DrawString(scoreStr, bigFont, Brushes.White, sx, 15f);
        }

        // Top-right interactive glass HUD pills
        DrawHudPill(g, _rectDifficulty, $"Zorluk: {State.Difficulty}", Color.FromArgb(56, 189, 248));
        DrawHudPill(g, _rectSound, SoundEnabled ? "Ses: Açık" : "Ses: Kapalı", SoundEnabled ? Color.FromArgb(52, 211, 153) : Color.FromArgb(248, 113, 113));
        DrawHudPill(g, _rectPause, State.Status == GameStatus.Paused ? "Devam (P)" : "Duraklat (P)", Color.FromArgb(251, 191, 36));
        DrawHudPill(g, _rectNewGame, "Yeni Oyun (R)", Color.FromArgb(255, 255, 255));
    }

    private static void DrawHudMetric(Graphics g, string label, string value, float x, float y, Color valColor)
    {
        using Font lblFont = new("Segoe UI", 7.2F, FontStyle.Bold);
        using Font valFont = new("Segoe UI", 10.5F, FontStyle.Bold);
        using SolidBrush lblBrush = new(Color.FromArgb(203, 213, 225));
        using SolidBrush valBrush = new(valColor);

        g.DrawString(label, lblFont, lblBrush, x, y);
        g.DrawString(value, valFont, valBrush, x, y + 12f);
    }

    private void DrawHudPill(Graphics g, RectangleF rect, string text, Color accent)
    {
        bool hovered = rect.Contains(_hoverPoint);
        using GraphicsPath path = SpriteAssets.CreateRoundedRect(rect, 18f);
        using SolidBrush bg = new(hovered ? Color.FromArgb(220, 30, 41, 59) : Color.FromArgb(175, 15, 23, 42));
        using Pen border = new(hovered ? accent : Color.FromArgb(110, 255, 255, 255), hovered ? 1.5f : 1f);
        g.FillPath(bg, path);
        g.DrawPath(border, path);

        using Font f = new("Segoe UI", 8.5F, FontStyle.Bold);
        TextRenderer.DrawText(g, text, f, Rectangle.Round(rect), hovered ? accent : Color.White,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
    }

    private void DrawStateOverlay(Graphics g)
    {
        if (State.Status == GameStatus.Ready)
        {
            DrawCenterModal(
                g,
                "FLAPPY BIRD ARCADE",
                "Zıplamak için BOŞLUK, YUKARI OK veya tıklayın",
                "Sağ üst cam butonlardan zorluk veya sesi ayarlayın",
                Color.FromArgb(56, 189, 248));
        }
        else if (State.Status == GameStatus.Paused)
        {
            DrawCenterModal(
                g,
                "OYUN DURAKLATILDI",
                "Kaldığınız yerden devam etmek için P tuşuna basın",
                $"Mevcut Skor: {State.Score}   |   Zorluk: {State.Difficulty}",
                Color.FromArgb(251, 191, 36));
        }
        else if (State.Status == GameStatus.GameOver)
        {
            string medal = State.Score >= 15 ? "Altın Madalya"
                : State.Score >= 8 ? "Gümüş Madalya"
                : State.Score >= 3 ? "Bronz Madalya"
                : "Başlangıç Rozeti";
            DrawCenterModal(
                g,
                "OYUN BİTTİ",
                $"{medal}   •   Skor: {State.Score}   |   En Yüksek: {State.HighScore}",
                "Tekrar oynamak için BOŞLUK, R veya Yeni Oyun'a basın",
                Color.FromArgb(248, 113, 113));
        }
    }

    private void DrawCenterModal(Graphics g, string title, string line1, string line2, Color accent)
    {
        int boxW = Math.Min(600, WorldWidth - 60);
        int boxH = 152;
        int boxX = (WorldWidth - boxW) / 2;
        int boxY = (GroundTopY - boxH) / 2;

        RectangleF cardRect = new(boxX, boxY, boxW, boxH);
        using GraphicsPath shadowPath = SpriteAssets.CreateRoundedRect(new RectangleF(boxX + 3, boxY + 8, boxW, boxH), 20f);
        using SolidBrush shadow = new(Color.FromArgb(90, 2, 6, 23));
        g.FillPath(shadow, shadowPath);

        using GraphicsPath cardPath = SpriteAssets.CreateRoundedRect(cardRect, 20f);
        using SolidBrush bg = new(Color.FromArgb(232, 15, 23, 42));
        using Pen border = new(accent, 1.8f);
        g.FillPath(bg, cardPath);
        g.DrawPath(border, cardPath);

        if (Assets.BirdSprite is not null)
        {
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(Assets.BirdSprite, boxX + 26, boxY + 46, 62, 50);
        }

        int textX = Assets.BirdSprite is not null ? boxX + 102 : boxX + 20;
        int textW = boxW - (textX - boxX) - 22;

        using Font titleFont = new("Segoe UI", 17F, FontStyle.Bold);
        using Font l1Font = new("Segoe UI", 10F, FontStyle.Bold);
        using Font l2Font = new("Segoe UI", 8.8F, FontStyle.Regular);

        TextRenderer.DrawText(g, title, titleFont, new Rectangle(textX, boxY + 20, textW, 34), accent,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        TextRenderer.DrawText(g, line1, l1Font, new Rectangle(textX, boxY + 62, textW, 28), Color.White,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        TextRenderer.DrawText(g, line2, l2Font, new Rectangle(textX, boxY + 94, textW, 28), Color.FromArgb(203, 213, 225),
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }

    private void PlayBeep(SystemSound sound)
    {
        if (SoundEnabled) sound.Play();
    }

    public void Dispose()
    {
        Assets.Dispose();
    }
}
