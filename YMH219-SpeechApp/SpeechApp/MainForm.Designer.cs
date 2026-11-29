namespace SpeechApp;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblActivity = new Label();
        tblMain = new TableLayoutPanel();
        grpSpeech = new GroupBox();
        tblSpeech = new TableLayoutPanel();
        lblVoice = new Label();
        cmbVoice = new ComboBox();
        txtSpeech = new RichTextBox();
        lblRate = new Label();
        trkRate = new TrackBar();
        lblVolume = new Label();
        trkVolume = new TrackBar();
        tblSpeechButtons = new TableLayoutPanel();
        btnSpeak = new Button();
        btnSpeechPause = new Button();
        btnSpeechStop = new Button();
        btnSpeechClear = new Button();
        grpListen = new GroupBox();
        tblListen = new TableLayoutPanel();
        lblMicrophone = new Label();
        cmbMicrophone = new ComboBox();
        btnRefresh = new Button();
        prgLevel = new ProgressBar();
        lblLevel = new Label();
        lblPartialTitle = new Label();
        lblPartial = new Label();
        txtTranscript = new RichTextBox();
        lstEntries = new ListView();
        colTime = new ColumnHeader();
        colText = new ColumnHeader();
        tblListenButtons = new TableLayoutPanel();
        btnListen = new Button();
        btnListenPause = new Button();
        btnListenStop = new Button();
        btnTranscriptClear = new Button();
        tblTranscriptButtons = new TableLayoutPanel();
        btnSave = new Button();
        btnTransfer = new Button();
        lblInfo = new Label();
        tblMain.SuspendLayout();
        grpSpeech.SuspendLayout();
        tblSpeech.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)trkRate).BeginInit();
        ((System.ComponentModel.ISupportInitialize)trkVolume).BeginInit();
        tblSpeechButtons.SuspendLayout();
        grpListen.SuspendLayout();
        tblListen.SuspendLayout();
        tblListenButtons.SuspendLayout();
        tblTranscriptButtons.SuspendLayout();
        SuspendLayout();
        //
        // lblActivity
        //
        lblActivity.BackColor = Color.FromArgb(40, 120, 70);
        lblActivity.Dock = DockStyle.Top;
        lblActivity.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
        lblActivity.ForeColor = Color.White;
        lblActivity.Location = new Point(0, 0);
        lblActivity.Name = "lblActivity";
        lblActivity.Size = new Size(1064, 48);
        lblActivity.TabIndex = 0;
        lblActivity.Text = "Aktif işlem:  Hazır";
        lblActivity.TextAlign = ContentAlignment.MiddleCenter;
        //
        // tblMain
        //
        tblMain.ColumnCount = 2;
        tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
        tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
        tblMain.Controls.Add(grpSpeech, 0, 0);
        tblMain.Controls.Add(grpListen, 1, 0);
        tblMain.Dock = DockStyle.Fill;
        tblMain.Location = new Point(0, 48);
        tblMain.Name = "tblMain";
        tblMain.Padding = new Padding(10);
        tblMain.RowCount = 1;
        tblMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblMain.Size = new Size(1064, 563);
        tblMain.TabIndex = 1;
        //
        // grpSpeech
        //
        grpSpeech.Controls.Add(tblSpeech);
        grpSpeech.Dock = DockStyle.Fill;
        grpSpeech.Name = "grpSpeech";
        grpSpeech.Padding = new Padding(10);
        grpSpeech.TabIndex = 0;
        grpSpeech.TabStop = false;
        grpSpeech.Text = "Text-to-Speech (Metni Oku)";
        //
        // tblSpeech
        //
        tblSpeech.ColumnCount = 2;
        tblSpeech.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
        tblSpeech.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblSpeech.Controls.Add(lblVoice, 0, 0);
        tblSpeech.Controls.Add(cmbVoice, 1, 0);
        tblSpeech.Controls.Add(lblRate, 0, 1);
        tblSpeech.Controls.Add(trkRate, 1, 1);
        tblSpeech.Controls.Add(lblVolume, 0, 2);
        tblSpeech.Controls.Add(trkVolume, 1, 2);
        tblSpeech.Controls.Add(txtSpeech, 0, 3);
        tblSpeech.Controls.Add(tblSpeechButtons, 0, 4);
        tblSpeech.SetColumnSpan(txtSpeech, 2);
        tblSpeech.SetColumnSpan(tblSpeechButtons, 2);
        tblSpeech.Dock = DockStyle.Fill;
        tblSpeech.Name = "tblSpeech";
        tblSpeech.RowCount = 5;
        tblSpeech.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tblSpeech.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        tblSpeech.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        tblSpeech.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblSpeech.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        tblSpeech.TabIndex = 0;
        //
        // lblVoice
        //
        lblVoice.Dock = DockStyle.Fill;
        lblVoice.Name = "lblVoice";
        lblVoice.Text = "Konuşmacı:";
        lblVoice.TextAlign = ContentAlignment.MiddleLeft;
        //
        // cmbVoice
        //
        cmbVoice.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbVoice.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbVoice.Name = "cmbVoice";
        cmbVoice.TabIndex = 0;
        //
        // lblRate
        //
        lblRate.Dock = DockStyle.Fill;
        lblRate.Name = "lblRate";
        lblRate.Text = "Hız: 0";
        lblRate.TextAlign = ContentAlignment.MiddleLeft;
        //
        // trkRate
        //
        trkRate.AutoSize = false;
        trkRate.Dock = DockStyle.Fill;
        trkRate.Maximum = 10;
        trkRate.Minimum = -10;
        trkRate.Name = "trkRate";
        trkRate.TabIndex = 1;
        trkRate.TickFrequency = 2;
        trkRate.ValueChanged += TrkRate_ValueChanged;
        //
        // lblVolume
        //
        lblVolume.Dock = DockStyle.Fill;
        lblVolume.Name = "lblVolume";
        lblVolume.Text = "Ses: %100";
        lblVolume.TextAlign = ContentAlignment.MiddleLeft;
        //
        // trkVolume
        //
        trkVolume.AutoSize = false;
        trkVolume.Dock = DockStyle.Fill;
        trkVolume.Maximum = 100;
        trkVolume.Name = "trkVolume";
        trkVolume.TabIndex = 2;
        trkVolume.TickFrequency = 10;
        trkVolume.Value = 100;
        trkVolume.ValueChanged += TrkVolume_ValueChanged;
        //
        // txtSpeech
        //
        txtSpeech.Dock = DockStyle.Fill;
        txtSpeech.Name = "txtSpeech";
        txtSpeech.TabIndex = 3;
        txtSpeech.Text = "Merhaba! Bu uygulama yazdığınız metni sesli olarak okur.";
        //
        // tblSpeechButtons
        //
        tblSpeechButtons.ColumnCount = 4;
        tblSpeechButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tblSpeechButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tblSpeechButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tblSpeechButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tblSpeechButtons.Controls.Add(btnSpeak, 0, 0);
        tblSpeechButtons.Controls.Add(btnSpeechPause, 1, 0);
        tblSpeechButtons.Controls.Add(btnSpeechStop, 2, 0);
        tblSpeechButtons.Controls.Add(btnSpeechClear, 3, 0);
        tblSpeechButtons.Dock = DockStyle.Fill;
        tblSpeechButtons.Margin = new Padding(0);
        tblSpeechButtons.Name = "tblSpeechButtons";
        tblSpeechButtons.RowCount = 1;
        tblSpeechButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblSpeechButtons.TabIndex = 4;
        //
        // btnSpeak
        //
        btnSpeak.Dock = DockStyle.Fill;
        btnSpeak.Name = "btnSpeak";
        btnSpeak.TabIndex = 0;
        btnSpeak.Text = "Başlat";
        btnSpeak.UseVisualStyleBackColor = true;
        btnSpeak.Click += BtnSpeak_Click;
        //
        // btnSpeechPause
        //
        btnSpeechPause.Dock = DockStyle.Fill;
        btnSpeechPause.Name = "btnSpeechPause";
        btnSpeechPause.TabIndex = 1;
        btnSpeechPause.Text = "Duraklat";
        btnSpeechPause.UseVisualStyleBackColor = true;
        btnSpeechPause.Click += BtnSpeechPause_Click;
        //
        // btnSpeechStop
        //
        btnSpeechStop.Dock = DockStyle.Fill;
        btnSpeechStop.Name = "btnSpeechStop";
        btnSpeechStop.TabIndex = 2;
        btnSpeechStop.Text = "Durdur";
        btnSpeechStop.UseVisualStyleBackColor = true;
        btnSpeechStop.Click += BtnSpeechStop_Click;
        //
        // btnSpeechClear
        //
        btnSpeechClear.Dock = DockStyle.Fill;
        btnSpeechClear.Name = "btnSpeechClear";
        btnSpeechClear.TabIndex = 3;
        btnSpeechClear.Text = "Temizle";
        btnSpeechClear.UseVisualStyleBackColor = true;
        btnSpeechClear.Click += BtnSpeechClear_Click;
        //
        // grpListen
        //
        grpListen.Controls.Add(tblListen);
        grpListen.Dock = DockStyle.Fill;
        grpListen.Name = "grpListen";
        grpListen.Padding = new Padding(10);
        grpListen.TabIndex = 1;
        grpListen.TabStop = false;
        grpListen.Text = "Speech-to-Text (Konuşmayı Yaz)";
        //
        // tblListen
        //
        tblListen.ColumnCount = 3;
        tblListen.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
        tblListen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblListen.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 84F));
        tblListen.Controls.Add(lblMicrophone, 0, 0);
        tblListen.Controls.Add(cmbMicrophone, 1, 0);
        tblListen.Controls.Add(btnRefresh, 2, 0);
        tblListen.Controls.Add(lblLevel, 0, 1);
        tblListen.Controls.Add(prgLevel, 1, 1);
        tblListen.Controls.Add(lblPartialTitle, 0, 2);
        tblListen.Controls.Add(lblPartial, 1, 2);
        tblListen.Controls.Add(txtTranscript, 0, 3);
        tblListen.Controls.Add(lstEntries, 0, 4);
        tblListen.Controls.Add(tblTranscriptButtons, 0, 5);
        tblListen.Controls.Add(tblListenButtons, 0, 6);
        tblListen.SetColumnSpan(prgLevel, 2);
        tblListen.SetColumnSpan(lblPartial, 2);
        tblListen.SetColumnSpan(txtTranscript, 3);
        tblListen.SetColumnSpan(lstEntries, 3);
        tblListen.SetColumnSpan(tblTranscriptButtons, 3);
        tblListen.SetColumnSpan(tblListenButtons, 3);
        tblListen.Dock = DockStyle.Fill;
        tblListen.Name = "tblListen";
        tblListen.RowCount = 7;
        tblListen.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tblListen.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        tblListen.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        tblListen.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tblListen.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tblListen.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        tblListen.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        tblListen.TabIndex = 0;
        //
        // lblMicrophone
        //
        lblMicrophone.Dock = DockStyle.Fill;
        lblMicrophone.Name = "lblMicrophone";
        lblMicrophone.Text = "Mikrofon:";
        lblMicrophone.TextAlign = ContentAlignment.MiddleLeft;
        //
        // cmbMicrophone
        //
        cmbMicrophone.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbMicrophone.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMicrophone.Name = "cmbMicrophone";
        cmbMicrophone.TabIndex = 0;
        //
        // btnRefresh
        //
        btnRefresh.Dock = DockStyle.Fill;
        btnRefresh.Name = "btnRefresh";
        btnRefresh.TabIndex = 1;
        btnRefresh.Text = "Yenile";
        btnRefresh.UseVisualStyleBackColor = true;
        btnRefresh.Click += BtnRefresh_Click;
        //
        // lblLevel
        //
        lblLevel.Dock = DockStyle.Fill;
        lblLevel.Name = "lblLevel";
        lblLevel.Text = "Ses düzeyi:";
        lblLevel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // prgLevel
        //
        prgLevel.Dock = DockStyle.Fill;
        prgLevel.Margin = new Padding(3, 7, 3, 7);
        prgLevel.Name = "prgLevel";
        //
        // lblPartialTitle
        //
        lblPartialTitle.Dock = DockStyle.Fill;
        lblPartialTitle.Name = "lblPartialTitle";
        lblPartialTitle.Text = "Algılanan:";
        lblPartialTitle.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblPartial
        //
        lblPartial.AutoEllipsis = true;
        lblPartial.Dock = DockStyle.Fill;
        lblPartial.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
        lblPartial.ForeColor = Color.FromArgb(80, 80, 80);
        lblPartial.Name = "lblPartial";
        lblPartial.Text = "…";
        lblPartial.TextAlign = ContentAlignment.MiddleLeft;
        //
        // txtTranscript
        //
        txtTranscript.Dock = DockStyle.Fill;
        txtTranscript.Name = "txtTranscript";
        txtTranscript.TabIndex = 2;
        txtTranscript.Text = "";
        txtTranscript.TextChanged += TxtTranscript_TextChanged;
        //
        // lstEntries
        //
        lstEntries.Columns.AddRange(new ColumnHeader[] { colTime, colText });
        lstEntries.Dock = DockStyle.Fill;
        lstEntries.FullRowSelect = true;
        lstEntries.Name = "lstEntries";
        lstEntries.TabIndex = 3;
        lstEntries.UseCompatibleStateImageBehavior = false;
        lstEntries.View = View.Details;
        lstEntries.Resize += LstEntries_Resize;
        //
        // colTime
        //
        colTime.Text = "Saat";
        colTime.Width = 80;
        //
        // colText
        //
        colText.Text = "Tanınan konuşma";
        colText.Width = 400;
        //
        // tblTranscriptButtons
        //
        tblTranscriptButtons.ColumnCount = 2;
        tblTranscriptButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblTranscriptButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblTranscriptButtons.Controls.Add(btnSave, 0, 0);
        tblTranscriptButtons.Controls.Add(btnTransfer, 1, 0);
        tblTranscriptButtons.Dock = DockStyle.Fill;
        tblTranscriptButtons.Margin = new Padding(0);
        tblTranscriptButtons.Name = "tblTranscriptButtons";
        tblTranscriptButtons.RowCount = 1;
        tblTranscriptButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblTranscriptButtons.TabIndex = 4;
        //
        // btnSave
        //
        btnSave.Dock = DockStyle.Fill;
        btnSave.Name = "btnSave";
        btnSave.TabIndex = 0;
        btnSave.Text = ".txt Olarak Kaydet";
        btnSave.UseVisualStyleBackColor = true;
        btnSave.Click += BtnSave_Click;
        //
        // btnTransfer
        //
        btnTransfer.Dock = DockStyle.Fill;
        btnTransfer.Name = "btnTransfer";
        btnTransfer.TabIndex = 1;
        btnTransfer.Text = "Okuma Alanına Aktar";
        btnTransfer.UseVisualStyleBackColor = true;
        btnTransfer.Click += BtnTransfer_Click;
        //
        // tblListenButtons
        //
        tblListenButtons.ColumnCount = 4;
        tblListenButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tblListenButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tblListenButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tblListenButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tblListenButtons.Controls.Add(btnListen, 0, 0);
        tblListenButtons.Controls.Add(btnListenPause, 1, 0);
        tblListenButtons.Controls.Add(btnListenStop, 2, 0);
        tblListenButtons.Controls.Add(btnTranscriptClear, 3, 0);
        tblListenButtons.Dock = DockStyle.Fill;
        tblListenButtons.Margin = new Padding(0);
        tblListenButtons.Name = "tblListenButtons";
        tblListenButtons.RowCount = 1;
        tblListenButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblListenButtons.TabIndex = 5;
        //
        // btnListen
        //
        btnListen.Dock = DockStyle.Fill;
        btnListen.Name = "btnListen";
        btnListen.TabIndex = 0;
        btnListen.Text = "Başlat";
        btnListen.UseVisualStyleBackColor = true;
        btnListen.Click += BtnListen_Click;
        //
        // btnListenPause
        //
        btnListenPause.Dock = DockStyle.Fill;
        btnListenPause.Name = "btnListenPause";
        btnListenPause.TabIndex = 1;
        btnListenPause.Text = "Duraklat";
        btnListenPause.UseVisualStyleBackColor = true;
        btnListenPause.Click += BtnListenPause_Click;
        //
        // btnListenStop
        //
        btnListenStop.Dock = DockStyle.Fill;
        btnListenStop.Name = "btnListenStop";
        btnListenStop.TabIndex = 2;
        btnListenStop.Text = "Durdur";
        btnListenStop.UseVisualStyleBackColor = true;
        btnListenStop.Click += BtnListenStop_Click;
        //
        // btnTranscriptClear
        //
        btnTranscriptClear.Dock = DockStyle.Fill;
        btnTranscriptClear.Name = "btnTranscriptClear";
        btnTranscriptClear.TabIndex = 3;
        btnTranscriptClear.Text = "Temizle";
        btnTranscriptClear.UseVisualStyleBackColor = true;
        btnTranscriptClear.Click += BtnTranscriptClear_Click;
        //
        // lblInfo
        //
        lblInfo.AutoEllipsis = true;
        lblInfo.BackColor = Color.FromArgb(235, 237, 240);
        lblInfo.Dock = DockStyle.Bottom;
        lblInfo.Location = new Point(0, 611);
        lblInfo.Name = "lblInfo";
        lblInfo.Padding = new Padding(10, 0, 10, 0);
        lblInfo.Size = new Size(1064, 30);
        lblInfo.TabIndex = 2;
        lblInfo.TextAlign = ContentAlignment.MiddleLeft;
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1064, 641);
        Controls.Add(tblMain);
        Controls.Add(lblInfo);
        Controls.Add(lblActivity);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(900, 600);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 SpeechApp - Speech-to-Text / Text-to-Speech";
        FormClosing += MainForm_FormClosing;
        Load += MainForm_Load;
        tblMain.ResumeLayout(false);
        grpSpeech.ResumeLayout(false);
        tblSpeech.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)trkRate).EndInit();
        ((System.ComponentModel.ISupportInitialize)trkVolume).EndInit();
        tblSpeechButtons.ResumeLayout(false);
        grpListen.ResumeLayout(false);
        tblListen.ResumeLayout(false);
        tblListenButtons.ResumeLayout(false);
        tblTranscriptButtons.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Label lblActivity;
    private TableLayoutPanel tblMain;
    private GroupBox grpSpeech;
    private TableLayoutPanel tblSpeech;
    private Label lblVoice;
    private ComboBox cmbVoice;
    private RichTextBox txtSpeech;
    private Label lblRate;
    private TrackBar trkRate;
    private Label lblVolume;
    private TrackBar trkVolume;
    private TableLayoutPanel tblSpeechButtons;
    private Button btnSpeak;
    private Button btnSpeechPause;
    private Button btnSpeechStop;
    private Button btnSpeechClear;
    private GroupBox grpListen;
    private TableLayoutPanel tblListen;
    private Label lblMicrophone;
    private ComboBox cmbMicrophone;
    private Button btnRefresh;
    private ProgressBar prgLevel;
    private Label lblLevel;
    private Label lblPartialTitle;
    private Label lblPartial;
    private RichTextBox txtTranscript;
    private ListView lstEntries;
    private ColumnHeader colTime;
    private ColumnHeader colText;
    private TableLayoutPanel tblListenButtons;
    private Button btnListen;
    private Button btnListenPause;
    private Button btnListenStop;
    private Button btnTranscriptClear;
    private TableLayoutPanel tblTranscriptButtons;
    private Button btnSave;
    private Button btnTransfer;
    private Label lblInfo;
}
