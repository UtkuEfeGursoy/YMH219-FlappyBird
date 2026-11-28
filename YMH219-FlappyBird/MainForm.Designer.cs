#nullable enable
using System.Drawing;
using System.Windows.Forms;
using YMH219_FlappyBird.Controls;

namespace YMH219_FlappyBird;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private GameCanvas canvasOyun = null!;
    private System.Windows.Forms.Timer gameTimer = null!;

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        canvasOyun = new GameCanvas();
        gameTimer = new System.Windows.Forms.Timer(components);
        SuspendLayout();

        // Full-bleed Game Canvas (zero top/bottom WinForms chrome)
        canvasOyun.Dock = DockStyle.Fill;
        canvasOyun.BackColor = Color.FromArgb(14, 165, 233);
        canvasOyun.Paint += CanvasOyun_Paint;
        canvasOyun.Resize += CanvasOyun_Resize;
        canvasOyun.MouseDown += CanvasOyun_MouseDown;
        canvasOyun.MouseMove += CanvasOyun_MouseMove;

        // Timer (~60 FPS)
        gameTimer.Interval = 16;
        gameTimer.Tick += GameTimer_Tick;

        // MainForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(15, 23, 42);
        ClientSize = new Size(1024, 660);
        MinimumSize = new Size(800, 520);
        KeyPreview = true;
        Controls.Add(canvasOyun);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH 219 — Flappy Bird Arcade";
        Load += MainForm_Load;
        KeyDown += MainForm_KeyDown;
        PreviewKeyDown += MainForm_PreviewKeyDown;
        FormClosing += MainForm_FormClosing;

        ResumeLayout(false);
    }
}
