#nullable enable
using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace YMH219_FlappyBird.Models;

/// <summary>
/// Üst ve alt borudan oluşan tek bir engel çiftini ve orantı koruyan sprite çizimini temsil eder.
/// </summary>
public class PipePair
{
    public float X { get; private set; }
    public int Width { get; } = 74;
    public int GapY { get; private set; }
    public int GapHeight { get; private set; }
    public bool Passed { get; set; }

    public RectangleF TopBounds => new(X, 0, Width, GapY);

    public RectangleF BottomBounds(int groundTopY) =>
        new(X, GapY + GapHeight, Width, Math.Max(0, groundTopY - (GapY + GapHeight)));

    public PipePair(float startX, int gapY, int gapHeight)
    {
        Reset(startX, gapY, gapHeight);
    }

    public void Reset(float x, int gapY, int gapHeight)
    {
        X = x;
        GapY = gapY;
        GapHeight = gapHeight;
        Passed = false;
    }

    public void Update(float speed)
    {
        X -= speed;
    }

    public void Draw(Graphics g, int groundTopY, Image? bottomSprite = null, Image? topSprite = null)
    {
        RectangleF top = TopBounds;
        if (top.Height > 0)
        {
            if (topSprite is not null)
            {
                DrawPipeSprite(g, topSprite, top, capAtBottom: true);
            }
            else
            {
                DrawFallbackPipe(g, top, capAtBottom: true);
            }
        }

        RectangleF bottom = BottomBounds(groundTopY);
        if (bottom.Height > 0)
        {
            if (bottomSprite is not null)
            {
                DrawPipeSprite(g, bottomSprite, bottom, capAtBottom: false);
            }
            else
            {
                DrawFallbackPipe(g, bottom, capAtBottom: false);
            }
        }
    }

    private static void DrawPipeSprite(Graphics g, Image sprite, RectangleF target, bool capAtBottom)
    {
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;

        // Sprite içinde kapak ucu toplam yüksekliğin ~%15'lik kısmındadır; kapak oranı bozulmadan çizilir.
        int capSrcH = Math.Max(16, (int)(sprite.Height * 0.16f));
        float scaleW = target.Width / sprite.Width;
        float capDstH = Math.Min(target.Height, capSrcH * scaleW);

        if (capAtBottom)
        {
            float shaftDstH = target.Height - capDstH;
            if (shaftDstH > 0.5f)
            {
                RectangleF shaftDst = new(target.X, target.Y, target.Width, shaftDstH);
                RectangleF shaftSrc = new(0, 0, sprite.Width, sprite.Height - capSrcH);
                g.DrawImage(sprite, shaftDst, shaftSrc, GraphicsUnit.Pixel);
            }

            RectangleF capDst = new(target.X, target.Bottom - capDstH, target.Width, capDstH);
            RectangleF capSrc = new(0, sprite.Height - capSrcH, sprite.Width, capSrcH);
            g.DrawImage(sprite, capDst, capSrc, GraphicsUnit.Pixel);
        }
        else
        {
            RectangleF capDst = new(target.X, target.Y, target.Width, capDstH);
            RectangleF capSrc = new(0, 0, sprite.Width, capSrcH);
            g.DrawImage(sprite, capDst, capSrc, GraphicsUnit.Pixel);

            float shaftDstH = target.Height - capDstH;
            if (shaftDstH > 0.5f)
            {
                RectangleF shaftDst = new(target.X, target.Y + capDstH, target.Width, shaftDstH);
                RectangleF shaftSrc = new(0, capSrcH, sprite.Width, sprite.Height - capSrcH);
                g.DrawImage(sprite, shaftDst, shaftSrc, GraphicsUnit.Pixel);
            }
        }
    }

    private static void DrawFallbackPipe(Graphics g, RectangleF rect, bool capAtBottom)
    {
        using SolidBrush pipeBrush = new(Color.FromArgb(34, 197, 94));
        using SolidBrush highlightBrush = new(Color.FromArgb(74, 222, 128));
        using Pen borderPen = new(Color.FromArgb(21, 128, 61), 2f);

        g.FillRectangle(pipeBrush, rect);
        g.FillRectangle(highlightBrush, rect.X + 6, rect.Y, 10, rect.Height);
        g.DrawRectangle(borderPen, rect.X, rect.Y, rect.Width, rect.Height);

        float capY = capAtBottom ? Math.Max(0, rect.Bottom - 22) : rect.Y;
        RectangleF cap = new(rect.X - 4, capY, rect.Width + 8, Math.Min(22, rect.Height));
        g.FillRectangle(pipeBrush, cap);
        g.DrawRectangle(borderPen, cap.X, cap.Y, cap.Width, cap.Height);
    }
}
