using SpeechApp.Models;
using SpeechApp.Services;
using SpeechApp.Services.Recognition;
using SpeechApp.Services.Synthesis;

namespace SpeechApp;

public partial class MainForm : Form
{
    private static readonly string ModelPath = Path.Combine("SpeechModels", "vosk-model-small-tr-0.3");

    private readonly TextToSpeechService _speech;
    private readonly SpeechRecognitionService _recognition;
    private readonly VoskModelLoader _modelLoader;
    private readonly List<TranscriptEntry> _entries = [];
    private bool _closing;

    public MainForm()
    {
        InitializeComponent();

        _speech = new TextToSpeechService(new OneCoreSpeechProvider(), new SapiSpeechProvider());
        _speech.StateChanged += (_, _) => UpdateInterface();
        _speech.ErrorOccurred += (_, message) => ShowError("Text-to-Speech Hatası", message);

        _modelLoader = new VoskModelLoader(AppContext.BaseDirectory, ModelPath);
        _recognition = new SpeechRecognitionService(() => new VoskSpeechDecoder(_modelLoader.Load(), 16000));
        _recognition.StateChanged += (_, _) => UpdateInterface();
        _recognition.PartialTextChanged += (_, text) => lblPartial.Text = text.Length == 0 ? "…" : text;
        _recognition.TextRecognized += (_, entry) => AddTranscript(entry);
        _recognition.LevelChanged += (_, level) => prgLevel.Value = level;
        _recognition.ErrorOccurred += (_, message) => ShowError("Speech-to-Text Hatası", message);
        _recognition.SilenceDetected += Recognition_SilenceDetected;
    }

    private AppActivity CurrentActivity => (_speech.State, _recognition.State) switch
    {
        (SpeechState.Preparing, _) => AppActivity.PreparingSpeech,
        (SpeechState.Speaking, _) => AppActivity.Speaking,
        (SpeechState.Paused, _) => AppActivity.SpeechPaused,
        (_, RecognitionState.Loading) => AppActivity.LoadingRecognizer,
        (_, RecognitionState.Listening) => AppActivity.Listening,
        (_, RecognitionState.Paused) => AppActivity.ListeningPaused,
        (_, RecognitionState.Stopping) => AppActivity.StoppingRecognizer,
        _ => AppActivity.Ready
    };

    // ---------- Form olayları ----------

    private void MainForm_Load(object sender, EventArgs e)
    {
        LoadVoices();
        LoadMicrophones();
        UpdateSliderLabels();
        UpdateInterface();
    }

    private async void MainForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (_closing)
        {
            return;
        }

        // Kaynaklar sırayla kapatıldıktan sonra form yeniden kapatılır.
        // Model yüklenirken kapatılırsa yüklemenin bitmesi beklenir; aksi hâlde yerel kaynak açık kalır.
        e.Cancel = true;
        _closing = true;
        Enabled = false;

        _speech.Stop();
        while (_recognition.State is RecognitionState.Loading or RecognitionState.Stopping)
        {
            await Task.Delay(50);
        }

