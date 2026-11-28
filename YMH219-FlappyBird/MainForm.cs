#nullable enable
using System;
using System.Windows.Forms;
using YMH219_FlappyBird.Services;

namespace YMH219_FlappyBird;

public partial class MainForm : Form
{
    private readonly GameEngine _engine;

    public MainForm()
    {
        _engine = new GameEngine();
        InitializeComponent();
        _engine.StateChanged += () => canvasOyun.Invalidate();
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        _engine.UpdateViewportSize(canvasOyun.ClientSize.Width, canvasOyun.ClientSize.Height);
        _engine.PrepareReadyScreen();
        if (Array.Exists(Environment.GetCommandLineArgs(), a => a == "--demo-play"))
        {
            _engine.PrepareDemoShowcaseScene();
        }
        else
        {
            gameTimer.Start();
        }
        canvasOyun.Focus();
    }

    private void GameTimer_Tick(object? sender, EventArgs e)
    {
        _engine.Update();
        canvasOyun.Invalidate();
    }

    private void CanvasOyun_Paint(object? sender, PaintEventArgs e)
    {
        _engine.Render(e.Graphics);
    }

    private void CanvasOyun_Resize(object? sender, EventArgs e)
    {
        _engine.UpdateViewportSize(canvasOyun.ClientSize.Width, canvasOyun.ClientSize.Height);
        canvasOyun.Invalidate();
    }

    private void CanvasOyun_MouseMove(object? sender, MouseEventArgs e)
    {
        bool overHud = _engine.SetHoverPoint(e.Location);
        Cursor desired = overHud ? Cursors.Hand : Cursors.Default;
        if (canvasOyun.Cursor != desired)
        {
            canvasOyun.Cursor = desired;
        }
    }

    private void CanvasOyun_MouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            _engine.HandleCanvasClick(e.Location);
            canvasOyun.Invalidate();
            canvasOyun.Focus();
        }
    }

    private void MainForm_PreviewKeyDown(object? sender, PreviewKeyDownEventArgs e)
    {
        if (e.KeyCode is Keys.Space or Keys.Up or Keys.W or Keys.Enter)
        {
            e.IsInputKey = true;
        }
    }

    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode is Keys.Space or Keys.Up or Keys.W or Keys.Enter)
        {
            _engine.JumpOrStart();
            canvasOyun.Invalidate();
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
        else if (e.KeyCode == Keys.P)
        {
            _engine.TogglePause();
            canvasOyun.Invalidate();
            e.Handled = true;
        }
        else if (e.KeyCode == Keys.R)
        {
            _engine.StartNewGame();
            canvasOyun.Invalidate();
            e.Handled = true;
        }
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        gameTimer.Stop();
        _engine.Dispose();
    }
}
