using System.Drawing;
using System.Drawing.Drawing2D;

namespace YMH219_FlappyBird.Models;

/// <summary>
/// Oyuncu kuş nesnesini, fizik hareketini ve çizimini yöneten sınıf.
/// </summary>
public class Bird
{
    public float X { get; private set; }
    public float Y { get; private set; }
    public int Width { get; } = 38;
    public int Height { get; } = 28;
    public float VelocityY { get; private set; }
    public float Gravity { get; set; } = 0.52f;
    public float JumpForce { get; set; } = -8.6f;

    public RectangleF Bounds => new(X + 3, Y + 3, Width - 6, Height - 6);

    public Bird(float startX, float startY)
    {
        Reset(startX, startY);
    }

    public void Reset(float startX, float startY)
    {
        X = startX;
        Y = startY;
        VelocityY = 0f;
    }

    public void Jump()
    {
        VelocityY = JumpForce;
    }

    public void Update()
    {
        VelocityY = Math.Min(VelocityY + Gravity, 13f);
        Y += VelocityY;
        if (Y < 0)
        {
            Y = 0;
            VelocityY = 0;
        }
    }

    public void Draw(Graphics g)
    {
        GraphicsState state = g.Save();
        float angle = Math.Clamp(VelocityY * 3.5f, -25f, 65f);
        float centerX = X + Width / 2f;
        float centerY = Y + Height / 2f;

        g.TranslateTransform(centerX, centerY);
        g.RotateTransform(angle);
        g.TranslateTransform(-centerX, -centerY);

        // Gövde
        using (SolidBrush bodyBrush = new(Color.FromArgb(250, 204, 21)))
        using (Pen outlinePen = new(Color.FromArgb(161, 98, 7), 2f))
        {
            g.FillEllipse(bodyBrush, X, Y, Width, Height);
            g.DrawEllipse(outlinePen, X, Y, Width, Height);
        }

        // Kanat
        using (SolidBrush wingBrush = new(Color.FromArgb(254, 240, 138)))
        using (Pen wingPen = new(Color.FromArgb(161, 98, 7), 1.5f))
        {
            float wingOffset = VelocityY < 0 ? 3f : -2f;
            g.FillEllipse(wingBrush, X + 6, Y + 10 + wingOffset, 16, 10);
            g.DrawEllipse(wingPen, X + 6, Y + 10 + wingOffset, 16, 10);
        }

        // Göz
        g.FillEllipse(Brushes.White, X + 22, Y + 5, 10, 10);
        g.DrawEllipse(Pens.Black, X + 22, Y + 5, 10, 10);
        g.FillEllipse(Brushes.Black, X + 26, Y + 8, 4, 4);

        // Gaga
        PointF[] beak =
        {
            new(X + Width - 2, Y + 12),
            new(X + Width + 10, Y + 16),
            new(X + Width - 2, Y + 21)
        };
        using (SolidBrush beakBrush = new(Color.FromArgb(234, 88, 12)))
        {
            g.FillPolygon(beakBrush, beak);
        }

        g.Restore(state);
    }
}