        await _recognition.StopAsync();
        _speech.Dispose();
        _recognition.Dispose();
        _modelLoader.Dispose();
        Close();
    }

    // ---------- Text-to-Speech ----------

    private async void BtnSpeak_Click(object sender, EventArgs e)
    {
        if (cmbVoice.SelectedItem is not VoiceOption voice)
        {
            ShowError("Text-to-Speech Hatası",
                "Bilgisayarda kullanılabilir bir ses bulunamadı.\n\n"
                + "Ayarlar > Zaman ve dil > Konuşma bölümünden bir ses paketi ekleyin.");
            return;
        }

        try
        {
            await _speech.SpeakAsync(txtSpeech.Text, voice, trkRate.Value);
        }
        catch (SpeechServiceException ex)
        {
            ShowError("Text-to-Speech", ex.Message);
            txtSpeech.Focus();
        }
    }

    private void BtnSpeechPause_Click(object sender, EventArgs e)
    {
        if (_speech.State == SpeechState.Paused)
        {
            _speech.Resume();
        }
        else
        {
            _speech.Pause();
        }
    }

    private void BtnSpeechStop_Click(object sender, EventArgs e) => _speech.Stop();

    private void BtnSpeechClear_Click(object sender, EventArgs e)
    {
        _speech.Stop();
        txtSpeech.Clear();
        txtSpeech.Focus();
    }

    private void TrkRate_ValueChanged(object sender, EventArgs e) => UpdateSliderLabels();

    private void TrkVolume_ValueChanged(object sender, EventArgs e)
    {
        _speech.Volume = trkVolume.Value / 100f;
        UpdateSliderLabels();
    }

    // ---------- Speech-to-Text ----------

    private async void BtnListen_Click(object sender, EventArgs e)
    {
        if (cmbMicrophone.SelectedItem is not MicrophoneDevice microphone)
        {
            ShowError("Mikrofon Bulunamadı",
                "Bilgisayara bağlı bir mikrofon bulunamadı.\n\n"
                + "Mikrofonu bağlayıp \"Yenile\" butonuna basın.");
            return;
        }

        try
        {
            await _recognition.StartAsync(microphone);
            lblInfo.Text = "Konuşmaya başlayabilirsiniz.";
            btnListenStop.Select();
        }
        catch (SpeechServiceException ex)
        {
            ShowError("Speech-to-Text Hatası", ex.Message);
        }
    }

    private void BtnListenPause_Click(object sender, EventArgs e)
    {
        if (_recognition.State == RecognitionState.Paused)
        {
            _recognition.Resume();
        }
        else
        {
            _recognition.Pause();
        }
    }

    private async void BtnListenStop_Click(object sender, EventArgs e) => await _recognition.StopAsync();

    private void BtnTranscriptClear_Click(object sender, EventArgs e)
    {
        _entries.Clear();
        lstEntries.Items.Clear();
        txtTranscript.Clear();
        lblPartial.Text = "…";
        UpdateInterface();
    }

    private void BtnSave_Click(object sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Tanınan metni kaydet",
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = $"konusma_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            TranscriptFileWriter.Save(dialog.FileName, txtTranscript.Text, _entries);
            lblInfo.Text = "Kaydedildi: " + dialog.FileName;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ShowError("Kaydetme Hatası", "Dosya kaydedilemedi.\n\nAyrıntı: " + ex.Message);
        }
    }

    private void BtnTransfer_Click(object sender, EventArgs e)
    {
        txtSpeech.Text = txtTranscript.Text.Trim();
        lblInfo.Text = "Tanınan metin, Text-to-Speech bölümüne aktarıldı.";
    }

    private void BtnRefresh_Click(object sender, EventArgs e) => LoadMicrophones();

    private void TxtTranscript_TextChanged(object sender, EventArgs e) => UpdateInterface();

    private void LstEntries_Resize(object sender, EventArgs e) =>
        colText.Width = Math.Max(100, lstEntries.ClientSize.Width - colTime.Width);

    private void Recognition_SilenceDetected(object? sender, EventArgs e) =>
        lblInfo.Text = "Uyarı: Mikrofondan ses algılanmıyor. Bağlantıyı, sessiz (mute) ayarını ve Windows mikrofon iznini kontrol edin.";

    // ---------- Yardımcı metotlar ----------

    private void LoadVoices()
    {
        cmbVoice.Items.Clear();
        foreach (VoiceOption voice in _speech.GetVoices())
        {
            cmbVoice.Items.Add(voice);
        }

        if (cmbVoice.Items.Count > 0)
        {
            cmbVoice.SelectedIndex = 0;
        }
        else
        {
            lblInfo.Text = "Uyarı: Yüklü bir seslendirme sesi bulunamadı.";
        }
    }

    private void LoadMicrophones()
    {
        cmbMicrophone.Items.Clear();
        try
        {
            foreach (MicrophoneDevice device in SpeechRecognitionService.GetMicrophones())
            {
                cmbMicrophone.Items.Add(device);
            }
        }
        catch (Exception ex)
        {
            ShowError("Mikrofon Hatası", "Mikrofon listesi alınamadı.\n\nAyrıntı: " + ex.Message);
        }

        if (cmbMicrophone.Items.Count > 0)
        {
            cmbMicrophone.SelectedIndex = 0;
            lblInfo.Text = $"{cmbMicrophone.Items.Count} ses giriş aygıtı bulundu.";
        }
        else
        {
            lblInfo.Text = "Uyarı: Bağlı bir mikrofon bulunamadı.";
        }
    }

    private void AddTranscript(TranscriptEntry entry)
    {
        _entries.Add(entry);
        lblInfo.Text = $"{_entries.Count} konuşma tanındı.";
        lstEntries.Items.Add(new ListViewItem([entry.Time.ToString("HH:mm:ss"), entry.Text]));
        lstEntries.Items[^1].EnsureVisible();

        txtTranscript.AppendText(entry.Text + Environment.NewLine);
        txtTranscript.ScrollToCaret();
    }

    private void UpdateSliderLabels()
    {
        lblRate.Text = $"Hız: {trkRate.Value:+0;-0;0}";
        lblVolume.Text = $"Ses: %{trkVolume.Value}";
    }

    /// <summary>Aktif işlem göstergesini ve butonların kullanılabilirliğini günceller.</summary>
    private void UpdateInterface()
    {
        AppActivity activity = CurrentActivity;
        Control? focused = ActiveControl;
        ShowActivity(activity);

        bool ready = activity == AppActivity.Ready;
        bool speechRunning = activity is AppActivity.Speaking or AppActivity.SpeechPaused;
        bool listening = activity is AppActivity.Listening or AppActivity.ListeningPaused;

        // Hoparlörden çıkan sesin mikrofondan tanınmaması için iki işlem aynı anda çalışmaz.
        btnSpeak.Enabled = ready;
        btnSpeechPause.Enabled = speechRunning;
        btnSpeechPause.Text = activity == AppActivity.SpeechPaused ? "Devam Et" : "Duraklat";
        btnSpeechStop.Enabled = speechRunning || activity == AppActivity.PreparingSpeech;
        cmbVoice.Enabled = ready;
        trkRate.Enabled = ready;

        btnListen.Enabled = ready;
        btnListenPause.Enabled = listening;
        btnListenPause.Text = activity == AppActivity.ListeningPaused ? "Devam Et" : "Duraklat";
        btnListenStop.Enabled = listening;
        cmbMicrophone.Enabled = ready;
        btnRefresh.Enabled = ready;

        bool hasTranscript = !string.IsNullOrWhiteSpace(txtTranscript.Text);
        btnSave.Enabled = hasTranscript;
        btnTransfer.Enabled = hasTranscript && ready;

        RestoreFocus(focused, activity);
    }

    /// <summary>
    /// Pasifleşen butonun odağı kendiliğinden "Temizle" butonuna geçip
    /// yanlışlıkla metnin silinmesine yol açmasın diye odağı uygun butona taşır.
    /// </summary>
    private void RestoreFocus(Control? focused, AppActivity activity)
    {
        bool isActionButton = focused == btnSpeak || focused == btnSpeechPause || focused == btnSpeechStop
            || focused == btnListen || focused == btnListenPause || focused == btnListenStop;
        if (!isActionButton || focused!.Enabled)
        {
            return;
        }

        bool inSpeechGroup = focused.Parent == tblSpeechButtons;
        Control target = activity switch
        {
            AppActivity.Ready => inSpeechGroup ? btnSpeak : btnListen,
            AppActivity.PreparingSpeech or AppActivity.Speaking or AppActivity.SpeechPaused => btnSpeechStop,
            AppActivity.Listening or AppActivity.ListeningPaused => btnListenStop,
            _ => txtTranscript
        };
        target.Select();
    }

    private void ShowActivity(AppActivity activity)
    {
        (string text, Color color) = activity switch
        {
            AppActivity.PreparingSpeech => ("Ses hazırlanıyor…", Color.FromArgb(180, 110, 10)),
            AppActivity.Speaking => ("Metin okunuyor (Text-to-Speech)", Color.FromArgb(25, 100, 180)),
            AppActivity.SpeechPaused => ("Okuma duraklatıldı", Color.FromArgb(180, 110, 10)),
            AppActivity.LoadingRecognizer => ("Konuşma modeli yükleniyor…", Color.FromArgb(180, 110, 10)),
            AppActivity.Listening => ("Mikrofon dinleniyor (Speech-to-Text)", Color.FromArgb(185, 40, 50)),
            AppActivity.ListeningPaused => ("Dinleme duraklatıldı", Color.FromArgb(180, 110, 10)),
            AppActivity.StoppingRecognizer => ("Dinleme durduruluyor…", Color.FromArgb(180, 110, 10)),
            _ => ("Hazır", Color.FromArgb(40, 120, 70))
        };

        lblActivity.Text = "Aktif işlem:  " + text;
        lblActivity.BackColor = color;
    }

    private void ShowError(string title, string message)
    {
        if (_closing)
        {
            return;
        }

        lblInfo.Text = message.Split('\n')[0];
        MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
