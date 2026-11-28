#nullable enable
using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace YMH219_FlappyBird.Models;

/// <summary>
/// Oyuncu kuş nesnesini, fizik hareketini ve özel sprite çizimini yöneten sınıf.
/// </summary>
public class Bird
{
    public float X { get; private set; }
    public float Y { get; private set; }
    public int Width { get; } = 46;
    public int Height { get; } = 36;
    public float VelocityY { get; private set; }
    public float Gravity { get; set; } = 0.52f;
    public float JumpForce { get; set; } = -8.6f;

    public RectangleF Bounds => new(X + 5, Y + 4, Width - 10, Height - 8);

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

    public void Draw(Graphics g, Image? sprite = null)
    {
        GraphicsState state = g.Save();
        float angle = Math.Clamp(VelocityY * 3.4f, -26f, 65f);
        float centerX = X + Width / 2f;
        float centerY = Y + Height / 2f;

        g.TranslateTransform(centerX, centerY);
        g.RotateTransform(angle);
        g.TranslateTransform(-centerX, -centerY);

        if (sprite is not null)
        {
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(sprite, new RectangleF(X, Y, Width, Height));
        }
        else
        {
            using SolidBrush bodyBrush = new(Color.FromArgb(250, 204, 21));
            using Pen outlinePen = new(Color.FromArgb(161, 98, 7), 2f);
            g.FillEllipse(bodyBrush, X, Y, Width, Height);
            g.DrawEllipse(outlinePen, X, Y, Width, Height);
            g.FillEllipse(Brushes.White, X + 26, Y + 6, 10, 10);
            g.FillEllipse(Brushes.Black, X + 30, Y + 9, 4, 4);
        }

        g.Restore(state);
    }
}
