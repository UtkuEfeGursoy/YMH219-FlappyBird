#nullable enable
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;

namespace YMH219_FlappyBird.Services;

/// <summary>
/// Özel üretilmiş 2D oyun varlıklarını (gökyüzü, kuş, boru, zemin) yükleyen ve ömrünü yöneten sınıf.
/// </summary>
public sealed class SpriteAssets : IDisposable
{
    public Image? BackgroundSky { get; }
    public Image? BirdSprite { get; }
    public Image? PipeBottomSprite { get; }
    public Image? PipeTopSprite { get; }
    public Image? GroundStrip { get; }

    public bool HasAllSprites =>
        BackgroundSky is not null &&
        BirdSprite is not null &&
        PipeBottomSprite is not null &&
        PipeTopSprite is not null &&
        GroundStrip is not null;

    public SpriteAssets(string? assetsDirectory = null)
    {
        string dir = assetsDirectory ?? Path.Combine(AppContext.BaseDirectory, "Assets");
        BackgroundSky = TryLoadImage(Path.Combine(dir, "bg_sky.png"));
        BirdSprite = TryLoadImage(Path.Combine(dir, "bird_sprite.png"));
        GroundStrip = TryLoadImage(Path.Combine(dir, "ground_strip.png"));

        PipeBottomSprite = TryLoadImage(Path.Combine(dir, "pipe_sprite.png"));
        if (PipeBottomSprite is not null)
        {
            Bitmap flipped = new(PipeBottomSprite);
            flipped.RotateFlip(RotateFlipType.RotateNoneFlipY);
            PipeTopSprite = flipped;
        }
    }

    private static Image? TryLoadImage(string path)
    {
        if (!File.Exists(path)) return null;
        try
        {
            using FileStream fs = new(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            using Image img = Image.FromStream(fs);
            return new Bitmap(img);
        }
        catch
        {
            return null;
        }
    }

    public static GraphicsPath CreateRoundedRect(RectangleF rect, float radius)
    {
        float d = Math.Min(radius * 2f, Math.Min(rect.Width, rect.Height));
        GraphicsPath path = new();
        if (d <= 0.5f)
        {
            path.AddRectangle(rect);
            return path;
        }
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    public void Dispose()
    {
        BackgroundSky?.Dispose();
        BirdSprite?.Dispose();
        PipeBottomSprite?.Dispose();
        PipeTopSprite?.Dispose();
        GroundStrip?.Dispose();
    }
}
