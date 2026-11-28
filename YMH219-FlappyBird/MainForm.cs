using System;
using System.Windows.Forms;
using YMH219_FlappyBird.Models;
using YMH219_FlappyBird.Services;
using YMH219_FlappyBird.UI;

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
            UpdateHud();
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
        tileSkor.UpdateMetric("Skor", _engine.State.Score.ToString());
        tileEnYuksek.UpdateMetric("En Yüksek", _engine.State.HighScore.ToString());
        tileSeviye.UpdateMetric("Seviye", _engine.State.Level.ToString());
        tileHiz.UpdateMetric("Hız", $"{_engine.State.CurrentSpeed:F1}x");

        btnDuraklat.Text = _engine.State.Status == GameStatus.Paused ? "Devam Et" : "Duraklat";
        btnDuraklat.Glyph = _engine.State.Status == GameStatus.Paused ? StudioGlyph.Play : StudioGlyph.Pause;

        switch (_engine.State.Status)
        {
            case GameStatus.Ready:
                headerBar.SetBadge("Hazır", StudioTheme.RoyalBlueSoft, StudioTheme.RoyalBlueHover, StudioTheme.RoyalBlue);
                footerBar.SetStatus("Zıplamak için Boşluk, Yukarı Ok veya fare tıklaması kullanın.", "P: Duraklat | R: Yeni Oyun", StudioTheme.RoyalBlue);
                break;
            case GameStatus.Playing:
                headerBar.SetBadge("Oynanıyor", StudioTheme.EmeraldSoft, StudioTheme.EmeraldHover, StudioTheme.Emerald);
                footerBar.SetStatus($"Aktif oyun — Zorluk: {_engine.State.Difficulty}", $"Hız: {_engine.State.CurrentSpeed:F1}x | Seviye {_engine.State.Level}", StudioTheme.Emerald);
                break;
            case GameStatus.Paused:
                headerBar.SetBadge("Duraklatıldı", StudioTheme.AmberSoft, StudioTheme.Amber, StudioTheme.Amber);
                footerBar.SetStatus("Oyun duraklatıldı.", "Devam etmek için P tuşuna basın", StudioTheme.Amber);
                break;
            case GameStatus.GameOver:
                headerBar.SetBadge("Oyun Bitti", StudioTheme.RoseSoft, StudioTheme.RoseHover, StudioTheme.Rose);
                footerBar.SetStatus($"Oyun Bitti! Skor: {_engine.State.Score} | En Yüksek: {_engine.State.HighScore}", "Tekrar başlamak için Boşluk veya R", StudioTheme.Rose);
                break;
        }
    }
}
