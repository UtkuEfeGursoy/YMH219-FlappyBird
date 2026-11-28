using System.Drawing;

namespace YMH219_FlappyBird.Models;

/// <summary>
/// Üst ve alt borudan oluşan tek bir engel çiftini temsil eder.
/// </summary>
public class PipePair
{
    public float X { get; private set; }
    public int Width { get; } = 64;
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

    public void Draw(Graphics g, int groundTopY)
    {
        using SolidBrush pipeBrush = new(Color.FromArgb(34, 197, 94));
        using SolidBrush highlightBrush = new(Color.FromArgb(74, 222, 128));
        using Pen borderPen = new(Color.FromArgb(21, 128, 61), 2f);

        // Üst boru
        RectangleF top = TopBounds;
        if (top.Height > 0)
        {
            g.FillRectangle(pipeBrush, top);
            g.FillRectangle(highlightBrush, top.X + 6, top.Y, 10, top.Height);
            g.DrawRectangle(borderPen, top.X, top.Y, top.Width, top.Height);

            RectangleF topCap = new(X - 4, Math.Max(0, GapY - 22), Width + 8, 22);
            g.FillRectangle(pipeBrush, topCap);
            g.DrawRectangle(borderPen, topCap.X, topCap.Y, topCap.Width, topCap.Height);
        }

        // Alt boru
        RectangleF bottom = BottomBounds(groundTopY);
        if (bottom.Height > 0)
        {
            g.FillRectangle(pipeBrush, bottom);
            g.FillRectangle(highlightBrush, bottom.X + 6, bottom.Y, 10, bottom.Height);
            g.DrawRectangle(borderPen, bottom.X, bottom.Y, bottom.Width, bottom.Height);

            RectangleF bottomCap = new(X - 4, bottom.Y, Width + 8, 22);
            g.FillRectangle(pipeBrush, bottomCap);
            g.DrawRectangle(borderPen, bottomCap.X, bottomCap.Y, bottomCap.Width, bottomCap.Height);
        }
    }
}
