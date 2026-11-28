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
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private Panel pnlUstBar = null!;
    private Label lblSkor = null!;
    private Label lblEnYuksek = null!;
    private Label lblSeviye = null!;
    private Label lblZorluk = null!;
    private ComboBox cmbZorluk = null!;
    private CheckBox chkSes = null!;
    private Button btnYeniOyun = null!;
    private Button btnDuraklat = null!;
    private GameCanvas canvasOyun = null!;
    private StatusStrip statusStrip1 = null!;
    private ToolStripStatusLabel lblDurum = null!;
    private System.Windows.Forms.Timer gameTimer = null!;

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        pnlUstBar = new Panel();
        lblSkor = new Label();
        lblEnYuksek = new Label();
        lblSeviye = new Label();
        lblZorluk = new Label();
        cmbZorluk = new ComboBox();
        chkSes = new CheckBox();
        btnYeniOyun = new Button();
        btnDuraklat = new Button();
        canvasOyun = new GameCanvas();
        statusStrip1 = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        gameTimer = new System.Windows.Forms.Timer(components);

        pnlUstBar.SuspendLayout();
        statusStrip1.SuspendLayout();
        SuspendLayout();

        // Top HUD Bar
        pnlUstBar.BackColor = Color.FromArgb(15, 23, 42);
        pnlUstBar.Dock = DockStyle.Top;
        pnlUstBar.Size = new Size(880, 56);
        pnlUstBar.Padding = new Padding(12, 10, 12, 10);
        pnlUstBar.Controls.AddRange(new Control[]
        {
            lblSkor, lblEnYuksek, lblSeviye, lblZorluk, cmbZorluk, chkSes, btnDuraklat, btnYeniOyun
        });

        lblSkor.ForeColor = Color.FromArgb(250, 204, 21);
        lblSkor.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblSkor.Location = new Point(12, 16);
        lblSkor.Size = new Size(95, 24);
        lblSkor.Text = "Skor: 0";

        lblEnYuksek.ForeColor = Color.FromArgb(148, 163, 184);
        lblEnYuksek.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblEnYuksek.Location = new Point(112, 17);
        lblEnYuksek.Size = new Size(135, 24);
        lblEnYuksek.Text = "En Yüksek: 0";

        lblSeviye.ForeColor = Color.FromArgb(56, 189, 248);
        lblSeviye.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblSeviye.Location = new Point(250, 17);
        lblSeviye.Size = new Size(95, 24);
        lblSeviye.Text = "Seviye: 1";

        lblZorluk.ForeColor = Color.White;
        lblZorluk.Font = new Font("Segoe UI", 9.5F);
        lblZorluk.Location = new Point(350, 18);
        lblZorluk.Size = new Size(55, 22);
        lblZorluk.Text = "Zorluk:";

        cmbZorluk.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbZorluk.Font = new Font("Segoe UI", 9.5F);
        cmbZorluk.Location = new Point(408, 14);
        cmbZorluk.Size = new Size(95, 25);
        cmbZorluk.Items.AddRange(new object[] { "Kolay", "Orta", "Zor" });
        cmbZorluk.SelectedIndex = 1;
        cmbZorluk.SelectedIndexChanged += CmbZorluk_SelectedIndexChanged;

        chkSes.ForeColor = Color.White;
        chkSes.Font = new Font("Segoe UI", 9.5F);
        chkSes.Location = new Point(515, 17);
        chkSes.Size = new Size(60, 24);
        chkSes.Checked = true;
        chkSes.Text = "Ses";
        chkSes.CheckedChanged += (_, _) => _engine.SoundEnabled = chkSes.Checked;

        btnYeniOyun.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnYeniOyun.BackColor = Color.FromArgb(34, 197, 94);
        btnYeniOyun.FlatStyle = FlatStyle.Flat;
        btnYeniOyun.FlatAppearance.BorderSize = 0;
        btnYeniOyun.ForeColor = Color.White;
        btnYeniOyun.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnYeniOyun.Location = new Point(628, 11);
        btnYeniOyun.Size = new Size(125, 34);
        btnYeniOyun.TabStop = false;
        btnYeniOyun.Text = "Yeni Oyun (R)";
        btnYeniOyun.Click += BtnYeniOyun_Click;

        btnDuraklat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnDuraklat.BackColor = Color.FromArgb(59, 130, 246);
        btnDuraklat.FlatStyle = FlatStyle.Flat;
        btnDuraklat.FlatAppearance.BorderSize = 0;
        btnDuraklat.ForeColor = Color.White;
        btnDuraklat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnDuraklat.Location = new Point(761, 11);
        btnDuraklat.Size = new Size(105, 34);
        btnDuraklat.TabStop = false;
        btnDuraklat.Text = "Duraklat (P)";
        btnDuraklat.Click += BtnDuraklat_Click;

        // Game Canvas
        canvasOyun.Dock = DockStyle.Fill;
        canvasOyun.Paint += CanvasOyun_Paint;
        canvasOyun.Resize += CanvasOyun_Resize;
        canvasOyun.MouseDown += CanvasOyun_MouseDown;

        // StatusStrip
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
        ClientSize = new Size(880, 560);
        MinimumSize = new Size(760, 480);
        KeyPreview = true;
        Controls.Add(canvasOyun);
        Controls.Add(pnlUstBar);
        Controls.Add(statusStrip1);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH 219 - Flappy Bird (Windows Forms + OOP)";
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
