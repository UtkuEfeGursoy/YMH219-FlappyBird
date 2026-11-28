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
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private Panel pnlUstBar = null!;
    private Panel pnlTopBorder = null!;
    private AppleStatusBadge badgeSkor = null!;
    private AppleStatusBadge badgeEnYuksek = null!;
    private AppleStatusBadge badgeSeviye = null!;
    private Label lblZorluk = null!;
    private ComboBox cmbZorluk = null!;
    private CheckBox chkSes = null!;
    private AppleButton btnYeniOyun = null!;
    private AppleButton btnDuraklat = null!;
    private GameCanvas canvasOyun = null!;
    private StatusStrip statusStrip1 = null!;
    private ToolStripStatusLabel lblDurum = null!;
    private System.Windows.Forms.Timer gameTimer = null!;

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        pnlUstBar = new Panel();
        pnlTopBorder = new Panel();
        badgeSkor = new AppleStatusBadge();
        badgeEnYuksek = new AppleStatusBadge();
        badgeSeviye = new AppleStatusBadge();
        lblZorluk = new Label();
        cmbZorluk = new ComboBox();
        chkSes = new CheckBox();
        btnYeniOyun = new AppleButton();
        btnDuraklat = new AppleButton();
        canvasOyun = new GameCanvas();
        statusStrip1 = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        gameTimer = new System.Windows.Forms.Timer(components);

        pnlUstBar.SuspendLayout();
        statusStrip1.SuspendLayout();
        SuspendLayout();

        // macOS Translucent-feel Toolbar
        pnlUstBar.BackColor = AppleTheme.WindowBackground;
        pnlUstBar.Dock = DockStyle.Top;
        pnlUstBar.Size = new Size(920, 60);
        pnlUstBar.Padding = new Padding(14, 12, 14, 12);
        pnlUstBar.Controls.AddRange(new Control[]
        {
            badgeSkor, badgeEnYuksek, badgeSeviye, lblZorluk, cmbZorluk, chkSes, btnDuraklat, btnYeniOyun
        });

        badgeSkor.Location = new Point(14, 15);
        badgeSkor.Size = new Size(100, 30);
        badgeSkor.BadgeBackColor = AppleTheme.SystemOrangeBg;
        badgeSkor.DotColor = AppleTheme.SystemOrangeDot;
        badgeSkor.BadgeTextColor = AppleTheme.SystemOrange;
        badgeSkor.Text = "Skor: 0";

        badgeEnYuksek.Location = new Point(124, 15);
        badgeEnYuksek.Size = new Size(138, 30);
        badgeEnYuksek.BadgeBackColor = AppleTheme.SystemGreenBg;
        badgeEnYuksek.DotColor = AppleTheme.SystemGreenDot;
        badgeEnYuksek.BadgeTextColor = AppleTheme.SystemGreen;
        badgeEnYuksek.Text = "En Yüksek: 0";

        badgeSeviye.Location = new Point(272, 15);
        badgeSeviye.Size = new Size(106, 30);
        badgeSeviye.BadgeBackColor = AppleTheme.SystemBlueBg;
        badgeSeviye.DotColor = AppleTheme.SystemBlue;
        badgeSeviye.BadgeTextColor = AppleTheme.SystemBlueHover;
        badgeSeviye.Text = "Seviye: 1";

        lblZorluk.ForeColor = AppleTheme.TextSecondary;
        lblZorluk.Font = new Font("Segoe UI", 9.5F);
        lblZorluk.Location = new Point(392, 19);
        lblZorluk.Size = new Size(52, 22);
        lblZorluk.Text = "Zorluk:";

        cmbZorluk.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbZorluk.Font = new Font("Segoe UI", 9.5F);
        cmbZorluk.BackColor = AppleTheme.CardBackground;
        cmbZorluk.ForeColor = AppleTheme.TextPrimary;
        cmbZorluk.Location = new Point(446, 16);
        cmbZorluk.Size = new Size(96, 26);
        cmbZorluk.TabStop = false;
        cmbZorluk.Items.AddRange(new object[] { "Kolay", "Orta", "Zor" });
        cmbZorluk.SelectedIndex = 1;
        cmbZorluk.SelectedIndexChanged += CmbZorluk_SelectedIndexChanged;

        chkSes.ForeColor = AppleTheme.TextPrimary;
        chkSes.Font = new Font("Segoe UI", 9.5F);
        chkSes.Location = new Point(554, 18);
        chkSes.Size = new Size(60, 24);
        chkSes.Checked = true;
        chkSes.TabStop = false;
        chkSes.Text = "Ses";
        chkSes.CheckedChanged += (_, _) => _engine.SoundEnabled = chkSes.Checked;

        btnYeniOyun.Variant = AppleButtonVariant.Primary;
        btnYeniOyun.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnYeniOyun.Location = new Point(662, 12);
        btnYeniOyun.Size = new Size(126, 36);
        btnYeniOyun.TabStop = false;
        btnYeniOyun.Text = "Yeni Oyun (R)";
        btnYeniOyun.Click += BtnYeniOyun_Click;

        btnDuraklat.Variant = AppleButtonVariant.Secondary;
        btnDuraklat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnDuraklat.Location = new Point(798, 12);
        btnDuraklat.Size = new Size(108, 36);
        btnDuraklat.TabStop = false;
        btnDuraklat.Text = "Duraklat (P)";
        btnDuraklat.Click += BtnDuraklat_Click;

        pnlTopBorder.Dock = DockStyle.Top;
        pnlTopBorder.Height = 1;
        pnlTopBorder.BackColor = AppleTheme.HairlineBorder;

        // Game Canvas
        canvasOyun.Dock = DockStyle.Fill;
        canvasOyun.Paint += CanvasOyun_Paint;
        canvasOyun.Resize += CanvasOyun_Resize;
        canvasOyun.MouseDown += CanvasOyun_MouseDown;

        // StatusStrip
        statusStrip1.BackColor = AppleTheme.WindowBackground;
        statusStrip1.ForeColor = AppleTheme.TextSecondary;
        statusStrip1.Items.Add(lblDurum);
        lblDurum.Spring = true;
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        lblDurum.Text = "Kontroller: Boşluk / Yukarı Ok / Tıklama = Zıpla | P = Duraklat | R = Yeni Oyun";

        // Timer (~60 FPS)
        gameTimer.Interval = 16;
        gameTimer.Tick += GameTimer_Tick;

        // MainForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = AppleTheme.WindowBackground;
        ClientSize = new Size(920, 580);
        MinimumSize = new Size(800, 500);
        KeyPreview = true;
        Controls.Add(canvasOyun);
        Controls.Add(pnlTopBorder);
        Controls.Add(pnlUstBar);
        Controls.Add(statusStrip1);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH 219 — Flappy Bird (Apple HIG Mimarisi)";
        Load += MainForm_Load;
        KeyDown += MainForm_KeyDown;
        PreviewKeyDown += MainForm_PreviewKeyDown;

        pnlUstBar.ResumeLayout(false);
        statusStrip1.ResumeLayout(false);
        statusStrip1.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
