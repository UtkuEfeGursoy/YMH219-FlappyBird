using System;
using System.Windows.Forms;
using YMH219_FlappyBird.Models;
using YMH219_FlappyBird.Services;

namespace YMH219_FlappyBird;

public partial class MainForm : Form
{
    private readonly GameEngine _engine;

    public MainForm()
    {
        _engine = new GameEngine();
        InitializeComponent();
        _engine.StateChanged += Engine_StateChanged;
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        _engine.UpdateViewportSize(canvasOyun.ClientSize.Width, canvasOyun.ClientSize.Height);
        _engine.PrepareReadyScreen();
        UpdateHud();
        gameTimer.Start();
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

    private void CanvasOyun_MouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            _engine.JumpOrStart();
            canvasOyun.Focus();
        }
    }

    private void MainForm_PreviewKeyDown(object? sender, PreviewKeyDownEventArgs e)
    {
        if (e.KeyCode is Keys.Space or Keys.Up or Keys.W)
        {
            e.IsInputKey = true;
        }
    }

    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode is Keys.Space or Keys.Up or Keys.W)
        {
            _engine.JumpOrStart();
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
        else if (e.KeyCode == Keys.P)
        {
            _engine.TogglePause();
            e.Handled = true;
        }
        else if (e.KeyCode == Keys.R)
        {
            _engine.StartNewGame();
            e.Handled = true;
        }
    }

    private void BtnYeniOyun_Click(object? sender, EventArgs e)
    {
        _engine.StartNewGame();
        canvasOyun.Focus();
    }

    private void BtnDuraklat_Click(object? sender, EventArgs e)
    {
        _engine.TogglePause();
        canvasOyun.Focus();
    }

    private void CmbZorluk_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cmbZorluk.SelectedItem is string secim &&
            Enum.TryParse<Difficulty>(secim, out Difficulty zorluk))
        {
            _engine.State.ApplyDifficulty(zorluk);
            if (_engine.State.Status == GameStatus.Ready)
            {
                _engine.PrepareReadyScreen();
            }
            canvasOyun.Invalidate();
            canvasOyun.Focus();
        }
    }

    private void Engine_StateChanged()
    {
        if (InvokeRequired)
        {
            Invoke(UpdateHud);
        }
        else
        {
            UpdateHud();
        }
    }

    private void UpdateHud()
    {
        badgeSkor.Text = $"Skor: {_engine.State.Score}";
        badgeEnYuksek.Text = $"En Yüksek: {_engine.State.HighScore}";
        badgeSeviye.Text = $"Seviye: {_engine.State.Level}";
        btnDuraklat.Text = _engine.State.Status == GameStatus.Paused ? "Devam (P)" : "Duraklat (P)";

        lblDurum.Text = _engine.State.Status switch
        {
            GameStatus.Ready => "Hazır — Zıplamak için Boşluk/Yukarı Ok/Tıklama kullanın.",
            GameStatus.Playing => $"Oynanıyor (Hız: {_engine.State.CurrentSpeed:F1}) — P: Duraklat | R: Yeni Oyun",
            GameStatus.Paused => "Oyun duraklatıldı — Devam etmek için P tuşuna basın.",
            GameStatus.GameOver => $"Oyun Bitti! Skor: {_engine.State.Score} — Yeniden başlamak için R veya Yeni Oyun.",
            _ => string.Empty
        };
    }
}
