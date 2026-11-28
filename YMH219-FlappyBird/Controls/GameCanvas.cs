using System.Windows.Forms;

namespace YMH219_FlappyBird.Controls;

/// <summary>
/// Titremesiz (flicker-free) 2D oyun çizimi için DoubleBuffered Panel bileşeni.
/// </summary>
public class GameCanvas : Panel
{
    public GameCanvas()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
    }
}
