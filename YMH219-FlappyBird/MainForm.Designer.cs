#nullable enable
using System.Drawing;
using System.Windows.Forms;
using YMH219_FlappyBird.Controls;
using YMH219_FlappyBird.UI;

namespace YMH219_FlappyBird;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private StudioHeaderBar headerBar = null!;
    private StudioFooterBar footerBar = null!;
    private Panel pnlWorkspace = null!;
    private Panel pnlHudStrip = null!;
    private StudioStatTile tileSkor = null!;
    private StudioStatTile tileEnYuksek = null!;
    private StudioStatTile tileSeviye = null!;
    private StudioStatTile tileHiz = null!;
    private StudioCard cardControls = null!;
    private Label lblZorluk = null!;
    private ComboBox cmbZorluk = null!;
    private CheckBox chkSes = null!;
    private StudioButton btnYeniOyun = null!;
    private StudioButton btnDuraklat = null!;
    private StudioCard cardCanvas = null!;
    private GameCanvas canvasOyun = null!;
    private System.Windows.Forms.Timer gameTimer = null!;

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        headerBar = new StudioHeaderBar();
        footerBar = new StudioFooterBar();
        pnlWorkspace = new Panel();
        pnlHudStrip = new Panel();
        tileSkor = new StudioStatTile();
        tileEnYuksek = new StudioStatTile();
        tileSeviye = new StudioStatTile();
        tileHiz = new StudioStatTile();
        cardControls = new StudioCard();
        lblZorluk = new Label();
        cmbZorluk = new ComboBox();
        chkSes = new CheckBox();
        btnYeniOyun = new StudioButton();
        btnDuraklat = new StudioButton();
        cardCanvas = new StudioCard();
        canvasOyun = new GameCanvas();
        gameTimer = new System.Windows.Forms.Timer(components);

        pnlWorkspace.SuspendLayout();
        pnlHudStrip.SuspendLayout();
        cardControls.SuspendLayout();
        cardCanvas.SuspendLayout();
        SuspendLayout();

        // Hero Header
        headerBar.IconKind = StudioIconKind.Game;
        headerBar.IconAccent = StudioTheme.Emerald;
        headerBar.Title = "Flappy Bird Arcade";
        headerBar.Subtitle = "60 FPS Fizik Motoru, Paralaks Sahne ve Kalıcı Skor Sistemi";
        headerBar.BadgeText = "Hazır";

        // Workspace
        pnlWorkspace.Dock = DockStyle.Fill;
        pnlWorkspace.BackColor = StudioTheme.AppCanvas;
        pnlWorkspace.Padding = new Padding(18, 14, 18, 14);
        pnlWorkspace.Controls.Add(cardCanvas);
        pnlWorkspace.Controls.Add(pnlHudStrip);

        // HUD Strip (4 KPI tiles + Controls Card)
        pnlHudStrip.Dock = DockStyle.Top;
        pnlHudStrip.BackColor = StudioTheme.AppCanvas;
        pnlHudStrip.Height = 80;
        pnlHudStrip.Padding = new Padding(0, 0, 0, 12);
        pnlHudStrip.Controls.AddRange(new Control[]
        {
            tileSkor, tileEnYuksek, tileSeviye, tileHiz, cardControls
        });
        pnlHudStrip.Resize += (_, _) =>
        {
            int w = pnlHudStrip.ClientSize.Width;
            int controlsW = Math.Min(w - 360, btnDuraklat.Right + 14);
            cardControls.Left = w - controlsW;
            cardControls.Width = controlsW;
            int tilesArea = Math.Max(320, cardControls.Left - 12);
            int tileW = (tilesArea - 30) / 4;
            tileSkor.Width = tileW;
            tileEnYuksek.Left = tileW + 10;
            tileEnYuksek.Width = tileW;
            tileSeviye.Left = (tileW + 10) * 2;
            tileSeviye.Width = tileW;
            tileHiz.Left = (tileW + 10) * 3;
            tileHiz.Width = tilesArea - tileHiz.Left;
        };

        tileSkor.Location = new Point(0, 0);
        tileSkor.Size = new Size(118, 68);
        tileSkor.AccentColor = StudioTheme.Amber;
        tileSkor.Caption = "Skor";
        tileSkor.ValueText = "0";

        tileEnYuksek.Location = new Point(128, 0);
        tileEnYuksek.Size = new Size(118, 68);
        tileEnYuksek.AccentColor = StudioTheme.Emerald;
        tileEnYuksek.Caption = "En Yüksek";
        tileEnYuksek.ValueText = "0";

        tileSeviye.Location = new Point(256, 0);
        tileSeviye.Size = new Size(118, 68);
        tileSeviye.AccentColor = StudioTheme.RoyalBlue;
        tileSeviye.Caption = "Seviye";
        tileSeviye.ValueText = "1";

        tileHiz.Location = new Point(384, 0);
        tileHiz.Size = new Size(118, 68);
        tileHiz.AccentColor = StudioTheme.Violet;
        tileHiz.Caption = "Hız";
        tileHiz.ValueText = "3.8";

        cardControls.Location = new Point(512, 0);
        cardControls.Size = new Size(468, 68);
        cardControls.Padding = new Padding(12);
        cardControls.Controls.AddRange(new Control[]
        {
            lblZorluk, cmbZorluk, chkSes, btnYeniOyun, btnDuraklat
        });

        lblZorluk.Location = new Point(12, 22);
        lblZorluk.Size = new Size(50, 22);
        lblZorluk.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblZorluk.ForeColor = StudioTheme.TextSecondary;
        lblZorluk.Text = "Zorluk";

        cmbZorluk.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbZorluk.Location = new Point(66, 19);
        cmbZorluk.Size = new Size(88, 28);
        cmbZorluk.Font = new Font("Segoe UI", 9.5F);
        cmbZorluk.TabStop = false;
        cmbZorluk.Items.AddRange(new object[] { "Kolay", "Orta", "Zor" });
        cmbZorluk.SelectedIndex = 1;
        cmbZorluk.SelectedIndexChanged += CmbZorluk_SelectedIndexChanged;

        chkSes.Location = new Point(164, 21);
        chkSes.Size = new Size(54, 24);
        chkSes.Font = new Font("Segoe UI", 9.5F);
        chkSes.ForeColor = StudioTheme.TextPrimary;
        chkSes.Checked = true;
        chkSes.TabStop = false;
        chkSes.Text = "Ses";
        chkSes.CheckedChanged += (_, _) => _engine.SoundEnabled = chkSes.Checked;

        btnYeniOyun.Variant = StudioButtonVariant.Primary;
        btnYeniOyun.Glyph = StudioGlyph.Play;
        btnYeniOyun.Location = new Point(226, 14);
        btnYeniOyun.Size = new Size(118, 38);
        btnYeniOyun.TabStop = false;
        btnYeniOyun.Text = "Yeni Oyun";
        btnYeniOyun.Click += BtnYeniOyun_Click;

        btnDuraklat.Variant = StudioButtonVariant.Secondary;
        btnDuraklat.Glyph = StudioGlyph.Pause;
        btnDuraklat.Location = new Point(352, 14);
        btnDuraklat.Size = new Size(104, 38);
        btnDuraklat.TabStop = false;
        btnDuraklat.Text = "Duraklat";
        btnDuraklat.Click += BtnDuraklat_Click;

        // Canvas Card
        cardCanvas.Dock = DockStyle.Fill;
        cardCanvas.Padding = new Padding(10);
        cardCanvas.Controls.Add(canvasOyun);

        canvasOyun.Dock = DockStyle.Fill;
        canvasOyun.Paint += CanvasOyun_Paint;
        canvasOyun.Resize += CanvasOyun_Resize;
        canvasOyun.MouseDown += CanvasOyun_MouseDown;

        // Timer (~60 FPS)
        gameTimer.Interval = 16;
        gameTimer.Tick += GameTimer_Tick;

        // MainForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = StudioTheme.AppCanvas;
        ClientSize = new Size(1020, 680);
        MinimumSize = new Size(880, 560);
        KeyPreview = true;
        Controls.Add(pnlWorkspace);
        Controls.Add(footerBar);
        Controls.Add(headerBar);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH 219 — Flappy Bird Arcade";
        Load += MainForm_Load;
        KeyDown += MainForm_KeyDown;
        PreviewKeyDown += MainForm_PreviewKeyDown;

        pnlWorkspace.ResumeLayout(false);
        pnlHudStrip.ResumeLayout(false);
        cardControls.ResumeLayout(false);
        cardCanvas.ResumeLayout(false);
        ResumeLayout(false);
    }
}
